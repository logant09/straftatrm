using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Object.Synchronizing;
using FishNet.Serializing;
using FishNet.Serializing.Generated;
using FishNet.Transporting;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x02000088 RID: 136
public class VictoryMenu : InteractEnvironment
{
	// Token: 0x0600058F RID: 1423 RVA: 0x00023E64 File Offset: 0x00022064
	public override void OnStartServer()
	{
		base.OnStartServer();
		if (!this.saveRandomizerSwapper)
		{
			return;
		}
		this.sync___set_value_weaponPresetMode((WeaponRemapper.SelectedPreset != null) ? VictoryMenu.WeaponPresetMode.Swapper : (SpawnerManager.Instance.SyncAccessor_randomiseWeapons ? VictoryMenu.WeaponPresetMode.Randomizer : VictoryMenu.WeaponPresetMode.None), true);
	}

	// Token: 0x06000590 RID: 1424 RVA: 0x00023E96 File Offset: 0x00022096
	public override void OnStartClient()
	{
		base.OnStartClient();
		if (!this.saveRandomizerSwapper)
		{
			return;
		}
		if (this.SyncAccessor_weaponPresetMode == VictoryMenu.WeaponPresetMode.None)
		{
			this.HideButton();
			return;
		}
		this.saveRandomizerSwapperText.text = ((this.SyncAccessor_weaponPresetMode == VictoryMenu.WeaponPresetMode.Swapper) ? "SAVE SWAPPER" : "SAVE RANDOMIZER");
	}

	// Token: 0x06000591 RID: 1425 RVA: 0x00023ED8 File Offset: 0x000220D8
	private void Start()
	{
		this.restPos = base.transform.localPosition;
		if (!InstanceFinder.NetworkManager.IsServer && !this.savePlaylist && !this.restartGame && !this.sharePlaylist && !this.saveRandomizerSwapper)
		{
			this.HideButton();
			return;
		}
		if (this.restartGame)
		{
			this.playersThatCanRequestARestart = new HashSet<NetworkObject>(SteamLobby.Instance.players);
		}
		if (this.scrambleTeams)
		{
			bool flag = false;
			foreach (int key in GameManager.Instance.GetConnectedTeams())
			{
				List<int> list;
				if (ScoreManager.Instance.TeamIdToPlayerIds.TryGetValue(key, out list) && list.Count > 1)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				this.HideButton();
				return;
			}
			this.OriginalTeamSetup = new Dictionary<int, List<int>>(ScoreManager.Instance.TeamIdToPlayerIds);
		}
	}

	// Token: 0x06000592 RID: 1426 RVA: 0x00023FAE File Offset: 0x000221AE
	private void HideButton()
	{
		base.transform.localScale = Vector3.zero;
		if (this.textObject != null)
		{
			this.textObject.SetActive(false);
		}
	}

	// Token: 0x06000593 RID: 1427 RVA: 0x00023FDA File Offset: 0x000221DA
	public override void OnFocus()
	{
		PauseManager.Instance.interactPopup.gameObject.SetActive(true);
		PauseManager.Instance.interactPopup.text = this.popupText.ToLower();
		this.focused = true;
	}

	// Token: 0x06000594 RID: 1428 RVA: 0x00024014 File Offset: 0x00022214
	public override void OnInteract(Transform player)
	{
		if (this.returnMenu)
		{
			SteamLobby.Instance.LeaveMatch();
		}
		if (this.restartGame)
		{
			this.VoteRematchServer(null);
		}
		if (this.quitGame)
		{
			Application.Quit();
		}
		if (this.savePlaylist)
		{
			this.SaveCurrentPoolToPlaylist();
		}
		if (this.sharePlaylist)
		{
			this.SharePlaylist();
		}
		if (this.saveRandomizerSwapper)
		{
			this.SaveRandomizerSwapper();
		}
		if (this.scrambleTeams)
		{
			this.ScrambleTeams();
		}
	}

	// Token: 0x06000595 RID: 1429 RVA: 0x00024087 File Offset: 0x00022287
	public override void OnLoseFocus()
	{
		this.focused = false;
	}

	// Token: 0x06000596 RID: 1430 RVA: 0x00024090 File Offset: 0x00022290
	private void Update()
	{
		Vector3 b = this.focused ? (this.restPos + new Vector3(this.focusOffset, 0f, 0f)) : (this.act ? (this.restPos + new Vector3(this.pressOffset, 0f, 0f)) : this.restPos);
		base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, b, this.moveSpeed * Time.deltaTime);
		if (this.restartGame)
		{
			this.playersThatCanRequestARestart.RemoveWhere((NetworkObject c) => !c.Owner.IsActive);
			if (InstanceFinder.NetworkManager.IsServer)
			{
				for (int i = this.VotedPlayers.Count - 1; i >= 0; i--)
				{
					ClientInstance clientInstance;
					if (!ClientInstance.playerInstances.TryGetValue(this.VotedPlayers[i], out clientInstance) || !this.playersThatCanRequestARestart.Contains(clientInstance.GetComponent<NetworkObject>()))
					{
						this.VotedPlayers.RemoveAt(i);
					}
				}
			}
			this.voteRematchText.text = string.Format("REMATCH : ({0}/{1})", this.VotedPlayers.Count, this.playersThatCanRequestARestart.Count);
			string text = "";
			foreach (int key in this.VotedPlayers)
			{
				ClientInstance clientInstance2;
				if (ClientInstance.playerInstances.TryGetValue(key, out clientInstance2))
				{
					text = text + clientInstance2.PlayerName + "\n";
				}
			}
			this.playersText.text = text;
		}
		if (InstanceFinder.NetworkManager.IsServer && this.rematch && this.restartGame && this.playersThatCanRequestARestart.Count > 0 && this.VotedPlayers.Count >= this.playersThatCanRequestARestart.Count)
		{
			SceneMotor.Instance.ServerRestartGameScene();
			this.rematch = false;
		}
	}

	// Token: 0x06000597 RID: 1431 RVA: 0x000242B4 File Offset: 0x000224B4
	[ServerRpc(RequireOwnership = false)]
	public void VoteRematchServer(NetworkConnection sender = null)
	{
		this.RpcWriter___Server_VoteRematchServer_328543758(sender);
	}

	// Token: 0x06000598 RID: 1432 RVA: 0x000242CB File Offset: 0x000224CB
	private void SaveCurrentPoolToPlaylist()
	{
		if (this.hasAskedForMapPool)
		{
			return;
		}
		this.hasAskedForMapPool = true;
		this.RequestArrayDataForPlayedMaps(null);
	}

	// Token: 0x06000599 RID: 1433 RVA: 0x000242E4 File Offset: 0x000224E4
	private void SharePlaylist()
	{
		if (this.hasAskedForPlaylist)
		{
			return;
		}
		this.hasAskedForPlaylist = true;
		this.RequestArrayData(null);
	}

	// Token: 0x0600059A RID: 1434 RVA: 0x000242FD File Offset: 0x000224FD
	private void SaveRandomizerSwapper()
	{
		if (this.hasAskedForWeaponPreset || this.SyncAccessor_weaponPresetMode == VictoryMenu.WeaponPresetMode.None)
		{
			return;
		}
		this.hasAskedForWeaponPreset = true;
		this.RequestWeaponPreset(null);
	}

	// Token: 0x0600059B RID: 1435 RVA: 0x00024320 File Offset: 0x00022520
	[ServerRpc(RequireOwnership = false)]
	private void RequestWeaponPreset(NetworkConnection sender = null)
	{
		this.RpcWriter___Server_RequestWeaponPreset_328543758(sender);
	}

	// Token: 0x0600059C RID: 1436 RVA: 0x00024338 File Offset: 0x00022538
	private static byte[] CompressWeaponPreset(string json)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(json);
		byte[] result;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionLevel.Optimal, true))
			{
				gzipStream.Write(bytes, 0, bytes.Length);
			}
			result = memoryStream.ToArray();
		}
		return result;
	}

	// Token: 0x0600059D RID: 1437 RVA: 0x000243A8 File Offset: 0x000225A8
	private static string DecompressWeaponPreset(byte[] compressedPreset)
	{
		string result;
		using (MemoryStream memoryStream = new MemoryStream(compressedPreset))
		{
			using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Decompress))
			{
				using (StreamReader streamReader = new StreamReader(gzipStream, Encoding.UTF8))
				{
					result = streamReader.ReadToEnd();
				}
			}
		}
		return result;
	}

	// Token: 0x0600059E RID: 1438 RVA: 0x00024420 File Offset: 0x00022620
	[TargetRpc]
	private void GetWeaponPreset(NetworkConnection conn, VictoryMenu.WeaponPresetMode mode, byte[] compressedPreset)
	{
		this.RpcWriter___Target_GetWeaponPreset_1249265777(conn, mode, compressedPreset);
	}

	// Token: 0x0600059F RID: 1439 RVA: 0x0002443F File Offset: 0x0002263F
	[ServerRpc(RequireOwnership = false)]
	public void RequestArrayData(NetworkConnection sender = null)
	{
		this.RpcWriter___Server_RequestArrayData_328543758(sender);
	}

	// Token: 0x060005A0 RID: 1440 RVA: 0x0002444B File Offset: 0x0002264B
	[ServerRpc(RequireOwnership = false)]
	public void RequestArrayDataForPlayedMaps(NetworkConnection sender = null)
	{
		this.RpcWriter___Server_RequestArrayDataForPlayedMaps_328543758(sender);
	}

	// Token: 0x060005A1 RID: 1441 RVA: 0x00024458 File Offset: 0x00022658
	[TargetRpc]
	private void GetPlaylist(NetworkConnection conn, string[] playlist)
	{
		this.RpcWriter___Target_GetPlaylist_2890081366(conn, playlist);
	}

	// Token: 0x060005A2 RID: 1442 RVA: 0x00024474 File Offset: 0x00022674
	[TargetRpc]
	private void GetPlaylistPlayedMaps(NetworkConnection conn, string[] playlist)
	{
		this.RpcWriter___Target_GetPlaylistPlayedMaps_2890081366(conn, playlist);
	}

	// Token: 0x060005A3 RID: 1443 RVA: 0x0002448F File Offset: 0x0002268F
	private void ScrambleTeams()
	{
		GameManager.Instance.ScrambleTeams(this.OriginalTeamSetup);
		PauseManager.Instance.WriteLog("Teams have been mixed");
	}

	// Token: 0x060005A5 RID: 1445 RVA: 0x0002450C File Offset: 0x0002270C
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_VictoryMenu_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_VictoryMenu_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
		this.VotedPlayers.InitializeInstance(this, 1U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, true);
		this.syncVar___weaponPresetMode = new SyncVar<VictoryMenu.WeaponPresetMode>(this, 0U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.weaponPresetMode);
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_VoteRematchServer_328543758));
		base.RegisterServerRpc(1U, new ServerRpcDelegate(this.RpcReader___Server_RequestWeaponPreset_328543758));
		base.RegisterTargetRpc(2U, new ClientRpcDelegate(this.RpcReader___Target_GetWeaponPreset_1249265777));
		base.RegisterServerRpc(3U, new ServerRpcDelegate(this.RpcReader___Server_RequestArrayData_328543758));
		base.RegisterServerRpc(4U, new ServerRpcDelegate(this.RpcReader___Server_RequestArrayDataForPlayedMaps_328543758));
		base.RegisterTargetRpc(5U, new ClientRpcDelegate(this.RpcReader___Target_GetPlaylist_2890081366));
		base.RegisterTargetRpc(6U, new ClientRpcDelegate(this.RpcReader___Target_GetPlaylistPlayedMaps_2890081366));
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___VictoryMenu));
	}

	// Token: 0x060005A6 RID: 1446 RVA: 0x00024634 File Offset: 0x00022834
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_VictoryMenu_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_VictoryMenu_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
		this.syncVar___weaponPresetMode.SetRegistered();
		this.VotedPlayers.SetRegistered();
	}

	// Token: 0x060005A7 RID: 1447 RVA: 0x00024663 File Offset: 0x00022863
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060005A8 RID: 1448 RVA: 0x00024674 File Offset: 0x00022874
	private void RpcWriter___Server_VoteRematchServer_328543758(NetworkConnection sender = null)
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

	// Token: 0x060005A9 RID: 1449 RVA: 0x00024710 File Offset: 0x00022910
	public void RpcLogic___VoteRematchServer_328543758(NetworkConnection sender = null)
	{
		ClientInstance clientInstance = null;
		foreach (ClientInstance clientInstance2 in ClientInstance.playerInstances.Values)
		{
			if (!(clientInstance2.Owner != sender))
			{
				clientInstance = clientInstance2;
				break;
			}
		}
		if (clientInstance == null)
		{
			return;
		}
		if (!this.playersThatCanRequestARestart.Contains(clientInstance.GetComponent<NetworkObject>()))
		{
			return;
		}
		int playerId = clientInstance.PlayerId;
		if (this.VotedPlayers.Contains(playerId))
		{
			this.VotedPlayers.Remove(playerId);
			return;
		}
		this.VotedPlayers.Add(playerId);
	}

	// Token: 0x060005AA RID: 1450 RVA: 0x000247C4 File Offset: 0x000229C4
	private void RpcReader___Server_VoteRematchServer_328543758(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___VoteRematchServer_328543758(conn);
	}

	// Token: 0x060005AB RID: 1451 RVA: 0x000247E8 File Offset: 0x000229E8
	private void RpcWriter___Server_RequestWeaponPreset_328543758(NetworkConnection sender = null)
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

	// Token: 0x060005AC RID: 1452 RVA: 0x00024884 File Offset: 0x00022A84
	private void RpcLogic___RequestWeaponPreset_328543758(NetworkConnection sender = null)
	{
		VictoryMenu.WeaponPresetMode weaponPresetMode = this.SyncAccessor_weaponPresetMode;
		if (weaponPresetMode == VictoryMenu.WeaponPresetMode.Swapper)
		{
			this.GetWeaponPreset(sender, this.SyncAccessor_weaponPresetMode, VictoryMenu.CompressWeaponPreset(JsonUtility.ToJson(WeaponRemapper.SelectedPreset)));
			return;
		}
		if (weaponPresetMode != VictoryMenu.WeaponPresetMode.Randomizer)
		{
			return;
		}
		WeaponPreset obj = new WeaponPreset
		{
			weapons = SpawnerManager.weaponInfo.Values.ToList<WeaponData>()
		};
		this.GetWeaponPreset(sender, this.SyncAccessor_weaponPresetMode, VictoryMenu.CompressWeaponPreset(JsonUtility.ToJson(obj)));
	}

	// Token: 0x060005AD RID: 1453 RVA: 0x000248F4 File Offset: 0x00022AF4
	private void RpcReader___Server_RequestWeaponPreset_328543758(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___RequestWeaponPreset_328543758(conn);
	}

	// Token: 0x060005AE RID: 1454 RVA: 0x00024918 File Offset: 0x00022B18
	private void RpcWriter___Target_GetWeaponPreset_1249265777(NetworkConnection conn, VictoryMenu.WeaponPresetMode mode, byte[] compressedPreset)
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
		writer.Write___VictoryMenu/WeaponPresetModeFishNet.Serializing.Generated(mode);
		writer.WriteBytesAndSize(compressedPreset);
		base.SendTargetRpc(2U, writer, channel, DataOrderType.Default, conn, false, true);
		writer.Store();
	}

	// Token: 0x060005AF RID: 1455 RVA: 0x000249DC File Offset: 0x00022BDC
	private void RpcLogic___GetWeaponPreset_1249265777(NetworkConnection conn, VictoryMenu.WeaponPresetMode mode, byte[] compressedPreset)
	{
		if (!this.hasAskedForWeaponPreset)
		{
			return;
		}
		this.hasAskedForWeaponPreset = false;
		string json = VictoryMenu.DecompressWeaponPreset(compressedPreset);
		string text = "Session " + DateTime.Now.ToString();
		if (mode != VictoryMenu.WeaponPresetMode.Swapper)
		{
			if (mode != VictoryMenu.WeaponPresetMode.Randomizer)
			{
				return;
			}
			WeaponPresetManager.Instance.weaponPresetUtil.Presets[text] = JsonUtility.FromJson<WeaponPreset>(json);
			WeaponPresetManager.Instance.PopulatePresetList();
		}
		else
		{
			WeaponRemapPreset weaponRemapPreset = JsonUtility.FromJson<WeaponRemapPreset>(json);
			weaponRemapPreset.Name = text;
			UnityEngine.Object.FindObjectOfType<WeaponRemapper>(true).AddPreset(weaponRemapPreset);
		}
		SaveLoadSystem.Instance.Save();
		PauseManager.Instance.WriteOfflineLog(text);
		base.gameObject.SetActive(false);
	}

	// Token: 0x060005B0 RID: 1456 RVA: 0x00024A84 File Offset: 0x00022C84
	private void RpcReader___Target_GetWeaponPreset_1249265777(PooledReader PooledReader0, Channel channel)
	{
		VictoryMenu.WeaponPresetMode mode = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___VictoryMenu/WeaponPresetModeFishNet.Serializing.Generateds(PooledReader0);
		byte[] compressedPreset = PooledReader0.ReadBytesAndSizeAllocated();
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___GetWeaponPreset_1249265777(base.LocalConnection, mode, compressedPreset);
	}

	// Token: 0x060005B1 RID: 1457 RVA: 0x00024ACC File Offset: 0x00022CCC
	private void RpcWriter___Server_RequestArrayData_328543758(NetworkConnection sender = null)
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

	// Token: 0x060005B2 RID: 1458 RVA: 0x00024B66 File Offset: 0x00022D66
	public void RpcLogic___RequestArrayData_328543758(NetworkConnection sender = null)
	{
		this.GetPlaylist(sender, SceneMotor.Instance.PlayListMaps.ToArray());
	}

	// Token: 0x060005B3 RID: 1459 RVA: 0x00024B80 File Offset: 0x00022D80
	private void RpcReader___Server_RequestArrayData_328543758(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___RequestArrayData_328543758(conn);
	}

	// Token: 0x060005B4 RID: 1460 RVA: 0x00024BA4 File Offset: 0x00022DA4
	private void RpcWriter___Server_RequestArrayDataForPlayedMaps_328543758(NetworkConnection sender = null)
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
		base.SendServerRpc(4U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060005B5 RID: 1461 RVA: 0x00024C3E File Offset: 0x00022E3E
	public void RpcLogic___RequestArrayDataForPlayedMaps_328543758(NetworkConnection sender = null)
	{
		this.GetPlaylistPlayedMaps(sender, SceneMotor.Instance.PlayedMaps.ToArray<string>());
	}

	// Token: 0x060005B6 RID: 1462 RVA: 0x00024C58 File Offset: 0x00022E58
	private void RpcReader___Server_RequestArrayDataForPlayedMaps_328543758(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___RequestArrayDataForPlayedMaps_328543758(conn);
	}

	// Token: 0x060005B7 RID: 1463 RVA: 0x00024C7C File Offset: 0x00022E7C
	private void RpcWriter___Target_GetPlaylist_2890081366(NetworkConnection conn, string[] playlist)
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
		writer.Write___System.String[]FishNet.Serializing.Generated(playlist);
		base.SendTargetRpc(5U, writer, channel, DataOrderType.Default, conn, false, true);
		writer.Store();
	}

	// Token: 0x060005B8 RID: 1464 RVA: 0x00024D34 File Offset: 0x00022F34
	private void RpcLogic___GetPlaylist_2890081366(NetworkConnection conn, string[] playlist)
	{
		if (!this.hasAskedForPlaylist)
		{
			return;
		}
		MapsManager.Instance.AddPlaylistWithoutUpdate(playlist, "Session " + DateTime.Now.ToString());
		PauseManager.Instance.WriteOfflineLog("Session " + DateTime.Now.ToString());
		base.gameObject.SetActive(false);
		this.hasAskedForPlaylist = false;
	}

	// Token: 0x060005B9 RID: 1465 RVA: 0x00024DA0 File Offset: 0x00022FA0
	private void RpcReader___Target_GetPlaylist_2890081366(PooledReader PooledReader0, Channel channel)
	{
		string[] playlist = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___System.String[]FishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___GetPlaylist_2890081366(base.LocalConnection, playlist);
	}

	// Token: 0x060005BA RID: 1466 RVA: 0x00024DD8 File Offset: 0x00022FD8
	private void RpcWriter___Target_GetPlaylistPlayedMaps_2890081366(NetworkConnection conn, string[] playlist)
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
		writer.Write___System.String[]FishNet.Serializing.Generated(playlist);
		base.SendTargetRpc(6U, writer, channel, DataOrderType.Default, conn, false, true);
		writer.Store();
	}

	// Token: 0x060005BB RID: 1467 RVA: 0x00024E90 File Offset: 0x00023090
	private void RpcLogic___GetPlaylistPlayedMaps_2890081366(NetworkConnection conn, string[] playlist)
	{
		if (!this.hasAskedForMapPool)
		{
			return;
		}
		MapsManager.Instance.AddPlaylistWithoutUpdate(playlist, "Session " + DateTime.Now.ToString());
		PauseManager.Instance.WriteOfflineLog("Session " + DateTime.Now.ToString());
		base.gameObject.SetActive(false);
		this.hasAskedForMapPool = false;
	}

	// Token: 0x060005BC RID: 1468 RVA: 0x00024EFC File Offset: 0x000230FC
	private void RpcReader___Target_GetPlaylistPlayedMaps_2890081366(PooledReader PooledReader0, Channel channel)
	{
		string[] playlist = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___System.String[]FishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___GetPlaylistPlayedMaps_2890081366(base.LocalConnection, playlist);
	}

	// Token: 0x17000077 RID: 119
	// (get) Token: 0x060005BD RID: 1469 RVA: 0x00024F33 File Offset: 0x00023133
	// (set) Token: 0x060005BE RID: 1470 RVA: 0x00024F3B File Offset: 0x0002313B
	public VictoryMenu.WeaponPresetMode SyncAccessor_weaponPresetMode
	{
		get
		{
			return this.weaponPresetMode;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.weaponPresetMode = value;
			}
			this.syncVar___weaponPresetMode.SetValue(value, value);
		}
	}

	// Token: 0x060005BF RID: 1471 RVA: 0x00024F70 File Offset: 0x00023170
	public virtual bool ReadSyncVar___VictoryMenu(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 != 0U)
		{
			return false;
		}
		if (PooledReader0 == null)
		{
			this.sync___set_value_weaponPresetMode(this.syncVar___weaponPresetMode.GetValue(true), true);
			return true;
		}
		VictoryMenu.WeaponPresetMode value = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___VictoryMenu/WeaponPresetModeFishNet.Serializing.Generateds(PooledReader0);
		this.sync___set_value_weaponPresetMode(value, Boolean2);
		return true;
	}

	// Token: 0x060005C0 RID: 1472 RVA: 0x00024FC2 File Offset: 0x000231C2
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		base.Awake();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060005C1 RID: 1473 RVA: 0x000023BA File Offset: 0x000005BA
	public override void Awake___UserLogic()
	{
	}

	// Token: 0x04000555 RID: 1365
	[SerializeField]
	private InputAction menu;

	// Token: 0x04000556 RID: 1366
	[SerializeField]
	private InputAction menu2;

	// Token: 0x04000557 RID: 1367
	[SerializeField]
	private bool returnMenu;

	// Token: 0x04000558 RID: 1368
	[SerializeField]
	private bool restartGame;

	// Token: 0x04000559 RID: 1369
	[SerializeField]
	private bool quitGame;

	// Token: 0x0400055A RID: 1370
	[SerializeField]
	private bool savePlaylist;

	// Token: 0x0400055B RID: 1371
	[SerializeField]
	private bool saveRandomizerSwapper;

	// Token: 0x0400055C RID: 1372
	[SerializeField]
	private bool sharePlaylist;

	// Token: 0x0400055D RID: 1373
	[SerializeField]
	private bool scrambleTeams;

	// Token: 0x0400055E RID: 1374
	private Vector3 restPos;

	// Token: 0x0400055F RID: 1375
	[SerializeField]
	private float focusOffset = 0.15f;

	// Token: 0x04000560 RID: 1376
	[SerializeField]
	private float pressOffset = 0.33f;

	// Token: 0x04000561 RID: 1377
	[SerializeField]
	private float moveSpeed = 12f;

	// Token: 0x04000562 RID: 1378
	[Space]
	[SerializeField]
	private GameObject textObject;

	// Token: 0x04000563 RID: 1379
	[SerializeField]
	private TMP_Text saveRandomizerSwapperText;

	// Token: 0x04000564 RID: 1380
	[SerializeField]
	private TMP_Text voteRematchText;

	// Token: 0x04000565 RID: 1381
	[SerializeField]
	private TMP_Text playersText;

	// Token: 0x04000566 RID: 1382
	private bool act;

	// Token: 0x04000567 RID: 1383
	private bool focused;

	// Token: 0x04000568 RID: 1384
	[SyncVar]
	public VictoryMenu.WeaponPresetMode weaponPresetMode;

	// Token: 0x04000569 RID: 1385
	private bool hasAskedForWeaponPreset;

	// Token: 0x0400056A RID: 1386
	private HashSet<NetworkObject> playersThatCanRequestARestart = new HashSet<NetworkObject>();

	// Token: 0x0400056B RID: 1387
	private bool rematch = true;

	// Token: 0x0400056C RID: 1388
	[SyncObject]
	private readonly SyncList<int> VotedPlayers = new SyncList<int>();

	// Token: 0x0400056D RID: 1389
	public bool hasAskedForMapPool;

	// Token: 0x0400056E RID: 1390
	public bool hasAskedForPlaylist;

	// Token: 0x0400056F RID: 1391
	private Dictionary<int, List<int>> OriginalTeamSetup = new Dictionary<int, List<int>>();

	// Token: 0x04000570 RID: 1392
	public SyncVar<VictoryMenu.WeaponPresetMode> syncVar___weaponPresetMode;

	// Token: 0x04000571 RID: 1393
	private bool dll;

	// Token: 0x04000572 RID: 1394
	private bool dll;

	// Token: 0x02000089 RID: 137
	public enum WeaponPresetMode
	{
		// Token: 0x04000574 RID: 1396
		None,
		// Token: 0x04000575 RID: 1397
		Swapper,
		// Token: 0x04000576 RID: 1398
		Randomizer
	}
}
