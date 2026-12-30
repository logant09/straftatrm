using System;
using FishNet;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x02000087 RID: 135
public class ToggleEventInteract : BaseEventInteract
{
	// Token: 0x06000585 RID: 1413 RVA: 0x00023CA0 File Offset: 0x00021EA0
	[ObserversRpc]
	protected override void OnInteractObserverRpc()
	{
		this.RpcWriter___Observers_OnInteractObserverRpc_2166136261();
	}

	// Token: 0x06000587 RID: 1415 RVA: 0x00023CB3 File Offset: 0x00021EB3
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_ToggleEventInteract_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_ToggleEventInteract_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
		base.RegisterObserversRpc(5U, new ClientRpcDelegate(this.RpcReader___Observers_OnInteractObserverRpc_2166136261));
	}

	// Token: 0x06000588 RID: 1416 RVA: 0x00023CE3 File Offset: 0x00021EE3
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_ToggleEventInteract_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_ToggleEventInteract_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
	}

	// Token: 0x06000589 RID: 1417 RVA: 0x00023CFC File Offset: 0x00021EFC
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600058A RID: 1418 RVA: 0x00023D0C File Offset: 0x00021F0C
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

	// Token: 0x0600058B RID: 1419 RVA: 0x00023DB8 File Offset: 0x00021FB8
	protected virtual void RpcLogic___OnInteractObserverRpc_2166136261()
	{
		this.IsToggled = !this.IsToggled;
		if (this.IsToggled)
		{
			if (base.IsServer)
			{
				UnityEvent unityEvent = this.onEnableServerEvent;
				if (unityEvent != null)
				{
					unityEvent.Invoke();
				}
			}
			UnityEvent unityEvent2 = this.onEnableEvent;
			if (unityEvent2 == null)
			{
				return;
			}
			unityEvent2.Invoke();
			return;
		}
		else
		{
			if (base.IsServer)
			{
				UnityEvent unityEvent3 = this.onDisableServerEvent;
				if (unityEvent3 != null)
				{
					unityEvent3.Invoke();
				}
			}
			UnityEvent unityEvent4 = this.onDisableEvent;
			if (unityEvent4 == null)
			{
				return;
			}
			unityEvent4.Invoke();
			return;
		}
	}

	// Token: 0x0600058C RID: 1420 RVA: 0x00023E30 File Offset: 0x00022030
	private void RpcReader___Observers_OnInteractObserverRpc_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___OnInteractObserverRpc_2166136261();
	}

	// Token: 0x0600058D RID: 1421 RVA: 0x00023E50 File Offset: 0x00022050
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		base.Awake();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600058E RID: 1422 RVA: 0x000023BA File Offset: 0x000005BA
	public override void Awake___UserLogic()
	{
	}

	// Token: 0x0400054E RID: 1358
	private bool IsToggled;

	// Token: 0x0400054F RID: 1359
	[Header("These events trigger when the player toggles this object on.")]
	[SerializeField]
	private UnityEvent onEnableEvent;

	// Token: 0x04000550 RID: 1360
	[SerializeField]
	private UnityEvent onEnableServerEvent;

	// Token: 0x04000551 RID: 1361
	[Header("These events trigger when the player toggles this object off.")]
	[SerializeField]
	private UnityEvent onDisableEvent;

	// Token: 0x04000552 RID: 1362
	[SerializeField]
	private UnityEvent onDisableServerEvent;

	// Token: 0x04000553 RID: 1363
	private bool dll;

	// Token: 0x04000554 RID: 1364
	private bool dll;
}
