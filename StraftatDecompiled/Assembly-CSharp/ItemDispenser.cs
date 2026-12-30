using System;
using System.Collections;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Object.Synchronizing;
using FishNet.Serializing;
using FishNet.Transporting;
using UnityEngine;

// Token: 0x02000068 RID: 104
public class ItemDispenser : InteractEnvironment
{
	// Token: 0x0600045E RID: 1118 RVA: 0x0001E3D0 File Offset: 0x0001C5D0
	private void Start()
	{
		this.audio = base.GetComponent<AudioSource>();
	}

	// Token: 0x0600045F RID: 1119 RVA: 0x0001E3E0 File Offset: 0x0001C5E0
	public override void OnFocus()
	{
		PauseManager.Instance.interactPopup.gameObject.SetActive(true);
		PauseManager.Instance.interactPopup.text = this.popupText.ToLower() + " [" + PauseManager.Instance.InteractPromptLetter.ToLower() + "]";
	}

	// Token: 0x06000460 RID: 1120 RVA: 0x0001E43A File Offset: 0x0001C63A
	public override void OnInteract(Transform player)
	{
		if (this.SyncAccessor_timer > 0f || this.localTimer > 0f)
		{
			return;
		}
		this.CmdTimer();
		base.StartCoroutine(this.SpawnItem());
	}

	// Token: 0x06000461 RID: 1121 RVA: 0x0001E46A File Offset: 0x0001C66A
	private IEnumerator SpawnItem()
	{
		yield return new WaitForSeconds(0.2f);
		if (SpawnerManager.Instance.SyncAccessor_randomiseWeapons)
		{
			this.item = SpawnerManager.Instance.GetRandomSpawnableWeapon();
		}
		else
		{
			this.item = this.itemsToSpawn[UnityEngine.Random.Range(0, this.itemsToSpawn.Length)];
			string text;
			if (SpawnerManager.Instance.SyncAccessor_swapGuns && SpawnerManager.Instance.Swaps.TryGetValue(this.item.name, out text))
			{
				if (string.IsNullOrEmpty(text))
				{
					yield break;
				}
				GameObject gameObject;
				if (SpawnerManager.NameToWeaponDict.TryGetValue(text, out gameObject))
				{
					this.item = gameObject;
				}
			}
		}
		if (this.item == null)
		{
			yield break;
		}
		this.SpawnWeapon(this.item);
		yield break;
	}

	// Token: 0x06000462 RID: 1122 RVA: 0x000023BA File Offset: 0x000005BA
	public override void OnLoseFocus()
	{
	}

	// Token: 0x06000463 RID: 1123 RVA: 0x0001E47C File Offset: 0x0001C67C
	private void Update()
	{
		this.sync___set_value_timer(this.SyncAccessor_timer - Time.deltaTime, true);
		this.localTimer -= Time.deltaTime;
		if (((this.SyncAccessor_timer > 0f && this.SyncAccessor_timer < this.countdown - 0.3f) || (this.localTimer > 0f && this.localTimer < this.countdown - 0.3f)) && this.availableScreen.activeSelf)
		{
			this.availableScreen.SetActive(false);
			this.loadingScreen.SetActive(true);
			this.light.color = this.loadingLightColor;
			Material[] materials = new Material[]
			{
				this.loadingLightMat
			};
			this.screen.materials = materials;
			return;
		}
		if ((this.SyncAccessor_timer <= 0f || this.localTimer <= 0f) && this.loadingScreen.activeSelf)
		{
			this.availableScreen.SetActive(true);
			this.loadingScreen.SetActive(false);
			this.light.color = this.availableLightColor;
			Material[] materials2 = new Material[]
			{
				this.availableLightMat
			};
			this.screen.materials = materials2;
		}
	}

	// Token: 0x06000464 RID: 1124 RVA: 0x0001E5AF File Offset: 0x0001C7AF
	[ServerRpc(RunLocally = true, RequireOwnership = false)]
	private void CmdTimer()
	{
		this.RpcWriter___Server_CmdTimer_2166136261();
		this.RpcLogic___CmdTimer_2166136261();
	}

	// Token: 0x06000465 RID: 1125 RVA: 0x0001E5BD File Offset: 0x0001C7BD
	[ObserversRpc]
	private void PlaySound()
	{
		this.RpcWriter___Observers_PlaySound_2166136261();
	}

	// Token: 0x06000466 RID: 1126 RVA: 0x0001E5C8 File Offset: 0x0001C7C8
	[ServerRpc(RequireOwnership = false)]
	private void SpawnWeapon(GameObject item)
	{
		this.RpcWriter___Server_SpawnWeapon_1934289915(item);
	}

	// Token: 0x06000468 RID: 1128 RVA: 0x0001E5F4 File Offset: 0x0001C7F4
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_ItemDispenser_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_ItemDispenser_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
		this.syncVar___timer = new SyncVar<float>(this, 1U, WritePermission.ClientUnsynchronized, ReadPermission.Observers, -1f, Channel.Reliable, this.timer);
		this.syncVar___spawnedItem = new SyncVar<GameObject>(this, 0U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.spawnedItem);
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_CmdTimer_2166136261));
		base.RegisterObserversRpc(1U, new ClientRpcDelegate(this.RpcReader___Observers_PlaySound_2166136261));
		base.RegisterServerRpc(2U, new ServerRpcDelegate(this.RpcReader___Server_SpawnWeapon_1934289915));
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___ItemDispenser));
	}

	// Token: 0x06000469 RID: 1129 RVA: 0x0001E6C5 File Offset: 0x0001C8C5
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_ItemDispenser_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_ItemDispenser_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
		this.syncVar___timer.SetRegistered();
		this.syncVar___spawnedItem.SetRegistered();
	}

	// Token: 0x0600046A RID: 1130 RVA: 0x0001E6F4 File Offset: 0x0001C8F4
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600046B RID: 1131 RVA: 0x0001E704 File Offset: 0x0001C904
	private void RpcWriter___Server_CmdTimer_2166136261()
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

	// Token: 0x0600046C RID: 1132 RVA: 0x0001E79E File Offset: 0x0001C99E
	private void RpcLogic___CmdTimer_2166136261()
	{
		this.sync___set_value_timer(this.countdown, true);
		this.localTimer = this.countdown;
		this.PlaySound();
	}

	// Token: 0x0600046D RID: 1133 RVA: 0x0001E7C0 File Offset: 0x0001C9C0
	private void RpcReader___Server_CmdTimer_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___CmdTimer_2166136261();
	}

	// Token: 0x0600046E RID: 1134 RVA: 0x0001E7F0 File Offset: 0x0001C9F0
	private void RpcWriter___Observers_PlaySound_2166136261()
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
		base.SendObserversRpc(1U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x0600046F RID: 1135 RVA: 0x0001E899 File Offset: 0x0001CA99
	private void RpcLogic___PlaySound_2166136261()
	{
		this.anim.SetTrigger("Trigger");
		this.audio.PlayOneShot(this.triggerClip);
	}

	// Token: 0x06000470 RID: 1136 RVA: 0x0001E8BC File Offset: 0x0001CABC
	private void RpcReader___Observers_PlaySound_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___PlaySound_2166136261();
	}

	// Token: 0x06000471 RID: 1137 RVA: 0x0001E8DC File Offset: 0x0001CADC
	private void RpcWriter___Server_SpawnWeapon_1934289915(GameObject item)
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
		writer.WriteGameObject(item);
		base.SendServerRpc(2U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000472 RID: 1138 RVA: 0x0001E984 File Offset: 0x0001CB84
	private void RpcLogic___SpawnWeapon_1934289915(GameObject item)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(item, this.origin.position, Quaternion.identity);
		base.ServerManager.Spawn(gameObject, null);
		this.sync___set_value_spawnedItem(gameObject, true);
		gameObject.GetComponent<ItemBehaviour>().DispenserDrop(this.origin.forward);
		this.sync___set_value_timer(this.countdown, true);
		this.localTimer = this.countdown;
	}

	// Token: 0x06000473 RID: 1139 RVA: 0x0001E9EC File Offset: 0x0001CBEC
	private void RpcReader___Server_SpawnWeapon_1934289915(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject gameObject = PooledReader0.ReadGameObject();
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___SpawnWeapon_1934289915(gameObject);
	}

	// Token: 0x1700006A RID: 106
	// (get) Token: 0x06000474 RID: 1140 RVA: 0x0001EA1D File Offset: 0x0001CC1D
	// (set) Token: 0x06000475 RID: 1141 RVA: 0x0001EA25 File Offset: 0x0001CC25
	public GameObject SyncAccessor_spawnedItem
	{
		get
		{
			return this.spawnedItem;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.spawnedItem = value;
			}
			this.syncVar___spawnedItem.SetValue(value, value);
		}
	}

	// Token: 0x06000476 RID: 1142 RVA: 0x0001EA5C File Offset: 0x0001CC5C
	public virtual bool ReadSyncVar___ItemDispenser(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 == 1U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_timer(this.syncVar___timer.GetValue(true), true);
				return true;
			}
			float value = PooledReader0.ReadSingle(AutoPackType.Unpacked);
			this.sync___set_value_timer(value, Boolean2);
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
				this.sync___set_value_spawnedItem(this.syncVar___spawnedItem.GetValue(true), true);
				return true;
			}
			GameObject value2 = PooledReader0.ReadGameObject();
			this.sync___set_value_spawnedItem(value2, Boolean2);
			return true;
		}
	}

	// Token: 0x1700006B RID: 107
	// (get) Token: 0x06000477 RID: 1143 RVA: 0x0001EAF7 File Offset: 0x0001CCF7
	// (set) Token: 0x06000478 RID: 1144 RVA: 0x0001EAFF File Offset: 0x0001CCFF
	public float SyncAccessor_timer
	{
		get
		{
			return this.timer;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.timer = value;
			}
			this.syncVar___timer.SetValue(value, value);
		}
	}

	// Token: 0x06000479 RID: 1145 RVA: 0x0001EB34 File Offset: 0x0001CD34
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		base.Awake();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600047A RID: 1146 RVA: 0x000023BA File Offset: 0x000005BA
	public override void Awake___UserLogic()
	{
	}

	// Token: 0x04000486 RID: 1158
	public GameObject[] itemsToSpawn;

	// Token: 0x04000487 RID: 1159
	public Vector3 restPos;

	// Token: 0x04000488 RID: 1160
	[SyncVar]
	public GameObject spawnedItem;

	// Token: 0x04000489 RID: 1161
	[SerializeField]
	private Transform origin;

	// Token: 0x0400048A RID: 1162
	[SerializeField]
	private Animator anim;

	// Token: 0x0400048B RID: 1163
	[SerializeField]
	private AudioClip triggerClip;

	// Token: 0x0400048C RID: 1164
	[SyncVar(WritePermissions = WritePermission.ClientUnsynchronized)]
	public float timer;

	// Token: 0x0400048D RID: 1165
	private float localTimer;

	// Token: 0x0400048E RID: 1166
	[SerializeField]
	private float countdown = 3f;

	// Token: 0x0400048F RID: 1167
	[Space]
	[SerializeField]
	private Light light;

	// Token: 0x04000490 RID: 1168
	[SerializeField]
	private MeshRenderer screen;

	// Token: 0x04000491 RID: 1169
	[SerializeField]
	private GameObject availableScreen;

	// Token: 0x04000492 RID: 1170
	[SerializeField]
	private GameObject loadingScreen;

	// Token: 0x04000493 RID: 1171
	[SerializeField]
	private Color availableLightColor;

	// Token: 0x04000494 RID: 1172
	[SerializeField]
	private Color loadingLightColor;

	// Token: 0x04000495 RID: 1173
	[SerializeField]
	private Material availableLightMat;

	// Token: 0x04000496 RID: 1174
	[SerializeField]
	private Material loadingLightMat;

	// Token: 0x04000497 RID: 1175
	private AudioSource audio;

	// Token: 0x04000498 RID: 1176
	private GameObject item;

	// Token: 0x04000499 RID: 1177
	public SyncVar<GameObject> syncVar___spawnedItem;

	// Token: 0x0400049A RID: 1178
	public SyncVar<float> syncVar___timer;

	// Token: 0x0400049B RID: 1179
	private bool dll;

	// Token: 0x0400049C RID: 1180
	private bool dll;
}
