using System;
using System.Collections;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Object.Synchronizing;
using FishNet.Serializing;
using FishNet.Transporting;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x020000C7 RID: 199
public class Weapon : NetworkBehaviour
{
	// Token: 0x06000AB9 RID: 2745 RVA: 0x0004D3FC File Offset: 0x0004B5FC
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000ABA RID: 2746 RVA: 0x0004D41B File Offset: 0x0004B61B
	private void OnDisable()
	{
		base.transform.DOKill(false);
	}

	// Token: 0x06000ABB RID: 2747 RVA: 0x0004D42C File Offset: 0x0004B62C
	public void WeaponUpdate()
	{
		this.rootObject = this.behaviour.rootObject;
		this.lastPlayerHolder = this.behaviour.lastPlayerHolder;
		this.playerController = this.behaviour.playerController;
		this.cam = this.behaviour.cam;
		this.caseSoundTimer -= Time.deltaTime;
		if (this.SyncAccessor_currentAmmo <= 0)
		{
			this.cantTakeSafeBool = true;
		}
		if (this.SyncAccessor_currentAmmo <= 0 && this.SyncAccessor_currentAmmo > -100 && base.gameObject.layer == 7)
		{
			base.Invoke("DespawnObject", 0.65f);
			this.sync___set_value_currentAmmo(-103, true);
		}
		else if (this.heldOnce && this.lastPlayerHolder == null)
		{
			this.heldOnce = false;
			base.gameObject.SetActive(false);
			this.DespawnObjectServer();
		}
		else if (this.inHandDespawn && this.SyncAccessor_currentAmmo <= 0 && this.SyncAccessor_currentAmmo > -100 && base.gameObject.layer != 7)
		{
			if (this.inRightHand)
			{
				this.behaviour.playerPickup.RightHandDrop();
			}
			else if (this.inLeftHand)
			{
				this.behaviour.playerPickup.LeftHandDrop();
			}
			this.DespawnObjectServer();
			base.gameObject.SetActive(false);
			this.sync___set_value_currentAmmo(-103, true);
		}
		if (base.gameObject.layer == 7)
		{
			return;
		}
		this.fpArms.GetComponent<FPArms>().heavy = this.behaviour.heavy;
		this.fpArms.GetComponent<FPArms>().vertical = this.behaviour.vertical;
		if (this.inRightHand)
		{
			this.playerController.movementFactor = this.movementFactor;
			this.playerController.jumpFactor = this.jumpFactor;
			this.playerController.maxWallJumps = this.maxWallJumps;
			this.playerController.wallJumpFactor = this.wallJumpFactor;
		}
		if (this.playerController)
		{
			this.fire1 = this.playerController.fire1;
			this.fire2 = this.playerController.fire2;
			this.reload = this.playerController.reload;
			this.jump = this.playerController.jump;
		}
		if (base.IsOwner)
		{
			if (this.inRightHand && this.behaviour.playerPickup.SyncAccessor_objInHand != base.gameObject)
			{
				this.DespawnObject();
				base.gameObject.layer = 0;
				this.behaviour.playerPickup.HandsReconstruct();
			}
			if (this.inLeftHand && this.behaviour.playerPickup.SyncAccessor_objInLeftHand != base.gameObject)
			{
				this.DespawnObject();
				base.gameObject.layer = 0;
				this.behaviour.playerPickup.HandsReconstruct();
			}
		}
		if (this.rootObject.layer != 6)
		{
			this.SetLayerAllChildren(base.transform, 9);
		}
		if (this.elbowPivot)
		{
			this.elbowPivot.transform.localRotation = Quaternion.Slerp(this.elbowPivot.transform.localRotation, Quaternion.identity, this.foreArmAnimationSpeed * Time.deltaTime);
		}
		if (base.IsOwner)
		{
			this.pauseManager.ChangeAmmoText(this.needsAmmo ? Mathf.Clamp(this.SyncAccessor_currentAmmo, 0, this.SyncAccessor_currentAmmo).ToString() : "∞", this.reloadWeapon ? (this.chargedBullets.ToString() + " / ") : "", this.inRightHand);
		}
		if (base.IsOwner)
		{
			base.GetComponent<AudioSource>().spatialBlend = 0f;
		}
		else
		{
			base.GetComponent<AudioSource>().spatialBlend = 1f;
		}
		if (base.gameObject.layer == 8 && base.IsOwner)
		{
			this.invertFire = (this.behaviour.playerPickup.SyncAccessor_hasObjectInHand && this.behaviour.playerPickup.SyncAccessor_hasObjectInLeftHand && Settings.Instance.inverseFireBinding);
		}
	}

	// Token: 0x06000ABC RID: 2748 RVA: 0x0004D83C File Offset: 0x0004BA3C
	private void DespawnObject()
	{
		if (base.gameObject.layer == 8 || base.gameObject.layer == 9)
		{
			this.sync___set_value_currentAmmo(-50, true);
			return;
		}
		this.SpawnEffect(this.behaviour.depopVFX);
		this.DespawnObjectServer();
	}

	// Token: 0x06000ABD RID: 2749 RVA: 0x0004D87C File Offset: 0x0004BA7C
	[ServerRpc(RequireOwnership = false)]
	private void DespawnObjectServer()
	{
		this.RpcWriter___Server_DespawnObjectServer_2166136261();
	}

	// Token: 0x06000ABE RID: 2750 RVA: 0x0004D88F File Offset: 0x0004BA8F
	private void SpawnEffect(GameObject fx)
	{
		UnityEngine.Object.Instantiate<GameObject>(fx, base.transform.position, Quaternion.identity);
		base.gameObject.SetActive(false);
	}

	// Token: 0x06000ABF RID: 2751 RVA: 0x0004D8B4 File Offset: 0x0004BAB4
	public void CameraAnimation()
	{
		base.transform.DOKill(false);
		this.camAnimScript.baseSpeed = this.cameraLerpSpeed;
		if (this.tween == null)
		{
			this.tween = this.cam.DOShakeRotation(this.duration, this.strength, this.vibrato, this.randomness, this.fadeOut, this.randomnessMode).SetEase(this.shakeEase);
			return;
		}
		this.tween = this.cam.DOShakeRotation(this.duration, this.strength, this.vibrato, this.randomness, this.fadeOut, this.randomnessMode).SetEase(this.shakeEase);
	}

	// Token: 0x06000AC0 RID: 2752 RVA: 0x0004D968 File Offset: 0x0004BB68
	private void OnShoot()
	{
		if (this.fireSlowDown)
		{
			this.playerController.SetSpeed(this.fireSlowDownFactor, this.fireSlowDownDuration);
		}
		if (this.EjectVFX)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.ejectCaseVfx, this.ejectCasePoint.position, Quaternion.identity);
			gameObject.transform.forward = -this.ejectCasePoint.right;
			if (this.caseSoundTimer > 0f)
			{
				float num = (float)UnityEngine.Random.Range(0, 100);
				gameObject.GetComponent<EjectedCaseScript>().shouldPlaySound = (num > 60f);
			}
			else
			{
				gameObject.GetComponent<EjectedCaseScript>().shouldPlaySound = true;
			}
			gameObject.GetComponent<EjectedCaseScript>().ejectCaseIndex = this.ejectCaseIndex;
		}
		this.caseSoundTimer = 0.3f;
	}

	// Token: 0x06000AC1 RID: 2753 RVA: 0x0004DA30 File Offset: 0x0004BC30
	public void OnReload()
	{
		if (this.reloadEjectVfx)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.reloadEjectVfx, this.ejectCasePoint.position, Quaternion.identity);
			gameObject.transform.forward = -this.ejectCasePoint.right;
			if (this.caseSoundTimer > 0f)
			{
				float num = (float)UnityEngine.Random.Range(0, 100);
				gameObject.GetComponent<EjectedCaseScript>().shouldPlaySound = (num > 60f);
			}
			else
			{
				gameObject.GetComponent<EjectedCaseScript>().shouldPlaySound = true;
			}
			gameObject.GetComponent<EjectedCaseScript>().ejectCaseIndex = this.ejectCaseIndex;
		}
		this.caseSoundTimer = 0.3f;
	}

	// Token: 0x06000AC2 RID: 2754 RVA: 0x0004DADC File Offset: 0x0004BCDC
	public void CameraRevolverAnimation()
	{
		base.transform.DOKill(false);
		this.camAnimScript.baseSpeed = this.cameraLerpSpeed;
		if (!this.akAnim)
		{
			if (this.tween == null)
			{
				this.tween = this.cam.transform.DOPunchRotation(-this.recoil, this.duration, this.vibrato, this.elasticity).SetEase(this.shakeEase);
				return;
			}
			this.tween = this.cam.transform.DOPunchRotation(-this.recoil, this.duration, this.vibrato, this.elasticity).SetEase(this.shakeEase);
			return;
		}
		else
		{
			if (this.tween == null)
			{
				this.tween = this.cam.transform.DOLocalRotate(this.cam.transform.localEulerAngles - this.recoil, this.duration, RotateMode.Fast).SetEase(this.shakeEase);
				return;
			}
			this.tween = this.cam.transform.DOLocalRotate(this.cam.transform.localEulerAngles - this.recoil, this.duration, RotateMode.Fast).SetEase(this.shakeEase);
			return;
		}
	}

	// Token: 0x06000AC3 RID: 2755 RVA: 0x0004DC28 File Offset: 0x0004BE28
	public void AltCameraRevolverAnimation()
	{
		base.transform.DOKill(false);
		this.camAnimScript.baseSpeed = this.cameraLerpSpeed;
		if (!this.akAnim)
		{
			if (this.tween == null)
			{
				this.tween = this.cam.transform.DOPunchRotation(-this.recoil * 3f, this.duration, this.vibrato, this.elasticity).SetEase(this.shakeEase);
				return;
			}
			this.tween = this.cam.transform.DOPunchRotation(-this.recoil * 3f, this.duration, this.vibrato, this.elasticity).SetEase(this.shakeEase);
			return;
		}
		else
		{
			if (this.tween == null)
			{
				this.tween = this.cam.transform.DOLocalRotate(this.cam.transform.localEulerAngles - this.recoil * 3f, this.duration, RotateMode.Fast).SetEase(this.shakeEase);
				return;
			}
			this.tween = this.cam.transform.DOLocalRotate(this.cam.transform.localEulerAngles - this.recoil * 3f, this.duration, RotateMode.Fast).SetEase(this.shakeEase);
			return;
		}
	}

	// Token: 0x06000AC4 RID: 2756 RVA: 0x0004DD9C File Offset: 0x0004BF9C
	public void WeaponAnimation()
	{
		this.OnShoot();
		if (this.supplementAnimator)
		{
			this.animator.SetTrigger("Shoot");
		}
		if (this.instantComebackOnFire)
		{
			base.transform.DOKill(false);
			this.behaviour.InstantComeBackOnFire();
		}
		if (this.holdback)
		{
			base.transform.DOLocalMove(base.transform.localPosition - this.animationPunch, 0f, false);
			base.transform.DOLocalMove(base.transform.localPosition - this.animationPunch - base.transform.forward * 0.01f, this.animationDuration, false);
			return;
		}
		if (this.instantPush)
		{
			if (this.horizontalAnimation)
			{
				if (!this.playerController.isAiming && this.elbowPivot)
				{
					this.elbowPivot.transform.DOLocalRotate(-this.foreArmAnimationPunch, this.animationDuration, RotateMode.Fast);
				}
				base.transform.DOLocalMove(base.transform.localPosition - this.animationPunch, this.animationDuration, false);
				return;
			}
			if (this.requireBothHands)
			{
				this.fpArms.DOLocalRotate(this.fpArms.localEulerAngles - this.animationPunch, this.animationDuration, RotateMode.Fast);
				return;
			}
			if (!this.playerController.isAiming && this.elbowPivot)
			{
				this.elbowPivot.transform.DOLocalRotate(-this.foreArmAnimationPunch, this.animationDuration, RotateMode.Fast);
			}
			base.transform.DOLocalRotate(-this.animationPunch, this.animationDuration, RotateMode.Fast);
			return;
		}
		else
		{
			if (this.horizontalAnimation)
			{
				if (!this.playerController.isAiming && this.elbowPivot)
				{
					this.elbowPivot.transform.DOPunchRotation(-this.foreArmAnimationPunch, this.animationDuration, this.animationVibrato, this.animationElasticity);
				}
				base.transform.DOPunchPosition(-this.animationPunch, this.animationDuration, this.animationVibrato, this.animationElasticity, false);
				return;
			}
			if (this.requireBothHands)
			{
				this.fpArms.DOPunchRotation(-this.animationPunch, this.animationDuration, this.animationVibrato, this.animationElasticity);
				return;
			}
			if (!this.playerController.isAiming && this.elbowPivot)
			{
				this.elbowPivot.transform.DOPunchRotation(-this.foreArmAnimationPunch, this.animationDuration, this.animationVibrato, this.animationElasticity);
			}
			base.transform.DOPunchRotation(-this.animationPunch, this.animationDuration, this.animationVibrato, this.animationElasticity);
			return;
		}
	}

	// Token: 0x06000AC5 RID: 2757 RVA: 0x0004E081 File Offset: 0x0004C281
	private IEnumerator ComebackFromHoldbackAnimation()
	{
		yield return new WaitForSeconds(this.animationDuration);
		yield break;
	}

	// Token: 0x06000AC6 RID: 2758 RVA: 0x0004E090 File Offset: 0x0004C290
	public void KillShockWave()
	{
		this.playerController.lensDistortion.intensity.value = this.playerController.killShockWaveStrength;
		Settings.Instance.IncreaseKillsAmount();
		this.playerController.colorGrading.saturation.value = -100f;
	}

	// Token: 0x06000AC7 RID: 2759 RVA: 0x0004E0E4 File Offset: 0x0004C2E4
	public void TriggerEnvironment(GameObject obj, Vector3 hitPoint, Vector3 direction, Vector3 hitNormal)
	{
		if (obj.CompareTag("Mine") && obj.transform.root.GetComponent<ProximityMine>().canExplode)
		{
			obj.transform.root.GetComponent<ProximityMine>().ChangeState();
		}
		if (obj.CompareTag("Claymore") && obj.transform.root.GetComponent<Claymore>().canExplode)
		{
			obj.transform.root.GetComponent<Claymore>().ChangeState();
		}
		if (obj.CompareTag("Hat"))
		{
			if (base.IsOwner)
			{
				Settings.Instance.RecordAchievementHat(obj);
			}
			obj.transform.SetParent(null);
			if (!obj.GetComponent<Rigidbody>())
			{
				obj.AddComponent<Rigidbody>();
			}
			Rigidbody component = obj.GetComponent<Rigidbody>();
			component.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
			component.drag = 0f;
			component.interpolation = RigidbodyInterpolation.Interpolate;
			component.AddForce(direction * 10f, ForceMode.Impulse);
			UnityEngine.Random.Range(-1, 1);
			component.AddTorque(this.cam.transform.forward * 40f + base.transform.right * 40f, ForceMode.Impulse);
		}
		if (obj.layer == LayerMask.NameToLayer("Ragdoll"))
		{
			Rigidbody[] componentsInChildren = obj.transform.root.GetComponentsInChildren<Rigidbody>();
			UnityEngine.Object.Instantiate<GameObject>(this.bodyImpact, hitPoint, Quaternion.LookRotation(hitNormal));
			UnityEngine.Object.Instantiate<GameObject>(this.bloodSplatter, hitPoint, Quaternion.LookRotation(hitNormal));
			Rigidbody[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].AddExplosionForce(this.ragdollEjectForce, hitPoint - direction, 100f, 1f, ForceMode.Impulse);
			}
		}
		if (obj.CompareTag("Grenade"))
		{
			this.CmdExplodeGrenade(obj);
		}
		if (obj.CompareTag("Pig"))
		{
			this.CmdKillPig(obj);
		}
		if (obj.CompareTag("DetachableObject"))
		{
			this.CmdDetachObject(obj, direction, hitNormal);
		}
		if (obj.CompareTag("NoSound"))
		{
			if (obj.GetComponent<Pot>() != null)
			{
				Settings.Instance.potsBroken += 1f;
				this.CmdBreakPot(obj);
			}
			if (obj.GetComponent<PropDamage>() != null)
			{
				this.CmdDamageProp(obj);
			}
			if (obj.GetComponent<Pigeon>() != null)
			{
				this.CmdKillBird(obj);
			}
		}
	}

	// Token: 0x06000AC8 RID: 2760 RVA: 0x0004E333 File Offset: 0x0004C533
	public void BreakGlassServer(Vector3 hitPoint, Vector3 direction, GameObject obj)
	{
		Settings.Instance.windowsBroken += 1f;
		this.CmdBreakGlassServer(hitPoint, direction, obj);
	}

	// Token: 0x06000AC9 RID: 2761 RVA: 0x0004E354 File Offset: 0x0004C554
	[ServerRpc(RequireOwnership = false, RunLocally = true)]
	public void CmdBreakGlassServer(Vector3 hitPoint, Vector3 direction, GameObject obj)
	{
		this.RpcWriter___Server_CmdBreakGlassServer_4203392553(hitPoint, direction, obj);
		this.RpcLogic___CmdBreakGlassServer_4203392553(hitPoint, direction, obj);
	}

	// Token: 0x06000ACA RID: 2762 RVA: 0x0004E37A File Offset: 0x0004C57A
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void BreakGlassObservers(Vector3 hitPoint, Vector3 direction, GameObject obj)
	{
		this.RpcWriter___Observers_BreakGlassObservers_4203392553(hitPoint, direction, obj);
		this.RpcLogic___BreakGlassObservers_4203392553(hitPoint, direction, obj);
	}

	// Token: 0x06000ACB RID: 2763 RVA: 0x0004E3A0 File Offset: 0x0004C5A0
	[ServerRpc(RequireOwnership = false, RunLocally = true)]
	private void CmdExplodeGrenade(GameObject obj)
	{
		this.RpcWriter___Server_CmdExplodeGrenade_1934289915(obj);
		this.RpcLogic___CmdExplodeGrenade_1934289915(obj);
	}

	// Token: 0x06000ACC RID: 2764 RVA: 0x0004E3B6 File Offset: 0x0004C5B6
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void ExplodeGrenadeObservers(GameObject obj)
	{
		this.RpcWriter___Observers_ExplodeGrenadeObservers_1934289915(obj);
		this.RpcLogic___ExplodeGrenadeObservers_1934289915(obj);
	}

	// Token: 0x06000ACD RID: 2765 RVA: 0x0004E3CC File Offset: 0x0004C5CC
	[ServerRpc(RequireOwnership = false, RunLocally = true)]
	private void CmdKillPig(GameObject obj)
	{
		this.RpcWriter___Server_CmdKillPig_1934289915(obj);
		this.RpcLogic___CmdKillPig_1934289915(obj);
	}

	// Token: 0x06000ACE RID: 2766 RVA: 0x0004E3E2 File Offset: 0x0004C5E2
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void KillPigObservers(GameObject obj)
	{
		this.RpcWriter___Observers_KillPigObservers_1934289915(obj);
		this.RpcLogic___KillPigObservers_1934289915(obj);
	}

	// Token: 0x06000ACF RID: 2767 RVA: 0x0004E3F8 File Offset: 0x0004C5F8
	[ServerRpc(RequireOwnership = false, RunLocally = true)]
	private void CmdDetachObject(GameObject obj, Vector3 direction, Vector3 hitNormal)
	{
		this.RpcWriter___Server_CmdDetachObject_3779971553(obj, direction, hitNormal);
		this.RpcLogic___CmdDetachObject_3779971553(obj, direction, hitNormal);
	}

	// Token: 0x06000AD0 RID: 2768 RVA: 0x0004E41E File Offset: 0x0004C61E
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void DetachObjectObservers(GameObject obj, Vector3 direction, Vector3 hitNormal)
	{
		this.RpcWriter___Observers_DetachObjectObservers_3779971553(obj, direction, hitNormal);
		this.RpcLogic___DetachObjectObservers_3779971553(obj, direction, hitNormal);
	}

	// Token: 0x06000AD1 RID: 2769 RVA: 0x0004E444 File Offset: 0x0004C644
	[ServerRpc(RequireOwnership = false, RunLocally = true)]
	private void CmdKillBird(GameObject obj)
	{
		this.RpcWriter___Server_CmdKillBird_1934289915(obj);
		this.RpcLogic___CmdKillBird_1934289915(obj);
	}

	// Token: 0x06000AD2 RID: 2770 RVA: 0x0004E45A File Offset: 0x0004C65A
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void KillBirdObservers(GameObject obj)
	{
		this.RpcWriter___Observers_KillBirdObservers_1934289915(obj);
		this.RpcLogic___KillBirdObservers_1934289915(obj);
	}

	// Token: 0x06000AD3 RID: 2771 RVA: 0x0004E470 File Offset: 0x0004C670
	[ServerRpc(RequireOwnership = false, RunLocally = true)]
	private void CmdBreakPot(GameObject obj)
	{
		this.RpcWriter___Server_CmdBreakPot_1934289915(obj);
		this.RpcLogic___CmdBreakPot_1934289915(obj);
	}

	// Token: 0x06000AD4 RID: 2772 RVA: 0x0004E486 File Offset: 0x0004C686
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void BreakPotObservers(GameObject obj)
	{
		this.RpcWriter___Observers_BreakPotObservers_1934289915(obj);
		this.RpcLogic___BreakPotObservers_1934289915(obj);
	}

	// Token: 0x06000AD5 RID: 2773 RVA: 0x0004E49C File Offset: 0x0004C69C
	[ServerRpc(RequireOwnership = false, RunLocally = true)]
	private void CmdDamageProp(GameObject obj)
	{
		this.RpcWriter___Server_CmdDamageProp_1934289915(obj);
		this.RpcLogic___CmdDamageProp_1934289915(obj);
	}

	// Token: 0x06000AD6 RID: 2774 RVA: 0x0004E4B2 File Offset: 0x0004C6B2
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void CmdDamagePropObservers(GameObject obj)
	{
		this.RpcWriter___Observers_CmdDamagePropObservers_1934289915(obj);
		this.RpcLogic___CmdDamagePropObservers_1934289915(obj);
	}

	// Token: 0x06000AD7 RID: 2775 RVA: 0x0004E4C8 File Offset: 0x0004C6C8
	private void OnTriggerEnter(Collider col)
	{
		if (col.CompareTag("Teleport"))
		{
			base.transform.position = col.GetComponent<Teleporter>().teleportPoint.position;
		}
		if (col.CompareTag("Killz"))
		{
			base.Invoke("DespawnObject", 0.65f);
		}
	}

	// Token: 0x06000AD8 RID: 2776 RVA: 0x0004E51C File Offset: 0x0004C71C
	public void SetLayerAllChildren(Transform root, int layer)
	{
		Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = layer;
		}
	}

	// Token: 0x06000AD9 RID: 2777 RVA: 0x0004E550 File Offset: 0x0004C750
	public bool StartsWithVowel(string name)
	{
		name = name.ToLower();
		return name.StartsWith("a") || name.StartsWith("e") || name.StartsWith("i") || name.StartsWith("o") || name.StartsWith("u") || name.StartsWith("y");
	}

	// Token: 0x06000ADA RID: 2778 RVA: 0x0004E5B8 File Offset: 0x0004C7B8
	public bool FriendlyFireCheck(PlayerHealth enemyHealth)
	{
		if (GameManager.Instance.SyncAccessor_FriendlyFireEnabled)
		{
			return false;
		}
		int teamId = ScoreManager.Instance.GetTeamId(enemyHealth.SyncAccessor_playerValues.SyncAccessor_playerClient.PlayerId);
		int teamId2 = ScoreManager.Instance.GetTeamId(this.playerValues.SyncAccessor_playerClient.PlayerId);
		return teamId == teamId2;
	}

	// Token: 0x06000ADC RID: 2780 RVA: 0x0004E6FC File Offset: 0x0004C8FC
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_Weapon_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_Weapon_Assembly-CSharp.dll = true;
		this.syncVar___currentAmmo = new SyncVar<int>(this, 0U, WritePermission.ClientUnsynchronized, ReadPermission.Observers, -1f, Channel.Reliable, this.currentAmmo);
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_DespawnObjectServer_2166136261));
		base.RegisterServerRpc(1U, new ServerRpcDelegate(this.RpcReader___Server_CmdBreakGlassServer_4203392553));
		base.RegisterObserversRpc(2U, new ClientRpcDelegate(this.RpcReader___Observers_BreakGlassObservers_4203392553));
		base.RegisterServerRpc(3U, new ServerRpcDelegate(this.RpcReader___Server_CmdExplodeGrenade_1934289915));
		base.RegisterObserversRpc(4U, new ClientRpcDelegate(this.RpcReader___Observers_ExplodeGrenadeObservers_1934289915));
		base.RegisterServerRpc(5U, new ServerRpcDelegate(this.RpcReader___Server_CmdKillPig_1934289915));
		base.RegisterObserversRpc(6U, new ClientRpcDelegate(this.RpcReader___Observers_KillPigObservers_1934289915));
		base.RegisterServerRpc(7U, new ServerRpcDelegate(this.RpcReader___Server_CmdDetachObject_3779971553));
		base.RegisterObserversRpc(8U, new ClientRpcDelegate(this.RpcReader___Observers_DetachObjectObservers_3779971553));
		base.RegisterServerRpc(9U, new ServerRpcDelegate(this.RpcReader___Server_CmdKillBird_1934289915));
		base.RegisterObserversRpc(10U, new ClientRpcDelegate(this.RpcReader___Observers_KillBirdObservers_1934289915));
		base.RegisterServerRpc(11U, new ServerRpcDelegate(this.RpcReader___Server_CmdBreakPot_1934289915));
		base.RegisterObserversRpc(12U, new ClientRpcDelegate(this.RpcReader___Observers_BreakPotObservers_1934289915));
		base.RegisterServerRpc(13U, new ServerRpcDelegate(this.RpcReader___Server_CmdDamageProp_1934289915));
		base.RegisterObserversRpc(14U, new ClientRpcDelegate(this.RpcReader___Observers_CmdDamagePropObservers_1934289915));
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___Weapon));
	}

	// Token: 0x06000ADD RID: 2781 RVA: 0x0004E8B0 File Offset: 0x0004CAB0
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_Weapon_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_Weapon_Assembly-CSharp.dll = true;
		this.syncVar___currentAmmo.SetRegistered();
	}

	// Token: 0x06000ADE RID: 2782 RVA: 0x0004E8CE File Offset: 0x0004CACE
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000ADF RID: 2783 RVA: 0x0004E8DC File Offset: 0x0004CADC
	private void RpcWriter___Server_DespawnObjectServer_2166136261()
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
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		base.SendServerRpc(0U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000AE0 RID: 2784 RVA: 0x0004E978 File Offset: 0x0004CB78
	private void RpcLogic___DespawnObjectServer_2166136261()
	{
		base.transform.DOKill(false);
		base.Despawn(null);
	}

	// Token: 0x06000AE1 RID: 2785 RVA: 0x0004E9A4 File Offset: 0x0004CBA4
	private void RpcReader___Server_DespawnObjectServer_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___DespawnObjectServer_2166136261();
	}

	// Token: 0x06000AE2 RID: 2786 RVA: 0x0004E9C4 File Offset: 0x0004CBC4
	private void RpcWriter___Server_CmdBreakGlassServer_4203392553(Vector3 hitPoint, Vector3 direction, GameObject obj)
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
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteVector3(hitPoint);
		writer.WriteVector3(direction);
		writer.WriteGameObject(obj);
		base.SendServerRpc(1U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000AE3 RID: 2787 RVA: 0x0004EA85 File Offset: 0x0004CC85
	public void RpcLogic___CmdBreakGlassServer_4203392553(Vector3 hitPoint, Vector3 direction, GameObject obj)
	{
		this.BreakGlassObservers(hitPoint, direction, obj);
	}

	// Token: 0x06000AE4 RID: 2788 RVA: 0x0004EA90 File Offset: 0x0004CC90
	private void RpcReader___Server_CmdBreakGlassServer_4203392553(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		Vector3 hitPoint = PooledReader0.ReadVector3();
		Vector3 direction = PooledReader0.ReadVector3();
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___CmdBreakGlassServer_4203392553(hitPoint, direction, obj);
	}

	// Token: 0x06000AE5 RID: 2789 RVA: 0x0004EAF0 File Offset: 0x0004CCF0
	private void RpcWriter___Observers_BreakGlassObservers_4203392553(Vector3 hitPoint, Vector3 direction, GameObject obj)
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
		writer.WriteVector3(hitPoint);
		writer.WriteVector3(direction);
		writer.WriteGameObject(obj);
		base.SendObserversRpc(2U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000AE6 RID: 2790 RVA: 0x0004EBC0 File Offset: 0x0004CDC0
	private void RpcLogic___BreakGlassObservers_4203392553(Vector3 hitPoint, Vector3 direction, GameObject obj)
	{
		if (obj == null)
		{
			return;
		}
		if (obj.GetComponent<ShatterableGlass>() != null)
		{
			obj.GetComponent<ShatterableGlass>().Shatter3D(hitPoint, direction);
		}
	}

	// Token: 0x06000AE7 RID: 2791 RVA: 0x0004EBE8 File Offset: 0x0004CDE8
	private void RpcReader___Observers_BreakGlassObservers_4203392553(PooledReader PooledReader0, Channel channel)
	{
		Vector3 hitPoint = PooledReader0.ReadVector3();
		Vector3 direction = PooledReader0.ReadVector3();
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___BreakGlassObservers_4203392553(hitPoint, direction, obj);
	}

	// Token: 0x06000AE8 RID: 2792 RVA: 0x0004EC48 File Offset: 0x0004CE48
	private void RpcWriter___Server_CmdExplodeGrenade_1934289915(GameObject obj)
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
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteGameObject(obj);
		base.SendServerRpc(3U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000AE9 RID: 2793 RVA: 0x0004ECEF File Offset: 0x0004CEEF
	private void RpcLogic___CmdExplodeGrenade_1934289915(GameObject obj)
	{
		this.ExplodeGrenadeObservers(obj);
	}

	// Token: 0x06000AEA RID: 2794 RVA: 0x0004ECF8 File Offset: 0x0004CEF8
	private void RpcReader___Server_CmdExplodeGrenade_1934289915(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___CmdExplodeGrenade_1934289915(obj);
	}

	// Token: 0x06000AEB RID: 2795 RVA: 0x0004ED38 File Offset: 0x0004CF38
	private void RpcWriter___Observers_ExplodeGrenadeObservers_1934289915(GameObject obj)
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
		base.SendObserversRpc(4U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000AEC RID: 2796 RVA: 0x0004EDEE File Offset: 0x0004CFEE
	private void RpcLogic___ExplodeGrenadeObservers_1934289915(GameObject obj)
	{
		obj.transform.root.GetComponent<HandGrenade>().explosionTimer = 0f;
	}

	// Token: 0x06000AED RID: 2797 RVA: 0x0004EE0C File Offset: 0x0004D00C
	private void RpcReader___Observers_ExplodeGrenadeObservers_1934289915(PooledReader PooledReader0, Channel channel)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___ExplodeGrenadeObservers_1934289915(obj);
	}

	// Token: 0x06000AEE RID: 2798 RVA: 0x0004EE48 File Offset: 0x0004D048
	private void RpcWriter___Server_CmdKillPig_1934289915(GameObject obj)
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
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteGameObject(obj);
		base.SendServerRpc(5U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000AEF RID: 2799 RVA: 0x0004EEEF File Offset: 0x0004D0EF
	private void RpcLogic___CmdKillPig_1934289915(GameObject obj)
	{
		this.KillPigObservers(obj);
	}

	// Token: 0x06000AF0 RID: 2800 RVA: 0x0004EEF8 File Offset: 0x0004D0F8
	private void RpcReader___Server_CmdKillPig_1934289915(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___CmdKillPig_1934289915(obj);
	}

	// Token: 0x06000AF1 RID: 2801 RVA: 0x0004EF38 File Offset: 0x0004D138
	private void RpcWriter___Observers_KillPigObservers_1934289915(GameObject obj)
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
		base.SendObserversRpc(6U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000AF2 RID: 2802 RVA: 0x0004EFEE File Offset: 0x0004D1EE
	private void RpcLogic___KillPigObservers_1934289915(GameObject obj)
	{
		obj.GetComponent<Pig>().FallFar();
	}

	// Token: 0x06000AF3 RID: 2803 RVA: 0x0004EFFC File Offset: 0x0004D1FC
	private void RpcReader___Observers_KillPigObservers_1934289915(PooledReader PooledReader0, Channel channel)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___KillPigObservers_1934289915(obj);
	}

	// Token: 0x06000AF4 RID: 2804 RVA: 0x0004F038 File Offset: 0x0004D238
	private void RpcWriter___Server_CmdDetachObject_3779971553(GameObject obj, Vector3 direction, Vector3 hitNormal)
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
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteGameObject(obj);
		writer.WriteVector3(direction);
		writer.WriteVector3(hitNormal);
		base.SendServerRpc(7U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000AF5 RID: 2805 RVA: 0x0004F0F9 File Offset: 0x0004D2F9
	private void RpcLogic___CmdDetachObject_3779971553(GameObject obj, Vector3 direction, Vector3 hitNormal)
	{
		this.DetachObjectObservers(obj, direction, hitNormal);
	}

	// Token: 0x06000AF6 RID: 2806 RVA: 0x0004F104 File Offset: 0x0004D304
	private void RpcReader___Server_CmdDetachObject_3779971553(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		Vector3 direction = PooledReader0.ReadVector3();
		Vector3 hitNormal = PooledReader0.ReadVector3();
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___CmdDetachObject_3779971553(obj, direction, hitNormal);
	}

	// Token: 0x06000AF7 RID: 2807 RVA: 0x0004F164 File Offset: 0x0004D364
	private void RpcWriter___Observers_DetachObjectObservers_3779971553(GameObject obj, Vector3 direction, Vector3 hitNormal)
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
		writer.WriteVector3(direction);
		writer.WriteVector3(hitNormal);
		base.SendObserversRpc(8U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000AF8 RID: 2808 RVA: 0x0004F234 File Offset: 0x0004D434
	private void RpcLogic___DetachObjectObservers_3779971553(GameObject obj, Vector3 direction, Vector3 hitNormal)
	{
		obj.GetComponent<DetachableObject>().Detach(hitNormal, direction);
	}

	// Token: 0x06000AF9 RID: 2809 RVA: 0x0004F244 File Offset: 0x0004D444
	private void RpcReader___Observers_DetachObjectObservers_3779971553(PooledReader PooledReader0, Channel channel)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		Vector3 direction = PooledReader0.ReadVector3();
		Vector3 hitNormal = PooledReader0.ReadVector3();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___DetachObjectObservers_3779971553(obj, direction, hitNormal);
	}

	// Token: 0x06000AFA RID: 2810 RVA: 0x0004F2A4 File Offset: 0x0004D4A4
	private void RpcWriter___Server_CmdKillBird_1934289915(GameObject obj)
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
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteGameObject(obj);
		base.SendServerRpc(9U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000AFB RID: 2811 RVA: 0x0004F34B File Offset: 0x0004D54B
	private void RpcLogic___CmdKillBird_1934289915(GameObject obj)
	{
		this.KillBirdObservers(obj);
	}

	// Token: 0x06000AFC RID: 2812 RVA: 0x0004F354 File Offset: 0x0004D554
	private void RpcReader___Server_CmdKillBird_1934289915(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___CmdKillBird_1934289915(obj);
	}

	// Token: 0x06000AFD RID: 2813 RVA: 0x0004F394 File Offset: 0x0004D594
	private void RpcWriter___Observers_KillBirdObservers_1934289915(GameObject obj)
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
		base.SendObserversRpc(10U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000AFE RID: 2814 RVA: 0x0004F44A File Offset: 0x0004D64A
	private void RpcLogic___KillBirdObservers_1934289915(GameObject obj)
	{
		obj.GetComponent<Pigeon>().Die();
	}

	// Token: 0x06000AFF RID: 2815 RVA: 0x0004F458 File Offset: 0x0004D658
	private void RpcReader___Observers_KillBirdObservers_1934289915(PooledReader PooledReader0, Channel channel)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___KillBirdObservers_1934289915(obj);
	}

	// Token: 0x06000B00 RID: 2816 RVA: 0x0004F494 File Offset: 0x0004D694
	private void RpcWriter___Server_CmdBreakPot_1934289915(GameObject obj)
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
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteGameObject(obj);
		base.SendServerRpc(11U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000B01 RID: 2817 RVA: 0x0004F53B File Offset: 0x0004D73B
	private void RpcLogic___CmdBreakPot_1934289915(GameObject obj)
	{
		this.BreakPotObservers(obj);
	}

	// Token: 0x06000B02 RID: 2818 RVA: 0x0004F544 File Offset: 0x0004D744
	private void RpcReader___Server_CmdBreakPot_1934289915(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___CmdBreakPot_1934289915(obj);
	}

	// Token: 0x06000B03 RID: 2819 RVA: 0x0004F584 File Offset: 0x0004D784
	private void RpcWriter___Observers_BreakPotObservers_1934289915(GameObject obj)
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
		base.SendObserversRpc(12U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000B04 RID: 2820 RVA: 0x0004F63A File Offset: 0x0004D83A
	private void RpcLogic___BreakPotObservers_1934289915(GameObject obj)
	{
		obj.GetComponent<Pot>().Die();
	}

	// Token: 0x06000B05 RID: 2821 RVA: 0x0004F648 File Offset: 0x0004D848
	private void RpcReader___Observers_BreakPotObservers_1934289915(PooledReader PooledReader0, Channel channel)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___BreakPotObservers_1934289915(obj);
	}

	// Token: 0x06000B06 RID: 2822 RVA: 0x0004F684 File Offset: 0x0004D884
	private void RpcWriter___Server_CmdDamageProp_1934289915(GameObject obj)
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
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteGameObject(obj);
		base.SendServerRpc(13U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000B07 RID: 2823 RVA: 0x0004F72B File Offset: 0x0004D92B
	private void RpcLogic___CmdDamageProp_1934289915(GameObject obj)
	{
		this.CmdDamagePropObservers(obj);
	}

	// Token: 0x06000B08 RID: 2824 RVA: 0x0004F734 File Offset: 0x0004D934
	private void RpcReader___Server_CmdDamageProp_1934289915(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___CmdDamageProp_1934289915(obj);
	}

	// Token: 0x06000B09 RID: 2825 RVA: 0x0004F774 File Offset: 0x0004D974
	private void RpcWriter___Observers_CmdDamagePropObservers_1934289915(GameObject obj)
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
		base.SendObserversRpc(14U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000B0A RID: 2826 RVA: 0x0004F82A File Offset: 0x0004DA2A
	private void RpcLogic___CmdDamagePropObservers_1934289915(GameObject obj)
	{
		obj.GetComponent<PropDamage>().Damage();
	}

	// Token: 0x06000B0B RID: 2827 RVA: 0x0004F838 File Offset: 0x0004DA38
	private void RpcReader___Observers_CmdDamagePropObservers_1934289915(PooledReader PooledReader0, Channel channel)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___CmdDamagePropObservers_1934289915(obj);
	}

	// Token: 0x1700009B RID: 155
	// (get) Token: 0x06000B0C RID: 2828 RVA: 0x0004F873 File Offset: 0x0004DA73
	// (set) Token: 0x06000B0D RID: 2829 RVA: 0x0004F87B File Offset: 0x0004DA7B
	public int SyncAccessor_currentAmmo
	{
		get
		{
			return this.currentAmmo;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.currentAmmo = value;
			}
			this.syncVar___currentAmmo.SetValue(value, value);
		}
	}

	// Token: 0x06000B0E RID: 2830 RVA: 0x0004F8B0 File Offset: 0x0004DAB0
	public virtual bool ReadSyncVar___Weapon(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 != 0U)
		{
			return false;
		}
		if (PooledReader0 == null)
		{
			this.sync___set_value_currentAmmo(this.syncVar___currentAmmo.GetValue(true), true);
			return true;
		}
		int value = PooledReader0.ReadInt32(AutoPackType.Packed);
		this.sync___set_value_currentAmmo(value, Boolean2);
		return true;
	}

	// Token: 0x06000B0F RID: 2831 RVA: 0x0004F908 File Offset: 0x0004DB08
	public virtual void Awake___UserLogic()
	{
		this.playerControls = new PlayerControls();
		this.behaviour = base.GetComponent<ItemBehaviour>();
		this.audio = base.GetComponent<AudioSource>();
		if (base.GetComponent<Animator>() != null)
		{
			this.animator = base.GetComponent<Animator>();
		}
		if (base.GetComponentInChildren<ShootPointObject>())
		{
			this.shootPoint = base.GetComponentInChildren<ShootPointObject>().transform;
		}
		if (base.GetComponentInChildren<FlashPointObject>())
		{
			this.muzzleFlashPoint = base.GetComponentInChildren<FlashPointObject>().transform;
		}
		if (base.GetComponentInChildren<EjectCasePointObject>())
		{
			this.ejectCasePoint = base.GetComponentInChildren<EjectCasePointObject>().transform;
		}
		this.pauseManager = PauseManager.Instance;
		if (base.GetComponentInChildren<ElbowPivotPoint>() != null)
		{
			this.elbowPivot = base.GetComponentInChildren<ElbowPivotPoint>().transform;
		}
	}

	// Token: 0x04000907 RID: 2311
	[Header("Weapon Stats")]
	[SyncVar(WritePermissions = WritePermission.ClientUnsynchronized)]
	public int currentAmmo = 32;

	// Token: 0x04000908 RID: 2312
	public float timeBetweenFire = 0.2f;

	// Token: 0x04000909 RID: 2313
	public float damage = 1f;

	// Token: 0x0400090A RID: 2314
	public float headMultiplier = 2f;

	// Token: 0x0400090B RID: 2315
	public float movementFactor = 1f;

	// Token: 0x0400090C RID: 2316
	public int maxWallJumps = 1;

	// Token: 0x0400090D RID: 2317
	public float jumpFactor = 1f;

	// Token: 0x0400090E RID: 2318
	public float wallJumpFactor = 1f;

	// Token: 0x0400090F RID: 2319
	public bool fireSlowDown;

	// Token: 0x04000910 RID: 2320
	public float fireSlowDownFactor = 0.8f;

	// Token: 0x04000911 RID: 2321
	public float fireSlowDownDuration = 0.15f;

	// Token: 0x04000912 RID: 2322
	public float minSpread;

	// Token: 0x04000913 RID: 2323
	public float maxSpread = 0.2f;

	// Token: 0x04000914 RID: 2324
	public float standingAccuracy = 1f;

	// Token: 0x04000915 RID: 2325
	public float walkAccuracy = 0.75f;

	// Token: 0x04000916 RID: 2326
	public float sprintAccuracy = 0.5f;

	// Token: 0x04000917 RID: 2327
	public bool ScopeAimWeapon;

	// Token: 0x04000918 RID: 2328
	public float notAimingAccuracy = 0.5f;

	// Token: 0x04000919 RID: 2329
	public bool requireBothHands;

	// Token: 0x0400091A RID: 2330
	public bool needsAmmo = true;

	// Token: 0x0400091B RID: 2331
	public bool onePressShoot;

	// Token: 0x0400091C RID: 2332
	public bool changePitchOnShoot;

	// Token: 0x0400091D RID: 2333
	[SerializeField]
	private bool inHandDespawn;

	// Token: 0x0400091E RID: 2334
	public bool burstGun;

	// Token: 0x0400091F RID: 2335
	public bool aimBurstGun;

	// Token: 0x04000920 RID: 2336
	public int bulletsAmount;

	// Token: 0x04000921 RID: 2337
	public float timeBetweenBullets;

	// Token: 0x04000922 RID: 2338
	public float additionalPrecision = 1f;

	// Token: 0x04000923 RID: 2339
	[Header("SFX")]
	[HideInInspector]
	public AudioSource audio;

	// Token: 0x04000924 RID: 2340
	public AudioClip fireClip;

	// Token: 0x04000925 RID: 2341
	public AudioClip nobulletClip;

	// Token: 0x04000926 RID: 2342
	public AudioClip headHitClip;

	// Token: 0x04000927 RID: 2343
	public AudioClip bodyHitClip;

	// Token: 0x04000928 RID: 2344
	public AudioClip deathClip;

	// Token: 0x04000929 RID: 2345
	[Header("VFX")]
	public GameObject muzzleFlash;

	// Token: 0x0400092A RID: 2346
	public float lightIntensity = 5f;

	// Token: 0x0400092B RID: 2347
	public GameObject headImpact;

	// Token: 0x0400092C RID: 2348
	public GameObject bodyImpact;

	// Token: 0x0400092D RID: 2349
	public GameObject genericBodyImpact;

	// Token: 0x0400092E RID: 2350
	public bool playGenericBodyImpactOnBody;

	// Token: 0x0400092F RID: 2351
	public GameObject bloodSplatter;

	// Token: 0x04000930 RID: 2352
	public GameObject genericImpact;

	// Token: 0x04000931 RID: 2353
	public GameObject bulletHole;

	// Token: 0x04000932 RID: 2354
	public LineRenderer bulletTrailLocal;

	// Token: 0x04000933 RID: 2355
	public GameObject hitMarker;

	// Token: 0x04000934 RID: 2356
	[HideInInspector]
	public GameObject marker;

	// Token: 0x04000935 RID: 2357
	public bool SurfacesImpact;

	// Token: 0x04000936 RID: 2358
	public GameObject concreteHitImpact;

	// Token: 0x04000937 RID: 2359
	public GameObject sandHitImpact;

	// Token: 0x04000938 RID: 2360
	public GameObject dirtHitImpact;

	// Token: 0x04000939 RID: 2361
	public GameObject metalHitImpact;

	// Token: 0x0400093A RID: 2362
	public GameObject tauleHitImpact;

	// Token: 0x0400093B RID: 2363
	public GameObject waterHitImpact;

	// Token: 0x0400093C RID: 2364
	public GameObject woodHitImpact;

	// Token: 0x0400093D RID: 2365
	public GameObject softbodyHitImpact;

	// Token: 0x0400093E RID: 2366
	public bool SurfacesVFX;

	// Token: 0x0400093F RID: 2367
	public GameObject sandHitFx;

	// Token: 0x04000940 RID: 2368
	public GameObject dirtHitFx;

	// Token: 0x04000941 RID: 2369
	public GameObject metalHitFx;

	// Token: 0x04000942 RID: 2370
	public GameObject tauleHitFx;

	// Token: 0x04000943 RID: 2371
	public GameObject waterHitFx;

	// Token: 0x04000944 RID: 2372
	public GameObject woodHitFx;

	// Token: 0x04000945 RID: 2373
	public GameObject softbodyHitFx;

	// Token: 0x04000946 RID: 2374
	public bool EjectVFX;

	// Token: 0x04000947 RID: 2375
	public GameObject ejectCaseVfx;

	// Token: 0x04000948 RID: 2376
	[SerializeField]
	private GameObject reloadEjectVfx;

	// Token: 0x04000949 RID: 2377
	private Transform ejectCasePoint;

	// Token: 0x0400094A RID: 2378
	[Header("Layers")]
	public LayerMask defaultLayer;

	// Token: 0x0400094B RID: 2379
	public LayerMask playerLayer;

	// Token: 0x0400094C RID: 2380
	public LayerMask supLayer;

	// Token: 0x0400094D RID: 2381
	public float duration;

	// Token: 0x0400094E RID: 2382
	public int vibrato;

	// Token: 0x0400094F RID: 2383
	public Vector3 strength;

	// Token: 0x04000950 RID: 2384
	public float randomness;

	// Token: 0x04000951 RID: 2385
	public bool fadeOut;

	// Token: 0x04000952 RID: 2386
	public ShakeRandomnessMode randomnessMode;

	// Token: 0x04000953 RID: 2387
	public Ease shakeEase;

	// Token: 0x04000954 RID: 2388
	public bool revolverShake;

	// Token: 0x04000955 RID: 2389
	public bool akAnim;

	// Token: 0x04000956 RID: 2390
	[SerializeField]
	private float cameraLerpSpeed = 3f;

	// Token: 0x04000957 RID: 2391
	[SerializeField]
	private Vector3 recoil;

	// Token: 0x04000958 RID: 2392
	[SerializeField]
	private float elasticity;

	// Token: 0x04000959 RID: 2393
	[SerializeField]
	private bool instantPush;

	// Token: 0x0400095A RID: 2394
	[SerializeField]
	private bool holdback;

	// Token: 0x0400095B RID: 2395
	[SerializeField]
	private bool instantComebackOnFire;

	// Token: 0x0400095C RID: 2396
	[SerializeField]
	private bool horizontalAnimation;

	// Token: 0x0400095D RID: 2397
	[SerializeField]
	private bool supplementAnimator;

	// Token: 0x0400095E RID: 2398
	public Animator animator;

	// Token: 0x0400095F RID: 2399
	[SerializeField]
	private Vector3 animationPunch;

	// Token: 0x04000960 RID: 2400
	[SerializeField]
	private Vector3 foreArmAnimationPunch;

	// Token: 0x04000961 RID: 2401
	public float foreArmAnimationSpeed = 10f;

	// Token: 0x04000962 RID: 2402
	[SerializeField]
	private float animationDuration;

	// Token: 0x04000963 RID: 2403
	[SerializeField]
	private int animationVibrato;

	// Token: 0x04000964 RID: 2404
	[SerializeField]
	private float animationElasticity;

	// Token: 0x04000965 RID: 2405
	[Header("State")]
	public bool inRightHand;

	// Token: 0x04000966 RID: 2406
	public bool inLeftHand;

	// Token: 0x04000967 RID: 2407
	private PlayerControls playerControls;

	// Token: 0x04000968 RID: 2408
	[HideInInspector]
	public InputAction fire1;

	// Token: 0x04000969 RID: 2409
	[HideInInspector]
	public InputAction fire2;

	// Token: 0x0400096A RID: 2410
	[HideInInspector]
	public InputAction reload;

	// Token: 0x0400096B RID: 2411
	[HideInInspector]
	public InputAction jump;

	// Token: 0x0400096C RID: 2412
	[HideInInspector]
	public ItemBehaviour behaviour;

	// Token: 0x0400096D RID: 2413
	[HideInInspector]
	public FirstPersonController playerController;

	// Token: 0x0400096E RID: 2414
	[HideInInspector]
	public GameObject rootObject;

	// Token: 0x0400096F RID: 2415
	[HideInInspector]
	public GameObject lastPlayerHolder;

	// Token: 0x04000970 RID: 2416
	[HideInInspector]
	public CameraShakeConstrains camAnimScript;

	// Token: 0x04000971 RID: 2417
	private TextMeshProUGUI ammoDisplay;

	// Token: 0x04000972 RID: 2418
	[HideInInspector]
	public Transform shootPoint;

	// Token: 0x04000973 RID: 2419
	[HideInInspector]
	public Transform muzzleFlashPoint;

	// Token: 0x04000974 RID: 2420
	[HideInInspector]
	public Camera cam;

	// Token: 0x04000975 RID: 2421
	[HideInInspector]
	public Tween tween;

	// Token: 0x04000976 RID: 2422
	[HideInInspector]
	public bool isClicked;

	// Token: 0x04000977 RID: 2423
	[HideInInspector]
	public Transform fpArms;

	// Token: 0x04000978 RID: 2424
	[HideInInspector]
	public PlayerValues playerValues;

	// Token: 0x04000979 RID: 2425
	[HideInInspector]
	public bool shot;

	// Token: 0x0400097A RID: 2426
	[HideInInspector]
	public bool heldOnce;

	// Token: 0x0400097B RID: 2427
	[HideInInspector]
	public int noAmmoClicks;

	// Token: 0x0400097C RID: 2428
	[HideInInspector]
	public Transform elbowPivot;

	// Token: 0x0400097D RID: 2429
	private float caseSoundTimer;

	// Token: 0x0400097E RID: 2430
	public bool reloadWeapon;

	// Token: 0x0400097F RID: 2431
	[HideInInspector]
	public bool isReloading;

	// Token: 0x04000980 RID: 2432
	public int ammoCharge;

	// Token: 0x04000981 RID: 2433
	[SerializeField]
	private int ejectCaseIndex;

	// Token: 0x04000982 RID: 2434
	[HideInInspector]
	public float chargedBullets;

	// Token: 0x04000983 RID: 2435
	public float ragdollEjectForce = 50f;

	// Token: 0x04000984 RID: 2436
	private PauseManager pauseManager;

	// Token: 0x04000985 RID: 2437
	private Vector3 initialLocalPos;

	// Token: 0x04000986 RID: 2438
	[HideInInspector]
	public bool cantTakeSafeBool;

	// Token: 0x04000987 RID: 2439
	[HideInInspector]
	public bool invertFire;

	// Token: 0x04000988 RID: 2440
	public SyncVar<int> syncVar___currentAmmo;

	// Token: 0x04000989 RID: 2441
	private bool dll;

	// Token: 0x0400098A RID: 2442
	private bool dll;
}
