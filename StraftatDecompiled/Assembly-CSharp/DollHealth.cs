using System;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x0200005A RID: 90
public class DollHealth : NetworkBehaviour
{
	// Token: 0x060003EF RID: 1007 RVA: 0x0001CC80 File Offset: 0x0001AE80
	private void Start()
	{
		this.maxHealth = this.health;
	}

	// Token: 0x060003F0 RID: 1008 RVA: 0x0001CC8E File Offset: 0x0001AE8E
	private void OnEnable()
	{
		this.menu.Enable();
		this.menu.performed += this.Menu;
	}

	// Token: 0x060003F1 RID: 1009 RVA: 0x0001CCB2 File Offset: 0x0001AEB2
	private void OnDisable()
	{
		this.menu.Disable();
		this.menu.performed -= this.Menu;
	}

	// Token: 0x060003F2 RID: 1010 RVA: 0x0001CCD6 File Offset: 0x0001AED6
	private void Update()
	{
		if (this.health < 0f)
		{
			this.DollDeath();
		}
	}

	// Token: 0x060003F3 RID: 1011 RVA: 0x0001CCEB File Offset: 0x0001AEEB
	private void Menu(InputAction.CallbackContext ctx)
	{
		this.health = this.maxHealth;
		this.DollRevive();
	}

	// Token: 0x060003F4 RID: 1012 RVA: 0x0001CCFF File Offset: 0x0001AEFF
	[ServerRpc(RequireOwnership = false)]
	private void ServerDollDeath()
	{
		this.RpcWriter___Server_ServerDollDeath_2166136261();
	}

	// Token: 0x060003F5 RID: 1013 RVA: 0x0001CD07 File Offset: 0x0001AF07
	[ServerRpc(RequireOwnership = false)]
	private void ServerDollRevive()
	{
		this.RpcWriter___Server_ServerDollRevive_2166136261();
	}

	// Token: 0x060003F6 RID: 1014 RVA: 0x0001CD0F File Offset: 0x0001AF0F
	[ObserversRpc]
	private void DollDeath()
	{
		this.RpcWriter___Observers_DollDeath_2166136261();
	}

	// Token: 0x060003F7 RID: 1015 RVA: 0x0001CD17 File Offset: 0x0001AF17
	[ObserversRpc]
	private void DollRevive()
	{
		this.RpcWriter___Observers_DollRevive_2166136261();
	}

	// Token: 0x060003F9 RID: 1017 RVA: 0x0001CD34 File Offset: 0x0001AF34
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_DollHealth_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_DollHealth_Assembly-CSharp.dll = true;
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_ServerDollDeath_2166136261));
		base.RegisterServerRpc(1U, new ServerRpcDelegate(this.RpcReader___Server_ServerDollRevive_2166136261));
		base.RegisterObserversRpc(2U, new ClientRpcDelegate(this.RpcReader___Observers_DollDeath_2166136261));
		base.RegisterObserversRpc(3U, new ClientRpcDelegate(this.RpcReader___Observers_DollRevive_2166136261));
	}

	// Token: 0x060003FA RID: 1018 RVA: 0x0001CDAE File Offset: 0x0001AFAE
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_DollHealth_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_DollHealth_Assembly-CSharp.dll = true;
	}

	// Token: 0x060003FB RID: 1019 RVA: 0x0001CDC1 File Offset: 0x0001AFC1
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060003FC RID: 1020 RVA: 0x0001CDD0 File Offset: 0x0001AFD0
	private void RpcWriter___Server_ServerDollDeath_2166136261()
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

	// Token: 0x060003FD RID: 1021 RVA: 0x0001CE6A File Offset: 0x0001B06A
	private void RpcLogic___ServerDollDeath_2166136261()
	{
		this.DollDeath();
	}

	// Token: 0x060003FE RID: 1022 RVA: 0x0001CE74 File Offset: 0x0001B074
	private void RpcReader___Server_ServerDollDeath_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___ServerDollDeath_2166136261();
	}

	// Token: 0x060003FF RID: 1023 RVA: 0x0001CE94 File Offset: 0x0001B094
	private void RpcWriter___Server_ServerDollRevive_2166136261()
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
		base.SendServerRpc(1U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000400 RID: 1024 RVA: 0x0001CF2E File Offset: 0x0001B12E
	private void RpcLogic___ServerDollRevive_2166136261()
	{
		this.DollRevive();
	}

	// Token: 0x06000401 RID: 1025 RVA: 0x0001CF38 File Offset: 0x0001B138
	private void RpcReader___Server_ServerDollRevive_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___ServerDollRevive_2166136261();
	}

	// Token: 0x06000402 RID: 1026 RVA: 0x0001CF58 File Offset: 0x0001B158
	private void RpcWriter___Observers_DollDeath_2166136261()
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

	// Token: 0x06000403 RID: 1027 RVA: 0x0001D001 File Offset: 0x0001B201
	private void RpcLogic___DollDeath_2166136261()
	{
		base.GetComponent<MeshRenderer>().enabled = false;
		base.GetComponent<Collider>().enabled = false;
	}

	// Token: 0x06000404 RID: 1028 RVA: 0x0001D01C File Offset: 0x0001B21C
	private void RpcReader___Observers_DollDeath_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___DollDeath_2166136261();
	}

	// Token: 0x06000405 RID: 1029 RVA: 0x0001D03C File Offset: 0x0001B23C
	private void RpcWriter___Observers_DollRevive_2166136261()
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
		base.SendObserversRpc(3U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000406 RID: 1030 RVA: 0x0001D0E5 File Offset: 0x0001B2E5
	private void RpcLogic___DollRevive_2166136261()
	{
		base.GetComponent<MeshRenderer>().enabled = true;
		base.GetComponent<Collider>().enabled = true;
	}

	// Token: 0x06000407 RID: 1031 RVA: 0x0001D100 File Offset: 0x0001B300
	private void RpcReader___Observers_DollRevive_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___DollRevive_2166136261();
	}

	// Token: 0x06000408 RID: 1032 RVA: 0x0001CDC1 File Offset: 0x0001AFC1
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000409 RID: 1033 RVA: 0x000023BA File Offset: 0x000005BA
	public virtual void Awake___UserLogic()
	{
	}

	// Token: 0x0400043B RID: 1083
	public float health = 4f;

	// Token: 0x0400043C RID: 1084
	private float maxHealth;

	// Token: 0x0400043D RID: 1085
	[SerializeField]
	private InputAction menu;

	// Token: 0x0400043E RID: 1086
	private bool dll;

	// Token: 0x0400043F RID: 1087
	private bool dll;
}
