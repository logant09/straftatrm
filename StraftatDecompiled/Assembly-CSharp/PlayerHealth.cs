using System;
using System.Collections;
using DG.Tweening;
using FishNet;
using FishNet.Component.Utility;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Object.Synchronizing;
using FishNet.Serializing;
using FishNet.Serializing.Generated;
using FishNet.Transporting;
using TMPro;
using UnityEngine;

// Token: 0x02000037 RID: 55
public class PlayerHealth : NetworkBehaviour
{
	// Token: 0x06000226 RID: 550 RVA: 0x000122AC File Offset: 0x000104AC
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000227 RID: 551 RVA: 0x000122CB File Offset: 0x000104CB
	private IEnumerator Start()
	{
		for (;;)
		{
			this.count = 1f / Time.unscaledDeltaTime;
			yield return new WaitForSeconds(0.1f);
		}
		yield break;
	}

	// Token: 0x06000228 RID: 552 RVA: 0x000122DC File Offset: 0x000104DC
	private void Update()
	{
		if (!base.IsOwner)
		{
			return;
		}
		this.tweenScript.health = this.SyncAccessor_health;
		if (this.SyncAccessor_health <= 0f && this.mainCamObject != null)
		{
			this.KillCam();
			this.killCamScript.isDead = true;
			this.mainCamObject.GetComponent<Camera>().enabled = true;
			this.mainCamObject.GetComponent<AudioListener>().enabled = true;
		}
		if (this.SyncAccessor_health <= 0f && this.SyncAccessor_health > -1000f && this.SyncAccessor_isKilled)
		{
			if (!GameManager.Instance.SyncAccessor_roundWasWon)
			{
				GameManager.Instance.PlayerDied(this.SyncAccessor_playerValues.SyncAccessor_playerClient.PlayerId, this.SyncAccessor_spawnGeneration);
				if (this.fellVoid)
				{
					PauseManager.Instance.WriteLog(string.Concat(new string[]
					{
						"<b><color=#",
						PauseManager.Instance.selfNameLogColor,
						">",
						this.SyncAccessor_playerValues.SyncAccessor_playerClient.PlayerNameTag,
						"</color></b> fell into the void"
					}));
				}
				else if (this.suicide)
				{
					PauseManager.Instance.WriteLog(string.Concat(new string[]
					{
						"<b><color=#",
						PauseManager.Instance.selfNameLogColor,
						">",
						this.SyncAccessor_playerValues.SyncAccessor_playerClient.PlayerNameTag,
						"</color></b> commited suicide"
					}));
				}
				this.shouldDropWeapon = true;
			}
			this.DespawnObject();
			this.sync___set_value_health(-2000f, true);
			this.sync___set_value_isKilled(false, true);
		}
		else if (this.SyncAccessor_health <= 0f && this.SyncAccessor_health > -1000f)
		{
			base.StartCoroutine(this.SafeDeathFix());
			this.sync___set_value_health(-2000f, true);
		}
		if (!this.controller.pauseManager.nonSteamworksTransport)
		{
			this.controller.pauseManager.minimalistHealthText.text = "health : " + Mathf.Ceil(this.SyncAccessor_health / 4f * 100f).ToString();
			this.controller.pauseManager.minimalPingText.text = this.PingDisplay.ping.ToString() + " ms";
			this.controller.pauseManager.minimalFpsText.text = Mathf.Round(this.count).ToString() + " fps";
		}
		if (this.shouldBounce)
		{
			this.shouldBounce = false;
			this.AddForce(this.bounceDirection, this.bounceForce);
		}
		if (this.shouldDropWeapon)
		{
			this.shouldDropWeapon = false;
			if (base.GetComponent<PlayerPickup>().SyncAccessor_hasObjectInLeftHand)
			{
				base.GetComponent<PlayerPickup>().LeftHandDrop();
			}
			if (base.GetComponent<PlayerPickup>().SyncAccessor_hasObjectInHand)
			{
				base.GetComponent<PlayerPickup>().RightHandDrop();
			}
		}
		if (this.isDeadFromTargetRpc)
		{
			base.gameObject.SetActive(false);
		}
		if (this.SyncAccessor_health != this.tempHealth)
		{
			this.tempHealth = this.SyncAccessor_health;
			this.tweenScript.health = this.SyncAccessor_health;
			this.tweenScript.ChangeState();
		}
	}

	// Token: 0x06000229 RID: 553 RVA: 0x0001260C File Offset: 0x0001080C
	public IEnumerator UnfreezePlayer(float time)
	{
		yield return new WaitForSeconds(time);
		this.UnfreezePlayerServer();
		yield break;
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00012622 File Offset: 0x00010822
	[ServerRpc]
	private void UnfreezePlayerServer()
	{
		this.RpcWriter___Server_UnfreezePlayerServer_2166136261();
	}

	// Token: 0x0600022B RID: 555 RVA: 0x0001262A File Offset: 0x0001082A
	private IEnumerator SafeDeathFix()
	{
		yield return new WaitForSeconds(0.075f);
		if (!this.SyncAccessor_isShot && !GameManager.Instance.SyncAccessor_roundWasWon)
		{
			GameManager.Instance.PlayerDied(this.SyncAccessor_playerValues.SyncAccessor_playerClient.PlayerId, this.SyncAccessor_spawnGeneration);
			PauseManager.Instance.WriteLog(this.SyncAccessor_playerValues.SyncAccessor_playerClient.PlayerNameTag + " died");
		}
		this.DespawnObject();
		this.sync___set_value_isKilled(false, true);
		yield break;
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00012639 File Offset: 0x00010839
	[ServerRpc(RunLocally = true, RequireOwnership = false)]
	public void RemoveHealth(float damage)
	{
		this.RpcWriter___Server_RemoveHealth_431000436(damage);
		this.RpcLogic___RemoveHealth_431000436(damage);
	}

	// Token: 0x0600022D RID: 557 RVA: 0x0001264F File Offset: 0x0001084F
	[ObserversRpc]
	private void HitFeedbackObservers()
	{
		this.RpcWriter___Observers_HitFeedbackObservers_2166136261();
	}

	// Token: 0x0600022E RID: 558 RVA: 0x00012657 File Offset: 0x00010857
	public void BumpPlayer(Vector3 dir, float force)
	{
		this.BumpPlayerObservers(dir, force);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00012661 File Offset: 0x00010861
	private void BumpPlayerObservers(Vector3 dir, float force)
	{
		this.AddForce(dir, force);
	}

	// Token: 0x06000230 RID: 560 RVA: 0x0001266B File Offset: 0x0001086B
	[ServerRpc(RunLocally = true, RequireOwnership = false)]
	public void SetKiller(Transform tempKiller)
	{
		this.RpcWriter___Server_SetKiller_3068987916(tempKiller);
		this.RpcLogic___SetKiller_3068987916(tempKiller);
	}

	// Token: 0x06000231 RID: 561 RVA: 0x00012681 File Offset: 0x00010881
	[ServerRpc(RunLocally = true, RequireOwnership = false)]
	public void ChangeKilledState(bool tempBool)
	{
		this.RpcWriter___Server_ChangeKilledState_1140765316(tempBool);
		this.RpcLogic___ChangeKilledState_1140765316(tempBool);
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00012697 File Offset: 0x00010897
	[ObserversRpc]
	private void RemoveHealthObservers()
	{
		this.RpcWriter___Observers_RemoveHealthObservers_2166136261();
	}

	// Token: 0x06000233 RID: 563 RVA: 0x000023BA File Offset: 0x000005BA
	public void Dismemberment(string col)
	{
	}

	// Token: 0x06000234 RID: 564 RVA: 0x0001269F File Offset: 0x0001089F
	public void HitFeeback()
	{
		if (base.IsOwner)
		{
			this.camHit.TakeHit();
		}
	}

	// Token: 0x06000235 RID: 565 RVA: 0x000126B4 File Offset: 0x000108B4
	public void Explode(bool explode, bool dismemberment, string memberName, Vector3 ejectForceDir, float force, Vector3 position, bool creditAchievementHat = false)
	{
		PlayerSetup playerSetup;
		if (creditAchievementHat && !explode && !this.spawnedRagdoll && base.TryGetComponent<PlayerSetup>(out playerSetup))
		{
			Settings instance = Settings.Instance;
			if (instance != null)
			{
				instance.RecordAchievementHat(playerSetup.hat);
			}
		}
		this.ExplodeServer(explode, dismemberment, memberName, ejectForceDir, force, position);
		this.killCamScript.ragdollCam = true;
	}

	// Token: 0x06000236 RID: 566 RVA: 0x0001270B File Offset: 0x0001090B
	[ServerRpc(RunLocally = true, RequireOwnership = false)]
	public void ExplodeServer(bool explode, bool dismemberment, string memberName, Vector3 ejectForceDir, float force, Vector3 position)
	{
		this.RpcWriter___Server_ExplodeServer_576886416(explode, dismemberment, memberName, ejectForceDir, force, position);
		this.RpcLogic___ExplodeServer_576886416(explode, dismemberment, memberName, ejectForceDir, force, position);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x0001274C File Offset: 0x0001094C
	[ObserversRpc(RunLocally = true)]
	private void ExplodeForAll(bool explode, bool dismemberment, string memberName, Vector3 ejectForceDir, float force, Vector3 position)
	{
		this.RpcWriter___Observers_ExplodeForAll_576886416(explode, dismemberment, memberName, ejectForceDir, force, position);
		this.RpcLogic___ExplodeForAll_576886416(explode, dismemberment, memberName, ejectForceDir, force, position);
	}

	// Token: 0x06000238 RID: 568 RVA: 0x00012795 File Offset: 0x00010995
	[ServerRpc(RequireOwnership = false)]
	public void DisablePlayerObjectWhenKilled()
	{
		this.RpcWriter___Server_DisablePlayerObjectWhenKilled_2166136261();
	}

	// Token: 0x06000239 RID: 569 RVA: 0x0001279D File Offset: 0x0001099D
	[ObserversRpc]
	private void DisablePlayerObjectForAll()
	{
		this.RpcWriter___Observers_DisablePlayerObjectForAll_2166136261();
	}

	// Token: 0x0600023A RID: 570 RVA: 0x000127A8 File Offset: 0x000109A8
	private void Hat(GameObject obj, Vector3 dir)
	{
		obj.transform.SetParent(null);
		if (!obj.GetComponent<Rigidbody>())
		{
			obj.AddComponent<Rigidbody>();
		}
		Rigidbody component = obj.GetComponent<Rigidbody>();
		component.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
		component.drag = 0f;
		component.interpolation = RigidbodyInterpolation.Interpolate;
		component.AddForce(dir * 1.5f, ForceMode.Impulse);
		UnityEngine.Random.Range(-1, 1);
		component.AddTorque(base.transform.forward * 5f + base.transform.right * 5f, ForceMode.Impulse);
		Crosshair.Instance.hatObj = obj;
	}

	// Token: 0x0600023B RID: 571 RVA: 0x0001284E File Offset: 0x00010A4E
	[ServerRpc(RunLocally = true)]
	public void DespawnObject()
	{
		this.RpcWriter___Server_DespawnObject_2166136261();
		this.RpcLogic___DespawnObject_2166136261();
	}

	// Token: 0x0600023C RID: 572 RVA: 0x0001285C File Offset: 0x00010A5C
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void DespawnObjectObservers()
	{
		this.RpcWriter___Observers_DespawnObjectObservers_2166136261();
		this.RpcLogic___DespawnObjectObservers_2166136261();
	}

	// Token: 0x0600023D RID: 573 RVA: 0x00012878 File Offset: 0x00010A78
	public void KillCam()
	{
		if (this.SyncAccessor_killer != null)
		{
			this.killCamScript.enemy = this.SyncAccessor_killer;
		}
		if (this.mainCamObject != null)
		{
			this.mainCamObject.transform.position = base.transform.position + new Vector3(0f, base.GetComponent<CharacterController>().height, 0f);
		}
	}

	// Token: 0x0600023E RID: 574 RVA: 0x000128EC File Offset: 0x00010AEC
	private void OnDisable()
	{
		this.KillCam();
		PauseManager.Instance.grabPopup.gameObject.SetActive(false);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x00012909 File Offset: 0x00010B09
	public void AddForce(Vector3 force, float factor)
	{
		this.controller.customForceScript.AddForce(force, factor);
	}

	// Token: 0x06000240 RID: 576 RVA: 0x0001291D File Offset: 0x00010B1D
	public void LocalScreenshake(float duration, float strength, int vibrato, float randomness, Ease shakeEase)
	{
		this.playerCamera.transform.DOKill(false);
		this.playerCamera.transform.DOShakeRotation(duration, strength, vibrato, randomness, true, ShakeRandomnessMode.Full).SetEase(shakeEase);
	}

	// Token: 0x06000241 RID: 577 RVA: 0x00012950 File Offset: 0x00010B50
	private GameObject FindRecursive(string name, Transform root)
	{
		Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>(true);
		GameObject result = null;
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.gameObject.name == name)
			{
				result = transform.gameObject;
				break;
			}
		}
		return result;
	}

	// Token: 0x06000242 RID: 578 RVA: 0x00012996 File Offset: 0x00010B96
	[ServerRpc(RunLocally = true, RequireOwnership = false)]
	public void TaserEnemy(PlayerHealth enemyHealth, float stunTime)
	{
		this.RpcWriter___Server_TaserEnemy_4069068711(enemyHealth, stunTime);
		this.RpcLogic___TaserEnemy_4069068711(enemyHealth, stunTime);
	}

	// Token: 0x06000243 RID: 579 RVA: 0x000129B4 File Offset: 0x00010BB4
	[TargetRpc]
	private void TaserEnemyTarget(NetworkConnection conn, PlayerHealth enemyHealth, float stunTime)
	{
		this.RpcWriter___Target_TaserEnemyTarget_865840858(conn, enemyHealth, stunTime);
	}

	// Token: 0x06000245 RID: 581 RVA: 0x000129F0 File Offset: 0x00010BF0
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_PlayerHealth_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_PlayerHealth_Assembly-CSharp.dll = true;
		this.syncVar___lastKillDirection = new SyncVar<Vector3>(this, 7U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.lastKillDirection);
		this.syncVar___isShot = new SyncVar<bool>(this, 6U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.isShot);
		this.syncVar___isKilled = new SyncVar<bool>(this, 5U, WritePermission.ClientUnsynchronized, ReadPermission.Observers, -1f, Channel.Reliable, this.isKilled);
		this.syncVar___killer = new SyncVar<Transform>(this, 4U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.killer);
		this.syncVar___playerValues = new SyncVar<PlayerValues>(this, 3U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.playerValues);
		this.syncVar___canMove = new SyncVar<bool>(this, 2U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.canMove);
		this.syncVar___spawnGeneration = new SyncVar<uint>(this, 1U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.spawnGeneration);
		this.syncVar___health = new SyncVar<float>(this, 0U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.health);
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_UnfreezePlayerServer_2166136261));
		base.RegisterServerRpc(1U, new ServerRpcDelegate(this.RpcReader___Server_RemoveHealth_431000436));
		base.RegisterObserversRpc(2U, new ClientRpcDelegate(this.RpcReader___Observers_HitFeedbackObservers_2166136261));
		base.RegisterServerRpc(3U, new ServerRpcDelegate(this.RpcReader___Server_SetKiller_3068987916));
		base.RegisterServerRpc(4U, new ServerRpcDelegate(this.RpcReader___Server_ChangeKilledState_1140765316));
		base.RegisterObserversRpc(5U, new ClientRpcDelegate(this.RpcReader___Observers_RemoveHealthObservers_2166136261));
		base.RegisterServerRpc(6U, new ServerRpcDelegate(this.RpcReader___Server_ExplodeServer_576886416));
		base.RegisterObserversRpc(7U, new ClientRpcDelegate(this.RpcReader___Observers_ExplodeForAll_576886416));
		base.RegisterServerRpc(8U, new ServerRpcDelegate(this.RpcReader___Server_DisablePlayerObjectWhenKilled_2166136261));
		base.RegisterObserversRpc(9U, new ClientRpcDelegate(this.RpcReader___Observers_DisablePlayerObjectForAll_2166136261));
		base.RegisterServerRpc(10U, new ServerRpcDelegate(this.RpcReader___Server_DespawnObject_2166136261));
		base.RegisterObserversRpc(11U, new ClientRpcDelegate(this.RpcReader___Observers_DespawnObjectObservers_2166136261));
		base.RegisterServerRpc(12U, new ServerRpcDelegate(this.RpcReader___Server_TaserEnemy_4069068711));
		base.RegisterTargetRpc(13U, new ClientRpcDelegate(this.RpcReader___Target_TaserEnemyTarget_865840858));
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___PlayerHealth));
	}

	// Token: 0x06000246 RID: 582 RVA: 0x00012CBC File Offset: 0x00010EBC
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_PlayerHealth_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_PlayerHealth_Assembly-CSharp.dll = true;
		this.syncVar___lastKillDirection.SetRegistered();
		this.syncVar___isShot.SetRegistered();
		this.syncVar___isKilled.SetRegistered();
		this.syncVar___killer.SetRegistered();
		this.syncVar___playerValues.SetRegistered();
		this.syncVar___canMove.SetRegistered();
		this.syncVar___spawnGeneration.SetRegistered();
		this.syncVar___health.SetRegistered();
	}

	// Token: 0x06000247 RID: 583 RVA: 0x00012D32 File Offset: 0x00010F32
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000248 RID: 584 RVA: 0x00012D40 File Offset: 0x00010F40
	private void RpcWriter___Server_UnfreezePlayerServer_2166136261()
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
		base.SendServerRpc(0U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000249 RID: 585 RVA: 0x00012E34 File Offset: 0x00011034
	private void RpcLogic___UnfreezePlayerServer_2166136261()
	{
		this.controller.sync___set_value_canMove(true, true);
	}

	// Token: 0x0600024A RID: 586 RVA: 0x00012E44 File Offset: 0x00011044
	private void RpcReader___Server_UnfreezePlayerServer_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___UnfreezePlayerServer_2166136261();
	}

	// Token: 0x0600024B RID: 587 RVA: 0x00012E78 File Offset: 0x00011078
	private void RpcWriter___Server_RemoveHealth_431000436(float damage)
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
		writer.WriteSingle(damage, AutoPackType.Unpacked);
		base.SendServerRpc(1U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x0600024C RID: 588 RVA: 0x00012F24 File Offset: 0x00011124
	public void RpcLogic___RemoveHealth_431000436(float damage)
	{
		this.sync___set_value_health(this.SyncAccessor_health - damage, true);
		this.HitFeedbackObservers();
	}

	// Token: 0x0600024D RID: 589 RVA: 0x00012F3C File Offset: 0x0001113C
	private void RpcReader___Server_RemoveHealth_431000436(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		float damage = PooledReader0.ReadSingle(AutoPackType.Unpacked);
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___RemoveHealth_431000436(damage);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x00012F80 File Offset: 0x00011180
	private void RpcWriter___Observers_HitFeedbackObservers_2166136261()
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
		base.SendObserversRpc(2U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x0600024F RID: 591 RVA: 0x00013029 File Offset: 0x00011229
	private void RpcLogic___HitFeedbackObservers_2166136261()
	{
		this.HitFeeback();
	}

	// Token: 0x06000250 RID: 592 RVA: 0x00013034 File Offset: 0x00011234
	private void RpcReader___Observers_HitFeedbackObservers_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___HitFeedbackObservers_2166136261();
	}

	// Token: 0x06000251 RID: 593 RVA: 0x00013054 File Offset: 0x00011254
	private void RpcWriter___Server_SetKiller_3068987916(Transform tempKiller)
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
		writer.WriteTransform(tempKiller);
		base.SendServerRpc(3U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000252 RID: 594 RVA: 0x000130FB File Offset: 0x000112FB
	public void RpcLogic___SetKiller_3068987916(Transform tempKiller)
	{
		this.sync___set_value_killer(tempKiller, true);
	}

	// Token: 0x06000253 RID: 595 RVA: 0x00013108 File Offset: 0x00011308
	private void RpcReader___Server_SetKiller_3068987916(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		Transform tempKiller = PooledReader0.ReadTransform();
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___SetKiller_3068987916(tempKiller);
	}

	// Token: 0x06000254 RID: 596 RVA: 0x00013148 File Offset: 0x00011348
	private void RpcWriter___Server_ChangeKilledState_1140765316(bool tempBool)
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
		writer.WriteBoolean(tempBool);
		base.SendServerRpc(4U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000255 RID: 597 RVA: 0x000131EF File Offset: 0x000113EF
	public void RpcLogic___ChangeKilledState_1140765316(bool tempBool)
	{
		this.sync___set_value_isKilled(tempBool, true);
	}

	// Token: 0x06000256 RID: 598 RVA: 0x000131FC File Offset: 0x000113FC
	private void RpcReader___Server_ChangeKilledState_1140765316(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		bool tempBool = PooledReader0.ReadBoolean();
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___ChangeKilledState_1140765316(tempBool);
	}

	// Token: 0x06000257 RID: 599 RVA: 0x0001323C File Offset: 0x0001143C
	private void RpcWriter___Observers_RemoveHealthObservers_2166136261()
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
		base.SendObserversRpc(5U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000258 RID: 600 RVA: 0x000132E5 File Offset: 0x000114E5
	private void RpcLogic___RemoveHealthObservers_2166136261()
	{
		this.KillCam();
	}

	// Token: 0x06000259 RID: 601 RVA: 0x000132F0 File Offset: 0x000114F0
	private void RpcReader___Observers_RemoveHealthObservers_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___RemoveHealthObservers_2166136261();
	}

	// Token: 0x0600025A RID: 602 RVA: 0x00013310 File Offset: 0x00011510
	private void RpcWriter___Server_ExplodeServer_576886416(bool explode, bool dismemberment, string memberName, Vector3 ejectForceDir, float force, Vector3 position)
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
		writer.WriteBoolean(explode);
		writer.WriteBoolean(dismemberment);
		writer.WriteString(memberName);
		writer.WriteVector3(ejectForceDir);
		writer.WriteSingle(force, AutoPackType.Unpacked);
		writer.WriteVector3(position);
		base.SendServerRpc(6U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x0600025B RID: 603 RVA: 0x000133FD File Offset: 0x000115FD
	public void RpcLogic___ExplodeServer_576886416(bool explode, bool dismemberment, string memberName, Vector3 ejectForceDir, float force, Vector3 position)
	{
		this.ExplodeForAll(explode, dismemberment, memberName, ejectForceDir, force, position);
	}

	// Token: 0x0600025C RID: 604 RVA: 0x00013410 File Offset: 0x00011610
	private void RpcReader___Server_ExplodeServer_576886416(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		bool explode = PooledReader0.ReadBoolean();
		bool dismemberment = PooledReader0.ReadBoolean();
		string memberName = PooledReader0.ReadString();
		Vector3 ejectForceDir = PooledReader0.ReadVector3();
		float force = PooledReader0.ReadSingle(AutoPackType.Unpacked);
		Vector3 position = PooledReader0.ReadVector3();
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___ExplodeServer_576886416(explode, dismemberment, memberName, ejectForceDir, force, position);
	}

	// Token: 0x0600025D RID: 605 RVA: 0x000134A8 File Offset: 0x000116A8
	private void RpcWriter___Observers_ExplodeForAll_576886416(bool explode, bool dismemberment, string memberName, Vector3 ejectForceDir, float force, Vector3 position)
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
		writer.WriteBoolean(explode);
		writer.WriteBoolean(dismemberment);
		writer.WriteString(memberName);
		writer.WriteVector3(ejectForceDir);
		writer.WriteSingle(force, AutoPackType.Unpacked);
		writer.WriteVector3(position);
		base.SendObserversRpc(7U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x0600025E RID: 606 RVA: 0x000135A4 File Offset: 0x000117A4
	private void RpcLogic___ExplodeForAll_576886416(bool explode, bool dismemberment, string memberName, Vector3 ejectForceDir, float force, Vector3 position)
	{
		if (this.spawnedRagdoll)
		{
			return;
		}
		this.spawnedRagdoll = true;
		if (explode)
		{
			if (base.IsOwner)
			{
				Settings.Instance.IncreaseDeathsAmount();
			}
			for (int i = 0; i < this.bodyParts.Length; i++)
			{
				UnityEngine.Object.Instantiate<GameObject>(this.bodyParts[i], base.transform.position + Vector3.up, Quaternion.identity).GetComponent<Rigidbody>().AddForce(new Vector3((float)UnityEngine.Random.Range(-1, 1), (float)UnityEngine.Random.Range(-1, 1), (float)UnityEngine.Random.Range(-1, 1)) * 10f, ForceMode.Impulse);
			}
			return;
		}
		if (base.IsOwner)
		{
			Settings.Instance.IncreaseDeathsAmount();
			SoundManager.Instance.PlaySoundWithPitch(PauseManager.Instance.deathAudioClip[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, PauseManager.Instance.deathAudioClip.Length))], UnityEngine.Random.Range(0.95f, 1.05f));
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.aboubiRagdoll, base.transform.position, base.transform.rotation);
		GameObject[] meshesToChange = gameObject.GetComponent<RagdollDress>().meshesToChange;
		for (int j = 0; j < meshesToChange.Length; j++)
		{
			meshesToChange[j].GetComponent<SkinnedMeshRenderer>().material = CosmeticsManager.Instance.mats[base.GetComponent<PlayerSetup>().SyncAccessor_mat];
		}
		if (base.GetComponent<PlayerSetup>().hat)
		{
			this.Hat(base.GetComponent<PlayerSetup>().hat, new Vector3(ejectForceDir.x, 0f, ejectForceDir.z).normalized);
		}
		Rigidbody[] componentsInChildren = gameObject.transform.GetComponentsInChildren<Rigidbody>();
		for (int j = 0; j < componentsInChildren.Length; j++)
		{
			componentsInChildren[j].AddExplosionForce(force * 1.5f, position - ejectForceDir * 1.5f, 100f, 0f, ForceMode.Impulse);
		}
		this.killCamScript.ragdoll = gameObject.transform;
		this.killCamScript.triggerLookAtBody = true;
		Vector3 normalized = new Vector3(ejectForceDir.x, 0f, ejectForceDir.z).normalized;
		this.killCamScript.firstPosition = base.transform.position + this.killCamRagdollOffset + normalized * this.directionOffset + Vector3.right;
		UnityEngine.Object.Instantiate<GameObject>(this.bloodFX, position, Quaternion.LookRotation(ejectForceDir), this.FindRecursive("Hips", gameObject.transform).transform);
	}

	// Token: 0x0600025F RID: 607 RVA: 0x00013830 File Offset: 0x00011A30
	private void RpcReader___Observers_ExplodeForAll_576886416(PooledReader PooledReader0, Channel channel)
	{
		bool explode = PooledReader0.ReadBoolean();
		bool dismemberment = PooledReader0.ReadBoolean();
		string memberName = PooledReader0.ReadString();
		Vector3 ejectForceDir = PooledReader0.ReadVector3();
		float force = PooledReader0.ReadSingle(AutoPackType.Unpacked);
		Vector3 position = PooledReader0.ReadVector3();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___ExplodeForAll_576886416(explode, dismemberment, memberName, ejectForceDir, force, position);
	}

	// Token: 0x06000260 RID: 608 RVA: 0x000138C8 File Offset: 0x00011AC8
	private void RpcWriter___Server_DisablePlayerObjectWhenKilled_2166136261()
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
		base.SendServerRpc(8U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000261 RID: 609 RVA: 0x00013962 File Offset: 0x00011B62
	public void RpcLogic___DisablePlayerObjectWhenKilled_2166136261()
	{
		this.DisablePlayerObjectForAll();
	}

	// Token: 0x06000262 RID: 610 RVA: 0x0001396C File Offset: 0x00011B6C
	private void RpcReader___Server_DisablePlayerObjectWhenKilled_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___DisablePlayerObjectWhenKilled_2166136261();
	}

	// Token: 0x06000263 RID: 611 RVA: 0x0001398C File Offset: 0x00011B8C
	private void RpcWriter___Observers_DisablePlayerObjectForAll_2166136261()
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
		base.SendObserversRpc(9U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000264 RID: 612 RVA: 0x00013A35 File Offset: 0x00011C35
	private void RpcLogic___DisablePlayerObjectForAll_2166136261()
	{
		this.graphics.SetActive(false);
		this.controller.playerPickupScript.fpArms.gameObject.SetActive(false);
		base.GetComponent<CharacterController>().enabled = false;
	}

	// Token: 0x06000265 RID: 613 RVA: 0x00013A6C File Offset: 0x00011C6C
	private void RpcReader___Observers_DisablePlayerObjectForAll_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___DisablePlayerObjectForAll_2166136261();
	}

	// Token: 0x06000266 RID: 614 RVA: 0x00013A8C File Offset: 0x00011C8C
	private void RpcWriter___Server_DespawnObject_2166136261()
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
		base.SendServerRpc(10U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000267 RID: 615 RVA: 0x00013B80 File Offset: 0x00011D80
	public void RpcLogic___DespawnObject_2166136261()
	{
		this.DespawnObjectObservers();
	}

	// Token: 0x06000268 RID: 616 RVA: 0x00013B88 File Offset: 0x00011D88
	private void RpcReader___Server_DespawnObject_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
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
		this.RpcLogic___DespawnObject_2166136261();
	}

	// Token: 0x06000269 RID: 617 RVA: 0x00013BC8 File Offset: 0x00011DC8
	private void RpcWriter___Observers_DespawnObjectObservers_2166136261()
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
		base.SendObserversRpc(11U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x0600026A RID: 618 RVA: 0x00013C74 File Offset: 0x00011E74
	private void RpcLogic___DespawnObjectObservers_2166136261()
	{
		base.transform.gameObject.SetActive(false);
		this.Explode(false, false, "", -base.transform.forward, 30f, base.transform.position + Vector3.up * 2f + Vector3.right, false);
	}

	// Token: 0x0600026B RID: 619 RVA: 0x00013CE0 File Offset: 0x00011EE0
	private void RpcReader___Observers_DespawnObjectObservers_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___DespawnObjectObservers_2166136261();
	}

	// Token: 0x0600026C RID: 620 RVA: 0x00013D0C File Offset: 0x00011F0C
	private void RpcWriter___Server_TaserEnemy_4069068711(PlayerHealth enemyHealth, float stunTime)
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
		writer.Write___PlayerHealthFishNet.Serializing.Generated(enemyHealth);
		writer.WriteSingle(stunTime, AutoPackType.Unpacked);
		base.SendServerRpc(12U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x0600026D RID: 621 RVA: 0x00013DC5 File Offset: 0x00011FC5
	public void RpcLogic___TaserEnemy_4069068711(PlayerHealth enemyHealth, float stunTime)
	{
		enemyHealth.controller.sync___set_value_canMove(false, true);
		this.TaserEnemyTarget(enemyHealth.SyncAccessor_playerValues.SyncAccessor_playerClient.transform.GetComponent<NetworkObject>().Owner, enemyHealth, stunTime);
	}

	// Token: 0x0600026E RID: 622 RVA: 0x00013DF8 File Offset: 0x00011FF8
	private void RpcReader___Server_TaserEnemy_4069068711(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		PlayerHealth enemyHealth = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___PlayerHealthFishNet.Serializing.Generateds(PooledReader0);
		float stunTime = PooledReader0.ReadSingle(AutoPackType.Unpacked);
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___TaserEnemy_4069068711(enemyHealth, stunTime);
	}

	// Token: 0x0600026F RID: 623 RVA: 0x00013E4C File Offset: 0x0001204C
	private void RpcWriter___Target_TaserEnemyTarget_865840858(NetworkConnection conn, PlayerHealth enemyHealth, float stunTime)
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
		writer.Write___PlayerHealthFishNet.Serializing.Generated(enemyHealth);
		writer.WriteSingle(stunTime, AutoPackType.Unpacked);
		base.SendTargetRpc(13U, writer, channel, DataOrderType.Default, conn, false, true);
		writer.Store();
	}

	// Token: 0x06000270 RID: 624 RVA: 0x00013F13 File Offset: 0x00012113
	private void RpcLogic___TaserEnemyTarget_865840858(NetworkConnection conn, PlayerHealth enemyHealth, float stunTime)
	{
		enemyHealth.StartCoroutine(enemyHealth.UnfreezePlayer(stunTime));
		Debug.Log("Taser");
	}

	// Token: 0x06000271 RID: 625 RVA: 0x00013F30 File Offset: 0x00012130
	private void RpcReader___Target_TaserEnemyTarget_865840858(PooledReader PooledReader0, Channel channel)
	{
		PlayerHealth enemyHealth = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___PlayerHealthFishNet.Serializing.Generateds(PooledReader0);
		float stunTime = PooledReader0.ReadSingle(AutoPackType.Unpacked);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___TaserEnemyTarget_865840858(base.LocalConnection, enemyHealth, stunTime);
	}

	// Token: 0x17000043 RID: 67
	// (get) Token: 0x06000272 RID: 626 RVA: 0x00013F7D File Offset: 0x0001217D
	// (set) Token: 0x06000273 RID: 627 RVA: 0x00013F85 File Offset: 0x00012185
	public float SyncAccessor_health
	{
		get
		{
			return this.health;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.health = value;
			}
			this.syncVar___health.SetValue(value, value);
		}
	}

	// Token: 0x06000274 RID: 628 RVA: 0x00013FBC File Offset: 0x000121BC
	public virtual bool ReadSyncVar___PlayerHealth(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 == 7U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_lastKillDirection(this.syncVar___lastKillDirection.GetValue(true), true);
				return true;
			}
			Vector3 value = PooledReader0.ReadVector3();
			this.sync___set_value_lastKillDirection(value, Boolean2);
			return true;
		}
		else if (UInt321 == 6U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_isShot(this.syncVar___isShot.GetValue(true), true);
				return true;
			}
			bool value2 = PooledReader0.ReadBoolean();
			this.sync___set_value_isShot(value2, Boolean2);
			return true;
		}
		else if (UInt321 == 5U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_isKilled(this.syncVar___isKilled.GetValue(true), true);
				return true;
			}
			bool value3 = PooledReader0.ReadBoolean();
			this.sync___set_value_isKilled(value3, Boolean2);
			return true;
		}
		else if (UInt321 == 4U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_killer(this.syncVar___killer.GetValue(true), true);
				return true;
			}
			Transform value4 = PooledReader0.ReadTransform();
			this.sync___set_value_killer(value4, Boolean2);
			return true;
		}
		else if (UInt321 == 3U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_playerValues(this.syncVar___playerValues.GetValue(true), true);
				return true;
			}
			PlayerValues value5 = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___PlayerValuesFishNet.Serializing.Generateds(PooledReader0);
			this.sync___set_value_playerValues(value5, Boolean2);
			return true;
		}
		else if (UInt321 == 2U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_canMove(this.syncVar___canMove.GetValue(true), true);
				return true;
			}
			bool value6 = PooledReader0.ReadBoolean();
			this.sync___set_value_canMove(value6, Boolean2);
			return true;
		}
		else if (UInt321 == 1U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_spawnGeneration(this.syncVar___spawnGeneration.GetValue(true), true);
				return true;
			}
			uint value7 = PooledReader0.ReadUInt32(AutoPackType.Packed);
			this.sync___set_value_spawnGeneration(value7, Boolean2);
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
				this.sync___set_value_health(this.syncVar___health.GetValue(true), true);
				return true;
			}
			float value8 = PooledReader0.ReadSingle(AutoPackType.Unpacked);
			this.sync___set_value_health(value8, Boolean2);
			return true;
		}
	}

	// Token: 0x17000044 RID: 68
	// (get) Token: 0x06000275 RID: 629 RVA: 0x000141F4 File Offset: 0x000123F4
	// (set) Token: 0x06000276 RID: 630 RVA: 0x000141FC File Offset: 0x000123FC
	public uint SyncAccessor_spawnGeneration
	{
		get
		{
			return this.spawnGeneration;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.spawnGeneration = value;
			}
			this.syncVar___spawnGeneration.SetValue(value, value);
		}
	}

	// Token: 0x17000045 RID: 69
	// (get) Token: 0x06000277 RID: 631 RVA: 0x00014231 File Offset: 0x00012431
	// (set) Token: 0x06000278 RID: 632 RVA: 0x00014239 File Offset: 0x00012439
	public bool SyncAccessor_canMove
	{
		get
		{
			return this.canMove;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.canMove = value;
			}
			this.syncVar___canMove.SetValue(value, value);
		}
	}

	// Token: 0x17000046 RID: 70
	// (get) Token: 0x06000279 RID: 633 RVA: 0x0001426E File Offset: 0x0001246E
	// (set) Token: 0x0600027A RID: 634 RVA: 0x00014276 File Offset: 0x00012476
	public PlayerValues SyncAccessor_playerValues
	{
		get
		{
			return this.playerValues;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.playerValues = value;
			}
			this.syncVar___playerValues.SetValue(value, value);
		}
	}

	// Token: 0x17000047 RID: 71
	// (get) Token: 0x0600027B RID: 635 RVA: 0x000142AB File Offset: 0x000124AB
	// (set) Token: 0x0600027C RID: 636 RVA: 0x000142B3 File Offset: 0x000124B3
	public Transform SyncAccessor_killer
	{
		get
		{
			return this.killer;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.killer = value;
			}
			this.syncVar___killer.SetValue(value, value);
		}
	}

	// Token: 0x17000048 RID: 72
	// (get) Token: 0x0600027D RID: 637 RVA: 0x000142E8 File Offset: 0x000124E8
	// (set) Token: 0x0600027E RID: 638 RVA: 0x000142F0 File Offset: 0x000124F0
	public bool SyncAccessor_isKilled
	{
		get
		{
			return this.isKilled;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.isKilled = value;
			}
			this.syncVar___isKilled.SetValue(value, value);
		}
	}

	// Token: 0x17000049 RID: 73
	// (get) Token: 0x0600027F RID: 639 RVA: 0x00014325 File Offset: 0x00012525
	// (set) Token: 0x06000280 RID: 640 RVA: 0x0001432D File Offset: 0x0001252D
	public bool SyncAccessor_isShot
	{
		get
		{
			return this.isShot;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.isShot = value;
			}
			this.syncVar___isShot.SetValue(value, value);
		}
	}

	// Token: 0x1700004A RID: 74
	// (get) Token: 0x06000281 RID: 641 RVA: 0x00014362 File Offset: 0x00012562
	// (set) Token: 0x06000282 RID: 642 RVA: 0x0001436A File Offset: 0x0001256A
	public Vector3 SyncAccessor_lastKillDirection
	{
		get
		{
			return this.lastKillDirection;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.lastKillDirection = value;
			}
			this.syncVar___lastKillDirection.SetValue(value, value);
		}
	}

	// Token: 0x06000283 RID: 643 RVA: 0x000143A0 File Offset: 0x000125A0
	public virtual void Awake___UserLogic()
	{
		this.fullHealth = this.SyncAccessor_health;
		this.controller = base.GetComponent<FirstPersonController>();
		this.sync___set_value_playerValues(base.GetComponent<PlayerValues>(), true);
		this.healthDisplay = GameObject.FindGameObjectWithTag("HealthDisplay").GetComponent<TMP_Text>();
		this.mainCamObject = GameObject.Find("Main Camera");
		if (this.mainCamObject.GetComponent<KillCam>() != null)
		{
			this.killCamScript = this.mainCamObject.GetComponent<KillCam>();
		}
		this.playerCamera = this.controller.playerCamera.transform;
		this.killCamScript.ragdollCam = false;
		this.killCamScript.isDead = false;
		this.tempHealth = this.SyncAccessor_health;
		this.PingDisplay = InstanceFinder.NetworkManager.GetComponent<PingDisplay>();
	}

	// Token: 0x040002B0 RID: 688
	[SyncVar]
	public float health = 10f;

	// Token: 0x040002B1 RID: 689
	[SyncVar]
	public uint spawnGeneration;

	// Token: 0x040002B2 RID: 690
	public float fullHealth;

	// Token: 0x040002B3 RID: 691
	public Vector3 spawn;

	// Token: 0x040002B4 RID: 692
	[HideInInspector]
	public FirstPersonController controller;

	// Token: 0x040002B5 RID: 693
	private float respawnTimer;

	// Token: 0x040002B6 RID: 694
	private float sceneTimer;

	// Token: 0x040002B7 RID: 695
	[SyncVar]
	public bool canMove = true;

	// Token: 0x040002B8 RID: 696
	[SyncVar]
	public PlayerValues playerValues;

	// Token: 0x040002B9 RID: 697
	[SyncVar]
	public Transform killer;

	// Token: 0x040002BA RID: 698
	[SyncVar(WritePermissions = WritePermission.ClientUnsynchronized)]
	public bool isKilled;

	// Token: 0x040002BB RID: 699
	[SyncVar]
	public bool isShot;

	// Token: 0x040002BC RID: 700
	[SyncVar]
	public Vector3 lastKillDirection;

	// Token: 0x040002BD RID: 701
	public bool shouldBounce;

	// Token: 0x040002BE RID: 702
	public bool shouldDropWeapon;

	// Token: 0x040002BF RID: 703
	public bool isDeadFromTargetRpc;

	// Token: 0x040002C0 RID: 704
	public Vector3 bounceDirection;

	// Token: 0x040002C1 RID: 705
	public float bounceForce;

	// Token: 0x040002C2 RID: 706
	[SerializeField]
	private GameObject[] bodyParts;

	// Token: 0x040002C3 RID: 707
	[SerializeField]
	private GameObject aboubiRagdoll;

	// Token: 0x040002C4 RID: 708
	[SerializeField]
	private Vector3 killCamRagdollOffset;

	// Token: 0x040002C5 RID: 709
	[SerializeField]
	private float directionOffset = 3f;

	// Token: 0x040002C6 RID: 710
	[SerializeField]
	private GameObject bloodFX;

	// Token: 0x040002C7 RID: 711
	[SerializeField]
	private HealthTween tweenScript;

	// Token: 0x040002C8 RID: 712
	[SerializeField]
	private CameraEffect camHit;

	// Token: 0x040002C9 RID: 713
	private TMP_Text healthDisplay;

	// Token: 0x040002CA RID: 714
	public GameObject graphics;

	// Token: 0x040002CB RID: 715
	private GameObject mainCamObject;

	// Token: 0x040002CC RID: 716
	private KillCam killCamScript;

	// Token: 0x040002CD RID: 717
	private Transform playerCamera;

	// Token: 0x040002CE RID: 718
	private float tempHealth;

	// Token: 0x040002CF RID: 719
	private bool spawnedRagdoll;

	// Token: 0x040002D0 RID: 720
	[HideInInspector]
	public bool suicide;

	// Token: 0x040002D1 RID: 721
	[HideInInspector]
	public bool fellVoid;

	// Token: 0x040002D2 RID: 722
	private PingDisplay PingDisplay;

	// Token: 0x040002D3 RID: 723
	private float count;

	// Token: 0x040002D4 RID: 724
	public SyncVar<float> syncVar___health;

	// Token: 0x040002D5 RID: 725
	public SyncVar<uint> syncVar___spawnGeneration;

	// Token: 0x040002D6 RID: 726
	public SyncVar<bool> syncVar___canMove;

	// Token: 0x040002D7 RID: 727
	public SyncVar<PlayerValues> syncVar___playerValues;

	// Token: 0x040002D8 RID: 728
	public SyncVar<Transform> syncVar___killer;

	// Token: 0x040002D9 RID: 729
	public SyncVar<bool> syncVar___isKilled;

	// Token: 0x040002DA RID: 730
	public SyncVar<bool> syncVar___isShot;

	// Token: 0x040002DB RID: 731
	public SyncVar<Vector3> syncVar___lastKillDirection;

	// Token: 0x040002DC RID: 732
	private bool dll;

	// Token: 0x040002DD RID: 733
	private bool dll;
}
