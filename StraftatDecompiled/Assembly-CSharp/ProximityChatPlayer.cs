using System;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using LambdaTheDev.NetworkAudioSync;
using UnityEngine;

// Token: 0x02000119 RID: 281
public class ProximityChatPlayer : NetworkBehaviour
{
	// Token: 0x06000D80 RID: 3456 RVA: 0x0005B342 File Offset: 0x00059542
	[ServerRpc]
	private void PlaybackServer(bool play)
	{
		this.RpcWriter___Server_PlaybackServer_1140765316(play);
	}

	// Token: 0x06000D81 RID: 3457 RVA: 0x0005B34E File Offset: 0x0005954E
	public override void OnStartClient()
	{
		base.OnStartClient();
		if (base.IsOwner)
		{
			base.GetComponent<AudioSource>().volume = 0f;
		}
	}

	// Token: 0x06000D83 RID: 3459 RVA: 0x0005B36E File Offset: 0x0005956E
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_ProximityChatPlayer_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_ProximityChatPlayer_Assembly-CSharp.dll = true;
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_PlaybackServer_1140765316));
	}

	// Token: 0x06000D84 RID: 3460 RVA: 0x0005B398 File Offset: 0x00059598
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_ProximityChatPlayer_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_ProximityChatPlayer_Assembly-CSharp.dll = true;
	}

	// Token: 0x06000D85 RID: 3461 RVA: 0x0005B3AB File Offset: 0x000595AB
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000D86 RID: 3462 RVA: 0x0005B3BC File Offset: 0x000595BC
	private void RpcWriter___Server_PlaybackServer_1140765316(bool play)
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
		writer.WriteBoolean(play);
		base.SendServerRpc(0U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000D87 RID: 3463 RVA: 0x0005B4BD File Offset: 0x000596BD
	private void RpcLogic___PlaybackServer_1140765316(bool play)
	{
		if (play)
		{
			this.outputSource.Play(0);
			return;
		}
		this.outputSource.Stop();
	}

	// Token: 0x06000D88 RID: 3464 RVA: 0x0005B4DC File Offset: 0x000596DC
	private void RpcReader___Server_PlaybackServer_1140765316(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		bool play = PooledReader0.ReadBoolean();
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___PlaybackServer_1140765316(play);
	}

	// Token: 0x06000D89 RID: 3465 RVA: 0x0005B3AB File Offset: 0x000595AB
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000D8A RID: 3466 RVA: 0x000023BA File Offset: 0x000005BA
	public virtual void Awake___UserLogic()
	{
	}

	// Token: 0x04000B94 RID: 2964
	[SerializeField]
	private NetworkAudioSource outputSource;

	// Token: 0x04000B95 RID: 2965
	[SerializeField]
	private AudioSource localOutputSource;

	// Token: 0x04000B96 RID: 2966
	public AudioClip clip;

	// Token: 0x04000B97 RID: 2967
	private bool dll;

	// Token: 0x04000B98 RID: 2968
	private bool dll;
}
