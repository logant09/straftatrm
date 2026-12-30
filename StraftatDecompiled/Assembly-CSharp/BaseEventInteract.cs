using System;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x02000051 RID: 81
public abstract class BaseEventInteract : InteractEnvironment
{
	// Token: 0x060003A2 RID: 930 RVA: 0x0001BD4F File Offset: 0x00019F4F
	protected virtual void OnEnable()
	{
		PauseManager.OnRoundStarted += this.RoundStart;
	}

	// Token: 0x060003A3 RID: 931 RVA: 0x0001BD62 File Offset: 0x00019F62
	protected virtual void OnDisable()
	{
		PauseManager.OnRoundStarted -= this.RoundStart;
	}

	// Token: 0x060003A4 RID: 932 RVA: 0x0001BD75 File Offset: 0x00019F75
	private void RoundStart()
	{
		this.IsReady = true;
	}

	// Token: 0x060003A5 RID: 933 RVA: 0x0001BD7E File Offset: 0x00019F7E
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060003A6 RID: 934 RVA: 0x0001BD92 File Offset: 0x00019F92
	public override void OnInteract(Transform player)
	{
		if (!this.IsReady)
		{
			return;
		}
		this.OnInteractServerRpc();
	}

	// Token: 0x060003A7 RID: 935 RVA: 0x0001BDA3 File Offset: 0x00019FA3
	[ServerRpc(RequireOwnership = false)]
	private void OnInteractServerRpc()
	{
		this.RpcWriter___Server_OnInteractServerRpc_2166136261();
	}

	// Token: 0x060003A8 RID: 936
	protected abstract void OnInteractObserverRpc();

	// Token: 0x060003A9 RID: 937 RVA: 0x0001BDAC File Offset: 0x00019FAC
	public override void OnFocus()
	{
		if (!this.IsReady)
		{
			return;
		}
		PauseManager.Instance.interactPopup.gameObject.SetActive(true);
		PauseManager.Instance.interactPopup.text = this.popupText + " [" + PauseManager.Instance.InteractPromptLetter.ToLower() + "]";
		this.OnFocusServerRpc();
	}

	// Token: 0x060003AA RID: 938 RVA: 0x0001BE10 File Offset: 0x0001A010
	[ServerRpc(RequireOwnership = false)]
	private void OnFocusServerRpc()
	{
		this.RpcWriter___Server_OnFocusServerRpc_2166136261();
	}

	// Token: 0x060003AB RID: 939 RVA: 0x0001BE18 File Offset: 0x0001A018
	[ObserversRpc]
	private void OnFocusObserverRpc()
	{
		this.RpcWriter___Observers_OnFocusObserverRpc_2166136261();
	}

	// Token: 0x060003AC RID: 940 RVA: 0x0001BE20 File Offset: 0x0001A020
	public override void OnLoseFocus()
	{
		if (!this.IsReady)
		{
			return;
		}
		this.OnLoseFocusServerRpc();
	}

	// Token: 0x060003AD RID: 941 RVA: 0x0001BE31 File Offset: 0x0001A031
	[ServerRpc(RequireOwnership = false)]
	private void OnLoseFocusServerRpc()
	{
		this.RpcWriter___Server_OnLoseFocusServerRpc_2166136261();
	}

	// Token: 0x060003AE RID: 942 RVA: 0x0001BE39 File Offset: 0x0001A039
	[ObserversRpc]
	private void OnLoseFocusObserverRpc()
	{
		this.RpcWriter___Observers_OnLoseFocusObserverRpc_2166136261();
	}

	// Token: 0x060003B0 RID: 944 RVA: 0x0001BE4C File Offset: 0x0001A04C
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_BaseEventInteract_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_BaseEventInteract_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_OnInteractServerRpc_2166136261));
		base.RegisterServerRpc(1U, new ServerRpcDelegate(this.RpcReader___Server_OnFocusServerRpc_2166136261));
		base.RegisterObserversRpc(2U, new ClientRpcDelegate(this.RpcReader___Observers_OnFocusObserverRpc_2166136261));
		base.RegisterServerRpc(3U, new ServerRpcDelegate(this.RpcReader___Server_OnLoseFocusServerRpc_2166136261));
		base.RegisterObserversRpc(4U, new ClientRpcDelegate(this.RpcReader___Observers_OnLoseFocusObserverRpc_2166136261));
	}

	// Token: 0x060003B1 RID: 945 RVA: 0x0001BEE3 File Offset: 0x0001A0E3
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_BaseEventInteract_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_BaseEventInteract_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
	}

	// Token: 0x060003B2 RID: 946 RVA: 0x0001BEFC File Offset: 0x0001A0FC
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060003B3 RID: 947 RVA: 0x0001BF0C File Offset: 0x0001A10C
	private void RpcWriter___Server_OnInteractServerRpc_2166136261()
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

	// Token: 0x060003B4 RID: 948 RVA: 0x0001BFA6 File Offset: 0x0001A1A6
	private void RpcLogic___OnInteractServerRpc_2166136261()
	{
		this.OnInteractObserverRpc();
	}

	// Token: 0x060003B5 RID: 949 RVA: 0x0001BFB0 File Offset: 0x0001A1B0
	private void RpcReader___Server_OnInteractServerRpc_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___OnInteractServerRpc_2166136261();
	}

	// Token: 0x060003B6 RID: 950 RVA: 0x0001BFD0 File Offset: 0x0001A1D0
	private void RpcWriter___Server_OnFocusServerRpc_2166136261()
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

	// Token: 0x060003B7 RID: 951 RVA: 0x0001C06A File Offset: 0x0001A26A
	private void RpcLogic___OnFocusServerRpc_2166136261()
	{
		UnityEvent unityEvent = this.onFocusServerEvent;
		if (unityEvent != null)
		{
			unityEvent.Invoke();
		}
		this.OnFocusObserverRpc();
	}

	// Token: 0x060003B8 RID: 952 RVA: 0x0001C084 File Offset: 0x0001A284
	private void RpcReader___Server_OnFocusServerRpc_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___OnFocusServerRpc_2166136261();
	}

	// Token: 0x060003B9 RID: 953 RVA: 0x0001C0A4 File Offset: 0x0001A2A4
	private void RpcWriter___Observers_OnFocusObserverRpc_2166136261()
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

	// Token: 0x060003BA RID: 954 RVA: 0x0001C14D File Offset: 0x0001A34D
	private void RpcLogic___OnFocusObserverRpc_2166136261()
	{
		UnityEvent unityEvent = this.onFocusEvent;
		if (unityEvent == null)
		{
			return;
		}
		unityEvent.Invoke();
	}

	// Token: 0x060003BB RID: 955 RVA: 0x0001C160 File Offset: 0x0001A360
	private void RpcReader___Observers_OnFocusObserverRpc_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___OnFocusObserverRpc_2166136261();
	}

	// Token: 0x060003BC RID: 956 RVA: 0x0001C180 File Offset: 0x0001A380
	private void RpcWriter___Server_OnLoseFocusServerRpc_2166136261()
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
		base.SendServerRpc(3U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060003BD RID: 957 RVA: 0x0001C21A File Offset: 0x0001A41A
	private void RpcLogic___OnLoseFocusServerRpc_2166136261()
	{
		UnityEvent unityEvent = this.onLoseFocusServerEvent;
		if (unityEvent != null)
		{
			unityEvent.Invoke();
		}
		this.OnLoseFocusObserverRpc();
	}

	// Token: 0x060003BE RID: 958 RVA: 0x0001C234 File Offset: 0x0001A434
	private void RpcReader___Server_OnLoseFocusServerRpc_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___OnLoseFocusServerRpc_2166136261();
	}

	// Token: 0x060003BF RID: 959 RVA: 0x0001C254 File Offset: 0x0001A454
	private void RpcWriter___Observers_OnLoseFocusObserverRpc_2166136261()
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
		base.SendObserversRpc(4U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x060003C0 RID: 960 RVA: 0x0001C2FD File Offset: 0x0001A4FD
	private void RpcLogic___OnLoseFocusObserverRpc_2166136261()
	{
		UnityEvent unityEvent = this.onLoseFocusEvent;
		if (unityEvent == null)
		{
			return;
		}
		unityEvent.Invoke();
	}

	// Token: 0x060003C1 RID: 961 RVA: 0x0001C310 File Offset: 0x0001A510
	private void RpcReader___Observers_OnLoseFocusObserverRpc_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___OnLoseFocusObserverRpc_2166136261();
	}

	// Token: 0x060003C2 RID: 962 RVA: 0x0001C330 File Offset: 0x0001A530
	public override void Awake___UserLogic()
	{
		base.Awake();
	}

	// Token: 0x040003FB RID: 1019
	private bool IsReady;

	// Token: 0x040003FC RID: 1020
	[Header("These events trigger when the player focuses on this object.")]
	[SerializeField]
	private UnityEvent onFocusEvent;

	// Token: 0x040003FD RID: 1021
	[SerializeField]
	private UnityEvent onFocusServerEvent;

	// Token: 0x040003FE RID: 1022
	[Header("These events trigger when the player loses focus on this object.")]
	[SerializeField]
	private UnityEvent onLoseFocusEvent;

	// Token: 0x040003FF RID: 1023
	[SerializeField]
	private UnityEvent onLoseFocusServerEvent;

	// Token: 0x04000400 RID: 1024
	private bool dll;

	// Token: 0x04000401 RID: 1025
	private bool dll;
}
