using System;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Serializing.Generated;
using FishNet.Transporting;
using UnityEngine;

// Token: 0x020000C5 RID: 197
public class Taser : Weapon
{
	// Token: 0x06000A72 RID: 2674 RVA: 0x0004B688 File Offset: 0x00049888
	private void Update()
	{
		base.WeaponUpdate();
		if (this.fireTimer > 0f)
		{
			this.fireTimer -= Time.deltaTime;
		}
		if (base.gameObject.layer == 7)
		{
			return;
		}
		if ((this.invertFire ? this.fire2 : this.fire1).ReadValue<float>() > 0.1f && this.inRightHand && base.SyncAccessor_currentAmmo > 0)
		{
			this.Fire();
		}
		if ((this.invertFire ? this.fire1 : this.fire2).ReadValue<float>() > 0.1f && this.inLeftHand && base.SyncAccessor_currentAmmo > 0)
		{
			this.Fire();
		}
		if (this.fireTimer < 0f && this.fireTimer > -1f)
		{
			this.fireTimer = -2f;
			this.chargingAudio.Stop();
			Material[] materials = new Material[]
			{
				this.readyMat
			};
			this.light.materials = materials;
			this.SetVfxActive(true);
		}
	}

	// Token: 0x06000A73 RID: 2675 RVA: 0x0004B78E File Offset: 0x0004998E
	[ServerRpc(RunLocally = true)]
	private void SetVfxActive(bool active)
	{
		this.RpcWriter___Server_SetVfxActive_1140765316(active);
		this.RpcLogic___SetVfxActive_1140765316(active);
	}

	// Token: 0x06000A74 RID: 2676 RVA: 0x0004B7A4 File Offset: 0x000499A4
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void SetVfxActiveObservers(bool active)
	{
		this.RpcWriter___Observers_SetVfxActiveObservers_1140765316(active);
		this.RpcLogic___SetVfxActiveObservers_1140765316(active);
	}

	// Token: 0x06000A75 RID: 2677 RVA: 0x0004B7BC File Offset: 0x000499BC
	private void Fire()
	{
		if (PauseManager.Instance.pause || !this.playerController.SyncAccessor_canMove)
		{
			return;
		}
		if (!this.playerController.IsOwner)
		{
			return;
		}
		if (this.fireTimer > 0f)
		{
			return;
		}
		if (!this.reloadWeapon && base.SyncAccessor_currentAmmo <= 0)
		{
			this.audio.PlayOneShot(this.nobulletClip);
			this.noAmmoClicks++;
		}
		this.chargingAudio.Play();
		Material[] materials = new Material[]
		{
			this.chargingMat
		};
		this.light.materials = materials;
		this.SetVfxActive(false);
		this.ShootServer(this.damage, this.cam.transform.position, this.cam.transform.forward);
		this.fireTimer = this.timeBetweenFire;
	}

	// Token: 0x06000A76 RID: 2678 RVA: 0x0004B898 File Offset: 0x00049A98
	private void ShootServer(float damageToGive, Vector3 position, Vector3 direction)
	{
		this.enemyHealth = null;
		this.ShootServerEffect();
		foreach (Collider collider in Physics.OverlapBox(position + direction * (this.boxdimensions.z / 2f), this.boxdimensions, Quaternion.LookRotation(direction), this.playerLayer))
		{
			if (collider.GetComponentInParent<PlayerHealth>() != null)
			{
				this.enemyHealth = collider.GetComponentInParent<PlayerHealth>();
				Transform transform = collider.transform;
				break;
			}
		}
		if (this.enemyHealth != null)
		{
			Settings.Instance.taserShots += 1f;
			if (this.enemyHealth.gameObject == base.transform.root.gameObject)
			{
				return;
			}
			this.TaserEnemy(this.enemyHealth);
		}
	}

	// Token: 0x06000A77 RID: 2679 RVA: 0x0004B974 File Offset: 0x00049B74
	[ServerRpc]
	private void TaserEnemy(PlayerHealth enemyHealth)
	{
		this.RpcWriter___Server_TaserEnemy_1722911636(enemyHealth);
	}

	// Token: 0x06000A78 RID: 2680 RVA: 0x0004B980 File Offset: 0x00049B80
	[TargetRpc]
	private void TaserEnemyTarget(NetworkConnection conn, PlayerHealth enemyHealth)
	{
		this.RpcWriter___Target_TaserEnemyTarget_4033860311(conn, enemyHealth);
	}

	// Token: 0x06000A79 RID: 2681 RVA: 0x0004B990 File Offset: 0x00049B90
	[ServerRpc(RunLocally = true)]
	private void ShootServerEffect()
	{
		this.RpcWriter___Server_ShootServerEffect_2166136261();
		this.RpcLogic___ShootServerEffect_2166136261();
	}

	// Token: 0x06000A7A RID: 2682 RVA: 0x0004B9A0 File Offset: 0x00049BA0
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void ShootObserversEffect()
	{
		this.RpcWriter___Observers_ShootObserversEffect_2166136261();
		this.RpcLogic___ShootObserversEffect_2166136261();
	}

	// Token: 0x06000A7B RID: 2683 RVA: 0x0004B9B9 File Offset: 0x00049BB9
	[ServerRpc(RunLocally = true)]
	private void SpawnBulletTrailServer(Vector3 hitPoint)
	{
		this.RpcWriter___Server_SpawnBulletTrailServer_4276783012(hitPoint);
		this.RpcLogic___SpawnBulletTrailServer_4276783012(hitPoint);
	}

	// Token: 0x06000A7C RID: 2684 RVA: 0x0004B9D0 File Offset: 0x00049BD0
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void SpawnBulletTrail(Vector3 hitPoint)
	{
		this.RpcWriter___Observers_SpawnBulletTrail_4276783012(hitPoint);
		this.RpcLogic___SpawnBulletTrail_4276783012(hitPoint);
	}

	// Token: 0x06000A7D RID: 2685 RVA: 0x0004B9F1 File Offset: 0x00049BF1
	[ServerRpc(RunLocally = true)]
	private void SpawnVFXServer(int index, Vector3 hitPoint, Vector3 hitNormal)
	{
		this.RpcWriter___Server_SpawnVFXServer_2552092910(index, hitPoint, hitNormal);
		this.RpcLogic___SpawnVFXServer_2552092910(index, hitPoint, hitNormal);
	}

	// Token: 0x06000A7E RID: 2686 RVA: 0x0004BA18 File Offset: 0x00049C18
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void SpawnVFX(int index, Vector3 hitPoint, Vector3 hitNormal)
	{
		this.RpcWriter___Observers_SpawnVFX_2552092910(index, hitPoint, hitNormal);
		this.RpcLogic___SpawnVFX_2552092910(index, hitPoint, hitNormal);
	}

	// Token: 0x06000A80 RID: 2688 RVA: 0x0004BA4C File Offset: 0x00049C4C
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_Taser_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_Taser_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
		base.RegisterServerRpc(15U, new ServerRpcDelegate(this.RpcReader___Server_SetVfxActive_1140765316));
		base.RegisterObserversRpc(16U, new ClientRpcDelegate(this.RpcReader___Observers_SetVfxActiveObservers_1140765316));
		base.RegisterServerRpc(17U, new ServerRpcDelegate(this.RpcReader___Server_TaserEnemy_1722911636));
		base.RegisterTargetRpc(18U, new ClientRpcDelegate(this.RpcReader___Target_TaserEnemyTarget_4033860311));
		base.RegisterServerRpc(19U, new ServerRpcDelegate(this.RpcReader___Server_ShootServerEffect_2166136261));
		base.RegisterObserversRpc(20U, new ClientRpcDelegate(this.RpcReader___Observers_ShootObserversEffect_2166136261));
		base.RegisterServerRpc(21U, new ServerRpcDelegate(this.RpcReader___Server_SpawnBulletTrailServer_4276783012));
		base.RegisterObserversRpc(22U, new ClientRpcDelegate(this.RpcReader___Observers_SpawnBulletTrail_4276783012));
		base.RegisterServerRpc(23U, new ServerRpcDelegate(this.RpcReader___Server_SpawnVFXServer_2552092910));
		base.RegisterObserversRpc(24U, new ClientRpcDelegate(this.RpcReader___Observers_SpawnVFX_2552092910));
	}

	// Token: 0x06000A81 RID: 2689 RVA: 0x0004BB56 File Offset: 0x00049D56
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_Taser_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_Taser_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
	}

	// Token: 0x06000A82 RID: 2690 RVA: 0x0004BB6F File Offset: 0x00049D6F
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000A83 RID: 2691 RVA: 0x0004BB80 File Offset: 0x00049D80
	private void RpcWriter___Server_SetVfxActive_1140765316(bool active)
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
		writer.WriteBoolean(active);
		base.SendServerRpc(15U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000A84 RID: 2692 RVA: 0x0004BC81 File Offset: 0x00049E81
	private void RpcLogic___SetVfxActive_1140765316(bool active)
	{
		this.SetVfxActiveObservers(active);
	}

	// Token: 0x06000A85 RID: 2693 RVA: 0x0004BC8C File Offset: 0x00049E8C
	private void RpcReader___Server_SetVfxActive_1140765316(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		bool active = PooledReader0.ReadBoolean();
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
		this.RpcLogic___SetVfxActive_1140765316(active);
	}

	// Token: 0x06000A86 RID: 2694 RVA: 0x0004BCDC File Offset: 0x00049EDC
	private void RpcWriter___Observers_SetVfxActiveObservers_1140765316(bool active)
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
		writer.WriteBoolean(active);
		base.SendObserversRpc(16U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000A87 RID: 2695 RVA: 0x0004BD92 File Offset: 0x00049F92
	private void RpcLogic___SetVfxActiveObservers_1140765316(bool active)
	{
		this.readyVfx.SetActive(active);
	}

	// Token: 0x06000A88 RID: 2696 RVA: 0x0004BDA0 File Offset: 0x00049FA0
	private void RpcReader___Observers_SetVfxActiveObservers_1140765316(PooledReader PooledReader0, Channel channel)
	{
		bool active = PooledReader0.ReadBoolean();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___SetVfxActiveObservers_1140765316(active);
	}

	// Token: 0x06000A89 RID: 2697 RVA: 0x0004BDDC File Offset: 0x00049FDC
	private void RpcWriter___Server_TaserEnemy_1722911636(PlayerHealth enemyHealth)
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
		writer.Write___PlayerHealthFishNet.Serializing.Generated(enemyHealth);
		base.SendServerRpc(17U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000A8A RID: 2698 RVA: 0x0004BEDD File Offset: 0x0004A0DD
	private void RpcLogic___TaserEnemy_1722911636(PlayerHealth enemyHealth)
	{
		enemyHealth.controller.sync___set_value_canMove(false, true);
		this.TaserEnemyTarget(enemyHealth.SyncAccessor_playerValues.SyncAccessor_playerClient.transform.GetComponent<NetworkObject>().Owner, enemyHealth);
	}

	// Token: 0x06000A8B RID: 2699 RVA: 0x0004BF10 File Offset: 0x0004A110
	private void RpcReader___Server_TaserEnemy_1722911636(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		PlayerHealth playerHealth = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___PlayerHealthFishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___TaserEnemy_1722911636(playerHealth);
	}

	// Token: 0x06000A8C RID: 2700 RVA: 0x0004BF54 File Offset: 0x0004A154
	private void RpcWriter___Target_TaserEnemyTarget_4033860311(NetworkConnection conn, PlayerHealth enemyHealth)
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
		base.SendTargetRpc(18U, writer, channel, DataOrderType.Default, conn, false, true);
		writer.Store();
	}

	// Token: 0x06000A8D RID: 2701 RVA: 0x0004C009 File Offset: 0x0004A209
	private void RpcLogic___TaserEnemyTarget_4033860311(NetworkConnection conn, PlayerHealth enemyHealth)
	{
		enemyHealth.StartCoroutine(enemyHealth.UnfreezePlayer(this.stunTime));
	}

	// Token: 0x06000A8E RID: 2702 RVA: 0x0004C020 File Offset: 0x0004A220
	private void RpcReader___Target_TaserEnemyTarget_4033860311(PooledReader PooledReader0, Channel channel)
	{
		PlayerHealth playerHealth = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___PlayerHealthFishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___TaserEnemyTarget_4033860311(base.LocalConnection, playerHealth);
	}

	// Token: 0x06000A8F RID: 2703 RVA: 0x0004C058 File Offset: 0x0004A258
	private void RpcWriter___Server_ShootServerEffect_2166136261()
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
		base.SendServerRpc(19U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000A90 RID: 2704 RVA: 0x0004C14C File Offset: 0x0004A34C
	private void RpcLogic___ShootServerEffect_2166136261()
	{
		this.ShootObserversEffect();
	}

	// Token: 0x06000A91 RID: 2705 RVA: 0x0004C154 File Offset: 0x0004A354
	private void RpcReader___Server_ShootServerEffect_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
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
		this.RpcLogic___ShootServerEffect_2166136261();
	}

	// Token: 0x06000A92 RID: 2706 RVA: 0x0004C194 File Offset: 0x0004A394
	private void RpcWriter___Observers_ShootObserversEffect_2166136261()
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
		base.SendObserversRpc(20U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000A93 RID: 2707 RVA: 0x0004C240 File Offset: 0x0004A440
	private void RpcLogic___ShootObserversEffect_2166136261()
	{
		this.audio.PlayOneShot(this.fireClip);
		if (Settings.Instance.reduceVFX)
		{
			return;
		}
		UnityEngine.Object.Instantiate<GameObject>(this.muzzleFlash, this.muzzleFlashPoint.position, this.shootPoint.rotation, this.behaviour.vfxAttachedOnGun ? base.transform : null).GetComponent<ParticleSystem>().Play();
	}

	// Token: 0x06000A94 RID: 2708 RVA: 0x0004C2AC File Offset: 0x0004A4AC
	private void RpcReader___Observers_ShootObserversEffect_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___ShootObserversEffect_2166136261();
	}

	// Token: 0x06000A95 RID: 2709 RVA: 0x0004C2D8 File Offset: 0x0004A4D8
	private void RpcWriter___Server_SpawnBulletTrailServer_4276783012(Vector3 hitPoint)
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
		writer.WriteVector3(hitPoint);
		base.SendServerRpc(21U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000A96 RID: 2710 RVA: 0x0004C3D9 File Offset: 0x0004A5D9
	private void RpcLogic___SpawnBulletTrailServer_4276783012(Vector3 hitPoint)
	{
		this.SpawnBulletTrail(hitPoint);
	}

	// Token: 0x06000A97 RID: 2711 RVA: 0x0004C3E4 File Offset: 0x0004A5E4
	private void RpcReader___Server_SpawnBulletTrailServer_4276783012(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		Vector3 hitPoint = PooledReader0.ReadVector3();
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
		this.RpcLogic___SpawnBulletTrailServer_4276783012(hitPoint);
	}

	// Token: 0x06000A98 RID: 2712 RVA: 0x0004C434 File Offset: 0x0004A634
	private void RpcWriter___Observers_SpawnBulletTrail_4276783012(Vector3 hitPoint)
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
		base.SendObserversRpc(22U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000A99 RID: 2713 RVA: 0x0004C4EC File Offset: 0x0004A6EC
	private void RpcLogic___SpawnBulletTrail_4276783012(Vector3 hitPoint)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.bulletTrailLocal.gameObject, this.shootPoint.position, Quaternion.identity);
		LineRenderer component = gameObject.GetComponent<LineRenderer>();
		component.SetPosition(0, this.shootPoint.position);
		component.SetPosition(1, hitPoint);
		UnityEngine.Object.Destroy(gameObject, 0.4f);
	}

	// Token: 0x06000A9A RID: 2714 RVA: 0x0004C544 File Offset: 0x0004A744
	private void RpcReader___Observers_SpawnBulletTrail_4276783012(PooledReader PooledReader0, Channel channel)
	{
		Vector3 hitPoint = PooledReader0.ReadVector3();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___SpawnBulletTrail_4276783012(hitPoint);
	}

	// Token: 0x06000A9B RID: 2715 RVA: 0x0004C580 File Offset: 0x0004A780
	private void RpcWriter___Server_SpawnVFXServer_2552092910(int index, Vector3 hitPoint, Vector3 hitNormal)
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
		writer.WriteInt32(index, AutoPackType.Packed);
		writer.WriteVector3(hitPoint);
		writer.WriteVector3(hitNormal);
		base.SendServerRpc(23U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000A9C RID: 2716 RVA: 0x0004C6A0 File Offset: 0x0004A8A0
	private void RpcLogic___SpawnVFXServer_2552092910(int index, Vector3 hitPoint, Vector3 hitNormal)
	{
		this.SpawnVFX(index, hitPoint, hitNormal);
	}

	// Token: 0x06000A9D RID: 2717 RVA: 0x0004C6AC File Offset: 0x0004A8AC
	private void RpcReader___Server_SpawnVFXServer_2552092910(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int index = PooledReader0.ReadInt32(AutoPackType.Packed);
		Vector3 hitPoint = PooledReader0.ReadVector3();
		Vector3 hitNormal = PooledReader0.ReadVector3();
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
		this.RpcLogic___SpawnVFXServer_2552092910(index, hitPoint, hitNormal);
	}

	// Token: 0x06000A9E RID: 2718 RVA: 0x0004C724 File Offset: 0x0004A924
	private void RpcWriter___Observers_SpawnVFX_2552092910(int index, Vector3 hitPoint, Vector3 hitNormal)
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
		writer.WriteInt32(index, AutoPackType.Packed);
		writer.WriteVector3(hitPoint);
		writer.WriteVector3(hitNormal);
		base.SendObserversRpc(24U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000A9F RID: 2719 RVA: 0x0004C7FC File Offset: 0x0004A9FC
	private void RpcLogic___SpawnVFX_2552092910(int index, Vector3 hitPoint, Vector3 hitNormal)
	{
		if (Settings.Instance.reduceVFX)
		{
			return;
		}
		if (index == 0)
		{
			UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal));
		}
		if (index == 1)
		{
			UnityEngine.Object.Instantiate<GameObject>(this.bulletHole, hitPoint, Quaternion.LookRotation(hitNormal));
		}
		if (index == 2)
		{
			UnityEngine.Object.Instantiate<GameObject>(this.bodyImpact, hitPoint, Quaternion.identity);
		}
	}

	// Token: 0x06000AA0 RID: 2720 RVA: 0x0004C85C File Offset: 0x0004AA5C
	private void RpcReader___Observers_SpawnVFX_2552092910(PooledReader PooledReader0, Channel channel)
	{
		int index = PooledReader0.ReadInt32(AutoPackType.Packed);
		Vector3 hitPoint = PooledReader0.ReadVector3();
		Vector3 hitNormal = PooledReader0.ReadVector3();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___SpawnVFX_2552092910(index, hitPoint, hitNormal);
	}

	// Token: 0x06000AA1 RID: 2721 RVA: 0x0004C8BE File Offset: 0x0004AABE
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		base.Awake();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000AA2 RID: 2722 RVA: 0x000023BA File Offset: 0x000005BA
	public override void Awake___UserLogic()
	{
	}

	// Token: 0x040008E7 RID: 2279
	[Header("Weapon Specials")]
	[SerializeField]
	private float chargeTime;

	// Token: 0x040008E8 RID: 2280
	[SerializeField]
	private AudioClip reloadClip;

	// Token: 0x040008E9 RID: 2281
	[SerializeField]
	private float stunTime;

	// Token: 0x040008EA RID: 2282
	[SerializeField]
	private Vector3 boxdimensions;

	// Token: 0x040008EB RID: 2283
	[Space]
	[SerializeField]
	private MeshRenderer light;

	// Token: 0x040008EC RID: 2284
	[SerializeField]
	private Material chargingMat;

	// Token: 0x040008ED RID: 2285
	[SerializeField]
	private Material readyMat;

	// Token: 0x040008EE RID: 2286
	[SerializeField]
	private AudioSource chargingAudio;

	// Token: 0x040008EF RID: 2287
	[SerializeField]
	private GameObject readyVfx;

	// Token: 0x040008F0 RID: 2288
	private float fireTimer;

	// Token: 0x040008F1 RID: 2289
	private PlayerHealth enemyHealth;

	// Token: 0x040008F2 RID: 2290
	private bool dll;

	// Token: 0x040008F3 RID: 2291
	private bool dll;
}
