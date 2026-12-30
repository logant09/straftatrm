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

// Token: 0x020000B9 RID: 185
public class Propeller : Weapon
{
	// Token: 0x0600096A RID: 2410 RVA: 0x00043A36 File Offset: 0x00041C36
	private void Start()
	{
		this.networkAudioSource = base.GetComponent<NetworkAudioSource>();
	}

	// Token: 0x0600096B RID: 2411 RVA: 0x00043A44 File Offset: 0x00041C44
	private void Update()
	{
		base.WeaponUpdate();
		if (base.gameObject.layer == 7)
		{
			return;
		}
		if (!this.playerController.IsOwner)
		{
			return;
		}
		if (this.playerController.isGrounded)
		{
			this.power = this.maxPower;
		}
		if (this.power <= 0f && this.active3)
		{
			this.AudioStop();
			this.active3 = false;
		}
		if (this.jump.ReadValue<float>() > 0.1f)
		{
			this.Fire();
		}
		else
		{
			this.isflying = false;
		}
		if (this.jump.ReadValue<float>() > 0.1f)
		{
			this.released = false;
		}
		else
		{
			this.pressed = false;
		}
		if (this.jump.ReadValue<float>() > 0.1f && !this.pressed)
		{
			this.pressed = true;
			this.active3 = true;
			this.AudioPlay();
		}
		if (this.jump.ReadValue<float>() < 0.1f && !this.released)
		{
			this.released = true;
			this.AudioStop();
		}
		this.rotateSpeed = Mathf.Lerp(this.rotateSpeed, this.isflying ? this.rotationSpeed : 0f, this.lerpSpeed * Time.deltaTime);
		this.rotativePart.Rotate(this.rotateSpeed, 0f, 0f);
	}

	// Token: 0x0600096C RID: 2412 RVA: 0x00043B94 File Offset: 0x00041D94
	[ServerRpc]
	private void AudioPlay()
	{
		this.RpcWriter___Server_AudioPlay_2166136261();
	}

	// Token: 0x0600096D RID: 2413 RVA: 0x00043B9C File Offset: 0x00041D9C
	[ServerRpc]
	private void AudioStop()
	{
		this.RpcWriter___Server_AudioStop_2166136261();
	}

	// Token: 0x0600096E RID: 2414 RVA: 0x00043BA4 File Offset: 0x00041DA4
	private void Fire()
	{
		if (this.power < 0f)
		{
			this.isflying = false;
		}
		else
		{
			this.isflying = true;
		}
		if (this.power < 0f)
		{
			return;
		}
		if (this.power < 0.1f)
		{
			this.power = -1f;
			this.audio.PlayOneShot(this.propOutClip);
		}
		this.Fly();
	}

	// Token: 0x0600096F RID: 2415 RVA: 0x00043C0C File Offset: 0x00041E0C
	private void Fly()
	{
		this.power -= Time.deltaTime;
		if (this.playerController.moveDirection.y < 7f)
		{
			FirstPersonController playerController = this.playerController;
			playerController.moveDirection.y = playerController.moveDirection.y + this.flySpeed * Time.deltaTime;
		}
	}

	// Token: 0x06000970 RID: 2416 RVA: 0x00043C62 File Offset: 0x00041E62
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void PlayReleaseClipObservers()
	{
		this.RpcWriter___Observers_PlayReleaseClipObservers_2166136261();
		this.RpcLogic___PlayReleaseClipObservers_2166136261();
	}

	// Token: 0x06000972 RID: 2418 RVA: 0x00043CAC File Offset: 0x00041EAC
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_Propeller_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_Propeller_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
		base.RegisterServerRpc(15U, new ServerRpcDelegate(this.RpcReader___Server_AudioPlay_2166136261));
		base.RegisterServerRpc(16U, new ServerRpcDelegate(this.RpcReader___Server_AudioStop_2166136261));
		base.RegisterObserversRpc(17U, new ClientRpcDelegate(this.RpcReader___Observers_PlayReleaseClipObservers_2166136261));
	}

	// Token: 0x06000973 RID: 2419 RVA: 0x00043D15 File Offset: 0x00041F15
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_Propeller_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_Propeller_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
	}

	// Token: 0x06000974 RID: 2420 RVA: 0x00043D2E File Offset: 0x00041F2E
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000975 RID: 2421 RVA: 0x00043D3C File Offset: 0x00041F3C
	private void RpcWriter___Server_AudioPlay_2166136261()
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

	// Token: 0x06000976 RID: 2422 RVA: 0x00043E30 File Offset: 0x00042030
	private void RpcLogic___AudioPlay_2166136261()
	{
		this.networkAudioSource.Play(0);
	}

	// Token: 0x06000977 RID: 2423 RVA: 0x00043E40 File Offset: 0x00042040
	private void RpcReader___Server_AudioPlay_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___AudioPlay_2166136261();
	}

	// Token: 0x06000978 RID: 2424 RVA: 0x00043E74 File Offset: 0x00042074
	private void RpcWriter___Server_AudioStop_2166136261()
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
		base.SendServerRpc(16U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000979 RID: 2425 RVA: 0x00043F68 File Offset: 0x00042168
	private void RpcLogic___AudioStop_2166136261()
	{
		this.networkAudioSource.Stop();
		this.PlayReleaseClipObservers();
	}

	// Token: 0x0600097A RID: 2426 RVA: 0x00043F7C File Offset: 0x0004217C
	private void RpcReader___Server_AudioStop_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___AudioStop_2166136261();
	}

	// Token: 0x0600097B RID: 2427 RVA: 0x00043FB0 File Offset: 0x000421B0
	private void RpcWriter___Observers_PlayReleaseClipObservers_2166136261()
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

	// Token: 0x0600097C RID: 2428 RVA: 0x00044059 File Offset: 0x00042259
	private void RpcLogic___PlayReleaseClipObservers_2166136261()
	{
		this.audio.PlayOneShot(this.propOutClip);
	}

	// Token: 0x0600097D RID: 2429 RVA: 0x0004406C File Offset: 0x0004226C
	private void RpcReader___Observers_PlayReleaseClipObservers_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___PlayReleaseClipObservers_2166136261();
	}

	// Token: 0x0600097E RID: 2430 RVA: 0x00044096 File Offset: 0x00042296
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		base.Awake();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600097F RID: 2431 RVA: 0x000023BA File Offset: 0x000005BA
	public override void Awake___UserLogic()
	{
	}

	// Token: 0x04000824 RID: 2084
	[Header("Weapon Specials")]
	[SerializeField]
	private float flySpeed;

	// Token: 0x04000825 RID: 2085
	[SerializeField]
	private float decelSpeed = 8f;

	// Token: 0x04000826 RID: 2086
	[SerializeField]
	private float maxPower;

	// Token: 0x04000827 RID: 2087
	[SerializeField]
	private AudioClip propOutClip;

	// Token: 0x04000828 RID: 2088
	[SerializeField]
	private Transform rotativePart;

	// Token: 0x04000829 RID: 2089
	[SerializeField]
	private float rotationSpeed = 1000f;

	// Token: 0x0400082A RID: 2090
	[SerializeField]
	private float lerpSpeed = 100f;

	// Token: 0x0400082B RID: 2091
	private float power = 4f;

	// Token: 0x0400082C RID: 2092
	private float rotateSpeed;

	// Token: 0x0400082D RID: 2093
	private NetworkAudioSource networkAudioSource;

	// Token: 0x0400082E RID: 2094
	private bool isflying;

	// Token: 0x0400082F RID: 2095
	private bool active3;

	// Token: 0x04000830 RID: 2096
	private bool active4;

	// Token: 0x04000831 RID: 2097
	private bool pressed;

	// Token: 0x04000832 RID: 2098
	private bool released = true;

	// Token: 0x04000833 RID: 2099
	private bool dll;

	// Token: 0x04000834 RID: 2100
	private bool dll;
}
