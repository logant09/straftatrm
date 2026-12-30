using System;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Object.Synchronizing;
using FishNet.Serializing;
using FishNet.Serializing.Generated;
using FishNet.Transporting;
using UnityEngine;

// Token: 0x0200007A RID: 122
public class PlayerValues : NetworkBehaviour
{
	// Token: 0x0600052C RID: 1324 RVA: 0x00022BFE File Offset: 0x00020DFE
	private void Start()
	{
		this.setup = base.GetComponent<PlayerSetup>();
	}

	// Token: 0x0600052D RID: 1325 RVA: 0x00022C0C File Offset: 0x00020E0C
	private void Update()
	{
		if (!SteamLobby.Instance)
		{
			return;
		}
		if (!base.IsOwner)
		{
			if (this.voiceChatSource.mute != this.SyncAccessor_playerClient.voiceChatSource.mute)
			{
				this.voiceChatSource.mute = this.SyncAccessor_playerClient.voiceChatSource.mute;
			}
			this.typingIndicator.SetActive(this.SyncAccessor_playerClient.SyncAccessor_IsTyping);
		}
		if (!this.setup.hat)
		{
			return;
		}
		if (!this.setup.hat.activeSelf)
		{
			this.setup.hat.SetActive(true);
		}
	}

	// Token: 0x0600052E RID: 1326 RVA: 0x00022CB4 File Offset: 0x00020EB4
	private void SyncedItemRaycast()
	{
		this.syncFixTimer -= Time.deltaTime;
		RaycastHit raycastHit;
		if (Physics.Raycast(this.head.position, this.head.forward, out raycastHit, this.raycastLength, this.itemLayer))
		{
			if (raycastHit.transform.gameObject.layer != 7)
			{
				if (this.currentInteractable != null)
				{
					this.currentInteractable.canTake = false;
				}
				this.currentInteractable = null;
				return;
			}
			if (raycastHit.transform.GetComponent<Interactable>() != null)
			{
				this.currentInteractable = raycastHit.transform.GetComponent<Interactable>();
				this.currentInteractable.canTake = false;
				return;
			}
		}
		else
		{
			if (this.currentInteractable != null)
			{
				this.currentInteractable.canTake = true;
			}
			this.currentInteractable = null;
		}
	}

	// Token: 0x06000530 RID: 1328 RVA: 0x00022D90 File Offset: 0x00020F90
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_PlayerValues_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_PlayerValues_Assembly-CSharp.dll = true;
		this.syncVar___playerClient = new SyncVar<ClientInstance>(this, 0U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.playerClient);
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___PlayerValues));
	}

	// Token: 0x06000531 RID: 1329 RVA: 0x00022DEB File Offset: 0x00020FEB
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_PlayerValues_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_PlayerValues_Assembly-CSharp.dll = true;
		this.syncVar___playerClient.SetRegistered();
	}

	// Token: 0x06000532 RID: 1330 RVA: 0x00022E09 File Offset: 0x00021009
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x17000074 RID: 116
	// (get) Token: 0x06000533 RID: 1331 RVA: 0x00022E17 File Offset: 0x00021017
	// (set) Token: 0x06000534 RID: 1332 RVA: 0x00022E1F File Offset: 0x0002101F
	public ClientInstance SyncAccessor_playerClient
	{
		get
		{
			return this.playerClient;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.playerClient = value;
			}
			this.syncVar___playerClient.SetValue(value, value);
		}
	}

	// Token: 0x06000535 RID: 1333 RVA: 0x00022E54 File Offset: 0x00021054
	public virtual bool ReadSyncVar___PlayerValues(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 != 0U)
		{
			return false;
		}
		if (PooledReader0 == null)
		{
			this.sync___set_value_playerClient(this.syncVar___playerClient.GetValue(true), true);
			return true;
		}
		ClientInstance value = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___ClientInstanceFishNet.Serializing.Generateds(PooledReader0);
		this.sync___set_value_playerClient(value, Boolean2);
		return true;
	}

	// Token: 0x06000536 RID: 1334 RVA: 0x00022E09 File Offset: 0x00021009
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000537 RID: 1335 RVA: 0x000023BA File Offset: 0x000005BA
	public virtual void Awake___UserLogic()
	{
	}

	// Token: 0x0400051E RID: 1310
	[SyncVar]
	public ClientInstance playerClient;

	// Token: 0x0400051F RID: 1311
	private PlayerSetup setup;

	// Token: 0x04000520 RID: 1312
	public GameObject typingIndicator;

	// Token: 0x04000521 RID: 1313
	[SerializeField]
	private AudioSource voiceChatSource;

	// Token: 0x04000522 RID: 1314
	[Space]
	[Header("Grab Sync Fix")]
	[SerializeField]
	private LayerMask itemLayer;

	// Token: 0x04000523 RID: 1315
	[SerializeField]
	private float syncFixTimer;

	// Token: 0x04000524 RID: 1316
	[SerializeField]
	private float raycastLength;

	// Token: 0x04000525 RID: 1317
	[SerializeField]
	private Transform head;

	// Token: 0x04000526 RID: 1318
	public Interactable currentInteractable;

	// Token: 0x04000527 RID: 1319
	public SyncVar<ClientInstance> syncVar___playerClient;

	// Token: 0x04000528 RID: 1320
	private bool dll;

	// Token: 0x04000529 RID: 1321
	private bool dll;
}
