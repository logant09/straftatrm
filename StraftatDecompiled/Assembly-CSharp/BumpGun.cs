using System;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using UnityEngine;

// Token: 0x0200009C RID: 156
public class BumpGun : Weapon
{
	// Token: 0x060006BC RID: 1724 RVA: 0x0002BA10 File Offset: 0x00029C10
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
		if (!this.onePressShoot)
		{
			if (this.fire1.ReadValue<float>() > 0.1f && this.inRightHand)
			{
				this.Fire();
			}
			if (this.fire2.ReadValue<float>() > 0.1f && this.inLeftHand)
			{
				this.Fire();
			}
		}
		else
		{
			if (this.fire1.ReadValue<float>() < 0.1f && this.inRightHand)
			{
				this.isClicked = true;
			}
			if (this.fire2.ReadValue<float>() < 0.1f && this.inLeftHand)
			{
				this.isClicked = true;
			}
		}
		if (this.isClicked && this.onePressShoot)
		{
			if (this.fire1.ReadValue<float>() > 0.1f && this.inRightHand)
			{
				this.Fire();
				this.isClicked = false;
			}
			if (this.fire2.ReadValue<float>() > 0.1f && this.inLeftHand)
			{
				this.Fire();
				this.isClicked = false;
			}
		}
	}

	// Token: 0x060006BD RID: 1725 RVA: 0x0002BB3C File Offset: 0x00029D3C
	private void Fire()
	{
		if (!this.playerController.IsOwner || !this.playerController.SyncAccessor_canMove)
		{
			return;
		}
		if (this.fireTimer > 0f)
		{
			return;
		}
		this.fireTimer = this.timeBetweenFire;
		if (base.SyncAccessor_currentAmmo <= 0)
		{
			this.audio.PlayOneShot(this.nobulletClip);
		}
		if (base.SyncAccessor_currentAmmo <= 0)
		{
			return;
		}
		base.sync___set_value_currentAmmo(base.SyncAccessor_currentAmmo - 1, true);
		Vector3 position = this.cam.transform.position;
		Vector3 forward = this.cam.transform.forward;
		this.SpawnProjectile(position, forward, 0f);
		this.ServerFire(position, forward, base.TimeManager.Tick);
		this.playerController.BForce(-this.cam.transform.forward, this.playerKnockback, true, false, 4f, true);
		base.CameraAnimation();
		base.WeaponAnimation();
	}

	// Token: 0x060006BE RID: 1726 RVA: 0x0002BC2D File Offset: 0x00029E2D
	private void SpawnProjectile(Vector3 position, Vector3 direction, float passedTime)
	{
		UnityEngine.Object.Instantiate<BumpBullet>(this._projectile, position, Quaternion.identity).Initialize(direction, this.launchForce, passedTime, this.rootObject, base.gameObject);
	}

	// Token: 0x060006BF RID: 1727 RVA: 0x0002BC5C File Offset: 0x00029E5C
	[ServerRpc(RunLocally = true)]
	private void ServerFire(Vector3 position, Vector3 direction, uint tick)
	{
		this.RpcWriter___Server_ServerFire_2754081237(position, direction, tick);
		this.RpcLogic___ServerFire_2754081237(position, direction, tick);
	}

	// Token: 0x060006C0 RID: 1728 RVA: 0x0002BC90 File Offset: 0x00029E90
	[ObserversRpc(ExcludeOwner = true)]
	private void ObserversFire(Vector3 position, Vector3 direction, uint tick)
	{
		this.RpcWriter___Observers_ObserversFire_2754081237(position, direction, tick);
	}

	// Token: 0x060006C1 RID: 1729 RVA: 0x0002BCB0 File Offset: 0x00029EB0
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void ShootObserversEffect()
	{
		this.RpcWriter___Observers_ShootObserversEffect_2166136261();
		this.RpcLogic___ShootObserversEffect_2166136261();
	}

	// Token: 0x060006C2 RID: 1730 RVA: 0x00027D4D File Offset: 0x00025F4D
	private void LocalSound(int index)
	{
		if (index == 0)
		{
			this.audio.PlayOneShot(this.headHitClip);
		}
	}

	// Token: 0x060006C4 RID: 1732 RVA: 0x0002BCE8 File Offset: 0x00029EE8
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_BumpGun_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_BumpGun_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
		base.RegisterServerRpc(15U, new ServerRpcDelegate(this.RpcReader___Server_ServerFire_2754081237));
		base.RegisterObserversRpc(16U, new ClientRpcDelegate(this.RpcReader___Observers_ObserversFire_2754081237));
		base.RegisterObserversRpc(17U, new ClientRpcDelegate(this.RpcReader___Observers_ShootObserversEffect_2166136261));
	}

	// Token: 0x060006C5 RID: 1733 RVA: 0x0002BD51 File Offset: 0x00029F51
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_BumpGun_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_BumpGun_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
	}

	// Token: 0x060006C6 RID: 1734 RVA: 0x0002BD6A File Offset: 0x00029F6A
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060006C7 RID: 1735 RVA: 0x0002BD78 File Offset: 0x00029F78
	private void RpcWriter___Server_ServerFire_2754081237(Vector3 position, Vector3 direction, uint tick)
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
		writer.WriteVector3(position);
		writer.WriteVector3(direction);
		writer.WriteUInt32(tick, AutoPackType.Packed);
		base.SendServerRpc(15U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060006C8 RID: 1736 RVA: 0x0002BE98 File Offset: 0x0002A098
	private void RpcLogic___ServerFire_2754081237(Vector3 position, Vector3 direction, uint tick)
	{
		float num = (float)base.TimeManager.TimePassed(tick, false);
		num = Mathf.Min(0.15f, num);
		this.ShootObserversEffect();
		if (!base.IsServer)
		{
			this.SpawnProjectile(position, direction, num);
		}
		this.ObserversFire(position, direction, tick);
	}

	// Token: 0x060006C9 RID: 1737 RVA: 0x0002BEE0 File Offset: 0x0002A0E0
	private void RpcReader___Server_ServerFire_2754081237(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		Vector3 position = PooledReader0.ReadVector3();
		Vector3 direction = PooledReader0.ReadVector3();
		uint tick = PooledReader0.ReadUInt32(AutoPackType.Packed);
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
		this.RpcLogic___ServerFire_2754081237(position, direction, tick);
	}

	// Token: 0x060006CA RID: 1738 RVA: 0x0002BF58 File Offset: 0x0002A158
	private void RpcWriter___Observers_ObserversFire_2754081237(Vector3 position, Vector3 direction, uint tick)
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
		writer.WriteVector3(position);
		writer.WriteVector3(direction);
		writer.WriteUInt32(tick, AutoPackType.Packed);
		base.SendObserversRpc(16U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060006CB RID: 1739 RVA: 0x0002C030 File Offset: 0x0002A230
	private void RpcLogic___ObserversFire_2754081237(Vector3 position, Vector3 direction, uint tick)
	{
		float num = (float)base.TimeManager.TimePassed(tick, false);
		num = Mathf.Min(0.3f, num);
		this.SpawnProjectile(position, direction, num);
	}

	// Token: 0x060006CC RID: 1740 RVA: 0x0002C064 File Offset: 0x0002A264
	private void RpcReader___Observers_ObserversFire_2754081237(PooledReader PooledReader0, Channel channel)
	{
		Vector3 position = PooledReader0.ReadVector3();
		Vector3 direction = PooledReader0.ReadVector3();
		uint tick = PooledReader0.ReadUInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___ObserversFire_2754081237(position, direction, tick);
	}

	// Token: 0x060006CD RID: 1741 RVA: 0x0002C0BC File Offset: 0x0002A2BC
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
		base.SendObserversRpc(17U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060006CE RID: 1742 RVA: 0x0002C168 File Offset: 0x0002A368
	private void RpcLogic___ShootObserversEffect_2166136261()
	{
		this.audio.PlayOneShot(this.fireClip);
		if (Settings.Instance.reduceVFX)
		{
			return;
		}
		UnityEngine.Object.Instantiate<GameObject>(this.muzzleFlash, this.muzzleFlashPoint.position, this.shootPoint.rotation).GetComponent<ParticleSystem>().Play();
	}

	// Token: 0x060006CF RID: 1743 RVA: 0x0002C1C0 File Offset: 0x0002A3C0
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

	// Token: 0x060006D0 RID: 1744 RVA: 0x0002C1EA File Offset: 0x0002A3EA
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		base.Awake();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060006D1 RID: 1745 RVA: 0x000023BA File Offset: 0x000005BA
	public override void Awake___UserLogic()
	{
	}

	// Token: 0x04000639 RID: 1593
	[Header("Weapon Specials")]
	[SerializeField]
	private float launchForce = 12f;

	// Token: 0x0400063A RID: 1594
	[SerializeField]
	private float playerKnockback = 2f;

	// Token: 0x0400063B RID: 1595
	[SerializeField]
	private BumpBullet _projectile;

	// Token: 0x0400063C RID: 1596
	private const float MAX_PASSED_TIME = 0.3f;

	// Token: 0x0400063D RID: 1597
	private float fireTimer;

	// Token: 0x0400063E RID: 1598
	private bool dll;

	// Token: 0x0400063F RID: 1599
	private bool dll;
}
