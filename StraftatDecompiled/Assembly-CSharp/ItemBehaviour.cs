using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using FishNet;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using UnityEngine;

// Token: 0x02000093 RID: 147
public class ItemBehaviour : Interactable
{
	// Token: 0x060005F0 RID: 1520 RVA: 0x00025318 File Offset: 0x00023518
	public override void OnFocus()
	{
		PauseManager.Instance.grabPopup.gameObject.SetActive(true);
		PauseManager.Instance.grabPopup.text = this.weaponName.ToLower() + " [" + PauseManager.Instance.InteractPromptLetter.ToLower() + "]";
		foreach (Material material in this.hoveredObjectMat)
		{
			material.SetFloat("_OutlineWidth", 0.007f);
		}
	}

	// Token: 0x060005F1 RID: 1521 RVA: 0x000253C0 File Offset: 0x000235C0
	public override void OnInteract()
	{
		this.dispenserStart = false;
		base.transform.DOKill(false);
	}

	// Token: 0x060005F2 RID: 1522 RVA: 0x000253D8 File Offset: 0x000235D8
	public override void OnLoseFocus()
	{
		PauseManager.Instance.grabPopup.gameObject.SetActive(false);
		foreach (Material material in this.hoveredObjectMat)
		{
			material.SetFloat("_OutlineWidth", 0f);
		}
	}

	// Token: 0x060005F3 RID: 1523 RVA: 0x00025448 File Offset: 0x00023648
	public void OnGrab(bool owner, bool rightHand)
	{
		if (base.GetComponent<Rigidbody>() != null)
		{
			UnityEngine.Object.Destroy(base.GetComponent<Rigidbody>());
		}
		if (!owner || !rightHand)
		{
			return;
		}
		Crosshair.Instance.standCrosshair = this.standCrosshair;
		Crosshair.Instance.sprintCrosshair = this.sprintCrosshair;
		Crosshair.Instance.instantAimLens = this.instantAimLens;
		if (this.aimWeapon && this.aimCrosshair != null)
		{
			Crosshair.Instance.aimCrosshair = this.aimCrosshair;
			Crosshair.Instance.canScopeAim = true;
			return;
		}
		Crosshair.Instance.canScopeAim = false;
	}

	// Token: 0x060005F4 RID: 1524 RVA: 0x000254E4 File Offset: 0x000236E4
	public void OnDrop(Camera tempCam)
	{
		this.weaponScript.isClicked = false;
		this.dispenserStart = false;
		base.gameObject.AddComponent<Rigidbody>();
		this.tempRb = base.GetComponent<Rigidbody>();
		this.tempRb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
		this.tempRb.drag = 0f;
		this.tempRb.interpolation = RigidbodyInterpolation.Interpolate;
		this.tempRb.AddForce(tempCam.transform.forward * this.ejectForce, ForceMode.Impulse);
		UnityEngine.Random.Range(-1, 1);
		this.tempRb.AddTorque(tempCam.transform.forward * this.torqueForce + base.transform.right * this.torqueForce, ForceMode.Impulse);
	}

	// Token: 0x060005F5 RID: 1525 RVA: 0x000255AC File Offset: 0x000237AC
	[ObserversRpc(RunLocally = true)]
	public void DispenserDrop(Vector3 dir)
	{
		this.RpcWriter___Observers_DispenserDrop_4276783012(dir);
		this.RpcLogic___DispenserDrop_4276783012(dir);
	}

	// Token: 0x060005F6 RID: 1526 RVA: 0x000255D0 File Offset: 0x000237D0
	private void Start()
	{
		this.maxPivot = -this.maxPivot;
		this.weaponScript = base.GetComponent<Weapon>();
		base.transform.localScale = new Vector3(2f, 2f, 2f);
		this.audio = base.GetComponent<AudioSource>();
		this.initialLocalPosition = base.transform.localPosition;
		this.hoveredObjectRenderer = base.GetComponentsInChildren<MeshRenderer>();
		this.hoveredObjectMat.Clear();
		for (int i = 0; i < this.hoveredObjectRenderer.Length; i++)
		{
			foreach (Material item in this.hoveredObjectRenderer[i].materials)
			{
				this.hoveredObjectMat.Add(item);
			}
		}
		this.col = base.GetComponent<Collider>();
		this.gripRight = base.GetComponentsInChildren<Grip>()[0].transform;
		this.gripLeft = base.GetComponentsInChildren<Grip>()[1].transform;
		if (!this.dispenserStart && base.gameObject.name != "Pig Held Item")
		{
			this.groundMov = base.transform.DOLocalMove(base.transform.localPosition + base.transform.parent.up / 2f, 1.4f, false).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
		}
		if (base.GetComponentInChildren<AimStrafePivot>() != null)
		{
			this.aimStrafePivot = base.GetComponentInChildren<AimStrafePivot>().transform;
		}
	}

	// Token: 0x060005F7 RID: 1527 RVA: 0x00025748 File Offset: 0x00023948
	private void Update()
	{
		if (base.gameObject.name == "Pig Held Item")
		{
			return;
		}
		if (this.rootObject == null)
		{
			this.col.enabled = true;
		}
		else
		{
			this.col.enabled = false;
		}
		if (this.dispenserStart)
		{
			base.transform.DOKill(false);
		}
		if (this.rootObject == null)
		{
			if (this.tempRb == null && !this.dispenserStart)
			{
				base.transform.Rotate(0f, 20f * Time.deltaTime, 0f);
			}
			return;
		}
		if (this.rootObject.layer == 3)
		{
			base.transform.position = (this.weaponScript.inRightHand ? this.playerPickup.pickupPositionOnline[0].position : this.playerPickup.pickupPositionOnline[1].position);
			base.transform.rotation = (this.weaponScript.inRightHand ? this.playerPickup.pickupPositionOnline[0].rotation : this.playerPickup.pickupPositionOnline[1].rotation);
			if (this.aimStrafePivot)
			{
				this.aimStrafePivot.localRotation = Quaternion.Slerp(this.aimStrafePivot.localRotation, Quaternion.Euler(this.aimStrafePivot.localRotation.x, this.aimStrafePivot.localRotation.y, 0f), this.aimStrafeLeanSpeed * Time.deltaTime);
			}
			return;
		}
		if (this.weaponScript.inRightHand)
		{
			this.CalculateMovementInput();
			if (this.aimCrosshair != null && this.playerController.isAiming && !this.weaponScript.isReloading)
			{
				this.playerController.isScopeAiming = true;
				if (this.aimWeapon && this.aimCrosshair != null)
				{
					Crosshair.Instance.canScopeAim = true;
				}
				else
				{
					Crosshair.Instance.canScopeAim = false;
				}
			}
			else
			{
				this.playerController.isScopeAiming = false;
				if (this.aimWeapon && this.aimCrosshair != null)
				{
					Crosshair.Instance.canScopeAim = false;
				}
			}
			if (this.playerController.isAiming && this.aimWeapon && !this.weaponScript.isReloading)
			{
				this.WeaponTransform(this.weaponScript.requireBothHands ? this.playerPickup.aimPositionBothHand[this.aimIndex] : this.playerPickup.aimPositionRightHand[this.aimIndex]);
				if (this.aimStrafePivot)
				{
					this.aimStrafePivot.localRotation = Quaternion.Slerp(this.aimStrafePivot.localRotation, Quaternion.Euler(this.aimStrafePivot.localRotation.x, this.aimStrafePivot.localRotation.y, (this.currentInputRaw.x != 0f) ? (this.aimStrafePivot.localRotation.z + this.currentInputRaw.x * this.maxPivot) : 0f), this.aimStrafeLeanSpeed * Time.deltaTime);
					return;
				}
			}
			else
			{
				if (this.weaponScript.requireBothHands)
				{
					this.finalPos = this.playerPickup.pickupPositionBothHand[this.camChildIndex].position;
					this.WeaponTransform(this.playerPickup.pickupPositionBothHand[this.camChildIndex]);
					return;
				}
				this.finalPos = this.playerPickup.pickupPositionRightHand[this.camChildIndex].position;
				this.WeaponTransform(this.playerPickup.pickupPositionRightHand[this.camChildIndex]);
				if (this.aimStrafePivot)
				{
					this.aimStrafePivot.localRotation = Quaternion.Slerp(this.aimStrafePivot.localRotation, Quaternion.Euler(this.aimStrafePivot.localRotation.x, this.aimStrafePivot.localRotation.y, 0f), this.aimStrafeLeanSpeed * Time.deltaTime);
					return;
				}
			}
		}
		else if (this.weaponScript.inLeftHand)
		{
			this.CalculateMovementInput();
			this.WeaponTransform(this.playerPickup.pickupPositionLeftHand[this.camChildIndexLeftHand]);
			this.finalPos = this.playerPickup.pickupPositionLeftHand[this.camChildIndexLeftHand].position;
		}
	}

	// Token: 0x060005F8 RID: 1528 RVA: 0x00025BA4 File Offset: 0x00023DA4
	public void InstantComeBackOnFire()
	{
		if (!this.weaponScript.inRightHand)
		{
			if (this.weaponScript.inLeftHand)
			{
				base.transform.position = this.playerPickup.pickupPositionLeftHand[this.camChildIndexLeftHand].position;
				base.transform.localRotation = this.playerPickup.pickupPositionLeftHand[this.camChildIndexLeftHand].localRotation;
				Physics.SyncTransforms();
			}
			return;
		}
		if (this.playerController.isAiming && this.aimWeapon)
		{
			base.transform.position = (this.weaponScript.requireBothHands ? this.playerPickup.aimPositionBothHand[this.aimIndex].position : this.playerPickup.aimPositionRightHand[this.aimIndex].position);
			base.transform.localRotation = (this.weaponScript.requireBothHands ? this.playerPickup.aimPositionBothHand[this.aimIndex].localRotation : this.playerPickup.aimPositionRightHand[this.aimIndex].localRotation);
			Physics.SyncTransforms();
			return;
		}
		if (this.weaponScript.requireBothHands)
		{
			base.transform.position = this.playerPickup.pickupPositionBothHand[this.camChildIndex].position;
			base.transform.localRotation = this.playerPickup.pickupPositionBothHand[this.camChildIndex].localRotation;
			Physics.SyncTransforms();
			return;
		}
		base.transform.position = this.playerPickup.pickupPositionRightHand[this.camChildIndex].position;
		base.transform.localRotation = this.playerPickup.pickupPositionRightHand[this.camChildIndex].localRotation;
		Physics.SyncTransforms();
	}

	// Token: 0x060005F9 RID: 1529 RVA: 0x000023BA File Offset: 0x000005BA
	private void FixedUpdate()
	{
	}

	// Token: 0x060005FA RID: 1530 RVA: 0x00025D69 File Offset: 0x00023F69
	public void KillAnimation()
	{
		if (base.transform != null)
		{
			base.transform.DOKill(false);
		}
	}

	// Token: 0x060005FB RID: 1531 RVA: 0x00025D86 File Offset: 0x00023F86
	private void WeaponTransform(Transform pos)
	{
		this.TiltSway(pos.localRotation);
		this.WeaponSway(pos.position);
	}

	// Token: 0x060005FC RID: 1532 RVA: 0x00025DA0 File Offset: 0x00023FA0
	private void CalculateMovementInput()
	{
		if (this.playerController != null)
		{
			this.currentInputRaw = this.playerController.currentInputRaw;
		}
		this.alreadyPlayed = false;
	}

	// Token: 0x060005FD RID: 1533 RVA: 0x00025DC8 File Offset: 0x00023FC8
	private void ItemMovement(Vector3 initialPosition)
	{
		if (this.currentInputRaw != Vector2.zero)
		{
			this.movTimer += Time.deltaTime * ((Input.GetKey(KeyCode.C) || Input.GetKey(KeyCode.LeftControl)) ? this.crouchBobSpeed : (Input.GetKey(KeyCode.LeftShift) ? this.sprintBobSpeed : this.walkBobSpeed));
		}
		else
		{
			this.movTimer = 0f;
		}
		float y = initialPosition.y;
		if (this.currentInputRaw != Vector2.zero)
		{
			base.transform.position = new Vector3(initialPosition.x, y + Mathf.Sin(this.movTimer) * ((Input.GetKey(KeyCode.C) || Input.GetKey(KeyCode.LeftControl)) ? this.crouchBobAmount : (Input.GetKey(KeyCode.LeftShift) ? this.sprintBobAmount : this.walkBobAmount)), initialPosition.z);
			return;
		}
		base.transform.position = initialPosition;
	}

	// Token: 0x060005FE RID: 1534 RVA: 0x00025EC8 File Offset: 0x000240C8
	private void WeaponSway(Vector3 initialPosition)
	{
		RaycastHit raycastHit;
		if (Physics.SphereCast(this.cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), this.radius, out raycastHit, this.distance, this.clippingLayerMask))
		{
			base.transform.position = Vector3.Lerp(base.transform.position, initialPosition - this.cam.transform.forward * this.offsetCurve.Evaluate(raycastHit.distance / this.distance), Time.deltaTime * this.smoothAmount);
			return;
		}
		this.InputX = -Input.GetAxis("Mouse X");
		this.InputY = -Input.GetAxis("Mouse Y");
		float x = Mathf.Clamp(this.InputX * this.amount, -this.maxAmount, this.maxAmount);
		float y = Mathf.Clamp(this.InputY * this.amount, -this.maxAmount, this.maxAmount);
		initialPosition + new Vector3(x, y, 0f);
		base.transform.position = Vector3.Lerp(base.transform.position, initialPosition, Time.deltaTime * this.smoothAmount);
	}

	// Token: 0x060005FF RID: 1535 RVA: 0x00026010 File Offset: 0x00024210
	private void TiltSway(Quaternion initialRotation)
	{
		float num = -Mathf.Clamp(Input.GetAxis("Mouse X") * this.rotationAmount, -this.maxRotationAmount, this.maxRotationAmount);
		float num2 = -Mathf.Clamp(-Input.GetAxis("Mouse Y") * this.rotationAmount, -this.maxRotationAmount, this.maxRotationAmount);
		initialRotation * Quaternion.Euler(new Vector3(this.rotationX ? num2 : 0f, this.rotationY ? num : 0f, this.rotationZ ? num : 0f));
		base.transform.localRotation = Quaternion.Slerp(base.transform.localRotation, initialRotation, Time.deltaTime * this.smoothRotation);
	}

	// Token: 0x06000600 RID: 1536 RVA: 0x000260D4 File Offset: 0x000242D4
	public void StickOnGround()
	{
		if (this.rootObject == null)
		{
			return;
		}
		Collider[] array = Physics.OverlapSphere(this.finalPos, 0.7f, this.groundLayer);
		Collider[] array2 = Physics.OverlapSphere(this.rootObject.transform.position + Vector3.up + this.rootObject.transform.forward, 0.7f, this.groundLayer);
		if (array.Length != 0 || array2.Length != 0)
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(this.rootObject.transform.position, -Vector3.up, out raycastHit, float.PositiveInfinity, this.groundLayer))
			{
				this.tween1 = base.transform.DOMove(raycastHit.point + new Vector3(0f, 0.5f, 0f), 0.5f, false).SetEase(Ease.OutQuart);
				this.tween2 = base.transform.DORotate(new Vector3(raycastHit.normal.x, this.rootObject.transform.eulerAngles.y, raycastHit.normal.z), 0.5f, RotateMode.Fast);
				return;
			}
		}
		else
		{
			Quaternion.Euler(base.transform.rotation.x, base.transform.eulerAngles.y - 90f, base.transform.rotation.z);
			base.transform.position = this.cam.transform.position + this.cam.transform.forward;
		}
	}

	// Token: 0x06000601 RID: 1537 RVA: 0x00026284 File Offset: 0x00024484
	public void StickOnGroundObservers()
	{
		if (this.rootObject == null)
		{
			return;
		}
		Collider[] array = Physics.OverlapSphere(this.finalPos, 0.7f, this.groundLayer);
		Collider[] array2 = Physics.OverlapSphere(this.rootObject.transform.position + Vector3.up + this.rootObject.transform.forward, 0.7f, this.groundLayer);
		if (array.Length != 0 || array2.Length != 0)
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(this.rootObject.transform.position, -Vector3.up, out raycastHit, float.PositiveInfinity, this.groundLayer))
			{
				base.transform.position = raycastHit.point + new Vector3(0f, 0.5f, 0f);
				base.transform.rotation = Quaternion.Euler(raycastHit.normal.x, this.rootObject.transform.eulerAngles.y, raycastHit.normal.z);
				return;
			}
		}
		else
		{
			Quaternion.Euler(base.transform.rotation.x, base.transform.eulerAngles.y - 90f, base.transform.rotation.z);
			base.transform.position = this.cam.transform.position + this.cam.transform.forward;
		}
	}

	// Token: 0x06000602 RID: 1538 RVA: 0x000023BA File Offset: 0x000005BA
	public void GroundMovement()
	{
	}

	// Token: 0x06000603 RID: 1539 RVA: 0x00026418 File Offset: 0x00024618
	private void SetLayerAllChildren(Transform root, int layer)
	{
		foreach (Transform transform in root.GetComponentsInChildren<Transform>(true))
		{
			if (transform.tag == "vfx")
			{
				return;
			}
			transform.gameObject.layer = layer;
		}
	}

	// Token: 0x06000604 RID: 1540 RVA: 0x0002645E File Offset: 0x0002465E
	public void KillTweens()
	{
		if (base.transform != null)
		{
			base.transform.DOPause();
			base.transform.DOKill(false);
		}
	}

	// Token: 0x06000605 RID: 1541 RVA: 0x00026487 File Offset: 0x00024687
	public void SetLayer()
	{
		this.SetLayerAllChildren(base.transform, 8);
	}

	// Token: 0x06000606 RID: 1542 RVA: 0x00026496 File Offset: 0x00024696
	public void UnsetLayer()
	{
		this.SetLayerAllChildren(base.transform, 0);
	}

	// Token: 0x06000607 RID: 1543 RVA: 0x0000E182 File Offset: 0x0000C382
	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
	}

	// Token: 0x06000608 RID: 1544 RVA: 0x000264A8 File Offset: 0x000246A8
	private void OnCollisionEnter(Collision col)
	{
		if (this.tempRb && !this.alreadyPlayed)
		{
			this.alreadyPlayed = true;
			if (this.tempRb.velocity.magnitude > 0.5f && this.audio != null)
			{
				this.audio.spatialBlend = 1f;
				this.audio.PlayOneShot(this.hitSurfaceClip, Mathf.Clamp(this.tempRb.velocity.magnitude, 1.3f, 5f) / 5f);
			}
		}
	}

	// Token: 0x0600060A RID: 1546 RVA: 0x00026676 File Offset: 0x00024876
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_ItemBehaviour_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_ItemBehaviour_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
		base.RegisterObserversRpc(0U, new ClientRpcDelegate(this.RpcReader___Observers_DispenserDrop_4276783012));
	}

	// Token: 0x0600060B RID: 1547 RVA: 0x000266A6 File Offset: 0x000248A6
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_ItemBehaviour_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_ItemBehaviour_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
	}

	// Token: 0x0600060C RID: 1548 RVA: 0x000266BF File Offset: 0x000248BF
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600060D RID: 1549 RVA: 0x000266D0 File Offset: 0x000248D0
	private void RpcWriter___Observers_DispenserDrop_4276783012(Vector3 dir)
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
		writer.WriteVector3(dir);
		base.SendObserversRpc(0U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x0600060E RID: 1550 RVA: 0x00026788 File Offset: 0x00024988
	public void RpcLogic___DispenserDrop_4276783012(Vector3 dir)
	{
		this.dispenserStart = true;
		base.gameObject.AddComponent<Rigidbody>();
		this.tempRb = base.GetComponent<Rigidbody>();
		this.tempRb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
		this.tempRb.drag = 0f;
		this.tempRb.interpolation = RigidbodyInterpolation.Interpolate;
		this.tempRb.AddForce(dir * this.ejectForce / 2f, ForceMode.Impulse);
		this.tempRb.AddTorque(dir * this.torqueForce + base.transform.right * this.torqueForce, ForceMode.Impulse);
		UnityEngine.Random.Range(-1, 1);
	}

	// Token: 0x0600060F RID: 1551 RVA: 0x0002683C File Offset: 0x00024A3C
	private void RpcReader___Observers_DispenserDrop_4276783012(PooledReader PooledReader0, Channel channel)
	{
		Vector3 dir = PooledReader0.ReadVector3();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___DispenserDrop_4276783012(dir);
	}

	// Token: 0x06000610 RID: 1552 RVA: 0x00026877 File Offset: 0x00024A77
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		base.Awake();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000611 RID: 1553 RVA: 0x000023BA File Offset: 0x000005BA
	public override void Awake___UserLogic()
	{
	}

	// Token: 0x0400058D RID: 1421
	public string weaponName;

	// Token: 0x0400058E RID: 1422
	public bool heavy;

	// Token: 0x0400058F RID: 1423
	public bool vertical;

	// Token: 0x04000590 RID: 1424
	public int camChildIndex;

	// Token: 0x04000591 RID: 1425
	public int camChildIndexLeftHand;

	// Token: 0x04000592 RID: 1426
	public int aimIndex;

	// Token: 0x04000593 RID: 1427
	public bool aimWeapon = true;

	// Token: 0x04000594 RID: 1428
	public float aimFOV = 45f;

	// Token: 0x04000595 RID: 1429
	[Space]
	public bool vfxAttachedOnGun;

	// Token: 0x04000596 RID: 1430
	public ParticleSystem smokeTrail;

	// Token: 0x04000597 RID: 1431
	[Space]
	public string rightHandAnim;

	// Token: 0x04000598 RID: 1432
	public string leftHandAnim;

	// Token: 0x04000599 RID: 1433
	public string outofhandsAnim;

	// Token: 0x0400059A RID: 1434
	[SerializeField]
	private Sprite standCrosshair;

	// Token: 0x0400059B RID: 1435
	[SerializeField]
	private Sprite sprintCrosshair;

	// Token: 0x0400059C RID: 1436
	[SerializeField]
	private bool instantAimLens;

	// Token: 0x0400059D RID: 1437
	[SerializeField]
	private Sprite aimCrosshair;

	// Token: 0x0400059E RID: 1438
	[SerializeField]
	private float ejectForce = 9.5f;

	// Token: 0x0400059F RID: 1439
	[SerializeField]
	private float torqueForce = 18f;

	// Token: 0x040005A0 RID: 1440
	[SerializeField]
	private float gravityAdded = 2f;

	// Token: 0x040005A1 RID: 1441
	[SerializeField]
	private AudioClip hitSurfaceClip;

	// Token: 0x040005A2 RID: 1442
	public Transform gripRight;

	// Token: 0x040005A3 RID: 1443
	public Transform gripLeft;

	// Token: 0x040005A4 RID: 1444
	private Vector3 finalPos;

	// Token: 0x040005A5 RID: 1445
	[SerializeField]
	private AudioClip grabClip;

	// Token: 0x040005A6 RID: 1446
	public GameObject depopVFX;

	// Token: 0x040005A7 RID: 1447
	[SerializeField]
	private LayerMask groundLayer;

	// Token: 0x040005A8 RID: 1448
	public Camera cam;

	// Token: 0x040005A9 RID: 1449
	public bool isTaken;

	// Token: 0x040005AA RID: 1450
	private Tween groundMov;

	// Token: 0x040005AB RID: 1451
	private Tween tween1;

	// Token: 0x040005AC RID: 1452
	private Tween tween2;

	// Token: 0x040005AD RID: 1453
	private Tween tween3;

	// Token: 0x040005AE RID: 1454
	private Tween tween4;

	// Token: 0x040005AF RID: 1455
	public GameObject rootObject;

	// Token: 0x040005B0 RID: 1456
	public GameObject lastPlayerHolder;

	// Token: 0x040005B1 RID: 1457
	public Transform[] fpArms = new Transform[2];

	// Token: 0x040005B2 RID: 1458
	public PlayerPickup playerPickup;

	// Token: 0x040005B3 RID: 1459
	public FirstPersonController playerController;

	// Token: 0x040005B4 RID: 1460
	private Weapon weaponScript;

	// Token: 0x040005B5 RID: 1461
	private MeshRenderer[] hoveredObjectRenderer = new MeshRenderer[2];

	// Token: 0x040005B6 RID: 1462
	private List<Material> hoveredObjectMat = new List<Material>();

	// Token: 0x040005B7 RID: 1463
	private AudioSource audio;

	// Token: 0x040005B8 RID: 1464
	private Rigidbody tempRb;

	// Token: 0x040005B9 RID: 1465
	public bool dispenserStart;

	// Token: 0x040005BA RID: 1466
	[Header("AimStrafe Lean")]
	[SerializeField]
	private Transform aimStrafePivot;

	// Token: 0x040005BB RID: 1467
	[SerializeField]
	private float maxPivot = 3f;

	// Token: 0x040005BC RID: 1468
	[SerializeField]
	private float aimStrafeLeanSpeed = 10f;

	// Token: 0x040005BD RID: 1469
	[Header("Position")]
	public float amount = 0.02f;

	// Token: 0x040005BE RID: 1470
	public float maxAmount = 0.06f;

	// Token: 0x040005BF RID: 1471
	public float smoothAmount = 6f;

	// Token: 0x040005C0 RID: 1472
	[Header("Rotation")]
	public float rotationAmount = 4f;

	// Token: 0x040005C1 RID: 1473
	public float maxRotationAmount = 5f;

	// Token: 0x040005C2 RID: 1474
	public float smoothRotation = 12f;

	// Token: 0x040005C3 RID: 1475
	[Space]
	public bool rotationX = true;

	// Token: 0x040005C4 RID: 1476
	public bool rotationY = true;

	// Token: 0x040005C5 RID: 1477
	public bool rotationZ = true;

	// Token: 0x040005C6 RID: 1478
	[Header("Headbob")]
	[SerializeField]
	public float walkBobSpeed = 14f;

	// Token: 0x040005C7 RID: 1479
	[SerializeField]
	public float walkBobAmount = 0.02f;

	// Token: 0x040005C8 RID: 1480
	[SerializeField]
	public float sprintBobSpeed = 18f;

	// Token: 0x040005C9 RID: 1481
	[SerializeField]
	public float sprintBobAmount = 0.05f;

	// Token: 0x040005CA RID: 1482
	[SerializeField]
	public float crouchBobSpeed = 8f;

	// Token: 0x040005CB RID: 1483
	[SerializeField]
	public float crouchBobAmount = 0.008f;

	// Token: 0x040005CC RID: 1484
	private float InputX;

	// Token: 0x040005CD RID: 1485
	private float InputY;

	// Token: 0x040005CE RID: 1486
	private Vector2 currentInputRaw;

	// Token: 0x040005CF RID: 1487
	private float verticalInputRaw;

	// Token: 0x040005D0 RID: 1488
	private float horizontalInputRaw;

	// Token: 0x040005D1 RID: 1489
	private float movTimer;

	// Token: 0x040005D2 RID: 1490
	private Collider col;

	// Token: 0x040005D3 RID: 1491
	private bool alreadyPlayed;

	// Token: 0x040005D4 RID: 1492
	[Header("Wall Clip Fix")]
	[SerializeField]
	private float distance = 1f;

	// Token: 0x040005D5 RID: 1493
	[SerializeField]
	private float radius = 0.125f;

	// Token: 0x040005D6 RID: 1494
	[SerializeField]
	private LayerMask clippingLayerMask;

	// Token: 0x040005D7 RID: 1495
	[SerializeField]
	private AnimationCurve offsetCurve;

	// Token: 0x040005D8 RID: 1496
	private Vector3 initialLocalPosition;

	// Token: 0x040005D9 RID: 1497
	private bool dll;

	// Token: 0x040005DA RID: 1498
	private bool dll;
}
