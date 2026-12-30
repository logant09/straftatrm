using System;
using System.Collections.Generic;
using FishNet;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Object.Synchronizing;
using FishNet.Serializing;
using FishNet.Serializing.Generated;
using FishNet.Transporting;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000139 RID: 313
public class SpawnerManager : NetworkBehaviour
{
	// Token: 0x06000EA5 RID: 3749 RVA: 0x00061FD5 File Offset: 0x000601D5
	[ObserversRpc(BufferLast = true, RunLocally = true)]
	public void SyncRandomSettings(Dictionary<string, string> newSwaps)
	{
		this.RpcWriter___Observers_SyncRandomSettings_2210485484(newSwaps);
		this.RpcLogic___SyncRandomSettings_2210485484(newSwaps);
	}

	// Token: 0x06000EA6 RID: 3750 RVA: 0x00061FEC File Offset: 0x000601EC
	private static void TryBakeSyncForMap(string mapName)
	{
		if (SpawnerManager.Instance == null || !InstanceFinder.NetworkManager.IsServer)
		{
			return;
		}
		if (SpawnerManager._currentMap == mapName)
		{
			return;
		}
		if (mapName == "MainMenu")
		{
			SpawnerManager._currentMap = "";
			return;
		}
		if (mapName == "EmptyScene" || mapName == "MovedObjectsHolder")
		{
			return;
		}
		SpawnerManager._currentMap = mapName;
		if (WeaponRemapper.SelectedPreset != null)
		{
			SpawnerManager.Instance.sync___set_value_swapGuns(true, true);
			Dictionary<string, string> newSwaps = WeaponRemapper.SelectedPreset.WeaponMap(SpawnerManager._currentMap);
			SpawnerManager.Instance.SyncRandomSettings(newSwaps);
			return;
		}
		SpawnerManager.Instance.sync___set_value_swapGuns(false, true);
	}

	// Token: 0x06000EA7 RID: 3751 RVA: 0x00062095 File Offset: 0x00060295
	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		SpawnerManager.TryBakeSyncForMap(scene.name);
	}

	// Token: 0x06000EA8 RID: 3752 RVA: 0x000620A4 File Offset: 0x000602A4
	public static void PopulateAllWeapons()
	{
		if (SpawnerManager.AllWeapons != null)
		{
			return;
		}
		SpawnerManager.AllWeapons = Resources.LoadAll<GameObject>("RandomWeapons");
		SpawnerManager.NameToWeaponDict.Clear();
		SpawnerManager.NameToIndexDict.Clear();
		for (int i = 0; i < SpawnerManager.AllWeapons.Length; i++)
		{
			GameObject gameObject = SpawnerManager.AllWeapons[i];
			SpawnerManager.NameToWeaponDict[gameObject.name] = gameObject;
			SpawnerManager.NameToIndexDict[gameObject.name] = i;
		}
	}

	// Token: 0x06000EA9 RID: 3753 RVA: 0x00062118 File Offset: 0x00060318
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000EAA RID: 3754 RVA: 0x0006212C File Offset: 0x0006032C
	public void SyncRandomSettings(IEnumerable<WeaponData> weaponData, uint totalWeight)
	{
		this.spawnChances.Clear();
		foreach (WeaponData weaponData2 in weaponData)
		{
			if (weaponData2.IsSpawnable)
			{
				this.spawnChances.Add(weaponData2);
			}
		}
		this.sync___set_value_totalSpawnWeight(totalWeight, true);
	}

	// Token: 0x06000EAB RID: 3755 RVA: 0x00062194 File Offset: 0x00060394
	public GameObject GetRandomSpawnableWeapon()
	{
		if (this.spawnChances == null || this.spawnChances.Count == 0)
		{
			SpawnerManager.UpdateSpawnableWeapons();
		}
		if (this.spawnChances.Count == 0)
		{
			Debug.LogWarning("No spawnable weapons available.");
			return null;
		}
		uint num = (uint)UnityEngine.Random.Range(0f, this.SyncAccessor_totalSpawnWeight);
		uint num2 = 0U;
		foreach (WeaponData weaponData in this.spawnChances)
		{
			num2 += weaponData.SpawnChance;
			if (num < num2)
			{
				return SpawnerManager.NameToWeaponDict[weaponData.WeaponName];
			}
		}
		Debug.LogError("Failed to find a weapon for the random value: " + num.ToString());
		return null;
	}

	// Token: 0x06000EAC RID: 3756 RVA: 0x00062264 File Offset: 0x00060464
	public static void UpdateSpawnableWeapons()
	{
		if (!InstanceFinder.NetworkManager.IsServer)
		{
			return;
		}
		uint num = 0U;
		foreach (WeaponData weaponData in SpawnerManager.weaponInfo.Values)
		{
			if (weaponData.IsSpawnable)
			{
				num += weaponData.SpawnChance;
			}
		}
		SpawnerManager.Instance.SyncRandomSettings(SpawnerManager.weaponInfo.Values, num);
	}

	// Token: 0x06000EAF RID: 3759 RVA: 0x00062334 File Offset: 0x00060534
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_SpawnerManager_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_SpawnerManager_Assembly-CSharp.dll = true;
		this.syncVar___swapGuns = new SyncVar<bool>(this, 3U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.swapGuns);
		this.syncVar___totalSpawnWeight = new SyncVar<uint>(this, 2U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.totalSpawnWeight);
		this.spawnChances.InitializeInstance(this, 1U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, true);
		this.syncVar___randomiseWeapons = new SyncVar<bool>(this, 0U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.randomiseWeapons);
		base.RegisterObserversRpc(0U, new ClientRpcDelegate(this.RpcReader___Observers_SyncRandomSettings_2210485484));
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___SpawnerManager));
	}

	// Token: 0x06000EB0 RID: 3760 RVA: 0x00062422 File Offset: 0x00060622
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_SpawnerManager_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_SpawnerManager_Assembly-CSharp.dll = true;
		this.syncVar___swapGuns.SetRegistered();
		this.syncVar___totalSpawnWeight.SetRegistered();
		this.syncVar___randomiseWeapons.SetRegistered();
		this.spawnChances.SetRegistered();
	}

	// Token: 0x06000EB1 RID: 3761 RVA: 0x00062461 File Offset: 0x00060661
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000EB2 RID: 3762 RVA: 0x00062470 File Offset: 0x00060670
	private void RpcWriter___Observers_SyncRandomSettings_2210485484(Dictionary<string, string> newSwaps)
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
		writer.Write___System.Collections.Generic.Dictionary`2<System.String,System.String>FishNet.Serializing.Generated(newSwaps);
		base.SendObserversRpc(0U, writer, channel, DataOrderType.Default, true, false, false);
		writer.Store();
	}

	// Token: 0x06000EB3 RID: 3763 RVA: 0x00062526 File Offset: 0x00060726
	public void RpcLogic___SyncRandomSettings_2210485484(Dictionary<string, string> newSwaps)
	{
		this.Swaps = newSwaps;
	}

	// Token: 0x06000EB4 RID: 3764 RVA: 0x00062530 File Offset: 0x00060730
	private void RpcReader___Observers_SyncRandomSettings_2210485484(PooledReader PooledReader0, Channel channel)
	{
		Dictionary<string, string> newSwaps = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___System.Collections.Generic.Dictionary`2<System.String,System.String>FishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___SyncRandomSettings_2210485484(newSwaps);
	}

	// Token: 0x170000CF RID: 207
	// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x0006256B File Offset: 0x0006076B
	// (set) Token: 0x06000EB6 RID: 3766 RVA: 0x00062573 File Offset: 0x00060773
	public bool SyncAccessor_randomiseWeapons
	{
		get
		{
			return this.randomiseWeapons;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.randomiseWeapons = value;
			}
			this.syncVar___randomiseWeapons.SetValue(value, value);
		}
	}

	// Token: 0x06000EB7 RID: 3767 RVA: 0x000625A8 File Offset: 0x000607A8
	public virtual bool ReadSyncVar___SpawnerManager(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 == 3U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_swapGuns(this.syncVar___swapGuns.GetValue(true), true);
				return true;
			}
			bool value = PooledReader0.ReadBoolean();
			this.sync___set_value_swapGuns(value, Boolean2);
			return true;
		}
		else if (UInt321 == 2U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_totalSpawnWeight(this.syncVar___totalSpawnWeight.GetValue(true), true);
				return true;
			}
			uint value2 = PooledReader0.ReadUInt32(AutoPackType.Packed);
			this.sync___set_value_totalSpawnWeight(value2, Boolean2);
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
				this.sync___set_value_randomiseWeapons(this.syncVar___randomiseWeapons.GetValue(true), true);
				return true;
			}
			bool value3 = PooledReader0.ReadBoolean();
			this.sync___set_value_randomiseWeapons(value3, Boolean2);
			return true;
		}
	}

	// Token: 0x170000D0 RID: 208
	// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x00062687 File Offset: 0x00060887
	// (set) Token: 0x06000EB9 RID: 3769 RVA: 0x0006268F File Offset: 0x0006088F
	public uint SyncAccessor_totalSpawnWeight
	{
		get
		{
			return this.totalSpawnWeight;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.totalSpawnWeight = value;
			}
			this.syncVar___totalSpawnWeight.SetValue(value, value);
		}
	}

	// Token: 0x170000D1 RID: 209
	// (get) Token: 0x06000EBA RID: 3770 RVA: 0x000626C4 File Offset: 0x000608C4
	// (set) Token: 0x06000EBB RID: 3771 RVA: 0x000626CC File Offset: 0x000608CC
	public bool SyncAccessor_swapGuns
	{
		get
		{
			return this.swapGuns;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.swapGuns = value;
			}
			this.syncVar___swapGuns.SetValue(value, value);
		}
	}

	// Token: 0x06000EBC RID: 3772 RVA: 0x00062701 File Offset: 0x00060901
	public virtual void Awake___UserLogic()
	{
		if (SpawnerManager.Instance == null)
		{
			SpawnerManager.Instance = this;
		}
		UnityEngine.SceneManagement.SceneManager.sceneLoaded += this.OnSceneLoaded;
	}

	// Token: 0x04000CE1 RID: 3297
	public static GameObject[] AllWeapons;

	// Token: 0x04000CE2 RID: 3298
	public static readonly Dictionary<string, GameObject> NameToWeaponDict = new Dictionary<string, GameObject>();

	// Token: 0x04000CE3 RID: 3299
	public static readonly Dictionary<string, int> NameToIndexDict = new Dictionary<string, int>();

	// Token: 0x04000CE4 RID: 3300
	[SyncVar]
	public bool randomiseWeapons;

	// Token: 0x04000CE5 RID: 3301
	[SyncObject]
	public readonly SyncList<WeaponData> spawnChances = new SyncList<WeaponData>();

	// Token: 0x04000CE6 RID: 3302
	[SyncVar]
	public uint totalSpawnWeight;

	// Token: 0x04000CE7 RID: 3303
	[SyncVar]
	public bool swapGuns;

	// Token: 0x04000CE8 RID: 3304
	public Dictionary<string, string> Swaps = new Dictionary<string, string>();

	// Token: 0x04000CE9 RID: 3305
	private static string _currentMap = "";

	// Token: 0x04000CEA RID: 3306
	private const string WeaponsPath = "RandomWeapons";

	// Token: 0x04000CEB RID: 3307
	public static SpawnerManager Instance;

	// Token: 0x04000CEC RID: 3308
	public static Dictionary<string, WeaponData> weaponInfo = new Dictionary<string, WeaponData>();

	// Token: 0x04000CED RID: 3309
	public SyncVar<bool> syncVar___randomiseWeapons;

	// Token: 0x04000CEE RID: 3310
	public SyncVar<uint> syncVar___totalSpawnWeight;

	// Token: 0x04000CEF RID: 3311
	public SyncVar<bool> syncVar___swapGuns;

	// Token: 0x04000CF0 RID: 3312
	private bool dll;

	// Token: 0x04000CF1 RID: 3313
	private bool dll;
}
