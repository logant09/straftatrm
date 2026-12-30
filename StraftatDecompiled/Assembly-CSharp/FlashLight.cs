using System;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using UnityEngine;

// Token: 0x020000A6 RID: 166
public class FlashLight : Weapon
{
	// Token: 0x0600079E RID: 1950 RVA: 0x00031E58 File Offset: 0x00030058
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
			if ((this.invertFire ? this.fire2 : this.fire1).ReadValue<float>() > 0.1f && this.inRightHand && (this.reloadWeapon || base.SyncAccessor_currentAmmo > 0))
			{
				this.Fire();
			}
			if ((this.invertFire ? this.fire1 : this.fire2).ReadValue<float>() > 0.1f && this.inLeftHand && (this.reloadWeapon || base.SyncAccessor_currentAmmo > 0))
			{
				this.Fire();
			}
			if ((this.invertFire ? this.fire2 : this.fire1).ReadValue<float>() > 0.1f && this.inRightHand && this.akAnim && base.SyncAccessor_currentAmmo > 0)
			{
				this.camAnimScript.rotateBack = false;
			}
			else if ((this.invertFire ? this.fire1 : this.fire2).ReadValue<float>() > 0.1f && this.inLeftHand && this.akAnim && base.SyncAccessor_currentAmmo > 0)
			{
				this.camAnimScript.rotateBack = false;
			}
			else
			{
				this.camAnimScript.rotateBack = true;
			}
			if (!this.reloadWeapon && base.SyncAccessor_currentAmmo <= 0)
			{
				if ((this.invertFire ? this.fire2 : this.fire1).ReadValue<float>() < 0.1f && this.inRightHand)
				{
					this.isClicked = true;
				}
				if ((this.invertFire ? this.fire1 : this.fire2).ReadValue<float>() < 0.1f && this.inLeftHand)
				{
					this.isClicked = true;
				}
			}
		}
		else
		{
			if ((this.invertFire ? this.fire2 : this.fire1).ReadValue<float>() < 0.1f && this.inRightHand)
			{
				this.isClicked = true;
			}
			if ((this.invertFire ? this.fire1 : this.fire2).ReadValue<float>() < 0.1f && this.inLeftHand)
			{
				this.isClicked = true;
			}
			this.camAnimScript.rotateBack = true;
		}
		if (this.isClicked)
		{
			if ((this.invertFire ? this.fire2 : this.fire1).ReadValue<float>() > 0.1f && this.inRightHand)
			{
				this.Fire();
				this.isClicked = false;
			}
			if ((this.invertFire ? this.fire1 : this.fire2).ReadValue<float>() > 0.1f && this.inLeftHand)
			{
				this.Fire();
				this.isClicked = false;
			}
		}
		if (this.shot && this.timeBetweenFire < 0.2f && this.onePressShoot)
		{
			this.Fire();
		}
	}

	// Token: 0x0600079F RID: 1951 RVA: 0x00032150 File Offset: 0x00030350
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
			this.shot = true;
			return;
		}
		this.shot = false;
		this.fireTimer = this.timeBetweenFire;
		if (!this.reloadWeapon && base.SyncAccessor_currentAmmo <= 0)
		{
			this.audio.PlayOneShot(this.nobulletClip);
			this.noAmmoClicks++;
		}
		if (!this.reloadWeapon && base.SyncAccessor_currentAmmo <= 0)
		{
			return;
		}
		if (this.reloadWeapon && this.isReloading)
		{
			return;
		}
		this.Power();
	}

	// Token: 0x060007A0 RID: 1952 RVA: 0x00032206 File Offset: 0x00030406
	[ServerRpc(RunLocally = true)]
	private void Power()
	{
		this.RpcWriter___Server_Power_2166136261();
		this.RpcLogic___Power_2166136261();
	}

	// Token: 0x060007A1 RID: 1953 RVA: 0x00032214 File Offset: 0x00030414
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void PowerObservers()
	{
		this.RpcWriter___Observers_PowerObservers_2166136261();
		this.RpcLogic___PowerObservers_2166136261();
	}

	// Token: 0x060007A3 RID: 1955 RVA: 0x0003222C File Offset: 0x0003042C
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_FlashLight_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_FlashLight_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
		base.RegisterServerRpc(15U, new ServerRpcDelegate(this.RpcReader___Server_Power_2166136261));
		base.RegisterObserversRpc(16U, new ClientRpcDelegate(this.RpcReader___Observers_PowerObservers_2166136261));
	}

	// Token: 0x060007A4 RID: 1956 RVA: 0x0003227E File Offset: 0x0003047E
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_FlashLight_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_FlashLight_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
	}

	// Token: 0x060007A5 RID: 1957 RVA: 0x00032297 File Offset: 0x00030497
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060007A6 RID: 1958 RVA: 0x000322A8 File Offset: 0x000304A8
	private void RpcWriter___Server_Power_2166136261()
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
		base.SendServerRpc(15U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060007A7 RID: 1959 RVA: 0x0003239C File Offset: 0x0003059C
	private void RpcLogic___Power_2166136261()
	{
		this.PowerObservers();
	}

	// Token: 0x060007A8 RID: 1960 RVA: 0x000323A4 File Offset: 0x000305A4
	private void RpcReader___Server_Power_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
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
		this.RpcLogic___Power_2166136261();
	}

	// Token: 0x060007A9 RID: 1961 RVA: 0x000323E4 File Offset: 0x000305E4
	private void RpcWriter___Observers_PowerObservers_2166136261()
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
		base.SendObserversRpc(16U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060007AA RID: 1962 RVA: 0x0003248D File Offset: 0x0003068D
	private void RpcLogic___PowerObservers_2166136261()
	{
		this.audio.PlayOneShot(this.fireClip);
		this.light.SetActive(!this.light.activeSelf);
	}

	// Token: 0x060007AB RID: 1963 RVA: 0x000324BC File Offset: 0x000306BC
	private void RpcReader___Observers_PowerObservers_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___PowerObservers_2166136261();
	}

	// Token: 0x060007AC RID: 1964 RVA: 0x000324E6 File Offset: 0x000306E6
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		base.Awake();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060007AD RID: 1965 RVA: 0x000023BA File Offset: 0x000005BA
	public override void Awake___UserLogic()
	{
	}

	// Token: 0x040006A4 RID: 1700
	[SerializeField]
	private float reloadTime;

	// Token: 0x040006A5 RID: 1701
	[SerializeField]
	private AudioClip reloadClip;

	// Token: 0x040006A6 RID: 1702
	private float fireTimer;

	// Token: 0x040006A7 RID: 1703
	private bool touched;

	// Token: 0x040006A8 RID: 1704
	private Vector3 spread;

	// Token: 0x040006A9 RID: 1705
	[SerializeField]
	private GameObject light;

	// Token: 0x040006AA RID: 1706
	private bool isOn;

	// Token: 0x040006AB RID: 1707
	private bool dll;

	// Token: 0x040006AC RID: 1708
	private bool dll;
}
