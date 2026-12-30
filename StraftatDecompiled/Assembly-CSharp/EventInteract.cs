using System;
using FishNet;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x0200005D RID: 93
public class EventInteract : BaseEventInteract
{
	// Token: 0x06000427 RID: 1063 RVA: 0x0001D9AC File Offset: 0x0001BBAC
	[ObserversRpc]
	protected override void OnInteractObserverRpc()
	{
		this.RpcWriter___Observers_OnInteractObserverRpc_2166136261();
	}

	// Token: 0x06000429 RID: 1065 RVA: 0x0001D9BC File Offset: 0x0001BBBC
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_EventInteract_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_EventInteract_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
		base.RegisterObserversRpc(5U, new ClientRpcDelegate(this.RpcReader___Observers_OnInteractObserverRpc_2166136261));
	}

	// Token: 0x0600042A RID: 1066 RVA: 0x0001D9EC File Offset: 0x0001BBEC
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_EventInteract_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_EventInteract_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
	}

	// Token: 0x0600042B RID: 1067 RVA: 0x0001DA05 File Offset: 0x0001BC05
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600042C RID: 1068 RVA: 0x0001DA14 File Offset: 0x0001BC14
	private void RpcWriter___Observers_OnInteractObserverRpc_2166136261()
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

	// Token: 0x0600042D RID: 1069 RVA: 0x0001DABD File Offset: 0x0001BCBD
	protected virtual void RpcLogic___OnInteractObserverRpc_2166136261()
	{
		if (base.IsServer)
		{
			UnityEvent unityEvent = this.onInteractServerEvent;
			if (unityEvent != null)
			{
				unityEvent.Invoke();
			}
		}
		UnityEvent unityEvent2 = this.onInteractEvent;
		if (unityEvent2 == null)
		{
			return;
		}
		unityEvent2.Invoke();
	}

	// Token: 0x0600042E RID: 1070 RVA: 0x0001DAE8 File Offset: 0x0001BCE8
	private void RpcReader___Observers_OnInteractObserverRpc_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___OnInteractObserverRpc_2166136261();
	}

	// Token: 0x0600042F RID: 1071 RVA: 0x0001DB08 File Offset: 0x0001BD08
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		base.Awake();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000430 RID: 1072 RVA: 0x000023BA File Offset: 0x000005BA
	public override void Awake___UserLogic()
	{
	}

	// Token: 0x0400045B RID: 1115
	[Header("These events trigger when the player interacts with this object.")]
	[SerializeField]
	private UnityEvent onInteractEvent;

	// Token: 0x0400045C RID: 1116
	[SerializeField]
	private UnityEvent onInteractServerEvent;

	// Token: 0x0400045D RID: 1117
	private bool dll;

	// Token: 0x0400045E RID: 1118
	private bool dll;
}
