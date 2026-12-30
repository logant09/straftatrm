using System;
using System.Collections;
using DG.Tweening;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Object.Synchronizing;
using FishNet.Serializing;
using FishNet.Serializing.Generated;
using FishNet.Transporting;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;

// Token: 0x0200003B RID: 59
public class PlayerPickup : NetworkBehaviour
{
	// Token: 0x06000296 RID: 662 RVA: 0x0001460E File Offset: 0x0001280E
	public void SetRightIKTarget(Transform transform)
	{
		this.TargetForRightIK = transform;
	}

	// Token: 0x06000297 RID: 663 RVA: 0x00014617 File Offset: 0x00012817
	public void SetLeftIKTarget(Transform transform)
	{
		this.TargetForLeftIK = transform;
	}

	// Token: 0x06000298 RID: 664 RVA: 0x00014620 File Offset: 0x00012820
	public void UpdateIKPoistion()
	{
		if (this.TargetForRightIK)
		{
			this.RightHandIKTarget.SetPositionAndRotation(this.TargetForRightIK.position, this.TargetForRightIK.rotation);
		}
		else
		{
			this.RightHandIKTarget.SetPositionAndRotation(this.RightIdlePosition.position, this.RightIdlePosition.rotation);
		}
		if (this.TargetForLeftIK)
		{
			this.LeftHandIKTarget.SetPositionAndRotation(this.TargetForLeftIK.position, this.TargetForLeftIK.rotation);
			return;
		}
		this.LeftHandIKTarget.SetPositionAndRotation(this.LeftIdlePosition.position, this.LeftIdlePosition.rotation);
	}

	// Token: 0x06000299 RID: 665 RVA: 0x000146D0 File Offset: 0x000128D0
	public override void OnStartClient()
	{
		base.OnStartClient();
		this.cam = base.GetComponent<FirstPersonController>().playerCamera;
		this.camHolder = base.GetComponent<FirstPersonController>().playerCameraHolder;
		this.playerController = base.GetComponent<FirstPersonController>();
		this.pickupPositionRightHand = new Transform[this.RightHandPositions.GetComponentsInChildren<ItemPosition>().Length];
		for (int i = 0; i < this.pickupPositionRightHand.Length; i++)
		{
			this.pickupPositionRightHand[i] = this.RightHandPositions.GetComponentsInChildren<ItemPosition>()[i].transform;
		}
		this.pickupPositionLeftHand = new Transform[this.LeftHandPositions.GetComponentsInChildren<ItemPosition>().Length];
		for (int j = 0; j < this.pickupPositionLeftHand.Length; j++)
		{
			this.pickupPositionLeftHand[j] = this.LeftHandPositions.GetComponentsInChildren<ItemPosition>()[j].transform;
		}
		this.pickupPositionBothHand = new Transform[this.BothHandPositions.GetComponentsInChildren<ItemPosition>().Length];
		for (int k = 0; k < this.pickupPositionBothHand.Length; k++)
		{
			this.pickupPositionBothHand[k] = this.BothHandPositions.GetComponentsInChildren<ItemPosition>()[k].transform;
		}
		this.aimPositionBothHand = new Transform[this.AimBothHandPositions.GetComponentsInChildren<ItemPosition>().Length];
		for (int l = 0; l < this.aimPositionBothHand.Length; l++)
		{
			this.aimPositionBothHand[l] = this.AimBothHandPositions.GetComponentsInChildren<ItemPosition>()[l].transform;
		}
		this.aimPositionRightHand = new Transform[this.AimRightHandPositions.GetComponentsInChildren<ItemPosition>().Length];
		for (int m = 0; m < this.aimPositionRightHand.Length; m++)
		{
			this.aimPositionRightHand[m] = this.AimRightHandPositions.GetComponentsInChildren<ItemPosition>()[m].transform;
		}
		this.pickupPositionOnline = new Transform[this.OnlinePositions.GetComponentsInChildren<ItemPosition>().Length];
		for (int n = 0; n < this.pickupPositionOnline.Length; n++)
		{
			this.pickupPositionOnline[n] = this.OnlinePositions.GetComponentsInChildren<ItemPosition>()[n].transform;
		}
	}

	// Token: 0x0600029A RID: 666 RVA: 0x000148BB File Offset: 0x00012ABB
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600029B RID: 667 RVA: 0x000148D0 File Offset: 0x00012AD0
	private void OnEnable()
	{
		this.interact = this.playerControls.Player.Interact;
		this.interact.Enable();
		this.interact.performed += this.HandleInteraction;
		this.drop = this.playerControls.Player.Drop;
		this.drop.Enable();
		this.drop.performed += this.HandleDrop;
		this.change = this.playerControls.Player.ChangeWeapon;
		this.change.Enable();
		this.change.performed += this.HandleDrop;
	}

	// Token: 0x0600029C RID: 668 RVA: 0x00014990 File Offset: 0x00012B90
	private void OnDisable()
	{
		this.interact.Disable();
		this.drop.Disable();
		this.change.Disable();
		this.change.performed -= this.HandleDrop;
		this.drop.performed -= this.HandleDrop;
		this.interact.performed -= this.HandleInteraction;
	}

	// Token: 0x0600029D RID: 669 RVA: 0x00014A04 File Offset: 0x00012C04
	private void Update()
	{
		this.UpdateIKPoistion();
		if (!base.IsOwner)
		{
			return;
		}
		this.RightHandFix();
		this.LeftHandFix();
		this.dropTimer -= Time.deltaTime;
		this.interactTimer -= Time.deltaTime;
		if (!this.SyncAccessor_hasObjectInHand)
		{
			this.playerController.movementFactor = 1f;
			this.playerController.jumpFactor = 1f;
			this.playerController.maxWallJumps = 1;
			this.playerController.wallJumpFactor = 1f;
		}
		if (this.cam != null)
		{
			this.HandleInteractionCheck();
			this.HandleInteractEnvironment();
			this.HandleAboubiGrab();
			if (this.SyncAccessor_objInHand == null && this.SyncAccessor_objInLeftHand == null)
			{
				this.animator.SetBool("TwoHanded", false);
				this.animator.SetBool("DoubleHanded", false);
				this.animator.SetBool("RightHanded", false);
				this.globalAnimator.SetBool("TwoHanded", false);
				this.globalAnimator.SetBool("DoubleSingle", false);
				this.globalAnimator.SetBool("SingleHanded", false);
				this.globalAnimator.SetBool("LeftHanded", false);
				return;
			}
			if (this.SyncAccessor_objInLeftHand == null && this.SyncAccessor_objInHand != null)
			{
				if (this.weaponInHand.requireBothHands)
				{
					if (this.behaviourInHand.rightHandAnim == "")
					{
						this.animator.SetBool("TwoHanded", true);
						this.animator.SetBool("DoubleHanded", false);
						this.animator.SetBool("RightHanded", false);
					}
					this.globalAnimator.SetBool("TwoHanded", true);
					this.globalAnimator.SetBool("DoubleSingle", false);
					this.globalAnimator.SetBool("SingleHanded", false);
					this.globalAnimator.SetBool("LeftHanded", false);
					return;
				}
				if (!this.weaponInHand.requireBothHands)
				{
					if (this.behaviourInHand.rightHandAnim == "")
					{
						this.animator.SetBool("TwoHanded", false);
						this.animator.SetBool("DoubleHanded", false);
						this.animator.SetBool("RightHanded", true);
					}
					this.globalAnimator.SetBool("TwoHanded", false);
					this.globalAnimator.SetBool("DoubleSingle", false);
					this.globalAnimator.SetBool("SingleHanded", true);
					this.globalAnimator.SetBool("LeftHanded", false);
					return;
				}
			}
			else
			{
				if (this.SyncAccessor_objInLeftHand != null && this.SyncAccessor_objInHand != null)
				{
					if (this.behaviourInLeftHand.leftHandAnim == "" && this.behaviourInHand.rightHandAnim == "")
					{
						this.animator.SetBool("TwoHanded", false);
						this.animator.SetBool("DoubleHanded", true);
						this.animator.SetBool("RightHanded", false);
					}
					this.globalAnimator.SetBool("TwoHanded", false);
					this.globalAnimator.SetBool("DoubleSingle", true);
					this.globalAnimator.SetBool("SingleHanded", false);
					this.globalAnimator.SetBool("LeftHanded", false);
					return;
				}
				if (this.SyncAccessor_objInLeftHand != null && this.SyncAccessor_objInHand == null)
				{
					if (this.behaviourInLeftHand.leftHandAnim == "")
					{
						this.animator.SetBool("TwoHanded", false);
						this.animator.SetBool("DoubleHanded", false);
						this.animator.SetBool("RightHanded", true);
					}
					this.globalAnimator.SetBool("TwoHanded", false);
					this.globalAnimator.SetBool("DoubleSingle", false);
					this.globalAnimator.SetBool("SingleHanded", false);
					this.globalAnimator.SetBool("LeftHanded", true);
					return;
				}
				if (!this.weaponInHand.requireBothHands)
				{
					if (this.behaviourInHand.rightHandAnim == "")
					{
						this.animator.SetBool("TwoHanded", false);
						this.animator.SetBool("DoubleHanded", false);
						this.animator.SetBool("RightHanded", true);
					}
					this.globalAnimator.SetBool("TwoHanded", false);
					this.globalAnimator.SetBool("DoubleSingle", false);
					this.globalAnimator.SetBool("SingleHanded", true);
					this.globalAnimator.SetBool("LeftHanded", false);
				}
			}
		}
	}

	// Token: 0x0600029E RID: 670 RVA: 0x00014EC8 File Offset: 0x000130C8
	private void RightHandPickup()
	{
		RaycastHit raycastHit;
		RaycastHit raycastHit2;
		if (Physics.Raycast(this.cam.transform.position, this.cam.transform.forward, out raycastHit, this.interactionDistance, this.interactionLayer))
		{
			if (!this.SyncAccessor_hasObjectInHand && raycastHit.transform.gameObject.layer == 7)
			{
				SoundManager.Instance.PlaySound(this.pickupClip);
				this.sync___set_value_objInHand(raycastHit.transform.gameObject, true);
				this.sync___set_value_hasObjectInHand(true, true);
				if (this.SyncAccessor_objInHand.GetComponent<Weapon>().requireBothHands)
				{
					this.SetObjectInHandServer(this.SyncAccessor_objInHand, this.pickupPositionBothHand[this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().camChildIndex].position, this.pickupPositionBothHand[this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().camChildIndex].rotation, this.cam.gameObject, true);
					this.SetRightIKTarget(this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().gripRight);
					this.SetLeftIKTarget(this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().gripLeft);
				}
				else
				{
					SoundManager.Instance.PlaySound(this.pickupClip);
					this.SetObjectInHandServer(this.SyncAccessor_objInHand, this.pickupPositionRightHand[this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().camChildIndex].position, this.pickupPositionRightHand[this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().camChildIndex].rotation, this.cam.gameObject, true);
					this.SetRightIKTarget(this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().gripRight);
				}
				this.RigBuilder.Build();
				return;
			}
			if (this.SyncAccessor_hasObjectInHand)
			{
				SoundManager.Instance.PlaySound(this.pickupClip);
				this.RightHandDrop();
				this.sync___set_value_objInHand(raycastHit.transform.gameObject, true);
				this.sync___set_value_hasObjectInHand(true, true);
				if (this.SyncAccessor_objInHand.GetComponent<Weapon>().requireBothHands)
				{
					this.SetObjectInHandServer(this.SyncAccessor_objInHand, this.pickupPositionBothHand[this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().camChildIndex].position, this.pickupPositionBothHand[this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().camChildIndex].rotation, this.cam.gameObject, true);
					this.SetRightIKTarget(this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().gripRight);
					this.SetLeftIKTarget(this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().gripLeft);
				}
				else
				{
					this.SetObjectInHandServer(this.SyncAccessor_objInHand, this.pickupPositionRightHand[this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().camChildIndex].position, this.pickupPositionRightHand[this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().camChildIndex].rotation, this.cam.gameObject, true);
					this.SetRightIKTarget(this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().gripRight);
				}
				this.RigBuilder.Build();
				return;
			}
		}
		else if (Physics.SphereCast(this.cam.transform.position, this.sphereRadius, this.cam.transform.forward, out raycastHit2, this.currentHitDistance, this.interactionLayer))
		{
			if (!this.SyncAccessor_hasObjectInHand && raycastHit2.transform.gameObject.layer == 7)
			{
				SoundManager.Instance.PlaySound(this.pickupClip);
				this.sync___set_value_objInHand(raycastHit2.transform.gameObject, true);
				this.sync___set_value_hasObjectInHand(true, true);
				if (this.SyncAccessor_objInHand.GetComponent<Weapon>().requireBothHands)
				{
					this.SetObjectInHandServer(this.SyncAccessor_objInHand, this.pickupPositionBothHand[this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().camChildIndex].position, this.pickupPositionBothHand[this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().camChildIndex].rotation, this.cam.gameObject, true);
					this.SetRightIKTarget(this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().gripRight);
					this.SetLeftIKTarget(this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().gripLeft);
				}
				else
				{
					this.SetObjectInHandServer(this.SyncAccessor_objInHand, this.pickupPositionRightHand[this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().camChildIndex].position, this.pickupPositionRightHand[this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().camChildIndex].rotation, this.cam.gameObject, true);
					this.SetRightIKTarget(this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().gripRight);
				}
				this.RigBuilder.Build();
				return;
			}
			if (this.SyncAccessor_hasObjectInHand)
			{
				SoundManager.Instance.PlaySound(this.pickupClip);
				this.RightHandDrop();
				this.sync___set_value_objInHand(raycastHit2.transform.gameObject, true);
				this.sync___set_value_hasObjectInHand(true, true);
				if (this.SyncAccessor_objInHand.GetComponent<Weapon>().requireBothHands)
				{
					this.SetObjectInHandServer(this.SyncAccessor_objInHand, this.pickupPositionBothHand[this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().camChildIndex].position, this.pickupPositionBothHand[this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().camChildIndex].rotation, this.cam.gameObject, true);
					this.SetRightIKTarget(this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().gripRight);
					this.SetLeftIKTarget(this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().gripLeft);
				}
				else
				{
					this.SetObjectInHandServer(this.SyncAccessor_objInHand, this.pickupPositionRightHand[this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().camChildIndex].position, this.pickupPositionRightHand[this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().camChildIndex].rotation, this.cam.gameObject, true);
					this.SetRightIKTarget(this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().gripRight);
				}
				this.RigBuilder.Build();
				return;
			}
		}
		else if (this.SyncAccessor_hasObjectInHand)
		{
			this.RightHandDrop();
		}
	}

	// Token: 0x0600029F RID: 671 RVA: 0x00015494 File Offset: 0x00013694
	private void LeftHandPickup()
	{
		RaycastHit raycastHit;
		RaycastHit raycastHit2;
		if (Physics.Raycast(this.cam.transform.position, this.cam.transform.forward, out raycastHit, this.interactionDistance, this.interactionLayer))
		{
			if (!this.SyncAccessor_hasObjectInLeftHand && raycastHit.transform.gameObject.layer == 7)
			{
				SoundManager.Instance.PlaySound(this.pickupClip);
				this.SetObjectInHandServer(raycastHit.transform.gameObject, this.pickupPositionLeftHand[raycastHit.transform.GetComponent<ItemBehaviour>().camChildIndexLeftHand].position, this.pickupPositionLeftHand[raycastHit.transform.GetComponent<ItemBehaviour>().camChildIndexLeftHand].rotation, this.cam.gameObject, false);
				this.sync___set_value_objInLeftHand(raycastHit.transform.gameObject, true);
				this.sync___set_value_hasObjectInLeftHand(true, true);
				this.SetLeftIKTarget(raycastHit.transform.GetComponent<ItemBehaviour>().gripLeft);
				this.RigBuilder.Build();
				return;
			}
			if (this.SyncAccessor_hasObjectInLeftHand)
			{
				SoundManager.Instance.PlaySound(this.pickupClip);
				this.LeftHandDrop();
				this.SetObjectInHandServer(raycastHit.transform.gameObject, this.pickupPositionLeftHand[raycastHit.transform.GetComponent<ItemBehaviour>().camChildIndexLeftHand].position, this.pickupPositionLeftHand[raycastHit.transform.GetComponent<ItemBehaviour>().camChildIndexLeftHand].rotation, this.cam.gameObject, false);
				this.sync___set_value_objInLeftHand(raycastHit.transform.gameObject, true);
				this.sync___set_value_hasObjectInLeftHand(true, true);
				this.SetLeftIKTarget(raycastHit.transform.GetComponent<ItemBehaviour>().gripLeft);
				this.RigBuilder.Build();
				return;
			}
		}
		else if (Physics.SphereCast(this.cam.transform.position, this.sphereRadius, this.cam.transform.forward, out raycastHit2, this.currentHitDistance, this.interactionLayer))
		{
			if (!this.SyncAccessor_hasObjectInLeftHand && raycastHit2.transform.gameObject.layer == 7)
			{
				SoundManager.Instance.PlaySound(this.pickupClip);
				this.SetObjectInHandServer(raycastHit2.transform.gameObject, this.pickupPositionLeftHand[raycastHit2.transform.GetComponent<ItemBehaviour>().camChildIndexLeftHand].position, this.pickupPositionLeftHand[raycastHit2.transform.GetComponent<ItemBehaviour>().camChildIndexLeftHand].rotation, this.cam.gameObject, false);
				this.sync___set_value_objInLeftHand(raycastHit2.transform.gameObject, true);
				this.sync___set_value_hasObjectInLeftHand(true, true);
				this.SetLeftIKTarget(raycastHit2.transform.GetComponent<ItemBehaviour>().gripLeft);
				this.RigBuilder.Build();
				return;
			}
			if (this.SyncAccessor_hasObjectInLeftHand)
			{
				SoundManager.Instance.PlaySound(this.pickupClip);
				this.LeftHandDrop();
				this.SetObjectInHandServer(raycastHit2.transform.gameObject, this.pickupPositionLeftHand[raycastHit2.transform.GetComponent<ItemBehaviour>().camChildIndexLeftHand].position, this.pickupPositionLeftHand[raycastHit2.transform.GetComponent<ItemBehaviour>().camChildIndexLeftHand].rotation, this.cam.gameObject, false);
				this.sync___set_value_objInLeftHand(raycastHit2.transform.gameObject, true);
				this.sync___set_value_hasObjectInLeftHand(true, true);
				this.SetLeftIKTarget(raycastHit2.transform.GetComponent<ItemBehaviour>().gripLeft);
				this.RigBuilder.Build();
				return;
			}
		}
		else if (this.SyncAccessor_hasObjectInLeftHand)
		{
			this.LeftHandDrop();
		}
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x00015834 File Offset: 0x00013A34
	public void RightHandDrop()
	{
		if (!this.SyncAccessor_hasObjectInHand || this.currentEnvironmentInteractable != null)
		{
			return;
		}
		SoundManager.Instance.PlaySound(this.dropClip);
		this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().StickOnGround();
		this.pauseManager.ChangeAmmoText("---", "", true);
		this.DropObjectServer(this.SyncAccessor_objInHand, true);
		this.sync___set_value_hasObjectInHand(false, true);
		if (this.SyncAccessor_objInHand.GetComponent<Weapon>().requireBothHands)
		{
			this.SetLeftIKTarget(this.LeftIdlePosition);
		}
		this.SetRightIKTarget(this.RightIdlePosition);
		this.sync___set_value_objInHand(null, true);
		this.RigBuilder.Build();
		if (this.SyncAccessor_hasObjectInLeftHand && this.currentInteractable == null)
		{
			this.SwitchWeapons();
		}
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x00015900 File Offset: 0x00013B00
	public void LeftHandDrop()
	{
		if (!this.SyncAccessor_hasObjectInLeftHand || this.currentEnvironmentInteractable != null)
		{
			return;
		}
		SoundManager.Instance.PlaySound(this.dropClip);
		this.SyncAccessor_objInLeftHand.GetComponent<ItemBehaviour>().StickOnGround();
		this.pauseManager.ChangeAmmoText("---", "", false);
		this.DropObjectServer(this.SyncAccessor_objInLeftHand, false);
		this.sync___set_value_hasObjectInLeftHand(false, true);
		this.SetLeftIKTarget(this.LeftIdlePosition);
		this.sync___set_value_objInLeftHand(null, true);
		this.RigBuilder.Build();
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x00015990 File Offset: 0x00013B90
	public void RightHandFix()
	{
		if (!this.SyncAccessor_hasObjectInHand)
		{
			return;
		}
		if (this.SyncAccessor_objInHand == null)
		{
			this.sync___set_value_hasObjectInHand(false, true);
			this.SetRightIKTarget(this.RightIdlePosition);
			return;
		}
		if (this.SyncAccessor_objInHand.layer == 7 || this.SyncAccessor_objInHand.layer == 9)
		{
			this.RightHandDrop();
			SoundManager.Instance.PlaySound(this.dropClip);
			this.pauseManager.ChangeAmmoText("---", "", true);
			this.sync___set_value_hasObjectInHand(false, true);
			if (this.SyncAccessor_objInLeftHand == null)
			{
				this.SetLeftIKTarget(this.LeftIdlePosition);
			}
			this.SetRightIKTarget(this.RightIdlePosition);
			this.sync___set_value_objInHand(null, true);
			this.RigBuilder.Build();
		}
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x00015A54 File Offset: 0x00013C54
	public void LeftHandFix()
	{
		if (!this.SyncAccessor_hasObjectInLeftHand)
		{
			return;
		}
		if (this.SyncAccessor_objInLeftHand == null)
		{
			this.sync___set_value_hasObjectInLeftHand(false, true);
			this.SetLeftIKTarget(this.LeftIdlePosition);
			return;
		}
		if (this.SyncAccessor_objInLeftHand.layer == 7 || this.SyncAccessor_objInLeftHand.layer == 9)
		{
			this.LeftHandDrop();
			SoundManager.Instance.PlaySound(this.dropClip);
			this.pauseManager.ChangeAmmoText("---", "", false);
			this.sync___set_value_hasObjectInLeftHand(false, true);
			this.SetLeftIKTarget(this.LeftIdlePosition);
			this.sync___set_value_objInLeftHand(null, true);
			this.RigBuilder.Build();
		}
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x00015B00 File Offset: 0x00013D00
	public void HandsReconstruct()
	{
		this.SetLeftIKTarget(this.LeftIdlePosition);
		this.SetRightIKTarget(this.RightIdlePosition);
		if (this.SyncAccessor_objInHand != null && this.SyncAccessor_objInHand.GetComponent<Weapon>().requireBothHands)
		{
			this.SetRightIKTarget(this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().gripRight);
			this.SetLeftIKTarget(this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().gripLeft);
		}
		else if (this.SyncAccessor_objInHand != null)
		{
			this.SetRightIKTarget(this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().gripRight);
		}
		if (this.SyncAccessor_objInLeftHand != null)
		{
			this.SetRightIKTarget(this.SyncAccessor_objInHand.GetComponent<ItemBehaviour>().gripLeft);
		}
		this.RigBuilder.Build();
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x00015BC7 File Offset: 0x00013DC7
	private IEnumerator BuildOnDrop()
	{
		yield return new WaitForSeconds(0.1f);
		yield break;
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x00015BCF File Offset: 0x00013DCF
	[ServerRpc]
	private void GiveOwnerToObj(GameObject obj)
	{
		this.RpcWriter___Server_GiveOwnerToObj_1934289915(obj);
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x00015BDC File Offset: 0x00013DDC
	private void HandleInteraction(InputAction.CallbackContext ctx)
	{
		if (this.pauseManager.pause || this.pauseManager.chatting || this.pauseManager.startRound || this.interactTimer > 0f || !this.playerController.SyncAccessor_canMove)
		{
			return;
		}
		this.interactTimer = 0.1f;
		bool flag = true;
		this.PlayerGrab();
		Weapon weapon;
		if (this.currentInteractable != null && this.currentInteractable.TryGetComponent<Weapon>(out weapon))
		{
			flag = (weapon.SyncAccessor_currentAmmo > 0 && !weapon.cantTakeSafeBool);
		}
		if (!flag)
		{
			return;
		}
		if (this.currentInteractable && !this.currentInteractable.canTake)
		{
			return;
		}
		if (this.currentInteractable != null && this.interactionSphere)
		{
			this.currentInteractable.OnInteract();
		}
		if (this.currentEnvironmentInteractable != null)
		{
			this.currentEnvironmentInteractable.GetComponent<NetworkObject>().RemoveOwnership();
			this.GiveOwnerToObj(this.currentEnvironmentInteractable.gameObject);
			this.currentEnvironmentInteractable.OnInteract(base.transform);
		}
		if (this.SyncAccessor_hasObjectInHand && this.SyncAccessor_objInHand.GetComponent<DualLauncher>() != null && this.SyncAccessor_objInHand.GetComponent<DualLauncher>().SyncAccessor_grenadeOpen)
		{
			return;
		}
		if (this.SyncAccessor_hasObjectInLeftHand && this.SyncAccessor_objInLeftHand.GetComponent<DualLauncher>() != null && this.SyncAccessor_objInLeftHand.GetComponent<DualLauncher>().SyncAccessor_grenadeOpen)
		{
			return;
		}
		if (this.cam != null && this.dropTimer < 0f)
		{
			this.dropTimer = 0.1f;
			if (this.currentInteractable != null && this.interactionSphere && !this.SyncAccessor_hasObjectInHand)
			{
				this.RightHandPickup();
				if (this.SyncAccessor_hasObjectInLeftHand && this.currentInteractable.GetComponent<Weapon>().requireBothHands)
				{
					this.LeftHandDrop();
					return;
				}
			}
			else if (this.currentInteractable != null && this.interactionSphere && this.SyncAccessor_hasObjectInHand)
			{
				if (this.SyncAccessor_objInHand.GetComponent<Weapon>().requireBothHands)
				{
					this.RightHandPickup();
					Weapon weapon2;
					this.currentInteractable.TryGetComponent<Weapon>(out weapon2);
					return;
				}
				Weapon weapon3;
				if (this.currentInteractable.TryGetComponent<Weapon>(out weapon3) && this.SyncAccessor_hasObjectInHand && this.SyncAccessor_hasObjectInLeftHand)
				{
					if (weapon3.requireBothHands)
					{
						this.RightHandDrop();
						this.LeftHandDrop();
						this.RightHandPickup();
						return;
					}
					if (this.SyncAccessor_objInHand.GetComponent<Weapon>().SyncAccessor_currentAmmo <= 0)
					{
						this.RightHandPickup();
						return;
					}
					this.LeftHandPickup();
					return;
				}
				else
				{
					Weapon weapon4;
					if (!this.currentInteractable.TryGetComponent<Weapon>(out weapon4))
					{
						this.LeftHandPickup();
						return;
					}
					if (weapon4.requireBothHands)
					{
						this.RightHandPickup();
						return;
					}
					if (this.SyncAccessor_objInHand.GetComponent<Weapon>().SyncAccessor_currentAmmo <= 0)
					{
						this.RightHandPickup();
						return;
					}
					if (!this.SyncAccessor_hasObjectInLeftHand)
					{
						this.LeftHandPickup();
						return;
					}
					if (this.SyncAccessor_objInLeftHand.GetComponent<Weapon>().SyncAccessor_currentAmmo <= 0)
					{
						this.LeftHandPickup();
						return;
					}
				}
			}
			else if (this.currentInteractable == null && this.SyncAccessor_hasObjectInLeftHand)
			{
				if (!this.SyncAccessor_hasObjectInHand)
				{
					this.LeftHandPickup();
					return;
				}
				if (this.SyncAccessor_objInLeftHand.GetComponent<Weapon>().SyncAccessor_currentAmmo <= 0)
				{
					this.LeftHandPickup();
					return;
				}
				if (this.SyncAccessor_objInHand.GetComponent<Weapon>().SyncAccessor_currentAmmo <= 0)
				{
					this.RightHandPickup();
					return;
				}
				this.LeftHandPickup();
				return;
			}
			else if (this.currentInteractable == null && this.SyncAccessor_hasObjectInHand)
			{
				this.RightHandPickup();
			}
		}
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x00015F56 File Offset: 0x00014156
	private void HandleDrop(InputAction.CallbackContext ctx)
	{
		this.SwitchWeapons();
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x00015F60 File Offset: 0x00014160
	private void SwitchWeapons()
	{
		if (this.pauseManager.pause || this.pauseManager.chatting)
		{
			return;
		}
		if (this.cam != null)
		{
			if (this.dropTimer > 0f)
			{
				return;
			}
			if (this.SyncAccessor_hasObjectInHand && this.SyncAccessor_hasObjectInLeftHand)
			{
				this.dropTimer = 0.1f;
				if (this.SyncAccessor_objInHand.GetComponent<Weapon>().requireBothHands)
				{
					return;
				}
				SoundManager.Instance.PlaySound(this.switchWeaponsClip);
				GameObject gameObject = this.SyncAccessor_objInHand;
				GameObject gameObject2 = this.SyncAccessor_objInLeftHand;
				this.DropObjectServer(this.SyncAccessor_objInHand, true);
				this.DropObjectServer(this.SyncAccessor_objInLeftHand, false);
				this.SetObjectInHandServer(gameObject, this.pickupPositionLeftHand[gameObject.GetComponent<ItemBehaviour>().camChildIndexLeftHand].position, this.pickupPositionLeftHand[gameObject.GetComponent<ItemBehaviour>().camChildIndexLeftHand].rotation, this.cam.gameObject, false);
				this.SetObjectInHandServer(gameObject2, this.pickupPositionRightHand[gameObject2.GetComponent<ItemBehaviour>().camChildIndex].position, this.pickupPositionRightHand[gameObject2.GetComponent<ItemBehaviour>().camChildIndex].rotation, this.cam.gameObject, true);
				this.SetRightIKTarget(gameObject2.GetComponent<ItemBehaviour>().gripRight);
				this.SetLeftIKTarget(gameObject.GetComponent<ItemBehaviour>().gripLeft);
				this.sync___set_value_objInHand(gameObject2, true);
				this.sync___set_value_objInLeftHand(gameObject, true);
				this.RigBuilder.Build();
				return;
			}
			else
			{
				if (this.SyncAccessor_hasObjectInLeftHand)
				{
					this.dropTimer = 0.1f;
					SoundManager.Instance.PlaySound(this.switchWeaponsClip);
					this.pauseManager.ChangeAmmoText("---", "", false);
					GameObject gameObject3 = this.SyncAccessor_objInLeftHand;
					this.DropObjectServer(this.SyncAccessor_objInLeftHand, false);
					this.SetObjectInHandServer(gameObject3, this.pickupPositionRightHand[gameObject3.GetComponent<ItemBehaviour>().camChildIndex].position, this.pickupPositionRightHand[gameObject3.GetComponent<ItemBehaviour>().camChildIndex].rotation, this.cam.gameObject, true);
					this.SetRightIKTarget(gameObject3.GetComponent<ItemBehaviour>().gripRight);
					this.SetLeftIKTarget(this.LeftIdlePosition);
					this.sync___set_value_objInHand(gameObject3, true);
					this.sync___set_value_objInLeftHand(null, true);
					this.sync___set_value_hasObjectInLeftHand(false, true);
					this.sync___set_value_hasObjectInHand(true, true);
					this.RigBuilder.Build();
					return;
				}
				if (this.SyncAccessor_hasObjectInHand)
				{
					this.dropTimer = 0.1f;
					if (this.weaponInHand.requireBothHands)
					{
						return;
					}
					SoundManager.Instance.PlaySound(this.switchWeaponsClip);
					this.pauseManager.ChangeAmmoText("---", "", true);
					GameObject gameObject4 = this.SyncAccessor_objInHand;
					this.DropObjectServer(this.SyncAccessor_objInHand, true);
					this.SetObjectInHandServer(gameObject4, this.pickupPositionLeftHand[gameObject4.GetComponent<ItemBehaviour>().camChildIndexLeftHand].position, this.pickupPositionLeftHand[gameObject4.GetComponent<ItemBehaviour>().camChildIndexLeftHand].rotation, this.cam.gameObject, false);
					this.SetRightIKTarget(this.RightIdlePosition);
					this.SetLeftIKTarget(gameObject4.GetComponent<ItemBehaviour>().gripLeft);
					this.sync___set_value_objInHand(null, true);
					this.sync___set_value_objInLeftHand(gameObject4, true);
					this.sync___set_value_hasObjectInLeftHand(true, true);
					this.sync___set_value_hasObjectInHand(false, true);
					this.RigBuilder.Build();
				}
			}
		}
	}

	// Token: 0x060002AA RID: 682 RVA: 0x00016297 File Offset: 0x00014497
	[ServerRpc(RunLocally = true)]
	private void SetObjectInHandServer(GameObject obj, Vector3 position, Quaternion rotation, GameObject player, bool rightHand)
	{
		this.RpcWriter___Server_SetObjectInHandServer_46969756(obj, position, rotation, player, rightHand);
		this.RpcLogic___SetObjectInHandServer_46969756(obj, position, rotation, player, rightHand);
	}

	// Token: 0x060002AB RID: 683 RVA: 0x000162D0 File Offset: 0x000144D0
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void SetObjectInHandObserver(GameObject obj, Vector3 position, Quaternion rotation, GameObject player, bool rightHand)
	{
		this.RpcWriter___Observers_SetObjectInHandObserver_46969756(obj, position, rotation, player, rightHand);
		this.RpcLogic___SetObjectInHandObserver_46969756(obj, position, rotation, player, rightHand);
	}

	// Token: 0x060002AC RID: 684 RVA: 0x00016311 File Offset: 0x00014511
	[ServerRpc(RunLocally = true)]
	private void DropObjectServer(GameObject obj, bool rightHand)
	{
		this.RpcWriter___Server_DropObjectServer_2127535046(obj, rightHand);
		this.RpcLogic___DropObjectServer_2127535046(obj, rightHand);
	}

	// Token: 0x060002AD RID: 685 RVA: 0x00016330 File Offset: 0x00014530
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void DropObjectObserver(GameObject obj, bool rightHand)
	{
		this.RpcWriter___Observers_DropObjectObserver_2127535046(obj, rightHand);
		this.RpcLogic___DropObjectObserver_2127535046(obj, rightHand);
	}

	// Token: 0x060002AE RID: 686 RVA: 0x0001635C File Offset: 0x0001455C
	private void HandleInteractEnvironment()
	{
		RaycastHit raycastHit;
		if (Physics.Raycast(this.cam.transform.position, this.cam.transform.forward, out raycastHit, this.interactionDistance, this.environmentInteractionLayer) && this.currentInteractable == null)
		{
			raycastHit.collider.TryGetComponent<InteractEnvironment>(out this.currentEnvironmentInteractable);
			if (!this.currentEnvironmentObject)
			{
				this.currentEnvironmentInteractable.OnFocus();
			}
			this.currentEnvironmentObject = raycastHit.collider.gameObject;
		}
		else if (this.currentEnvironmentInteractable)
		{
			this.currentEnvironmentInteractable.OnLoseFocus();
			this.currentEnvironmentInteractable = null;
			this.currentEnvironmentObject = null;
		}
		if (this.currentEnvironmentInteractable != null && this.SyncAccessor_objInHand == null && Input.GetMouseButtonDown(0))
		{
			this.currentEnvironmentInteractable.GetComponent<NetworkObject>().RemoveOwnership();
			this.GiveOwnerToObj(this.currentEnvironmentInteractable.gameObject);
			this.currentEnvironmentInteractable.OnInteract(base.transform);
		}
		if (this.currentEnvironmentInteractable == null)
		{
			PauseManager.Instance.interactPopup.gameObject.SetActive(false);
		}
	}

	// Token: 0x060002AF RID: 687 RVA: 0x00016490 File Offset: 0x00014690
	private void HandleInteractionCheck()
	{
		RaycastHit raycastHit;
		if (Physics.Raycast(this.cam.transform.position, this.cam.transform.forward, out raycastHit, this.maxSphereDistance, this.landLayer))
		{
			this.currentHitObject = raycastHit.transform.gameObject;
			this.currentHitDistance = raycastHit.distance + this.sphereRadius;
		}
		else
		{
			this.currentHitDistance = this.maxSphereDistance;
			this.currentHitObject = null;
		}
		RaycastHit raycastHit2;
		if (Physics.Raycast(this.cam.transform.position, this.cam.transform.forward, out raycastHit2, this.maxInteractionDistance, this.landLayer))
		{
			if (raycastHit2.transform.gameObject.layer == 7)
			{
				this.currentHitObject = raycastHit2.transform.gameObject;
			}
			this.interactionDistance = raycastHit2.distance;
		}
		else
		{
			this.interactionDistance = this.maxInteractionDistance;
		}
		RaycastHit raycastHit3;
		RaycastHit raycastHit4;
		if (Physics.Raycast(this.cam.transform.position, this.cam.transform.forward, out raycastHit3, this.interactionDistance, this.interactionLayer))
		{
			this.interactionSphere = true;
			Interactable interactable = this.currentInteractable ? this.currentInteractable : null;
			raycastHit3.collider.TryGetComponent<Interactable>(out this.currentInteractable);
			if (interactable && interactable != this.currentInteractable)
			{
				interactable.OnLoseFocus();
			}
			this.currentObject = raycastHit3.collider.gameObject;
			if (this.currentInteractable)
			{
				this.currentInteractable.OnFocus();
			}
		}
		else if (Physics.SphereCast(this.cam.transform.position, this.sphereRadius, this.cam.transform.forward, out raycastHit4, this.currentHitDistance, this.interactionLayer))
		{
			this.interactionSphere = true;
			Interactable interactable2 = this.currentInteractable ? this.currentInteractable : null;
			raycastHit4.collider.TryGetComponent<Interactable>(out this.currentInteractable);
			if (interactable2 && interactable2 != this.currentInteractable)
			{
				interactable2.OnLoseFocus();
			}
			this.currentObject = raycastHit4.collider.gameObject;
			if (this.currentInteractable)
			{
				this.currentInteractable.OnFocus();
			}
		}
		else if (this.currentInteractable)
		{
			this.interactionSphere = false;
			this.currentInteractable.OnLoseFocus();
			this.currentInteractable = null;
			this.currentObject = null;
		}
		if (this.currentInteractable == null)
		{
			PauseManager.Instance.grabPopup.gameObject.SetActive(false);
			this.interactionSphere = false;
		}
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x0001675A File Offset: 0x0001495A
	private void OnDestroy()
	{
		PauseManager.Instance.grabPopup.gameObject.SetActive(false);
		PauseManager.Instance.interactPopup.gameObject.SetActive(false);
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x00016788 File Offset: 0x00014988
	private void OnDrawGizmos()
	{
		if (this.cam == null)
		{
			return;
		}
		Gizmos.color = Color.red;
		Debug.DrawLine(this.cam.transform.position, this.cam.transform.position + this.cam.transform.forward * this.currentHitDistance);
		Gizmos.DrawWireSphere(this.cam.transform.position + this.cam.transform.forward * this.currentHitDistance, this.sphereRadius);
		Debug.DrawRay(this.cam.transform.position, this.cam.transform.forward * this.interactionDistance, Color.green);
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x00016864 File Offset: 0x00014A64
	private void PlayerGrab()
	{
		RaycastHit raycastHit;
		if (this.ragdoll)
		{
			this.ragdoll.SetParent(null);
			foreach (Rigidbody rigidbody in this.ragdoll.GetComponentsInChildren<Rigidbody>())
			{
				rigidbody.isKinematic = false;
				rigidbody.AddExplosionForce(150f, this.cam.transform.position - this.cam.transform.forward, 0f, 1f, ForceMode.Impulse);
			}
			RagdollSound componentInChildren = this.ragdoll.GetComponentInChildren<RagdollSound>();
			if (componentInChildren)
			{
				componentInChildren.thrownByLocalPlayer = true;
			}
			this.hips = null;
			this.ragdoll = null;
		}
		else if (Physics.Raycast(this.cam.transform.position, this.cam.transform.forward, out raycastHit, this.interactionDistance, this.ragdollInteractionLayer) && raycastHit.transform.gameObject.layer == LayerMask.NameToLayer("Ragdoll"))
		{
			this.RightHandDrop();
			this.LeftHandDrop();
			this.ragdoll = raycastHit.transform.root;
			this.ragdoll.SetParent(this.cam.transform);
			foreach (Rigidbody rigidbody2 in this.ragdoll.GetComponentsInChildren<Rigidbody>())
			{
				if (rigidbody2.gameObject.name == "Hips")
				{
					this.hips = rigidbody2.transform;
					rigidbody2.isKinematic = true;
				}
			}
		}
		if (this.enemyBody)
		{
			this.SetEnemyParent(false, this.camPoint, this.enemyBody);
			this.BumpPlayerServer(this.cam.transform.forward, 70f, this.enemyBody);
			return;
		}
		if (!this.playerController.SyncAccessor_canMove)
		{
			return;
		}
		RaycastHit raycastHit2;
		if (Physics.Raycast(this.cam.transform.position, this.cam.transform.forward, out raycastHit2, this.interactionDistance, this.bodyInteractionLayer) && raycastHit2.transform.gameObject.layer == LayerMask.NameToLayer("Body"))
		{
			this.enemyBody = raycastHit2.transform.GetComponentInParent<PlayerHealth>();
			if (!this.enemyBody.controller.SyncAccessor_canMove)
			{
				this.SetEnemyParent(true, base.transform, this.enemyBody);
				return;
			}
			this.enemyBody = null;
		}
	}

	// Token: 0x060002B3 RID: 691 RVA: 0x00016ADC File Offset: 0x00014CDC
	private Transform FindRecursive(string name, Transform root)
	{
		Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>(true);
		Transform result = null;
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.gameObject.name == name)
			{
				result = transform;
				break;
			}
		}
		return result;
	}

	// Token: 0x060002B4 RID: 692 RVA: 0x00016B20 File Offset: 0x00014D20
	private void HandleAboubiGrab()
	{
		if (this.hips)
		{
			this.hips.position = this.cam.transform.position + this.cam.transform.forward * 1.5f;
		}
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x00016B74 File Offset: 0x00014D74
	[ServerRpc]
	private void BumpPlayerServer(Vector3 direction, float force, PlayerHealth ph)
	{
		this.RpcWriter___Server_BumpPlayerServer_1076951378(direction, force, ph);
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x00016B88 File Offset: 0x00014D88
	[ServerRpc]
	private void SetEnemyParent(bool set, Transform t, PlayerHealth ph)
	{
		this.RpcWriter___Server_SetEnemyParent_3492863138(set, t, ph);
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x00016B9C File Offset: 0x00014D9C
	[ObserversRpc]
	private void SetEnemyParentObservers(bool set)
	{
		this.RpcWriter___Observers_SetEnemyParentObservers_1140765316(set);
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x00016BD4 File Offset: 0x00014DD4
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_PlayerPickup_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_PlayerPickup_Assembly-CSharp.dll = true;
		this.syncVar___objInLeftHand = new SyncVar<GameObject>(this, 3U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.objInLeftHand);
		this.syncVar___hasObjectInLeftHand = new SyncVar<bool>(this, 2U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.hasObjectInLeftHand);
		this.syncVar___objInHand = new SyncVar<GameObject>(this, 1U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.objInHand);
		this.syncVar___hasObjectInHand = new SyncVar<bool>(this, 0U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.hasObjectInHand);
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_GiveOwnerToObj_1934289915));
		base.RegisterServerRpc(1U, new ServerRpcDelegate(this.RpcReader___Server_SetObjectInHandServer_46969756));
		base.RegisterObserversRpc(2U, new ClientRpcDelegate(this.RpcReader___Observers_SetObjectInHandObserver_46969756));
		base.RegisterServerRpc(3U, new ServerRpcDelegate(this.RpcReader___Server_DropObjectServer_2127535046));
		base.RegisterObserversRpc(4U, new ClientRpcDelegate(this.RpcReader___Observers_DropObjectObserver_2127535046));
		base.RegisterServerRpc(5U, new ServerRpcDelegate(this.RpcReader___Server_BumpPlayerServer_1076951378));
		base.RegisterServerRpc(6U, new ServerRpcDelegate(this.RpcReader___Server_SetEnemyParent_3492863138));
		base.RegisterObserversRpc(7U, new ClientRpcDelegate(this.RpcReader___Observers_SetEnemyParentObservers_1140765316));
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___PlayerPickup));
	}

	// Token: 0x060002BA RID: 698 RVA: 0x00016D68 File Offset: 0x00014F68
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_PlayerPickup_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_PlayerPickup_Assembly-CSharp.dll = true;
		this.syncVar___objInLeftHand.SetRegistered();
		this.syncVar___hasObjectInLeftHand.SetRegistered();
		this.syncVar___objInHand.SetRegistered();
		this.syncVar___hasObjectInHand.SetRegistered();
	}

	// Token: 0x060002BB RID: 699 RVA: 0x00016DA7 File Offset: 0x00014FA7
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060002BC RID: 700 RVA: 0x00016DB8 File Offset: 0x00014FB8
	private void RpcWriter___Server_GiveOwnerToObj_1934289915(GameObject obj)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteGameObject(obj);
		base.SendServerRpc(0U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060002BD RID: 701 RVA: 0x00016EB9 File Offset: 0x000150B9
	private void RpcLogic___GiveOwnerToObj_1934289915(GameObject obj)
	{
		obj.transform.GetComponent<NetworkObject>().GiveOwnership(base.Owner);
	}

	// Token: 0x060002BE RID: 702 RVA: 0x00016ED4 File Offset: 0x000150D4
	private void RpcReader___Server_GiveOwnerToObj_1934289915(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___GiveOwnerToObj_1934289915(obj);
	}

	// Token: 0x060002BF RID: 703 RVA: 0x00016F18 File Offset: 0x00015118
	private void RpcWriter___Server_SetObjectInHandServer_46969756(GameObject obj, Vector3 position, Quaternion rotation, GameObject player, bool rightHand)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteGameObject(obj);
		writer.WriteVector3(position);
		writer.WriteQuaternion(rotation, AutoPackType.Packed);
		writer.WriteGameObject(player);
		writer.WriteBoolean(rightHand);
		base.SendServerRpc(1U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x00017052 File Offset: 0x00015252
	private void RpcLogic___SetObjectInHandServer_46969756(GameObject obj, Vector3 position, Quaternion rotation, GameObject player, bool rightHand)
	{
		this.SetObjectInHandObserver(obj, position, rotation, player, rightHand);
		obj.GetComponent<NetworkObject>().GiveOwnership(base.Owner);
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x00017074 File Offset: 0x00015274
	private void RpcReader___Server_SetObjectInHandServer_46969756(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		Vector3 position = PooledReader0.ReadVector3();
		Quaternion rotation = PooledReader0.ReadQuaternion(AutoPackType.Packed);
		GameObject player = PooledReader0.ReadGameObject();
		bool rightHand = PooledReader0.ReadBoolean();
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___SetObjectInHandServer_46969756(obj, position, rotation, player, rightHand);
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x0001710C File Offset: 0x0001530C
	private void RpcWriter___Observers_SetObjectInHandObserver_46969756(GameObject obj, Vector3 position, Quaternion rotation, GameObject player, bool rightHand)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteGameObject(obj);
		writer.WriteVector3(position);
		writer.WriteQuaternion(rotation, AutoPackType.Packed);
		writer.WriteGameObject(player);
		writer.WriteBoolean(rightHand);
		base.SendObserversRpc(2U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x000171FC File Offset: 0x000153FC
	private void RpcLogic___SetObjectInHandObserver_46969756(GameObject obj, Vector3 position, Quaternion rotation, GameObject player, bool rightHand)
	{
		if (!base.IsOwner)
		{
			obj.transform.position = this.pickupPositionOnline[rightHand ? 0 : 1].position;
			obj.transform.rotation = this.pickupPositionOnline[rightHand ? 0 : 1].rotation;
		}
		if (base.IsOwner)
		{
			obj.transform.localScale = new Vector3(2f, 2f, 2f);
		}
		if (!base.IsOwner)
		{
			obj.transform.localScale = new Vector3(1f, 1f, 1f);
			obj.GetComponent<ItemBehaviour>().KillAnimation();
		}
		if (base.IsOwner)
		{
			PauseManager.Instance.MoveAmmoDisplay(true, rightHand);
			if (rightHand)
			{
				this.weaponInHand = obj.GetComponent<Weapon>();
				this.behaviourInHand = obj.GetComponent<ItemBehaviour>();
			}
			else if (!rightHand)
			{
				this.weaponInLeftHand = obj.GetComponent<Weapon>();
				this.behaviourInLeftHand = obj.GetComponent<ItemBehaviour>();
			}
		}
		obj.transform.parent = (obj.GetComponent<Weapon>().requireBothHands ? this.pickupPositionBothHand[obj.GetComponent<ItemBehaviour>().camChildIndex].transform : (rightHand ? this.pickupPositionRightHand[obj.GetComponent<ItemBehaviour>().camChildIndex].transform : this.pickupPositionLeftHand[obj.GetComponent<ItemBehaviour>().camChildIndexLeftHand].transform));
		obj.GetComponent<ItemBehaviour>().playerPickup = this;
		if (obj.GetComponent<ItemBehaviour>().rightHandAnim != "")
		{
			this.animator.SetBool("TwoHanded", false);
			this.animator.SetBool("DoubleHanded", false);
			this.animator.SetBool("RightHanded", false);
			this.animator.SetBool(rightHand ? obj.GetComponent<ItemBehaviour>().rightHandAnim : obj.GetComponent<ItemBehaviour>().leftHandAnim, true);
		}
		obj.GetComponent<ItemBehaviour>().playerController = base.GetComponent<FirstPersonController>();
		obj.GetComponent<ItemBehaviour>().rootObject = base.gameObject;
		obj.GetComponent<ItemBehaviour>().OnGrab(base.IsOwner, rightHand);
		obj.GetComponent<ItemBehaviour>().lastPlayerHolder = base.gameObject;
		obj.GetComponent<ItemBehaviour>().KillTweens();
		obj.GetComponent<Weapon>().camAnimScript = this.camAnimScript;
		obj.GetComponent<Weapon>().heldOnce = true;
		obj.GetComponent<Weapon>().playerValues = this.playerValues;
		obj.GetComponent<ItemBehaviour>().isTaken = true;
		obj.GetComponent<ItemBehaviour>().cam = this.cam;
		obj.GetComponent<Weapon>().inRightHand = rightHand;
		obj.GetComponent<Weapon>().inLeftHand = !rightHand;
		obj.GetComponent<Weapon>().fpArms = this.fpArms;
		obj.GetComponent<ItemBehaviour>().SetLayer();
		obj.layer = 8;
		if (obj.GetComponent<ItemBehaviour>().aimWeapon && base.IsOwner)
		{
			this.playerController.zoomFOV = obj.GetComponent<ItemBehaviour>().aimFOV + ((!Crosshair.Instance.canScopeAim) ? (this.playerController.defaultFOV - 68f) : 0f);
		}
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x00017508 File Offset: 0x00015708
	private void RpcReader___Observers_SetObjectInHandObserver_46969756(PooledReader PooledReader0, Channel channel)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		Vector3 position = PooledReader0.ReadVector3();
		Quaternion rotation = PooledReader0.ReadQuaternion(AutoPackType.Packed);
		GameObject player = PooledReader0.ReadGameObject();
		bool rightHand = PooledReader0.ReadBoolean();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___SetObjectInHandObserver_46969756(obj, position, rotation, player, rightHand);
	}

	// Token: 0x060002C5 RID: 709 RVA: 0x0001758C File Offset: 0x0001578C
	private void RpcWriter___Server_DropObjectServer_2127535046(GameObject obj, bool rightHand)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteGameObject(obj);
		writer.WriteBoolean(rightHand);
		base.SendServerRpc(3U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x0001769A File Offset: 0x0001589A
	private void RpcLogic___DropObjectServer_2127535046(GameObject obj, bool rightHand)
	{
		this.DropObjectObserver(obj, rightHand);
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x000176A4 File Offset: 0x000158A4
	private void RpcReader___Server_DropObjectServer_2127535046(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		bool rightHand = PooledReader0.ReadBoolean();
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___DropObjectServer_2127535046(obj, rightHand);
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x00017704 File Offset: 0x00015904
	private void RpcWriter___Observers_DropObjectObserver_2127535046(GameObject obj, bool rightHand)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteGameObject(obj);
		writer.WriteBoolean(rightHand);
		base.SendObserversRpc(4U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x000177C8 File Offset: 0x000159C8
	private void RpcLogic___DropObjectObserver_2127535046(GameObject obj, bool rightHand)
	{
		if (!base.IsOwner)
		{
			obj.GetComponent<ItemBehaviour>().StickOnGroundObservers();
		}
		obj.transform.DOKill(false);
		if (base.IsOwner)
		{
			PauseManager.Instance.MoveAmmoDisplay(false, rightHand);
			this.playerController.isZooming = (this.playerController.aimToggle ? this.playerController.isZooming : this.playerController.zoom.IsPressed());
			this.playerController.isScopeAiming = false;
			if (rightHand)
			{
				this.weaponInHand = null;
				this.behaviourInHand = null;
			}
			else if (!rightHand)
			{
				this.weaponInLeftHand = null;
				this.behaviourInLeftHand = null;
			}
		}
		if (obj.GetComponent<ItemBehaviour>().rightHandAnim != "")
		{
			this.animator.SetBool(rightHand ? obj.GetComponent<ItemBehaviour>().rightHandAnim : obj.GetComponent<ItemBehaviour>().leftHandAnim, false);
		}
		this.camAnimScript.rotateBack = true;
		obj.GetComponent<ItemBehaviour>().playerPickup = null;
		obj.GetComponent<ItemBehaviour>().playerController = null;
		obj.GetComponent<ItemBehaviour>().rootObject = null;
		obj.GetComponent<ItemBehaviour>().OnDrop(this.cam);
		obj.GetComponent<Weapon>().camAnimScript = null;
		obj.GetComponent<ItemBehaviour>().cam = null;
		obj.transform.parent = null;
		obj.transform.localScale = new Vector3(2f, 2f, 2f);
		obj.GetComponent<ItemBehaviour>().UnsetLayer();
		obj.layer = 7;
		this.RigBuilder.Build();
	}

	// Token: 0x060002CA RID: 714 RVA: 0x00017950 File Offset: 0x00015B50
	private void RpcReader___Observers_DropObjectObserver_2127535046(PooledReader PooledReader0, Channel channel)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		bool rightHand = PooledReader0.ReadBoolean();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___DropObjectObserver_2127535046(obj, rightHand);
	}

	// Token: 0x060002CB RID: 715 RVA: 0x0001799C File Offset: 0x00015B9C
	private void RpcWriter___Server_BumpPlayerServer_1076951378(Vector3 direction, float force, PlayerHealth ph)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteVector3(direction);
		writer.WriteSingle(force, AutoPackType.Unpacked);
		writer.Write___PlayerHealthFishNet.Serializing.Generated(ph);
		base.SendServerRpc(5U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060002CC RID: 716 RVA: 0x00017ABC File Offset: 0x00015CBC
	private void RpcLogic___BumpPlayerServer_1076951378(Vector3 direction, float force, PlayerHealth ph)
	{
		ph.bounceDirection = direction;
		ph.bounceForce = force;
		ph.shouldBounce = true;
	}

	// Token: 0x060002CD RID: 717 RVA: 0x00017AD4 File Offset: 0x00015CD4
	private void RpcReader___Server_BumpPlayerServer_1076951378(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		Vector3 direction = PooledReader0.ReadVector3();
		float force = PooledReader0.ReadSingle(AutoPackType.Unpacked);
		PlayerHealth ph = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___PlayerHealthFishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___BumpPlayerServer_1076951378(direction, force, ph);
	}

	// Token: 0x060002CE RID: 718 RVA: 0x00017B40 File Offset: 0x00015D40
	private void RpcWriter___Server_SetEnemyParent_3492863138(bool set, Transform t, PlayerHealth ph)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteBoolean(set);
		writer.WriteTransform(t);
		writer.Write___PlayerHealthFishNet.Serializing.Generated(ph);
		base.SendServerRpc(6U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060002CF RID: 719 RVA: 0x00017C5B File Offset: 0x00015E5B
	private void RpcLogic___SetEnemyParent_3492863138(bool set, Transform t, PlayerHealth ph)
	{
		if (!set)
		{
			ph.GetComponent<NetworkObject>().UnsetParent();
			ph.controller.sync___set_value_canMove(true, true);
		}
		else
		{
			ph.GetComponent<NetworkObject>().SetParent(t.GetComponent<NetworkBehaviour>());
		}
		this.SetEnemyParentObservers(set);
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x00017C94 File Offset: 0x00015E94
	private void RpcReader___Server_SetEnemyParent_3492863138(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		bool set = PooledReader0.ReadBoolean();
		Transform t = PooledReader0.ReadTransform();
		PlayerHealth ph = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___PlayerHealthFishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___SetEnemyParent_3492863138(set, t, ph);
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x00017CF8 File Offset: 0x00015EF8
	private void RpcWriter___Observers_SetEnemyParentObservers_1140765316(bool set)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteBoolean(set);
		base.SendObserversRpc(7U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x00017DAE File Offset: 0x00015FAE
	private void RpcLogic___SetEnemyParentObservers_1140765316(bool set)
	{
		if (!set)
		{
			this.enemyBody = null;
		}
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x00017DBC File Offset: 0x00015FBC
	private void RpcReader___Observers_SetEnemyParentObservers_1140765316(PooledReader PooledReader0, Channel channel)
	{
		bool set = PooledReader0.ReadBoolean();
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___SetEnemyParentObservers_1140765316(set);
	}

	// Token: 0x17000051 RID: 81
	// (get) Token: 0x060002D4 RID: 724 RVA: 0x00017DED File Offset: 0x00015FED
	// (set) Token: 0x060002D5 RID: 725 RVA: 0x00017DF5 File Offset: 0x00015FF5
	public bool SyncAccessor_hasObjectInHand
	{
		get
		{
			return this.hasObjectInHand;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.hasObjectInHand = value;
			}
			this.syncVar___hasObjectInHand.SetValue(value, value);
		}
	}

	// Token: 0x060002D6 RID: 726 RVA: 0x00017E2C File Offset: 0x0001602C
	public virtual bool ReadSyncVar___PlayerPickup(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 == 3U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_objInLeftHand(this.syncVar___objInLeftHand.GetValue(true), true);
				return true;
			}
			GameObject value = PooledReader0.ReadGameObject();
			this.sync___set_value_objInLeftHand(value, Boolean2);
			return true;
		}
		else if (UInt321 == 2U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_hasObjectInLeftHand(this.syncVar___hasObjectInLeftHand.GetValue(true), true);
				return true;
			}
			bool value2 = PooledReader0.ReadBoolean();
			this.sync___set_value_hasObjectInLeftHand(value2, Boolean2);
			return true;
		}
		else if (UInt321 == 1U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_objInHand(this.syncVar___objInHand.GetValue(true), true);
				return true;
			}
			GameObject value3 = PooledReader0.ReadGameObject();
			this.sync___set_value_objInHand(value3, Boolean2);
			return true;
		}
		else
		{
			if (UInt321 != 0U)
			{
				return false;
			}
			if (PooledReader0 == null)
			{
				this.sync___set_value_hasObjectInHand(this.syncVar___hasObjectInHand.GetValue(true), true);
				return true;
			}
			bool value4 = PooledReader0.ReadBoolean();
			this.sync___set_value_hasObjectInHand(value4, Boolean2);
			return true;
		}
	}

	// Token: 0x17000052 RID: 82
	// (get) Token: 0x060002D7 RID: 727 RVA: 0x00017F4A File Offset: 0x0001614A
	// (set) Token: 0x060002D8 RID: 728 RVA: 0x00017F52 File Offset: 0x00016152
	public GameObject SyncAccessor_objInHand
	{
		get
		{
			return this.objInHand;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.objInHand = value;
			}
			this.syncVar___objInHand.SetValue(value, value);
		}
	}

	// Token: 0x17000053 RID: 83
	// (get) Token: 0x060002D9 RID: 729 RVA: 0x00017F87 File Offset: 0x00016187
	// (set) Token: 0x060002DA RID: 730 RVA: 0x00017F8F File Offset: 0x0001618F
	public bool SyncAccessor_hasObjectInLeftHand
	{
		get
		{
			return this.hasObjectInLeftHand;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.hasObjectInLeftHand = value;
			}
			this.syncVar___hasObjectInLeftHand.SetValue(value, value);
		}
	}

	// Token: 0x17000054 RID: 84
	// (get) Token: 0x060002DB RID: 731 RVA: 0x00017FC4 File Offset: 0x000161C4
	// (set) Token: 0x060002DC RID: 732 RVA: 0x00017FCC File Offset: 0x000161CC
	public GameObject SyncAccessor_objInLeftHand
	{
		get
		{
			return this.objInLeftHand;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.objInLeftHand = value;
			}
			this.syncVar___objInLeftHand.SetValue(value, value);
		}
	}

	// Token: 0x060002DD RID: 733 RVA: 0x00018001 File Offset: 0x00016201
	public virtual void Awake___UserLogic()
	{
		this.playerControls = InputManager.inputActions;
		this.playerValues = base.GetComponent<PlayerValues>();
		this.pauseManager = PauseManager.Instance;
	}

	// Token: 0x040002E8 RID: 744
	private PlayerControls playerControls;

	// Token: 0x040002E9 RID: 745
	private FirstPersonController playerController;

	// Token: 0x040002EA RID: 746
	private InputAction interact;

	// Token: 0x040002EB RID: 747
	private InputAction drop;

	// Token: 0x040002EC RID: 748
	private InputAction change;

	// Token: 0x040002ED RID: 749
	[Header("Interaction")]
	[SerializeField]
	private float interactionDistance;

	// Token: 0x040002EE RID: 750
	[SerializeField]
	private LayerMask interactionLayer;

	// Token: 0x040002EF RID: 751
	[SerializeField]
	private LayerMask environmentInteractionLayer;

	// Token: 0x040002F0 RID: 752
	[SerializeField]
	private LayerMask bodyInteractionLayer;

	// Token: 0x040002F1 RID: 753
	[SerializeField]
	private LayerMask ragdollInteractionLayer;

	// Token: 0x040002F2 RID: 754
	[SerializeField]
	private float sphereRadius = 0.5f;

	// Token: 0x040002F3 RID: 755
	[SerializeField]
	private float maxSphereDistance = 5f;

	// Token: 0x040002F4 RID: 756
	[SerializeField]
	private float maxInteractionDistance = 5f;

	// Token: 0x040002F5 RID: 757
	[SerializeField]
	private float currentHitDistance;

	// Token: 0x040002F6 RID: 758
	[SerializeField]
	private LayerMask landLayer;

	// Token: 0x040002F7 RID: 759
	[SerializeField]
	private Animator animator;

	// Token: 0x040002F8 RID: 760
	[SerializeField]
	public Animator globalAnimator;

	// Token: 0x040002F9 RID: 761
	public Transform fpArms;

	// Token: 0x040002FA RID: 762
	public Interactable currentInteractable;

	// Token: 0x040002FB RID: 763
	public InteractEnvironment currentEnvironmentInteractable;

	// Token: 0x040002FC RID: 764
	public InteractEnvironment heldEnvironmentInteractable;

	// Token: 0x040002FD RID: 765
	public GameObject currentObject;

	// Token: 0x040002FE RID: 766
	public GameObject currentHitObject;

	// Token: 0x040002FF RID: 767
	public GameObject currentEnvironmentObject;

	// Token: 0x04000300 RID: 768
	private bool interactionSphere;

	// Token: 0x04000301 RID: 769
	[HideInInspector]
	public PlayerValues playerValues;

	// Token: 0x04000302 RID: 770
	public Transform[] pickupPositionRightHand;

	// Token: 0x04000303 RID: 771
	public Transform[] pickupPositionBothHand;

	// Token: 0x04000304 RID: 772
	public Transform[] pickupPositionLeftHand;

	// Token: 0x04000305 RID: 773
	public Transform[] aimPositionBothHand;

	// Token: 0x04000306 RID: 774
	public Transform[] aimPositionRightHand;

	// Token: 0x04000307 RID: 775
	public Transform[] pickupPositionOnline;

	// Token: 0x04000308 RID: 776
	public Transform RightHandIKTarget;

	// Token: 0x04000309 RID: 777
	public Transform LeftHandIKTarget;

	// Token: 0x0400030A RID: 778
	private Transform TargetForRightIK;

	// Token: 0x0400030B RID: 779
	private Transform TargetForLeftIK;

	// Token: 0x0400030C RID: 780
	[SerializeField]
	private Transform LeftIdlePosition;

	// Token: 0x0400030D RID: 781
	[SerializeField]
	private Transform RightIdlePosition;

	// Token: 0x0400030E RID: 782
	[SerializeField]
	private RigBuilder RigBuilder;

	// Token: 0x0400030F RID: 783
	[Space]
	[SerializeField]
	private AudioClip pickupClip;

	// Token: 0x04000310 RID: 784
	[SerializeField]
	private AudioClip dropClip;

	// Token: 0x04000311 RID: 785
	[SerializeField]
	private AudioClip switchWeaponsClip;

	// Token: 0x04000312 RID: 786
	[Space]
	private Camera cam;

	// Token: 0x04000313 RID: 787
	[SerializeField]
	private GameObject graphics;

	// Token: 0x04000314 RID: 788
	[SerializeField]
	private GameObject RightHandPositions;

	// Token: 0x04000315 RID: 789
	[SerializeField]
	private GameObject BothHandPositions;

	// Token: 0x04000316 RID: 790
	[SerializeField]
	private GameObject LeftHandPositions;

	// Token: 0x04000317 RID: 791
	[SerializeField]
	private GameObject AimBothHandPositions;

	// Token: 0x04000318 RID: 792
	[SerializeField]
	private GameObject AimRightHandPositions;

	// Token: 0x04000319 RID: 793
	[SerializeField]
	private GameObject OnlinePositions;

	// Token: 0x0400031A RID: 794
	private GameObject camHolder;

	// Token: 0x0400031B RID: 795
	public CameraShakeConstrains camAnimScript;

	// Token: 0x0400031C RID: 796
	[SyncVar]
	public bool hasObjectInHand;

	// Token: 0x0400031D RID: 797
	[SyncVar]
	public GameObject objInHand;

	// Token: 0x0400031E RID: 798
	private Weapon weaponInHand;

	// Token: 0x0400031F RID: 799
	private ItemBehaviour behaviourInHand;

	// Token: 0x04000320 RID: 800
	[SyncVar]
	public bool hasObjectInLeftHand;

	// Token: 0x04000321 RID: 801
	[SyncVar]
	public GameObject objInLeftHand;

	// Token: 0x04000322 RID: 802
	private Weapon weaponInLeftHand;

	// Token: 0x04000323 RID: 803
	private ItemBehaviour behaviourInLeftHand;

	// Token: 0x04000324 RID: 804
	private PauseManager pauseManager;

	// Token: 0x04000325 RID: 805
	private float dropTimer;

	// Token: 0x04000326 RID: 806
	private float interactTimer;

	// Token: 0x04000327 RID: 807
	private PlayerHealth enemyBody;

	// Token: 0x04000328 RID: 808
	private Transform ragdoll;

	// Token: 0x04000329 RID: 809
	private Transform hips;

	// Token: 0x0400032A RID: 810
	[SerializeField]
	private Transform camPoint;

	// Token: 0x0400032B RID: 811
	public SyncVar<bool> syncVar___hasObjectInHand;

	// Token: 0x0400032C RID: 812
	public SyncVar<GameObject> syncVar___objInHand;

	// Token: 0x0400032D RID: 813
	public SyncVar<bool> syncVar___hasObjectInLeftHand;

	// Token: 0x0400032E RID: 814
	public SyncVar<GameObject> syncVar___objInLeftHand;

	// Token: 0x0400032F RID: 815
	private bool dll;

	// Token: 0x04000330 RID: 816
	private bool dll;
}
