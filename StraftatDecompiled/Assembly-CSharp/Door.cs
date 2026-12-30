using System;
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
using UnityEngine;

// Token: 0x0200005B RID: 91
public class Door : InteractEnvironment
{
	// Token: 0x0600040A RID: 1034 RVA: 0x0001D120 File Offset: 0x0001B320
	private void Start()
	{
		if (base.GetComponent<AudioSource>() != null)
		{
			this.audio = base.GetComponent<AudioSource>();
		}
		if (this.audio != null)
		{
			this.audio.maxDistance = 34f;
			this.audio.spatialBlend = 1f;
		}
	}

	// Token: 0x0600040B RID: 1035 RVA: 0x0001D178 File Offset: 0x0001B378
	public override void OnFocus()
	{
		PauseManager.Instance.interactPopup.gameObject.SetActive(true);
		PauseManager.Instance.interactPopup.text = (this.SyncAccessor_isOpen ? this.closeDoor.ToLower() : this.popupText.ToLower()) + " [" + PauseManager.Instance.InteractPromptLetter.ToLower() + "]";
	}

	// Token: 0x0600040C RID: 1036 RVA: 0x0001D1E7 File Offset: 0x0001B3E7
	public override void OnInteract(Transform player)
	{
		if (this.timerdoor > 0f)
		{
			return;
		}
		this.CmdInteract(player);
	}

	// Token: 0x0600040D RID: 1037 RVA: 0x000023BA File Offset: 0x000005BA
	public override void OnLoseFocus()
	{
	}

	// Token: 0x0600040E RID: 1038 RVA: 0x0001D1FE File Offset: 0x0001B3FE
	[ServerRpc(RunLocally = true, RequireOwnership = false)]
	private void CmdInteract(Transform player)
	{
		this.RpcWriter___Server_CmdInteract_3068987916(player);
		this.RpcLogic___CmdInteract_3068987916(player);
	}

	// Token: 0x0600040F RID: 1039 RVA: 0x0001D214 File Offset: 0x0001B414
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void TriggerDoor()
	{
		this.RpcWriter___Observers_TriggerDoor_2166136261();
		this.RpcLogic___TriggerDoor_2166136261();
	}

	// Token: 0x06000410 RID: 1040 RVA: 0x0001D224 File Offset: 0x0001B424
	private void Update()
	{
		if (this.audio != null && this.source != null && this.audio.volume != this.source.volume)
		{
			this.audio.volume = this.source.volume;
		}
		this.timerdoor -= Time.deltaTime;
		if (this.trigger)
		{
			this.trigger = false;
			this.tween.Kill(false);
			Vector3 lhs = base.transform.TransformDirection(Vector3.forward);
			Vector3 rhs = this.SyncAccessor_localplayer.position - base.transform.position;
			float num = Vector3.Dot(lhs, rhs);
			if (this.SyncAccessor_isOpen)
			{
				this.tween = base.transform.DOLocalRotate(new Vector3(0f, (num > 0f) ? this.maxRotation : (-this.maxRotation), 0f), this.doorOpeningTime, RotateMode.Fast).SetAutoKill(true);
				if (this.timerdoor < 0f)
				{
					if (this.audio != null)
					{
						this.audio.PlayOneShot(this.openClip);
					}
					this.firstSfx = false;
					this.timerdoor = 0.1f;
					return;
				}
			}
			else
			{
				this.tween = base.transform.DOLocalRotate(new Vector3(0f, 0f, 0f), this.doorOpeningTime, RotateMode.Fast).SetAutoKill(true);
				if (this.timerdoor < 0f)
				{
					if (this.audio != null)
					{
						this.audio.PlayOneShot(this.openClip);
					}
					this.firstSfx = false;
					this.timerdoor = 0.1f;
				}
			}
		}
	}

	// Token: 0x06000411 RID: 1041 RVA: 0x0001D3DF File Offset: 0x0001B5DF
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000413 RID: 1043 RVA: 0x0001D42C File Offset: 0x0001B62C
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_Door_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_Door_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
		this.syncVar___localplayer = new SyncVar<Transform>(this, 2U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.localplayer);
		this.syncVar___previousIsOpen = new SyncVar<bool>(this, 1U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.previousIsOpen);
		this.syncVar___isOpen = new SyncVar<bool>(this, 0U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.isOpen);
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_CmdInteract_3068987916));
		base.RegisterObserversRpc(1U, new ClientRpcDelegate(this.RpcReader___Observers_TriggerDoor_2166136261));
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___Door));
	}

	// Token: 0x06000414 RID: 1044 RVA: 0x0001D511 File Offset: 0x0001B711
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_Door_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_Door_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
		this.syncVar___localplayer.SetRegistered();
		this.syncVar___previousIsOpen.SetRegistered();
		this.syncVar___isOpen.SetRegistered();
	}

	// Token: 0x06000415 RID: 1045 RVA: 0x0001D54B File Offset: 0x0001B74B
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000416 RID: 1046 RVA: 0x0001D55C File Offset: 0x0001B75C
	private void RpcWriter___Server_CmdInteract_3068987916(Transform player)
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
		writer.WriteTransform(player);
		base.SendServerRpc(0U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000417 RID: 1047 RVA: 0x0001D603 File Offset: 0x0001B803
	private void RpcLogic___CmdInteract_3068987916(Transform player)
	{
		this.TriggerDoor();
		this.sync___set_value_previousIsOpen(this.SyncAccessor_isOpen, true);
		this.sync___set_value_isOpen(!this.SyncAccessor_isOpen, true);
		this.sync___set_value_localplayer(player, true);
	}

	// Token: 0x06000418 RID: 1048 RVA: 0x0001D630 File Offset: 0x0001B830
	private void RpcReader___Server_CmdInteract_3068987916(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		Transform player = PooledReader0.ReadTransform();
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___CmdInteract_3068987916(player);
	}

	// Token: 0x06000419 RID: 1049 RVA: 0x0001D670 File Offset: 0x0001B870
	private void RpcWriter___Observers_TriggerDoor_2166136261()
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
		base.SendObserversRpc(1U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x0600041A RID: 1050 RVA: 0x0001D719 File Offset: 0x0001B919
	private void RpcLogic___TriggerDoor_2166136261()
	{
		if (this.timerdoor > 0f)
		{
			return;
		}
		this.trigger = true;
	}

	// Token: 0x0600041B RID: 1051 RVA: 0x0001D730 File Offset: 0x0001B930
	private void RpcReader___Observers_TriggerDoor_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___TriggerDoor_2166136261();
	}

	// Token: 0x17000065 RID: 101
	// (get) Token: 0x0600041C RID: 1052 RVA: 0x0001D75A File Offset: 0x0001B95A
	// (set) Token: 0x0600041D RID: 1053 RVA: 0x0001D762 File Offset: 0x0001B962
	public bool SyncAccessor_isOpen
	{
		get
		{
			return this.isOpen;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.isOpen = value;
			}
			this.syncVar___isOpen.SetValue(value, value);
		}
	}

	// Token: 0x0600041E RID: 1054 RVA: 0x0001D798 File Offset: 0x0001B998
	public virtual bool ReadSyncVar___Door(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 == 2U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_localplayer(this.syncVar___localplayer.GetValue(true), true);
				return true;
			}
			Transform value = PooledReader0.ReadTransform();
			this.sync___set_value_localplayer(value, Boolean2);
			return true;
		}
		else if (UInt321 == 1U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_previousIsOpen(this.syncVar___previousIsOpen.GetValue(true), true);
				return true;
			}
			bool value2 = PooledReader0.ReadBoolean();
			this.sync___set_value_previousIsOpen(value2, Boolean2);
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
				this.sync___set_value_isOpen(this.syncVar___isOpen.GetValue(true), true);
				return true;
			}
			bool value3 = PooledReader0.ReadBoolean();
			this.sync___set_value_isOpen(value3, Boolean2);
			return true;
		}
	}

	// Token: 0x17000066 RID: 102
	// (get) Token: 0x0600041F RID: 1055 RVA: 0x0001D872 File Offset: 0x0001BA72
	// (set) Token: 0x06000420 RID: 1056 RVA: 0x0001D87A File Offset: 0x0001BA7A
	public bool SyncAccessor_previousIsOpen
	{
		get
		{
			return this.previousIsOpen;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.previousIsOpen = value;
			}
			this.syncVar___previousIsOpen.SetValue(value, value);
		}
	}

	// Token: 0x17000067 RID: 103
	// (get) Token: 0x06000421 RID: 1057 RVA: 0x0001D8AF File Offset: 0x0001BAAF
	// (set) Token: 0x06000422 RID: 1058 RVA: 0x0001D8B7 File Offset: 0x0001BAB7
	public Transform SyncAccessor_localplayer
	{
		get
		{
			return this.localplayer;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.localplayer = value;
			}
			this.syncVar___localplayer.SetValue(value, value);
		}
	}

	// Token: 0x06000423 RID: 1059 RVA: 0x0001D8EC File Offset: 0x0001BAEC
	public override void Awake___UserLogic()
	{
		if (SoundManager.Instance._effectsSource != null)
		{
			this.source = SoundManager.Instance._effectsSource;
		}
	}

	// Token: 0x04000440 RID: 1088
	[SyncVar]
	public bool isOpen;

	// Token: 0x04000441 RID: 1089
	[SyncVar]
	public bool previousIsOpen = true;

	// Token: 0x04000442 RID: 1090
	private bool trigger;

	// Token: 0x04000443 RID: 1091
	private bool firstSfx = true;

	// Token: 0x04000444 RID: 1092
	[SerializeField]
	private AudioClip openClip;

	// Token: 0x04000445 RID: 1093
	[SerializeField]
	private AudioClip closeClip;

	// Token: 0x04000446 RID: 1094
	[SerializeField]
	private float maxRotation = 105f;

	// Token: 0x04000447 RID: 1095
	[SerializeField]
	private float doorOpeningTime = 0.33f;

	// Token: 0x04000448 RID: 1096
	[SerializeField]
	private string closeDoor = "close door";

	// Token: 0x04000449 RID: 1097
	private AudioSource audio;

	// Token: 0x0400044A RID: 1098
	private Tween tween;

	// Token: 0x0400044B RID: 1099
	[SyncVar]
	public Transform localplayer;

	// Token: 0x0400044C RID: 1100
	private float timerdoor;

	// Token: 0x0400044D RID: 1101
	private AudioSource source;

	// Token: 0x0400044E RID: 1102
	public SyncVar<bool> syncVar___isOpen;

	// Token: 0x0400044F RID: 1103
	public SyncVar<bool> syncVar___previousIsOpen;

	// Token: 0x04000450 RID: 1104
	public SyncVar<Transform> syncVar___localplayer;

	// Token: 0x04000451 RID: 1105
	private bool dll;

	// Token: 0x04000452 RID: 1106
	private bool dll;
}
