using System;
using System.Collections;
using System.Collections.Generic;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Managing.Scened;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Object.Synchronizing;
using FishNet.Serializing;
using FishNet.Transporting;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x0200016B RID: 363
public class SceneMotor : NetworkBehaviour
{
	// Token: 0x06000FE9 RID: 4073 RVA: 0x000677C4 File Offset: 0x000659C4
	public void IncrementScene()
	{
		this.sync___set_value_sceneIndex(this.SyncAccessor_sceneIndex + 1, true);
	}

	// Token: 0x06000FEA RID: 4074 RVA: 0x000677D5 File Offset: 0x000659D5
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000FEB RID: 4075 RVA: 0x000677E9 File Offset: 0x000659E9
	private void OnEnable()
	{
		InstanceFinder.SceneManager.OnLoadStart += this.OnLoadSceneStart;
		InstanceFinder.SceneManager.OnLoadEnd += this.OnLoadSceneEnd;
	}

	// Token: 0x06000FEC RID: 4076 RVA: 0x00067818 File Offset: 0x00065A18
	private void Start()
	{
		base.StartCoroutine(this.CanLoadIntoSceneEnable());
		if (SteamLobby.Instance.isInExplorationMap)
		{
			return;
		}
		MapSelection.Instance.InitiateMaps();
		this.roundAmountDropdown = GameObject.Find("RoundAmount").GetComponent<TMP_Dropdown>();
		this.OnRoundAmountChange();
		this.roundAmountDropdown.onValueChanged.AddListener(delegate(int <p0>)
		{
			this.OnRoundAmountChange();
		});
	}

	// Token: 0x06000FED RID: 4077 RVA: 0x00067880 File Offset: 0x00065A80
	private IEnumerator CanLoadIntoSceneEnable()
	{
		yield return new WaitForSeconds(0.1f);
		this.canLoadIntoScene = true;
		yield break;
	}

	// Token: 0x06000FEE RID: 4078 RVA: 0x0006788F File Offset: 0x00065A8F
	public void OnRoundAmountChange()
	{
		this.roundAmountDropdown = GameObject.Find("RoundAmount").GetComponent<TMP_Dropdown>();
		if (InstanceFinder.NetworkManager.IsServer)
		{
			this.CmdChangeRoundAmount();
		}
	}

	// Token: 0x06000FEF RID: 4079 RVA: 0x000678B8 File Offset: 0x00065AB8
	public string GetNextMap()
	{
		string text = this.PlayListMapsQueue.Dequeue();
		this.PlayListMapsQueue.Enqueue(text);
		return text;
	}

	// Token: 0x06000FF0 RID: 4080 RVA: 0x000678DE File Offset: 0x00065ADE
	[ServerRpc(RunLocally = true, RequireOwnership = false)]
	public void CmdChangeRoundAmount()
	{
		this.RpcWriter___Server_CmdChangeRoundAmount_2166136261();
		this.RpcLogic___CmdChangeRoundAmount_2166136261();
	}

	// Token: 0x06000FF1 RID: 4081 RVA: 0x000678EC File Offset: 0x00065AEC
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.M) && Input.GetKey(KeyCode.LeftControl) && Application.isEditor)
		{
			this.ChangeNetworkScene();
		}
		if (SceneMotor.Instance._loaderCanvas.activeSelf && Camera.main == null && !this.inLoadingScreen)
		{
			SceneMotor.Instance._loaderCanvas.SetActive(false);
		}
		if (this.explorationText.activeSelf != this.testMap)
		{
			this.explorationText.SetActive(this.testMap);
		}
	}

	// Token: 0x06000FF2 RID: 4082 RVA: 0x00067978 File Offset: 0x00065B78
	public void ChangeNetworkScene()
	{
		MapsManager.Instance.inExplorationMap = false;
		if (this.firstToXWins)
		{
			using (List<NetworkObject>.Enumerator enumerator = SteamLobby.Instance.players.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					NetworkObject networkObject = enumerator.Current;
					int playerId = networkObject.GetComponent<ClientInstance>().PlayerId;
					int teamId = ScoreManager.Instance.GetTeamId(playerId);
					if (ScoreManager.Instance.GetPoints(teamId) >= this.SyncAccessor_roundAmount)
					{
						GameManager.Instance.CompetitiveMatchEnded(teamId);
						this.ServerEndGameScene();
						return;
					}
				}
				goto IL_94;
			}
		}
		if (this.SyncAccessor_sceneIndex == 0)
		{
			this.ServerEndGameScene();
			return;
		}
		IL_94:
		this.PlayedMaps.Add(this.currentSceneName);
		this.currentSceneName = this.GetNextMap();
		if (this.currentSceneName == UnityEngine.SceneManagement.SceneManager.GetActiveScene().name)
		{
			SceneLoadData sceneLoadData = new SceneLoadData("EmptyScene");
			sceneLoadData.ReplaceScenes = ReplaceOption.All;
			InstanceFinder.SceneManager.LoadGlobalScenes(sceneLoadData);
		}
		SceneLoadData sceneLoadData2 = new SceneLoadData(this.currentSceneName);
		sceneLoadData2.ReplaceScenes = ReplaceOption.All;
		InstanceFinder.SceneManager.LoadGlobalScenes(sceneLoadData2);
		SceneMotor.Instance.ChangeSceneId();
	}

	// Token: 0x06000FF3 RID: 4083 RVA: 0x00067AAC File Offset: 0x00065CAC
	public void ServerStartGameScene()
	{
		bool flag = false;
		int teamId = ScoreManager.Instance.GetTeamId(ClientInstance.playerInstances[0].PlayerId);
		for (int i = 0; i < 4; i++)
		{
			if (ClientInstance.playerInstances.ContainsKey(i) && ScoreManager.Instance.GetTeamId(ClientInstance.playerInstances[i].PlayerId) != teamId)
			{
				flag = true;
				break;
			}
		}
		if (SceneMotor.Instance.PlayListMaps.Count == 0)
		{
			PauseManager.Instance.WriteOfflineLog("No Maps selected !");
			return;
		}
		if (!flag && GameManager.Instance.SyncAccessor_playingTeams && ClientInstance.playerInstances.Count > 1)
		{
			PauseManager.Instance.WriteLog("All Players are in the same Team !");
			return;
		}
		this.currentSceneName = this.GetNextMap();
		this.PlayedMaps.Clear();
		this.PlayedMaps.Add(this.currentSceneName);
		GameManager.Instance.StartGame();
		SceneLoadData sceneLoadData = new SceneLoadData(this.currentSceneName);
		sceneLoadData.ReplaceScenes = ReplaceOption.All;
		InstanceFinder.SceneManager.LoadGlobalScenes(sceneLoadData);
		SceneMotor.Instance.ChangeSceneId();
	}

	// Token: 0x06000FF4 RID: 4084 RVA: 0x00067BB8 File Offset: 0x00065DB8
	public void ServerRestartGameScene()
	{
		this.currentSceneName = this.GetNextMap();
		this.PlayedMaps.Clear();
		this.PlayedMaps.Add(this.currentSceneName);
		GameManager.Instance.StartGame();
		SceneLoadData sceneLoadData = new SceneLoadData(this.currentSceneName);
		sceneLoadData.ReplaceScenes = ReplaceOption.All;
		InstanceFinder.SceneManager.LoadGlobalScenes(sceneLoadData);
		SceneMotor.Instance.ResetSceneId(null);
	}

	// Token: 0x06000FF5 RID: 4085 RVA: 0x00067C24 File Offset: 0x00065E24
	public void ServerEndGameScene()
	{
		SceneLoadData sceneLoadData = new SceneLoadData(this.victoryScene);
		sceneLoadData.ReplaceScenes = ReplaceOption.All;
		InstanceFinder.SceneManager.LoadGlobalScenes(sceneLoadData);
		SceneMotor.Instance.ChangeSceneId();
	}

	// Token: 0x06000FF6 RID: 4086 RVA: 0x00067C5C File Offset: 0x00065E5C
	public void ServerLeaveGameScene()
	{
		SceneLoadData sceneLoadData = new SceneLoadData("MainMenu");
		sceneLoadData.ReplaceScenes = ReplaceOption.All;
		InstanceFinder.SceneManager.LoadGlobalScenes(sceneLoadData);
	}

	// Token: 0x06000FF7 RID: 4087 RVA: 0x0005D8F6 File Offset: 0x0005BAF6
	public void ClientLeaveGameScene()
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
	}

	// Token: 0x06000FF8 RID: 4088 RVA: 0x00067C86 File Offset: 0x00065E86
	[ServerRpc(RequireOwnership = false)]
	private void ChangeSceneId()
	{
		this.RpcWriter___Server_ChangeSceneId_2166136261();
	}

	// Token: 0x06000FF9 RID: 4089 RVA: 0x00067C8E File Offset: 0x00065E8E
	[ServerRpc(RequireOwnership = false)]
	public void ResetSceneId(NetworkConnection conn = null)
	{
		this.RpcWriter___Server_ResetSceneId_328543758(conn);
	}

	// Token: 0x06000FFA RID: 4090 RVA: 0x00067C9A File Offset: 0x00065E9A
	[ServerRpc(RequireOwnership = false)]
	public void SetSceneIdToZero(NetworkConnection conn = null)
	{
		this.RpcWriter___Server_SetSceneIdToZero_328543758(conn);
	}

	// Token: 0x06000FFB RID: 4091 RVA: 0x00067CA6 File Offset: 0x00065EA6
	[ServerRpc(RequireOwnership = false)]
	private void CloseScene(string sceneToClose, NetworkConnection conn = null)
	{
		this.RpcWriter___Server_CloseScene_2943234052(sceneToClose, conn);
	}

	// Token: 0x06000FFC RID: 4092 RVA: 0x00067CB6 File Offset: 0x00065EB6
	[ObserversRpc]
	private void CloseScenesObserver(string sceneToClose)
	{
		this.RpcWriter___Observers_CloseScenesObserver_3615296227(sceneToClose);
	}

	// Token: 0x06000FFD RID: 4093 RVA: 0x00067CC4 File Offset: 0x00065EC4
	public void Shuffle(List<string> texts)
	{
		for (int i = 0; i < texts.Count; i++)
		{
			string value = texts[i];
			int index = UnityEngine.Random.Range(i, texts.Count);
			texts[i] = texts[index];
			texts[index] = value;
		}
	}

	// Token: 0x06000FFE RID: 4094 RVA: 0x00067D0D File Offset: 0x00065F0D
	[ServerRpc(RunLocally = true)]
	public void ReturnMenuServer()
	{
		this.RpcWriter___Server_ReturnMenuServer_2166136261();
		this.RpcLogic___ReturnMenuServer_2166136261();
	}

	// Token: 0x06000FFF RID: 4095 RVA: 0x00067D1B File Offset: 0x00065F1B
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void ReturnMenuObservers()
	{
		this.RpcWriter___Observers_ReturnMenuObservers_2166136261();
		this.RpcLogic___ReturnMenuObservers_2166136261();
	}

	// Token: 0x06001000 RID: 4096 RVA: 0x00067D2C File Offset: 0x00065F2C
	[ServerRpc(RequireOwnership = false)]
	public void LeaveMatchForAll(NetworkConnection conn = null)
	{
		this.RpcWriter___Server_LeaveMatchForAll_328543758(conn);
	}

	// Token: 0x06001001 RID: 4097 RVA: 0x00067D43 File Offset: 0x00065F43
	public void OnLoadSceneStart(SceneLoadStartEventArgs args)
	{
		if (!this.canLoadIntoScene)
		{
			return;
		}
		this.inLoadingScreen = true;
		SceneMotor.Instance._loaderCanvas.SetActive(true);
	}

	// Token: 0x06001002 RID: 4098 RVA: 0x00067D65 File Offset: 0x00065F65
	public void ShowLoadingScreen()
	{
		SceneMotor.Instance._loaderCanvas.SetActive(true);
	}

	// Token: 0x06001003 RID: 4099 RVA: 0x00067D77 File Offset: 0x00065F77
	public void OnLoadSceneEnd(SceneLoadEndEventArgs args)
	{
		SceneMotor.Instance.StartCoroutine(SceneMotor.Instance.DelayLoad());
	}

	// Token: 0x06001004 RID: 4100 RVA: 0x00067D8E File Offset: 0x00065F8E
	private IEnumerator DelayLoad()
	{
		yield return new WaitForSeconds(0.25f);
		this.inLoadingScreen = false;
		SceneMotor.Instance._loaderCanvas.SetActive(false);
		yield break;
	}

	// Token: 0x06001005 RID: 4101 RVA: 0x00067D9D File Offset: 0x00065F9D
	public IEnumerator StartGameClients()
	{
		yield return new WaitForSeconds(1.2f);
		SceneMotor.Instance._loaderCanvas.SetActive(false);
		yield break;
	}

	// Token: 0x06001006 RID: 4102 RVA: 0x00067DA8 File Offset: 0x00065FA8
	[ServerRpc(RequireOwnership = false)]
	public void EnterScene(string sceneName, NetworkConnection conn = null)
	{
		this.RpcWriter___Server_EnterScene_2943234052(sceneName, conn);
	}

	// Token: 0x06001007 RID: 4103 RVA: 0x00067DC3 File Offset: 0x00065FC3
	[ObserversRpc]
	private void EnterSceneForAll()
	{
		this.RpcWriter___Observers_EnterSceneForAll_2166136261();
	}

	// Token: 0x0600100A RID: 4106 RVA: 0x00067E14 File Offset: 0x00066014
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_SceneMotor_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_SceneMotor_Assembly-CSharp.dll = true;
		this.syncVar___roundAmount = new SyncVar<int>(this, 1U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.roundAmount);
		this.syncVar___sceneIndex = new SyncVar<int>(this, 0U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.sceneIndex);
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_CmdChangeRoundAmount_2166136261));
		base.RegisterServerRpc(1U, new ServerRpcDelegate(this.RpcReader___Server_ChangeSceneId_2166136261));
		base.RegisterServerRpc(2U, new ServerRpcDelegate(this.RpcReader___Server_ResetSceneId_328543758));
		base.RegisterServerRpc(3U, new ServerRpcDelegate(this.RpcReader___Server_SetSceneIdToZero_328543758));
		base.RegisterServerRpc(4U, new ServerRpcDelegate(this.RpcReader___Server_CloseScene_2943234052));
		base.RegisterObserversRpc(5U, new ClientRpcDelegate(this.RpcReader___Observers_CloseScenesObserver_3615296227));
		base.RegisterServerRpc(6U, new ServerRpcDelegate(this.RpcReader___Server_ReturnMenuServer_2166136261));
		base.RegisterObserversRpc(7U, new ClientRpcDelegate(this.RpcReader___Observers_ReturnMenuObservers_2166136261));
		base.RegisterServerRpc(8U, new ServerRpcDelegate(this.RpcReader___Server_LeaveMatchForAll_328543758));
		base.RegisterServerRpc(9U, new ServerRpcDelegate(this.RpcReader___Server_EnterScene_2943234052));
		base.RegisterObserversRpc(10U, new ClientRpcDelegate(this.RpcReader___Observers_EnterSceneForAll_2166136261));
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___SceneMotor));
	}

	// Token: 0x0600100B RID: 4107 RVA: 0x00067F97 File Offset: 0x00066197
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_SceneMotor_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_SceneMotor_Assembly-CSharp.dll = true;
		this.syncVar___roundAmount.SetRegistered();
		this.syncVar___sceneIndex.SetRegistered();
	}

	// Token: 0x0600100C RID: 4108 RVA: 0x00067FC0 File Offset: 0x000661C0
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600100D RID: 4109 RVA: 0x00067FD0 File Offset: 0x000661D0
	private void RpcWriter___Server_CmdChangeRoundAmount_2166136261()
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

	// Token: 0x0600100E RID: 4110 RVA: 0x0006806A File Offset: 0x0006626A
	public void RpcLogic___CmdChangeRoundAmount_2166136261()
	{
		this.sync___set_value_roundAmount(this.roundAmountDropdown.value + 2, true);
	}

	// Token: 0x0600100F RID: 4111 RVA: 0x00068080 File Offset: 0x00066280
	private void RpcReader___Server_CmdChangeRoundAmount_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___CmdChangeRoundAmount_2166136261();
	}

	// Token: 0x06001010 RID: 4112 RVA: 0x000680B0 File Offset: 0x000662B0
	private void RpcWriter___Server_ChangeSceneId_2166136261()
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

	// Token: 0x06001011 RID: 4113 RVA: 0x0006814A File Offset: 0x0006634A
	private void RpcLogic___ChangeSceneId_2166136261()
	{
		SceneMotor.Instance.IncrementScene();
	}

	// Token: 0x06001012 RID: 4114 RVA: 0x00068158 File Offset: 0x00066358
	private void RpcReader___Server_ChangeSceneId_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___ChangeSceneId_2166136261();
	}

	// Token: 0x06001013 RID: 4115 RVA: 0x00068178 File Offset: 0x00066378
	private void RpcWriter___Server_ResetSceneId_328543758(NetworkConnection conn = null)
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
		base.SendServerRpc(2U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06001014 RID: 4116 RVA: 0x00068212 File Offset: 0x00066412
	public void RpcLogic___ResetSceneId_328543758(NetworkConnection conn = null)
	{
		if (conn == null || !conn.IsHost)
		{
			return;
		}
		SceneMotor.Instance.sync___set_value_sceneIndex(1, true);
	}

	// Token: 0x06001015 RID: 4117 RVA: 0x00068234 File Offset: 0x00066434
	private void RpcReader___Server_ResetSceneId_328543758(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___ResetSceneId_328543758(conn);
	}

	// Token: 0x06001016 RID: 4118 RVA: 0x00068258 File Offset: 0x00066458
	private void RpcWriter___Server_SetSceneIdToZero_328543758(NetworkConnection conn = null)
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

	// Token: 0x06001017 RID: 4119 RVA: 0x000682F2 File Offset: 0x000664F2
	public void RpcLogic___SetSceneIdToZero_328543758(NetworkConnection conn = null)
	{
		if (conn == null || !conn.IsHost)
		{
			return;
		}
		SceneMotor.Instance.sync___set_value_sceneIndex(0, true);
	}

	// Token: 0x06001018 RID: 4120 RVA: 0x00068314 File Offset: 0x00066514
	private void RpcReader___Server_SetSceneIdToZero_328543758(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___SetSceneIdToZero_328543758(conn);
	}

	// Token: 0x06001019 RID: 4121 RVA: 0x00068338 File Offset: 0x00066538
	private void RpcWriter___Server_CloseScene_2943234052(string sceneToClose, NetworkConnection conn = null)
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
		writer.WriteString(sceneToClose);
		base.SendServerRpc(4U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x0600101A RID: 4122 RVA: 0x000683DF File Offset: 0x000665DF
	private void RpcLogic___CloseScene_2943234052(string sceneToClose, NetworkConnection conn = null)
	{
		if (conn == null || !conn.IsHost)
		{
			return;
		}
		this.CloseScenesObserver(sceneToClose);
	}

	// Token: 0x0600101B RID: 4123 RVA: 0x000683FC File Offset: 0x000665FC
	private void RpcReader___Server_CloseScene_2943234052(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		string sceneToClose = PooledReader0.ReadString();
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___CloseScene_2943234052(sceneToClose, conn);
	}

	// Token: 0x0600101C RID: 4124 RVA: 0x00068434 File Offset: 0x00066634
	private void RpcWriter___Observers_CloseScenesObserver_3615296227(string sceneToClose)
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
		writer.WriteString(sceneToClose);
		base.SendObserversRpc(5U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x0600101D RID: 4125 RVA: 0x000684EA File Offset: 0x000666EA
	private void RpcLogic___CloseScenesObserver_3615296227(string sceneToClose)
	{
		UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(sceneToClose);
	}

	// Token: 0x0600101E RID: 4126 RVA: 0x000684F4 File Offset: 0x000666F4
	private void RpcReader___Observers_CloseScenesObserver_3615296227(PooledReader PooledReader0, Channel channel)
	{
		string sceneToClose = PooledReader0.ReadString();
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___CloseScenesObserver_3615296227(sceneToClose);
	}

	// Token: 0x0600101F RID: 4127 RVA: 0x00068528 File Offset: 0x00066728
	private void RpcWriter___Server_ReturnMenuServer_2166136261()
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
		base.SendServerRpc(6U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06001020 RID: 4128 RVA: 0x0006861C File Offset: 0x0006681C
	public void RpcLogic___ReturnMenuServer_2166136261()
	{
		this.ReturnMenuObservers();
	}

	// Token: 0x06001021 RID: 4129 RVA: 0x00068624 File Offset: 0x00066824
	private void RpcReader___Server_ReturnMenuServer_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___ReturnMenuServer_2166136261();
	}

	// Token: 0x06001022 RID: 4130 RVA: 0x00068664 File Offset: 0x00066864
	private void RpcWriter___Observers_ReturnMenuObservers_2166136261()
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
		base.SendObserversRpc(7U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06001023 RID: 4131 RVA: 0x0005D8F6 File Offset: 0x0005BAF6
	private void RpcLogic___ReturnMenuObservers_2166136261()
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
	}

	// Token: 0x06001024 RID: 4132 RVA: 0x00068710 File Offset: 0x00066910
	private void RpcReader___Observers_ReturnMenuObservers_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___ReturnMenuObservers_2166136261();
	}

	// Token: 0x06001025 RID: 4133 RVA: 0x0006873C File Offset: 0x0006693C
	private void RpcWriter___Server_LeaveMatchForAll_328543758(NetworkConnection conn = null)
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
		base.SendServerRpc(8U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06001026 RID: 4134 RVA: 0x000687D8 File Offset: 0x000669D8
	public void RpcLogic___LeaveMatchForAll_328543758(NetworkConnection conn = null)
	{
		if ((conn == null || !conn.IsHost) && SteamLobby.Instance.players.Count > 2)
		{
			return;
		}
		SceneLoadData sceneLoadData = new SceneLoadData("MainMenu");
		sceneLoadData.ReplaceScenes = ReplaceOption.All;
		InstanceFinder.SceneManager.LoadGlobalScenes(sceneLoadData);
		this.SetSceneIdToZero(null);
	}

	// Token: 0x06001027 RID: 4135 RVA: 0x00068830 File Offset: 0x00066A30
	private void RpcReader___Server_LeaveMatchForAll_328543758(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___LeaveMatchForAll_328543758(conn);
	}

	// Token: 0x06001028 RID: 4136 RVA: 0x00068854 File Offset: 0x00066A54
	private void RpcWriter___Server_EnterScene_2943234052(string sceneName, NetworkConnection conn = null)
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
		writer.WriteString(sceneName);
		base.SendServerRpc(9U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06001029 RID: 4137 RVA: 0x000688FC File Offset: 0x00066AFC
	public void RpcLogic___EnterScene_2943234052(string sceneName, NetworkConnection conn = null)
	{
		if (conn == null || !conn.IsHost)
		{
			return;
		}
		this.EnterSceneForAll();
		if (SteamLobby.Instance.players.Count > 1)
		{
			SceneLoadData sceneLoadData = new SceneLoadData(sceneName);
			sceneLoadData.ReplaceScenes = ReplaceOption.All;
			InstanceFinder.SceneManager.LoadGlobalScenes(sceneLoadData);
			return;
		}
		UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync("MainMenu");
		SceneLookupData preferredActiveScene = new SceneLookupData
		{
			Name = sceneName
		};
		SceneLoadData sceneLoadData2 = new SceneLoadData(sceneName);
		sceneLoadData2.PreferredActiveScene = preferredActiveScene;
		sceneLoadData2.ReplaceScenes = ReplaceOption.All;
		InstanceFinder.SceneManager.LoadConnectionScenes(LobbyController.Instance.LocalPlayerController.Owner, sceneLoadData2);
	}

	// Token: 0x0600102A RID: 4138 RVA: 0x00068994 File Offset: 0x00066B94
	private void RpcReader___Server_EnterScene_2943234052(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		string sceneName = PooledReader0.ReadString();
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___EnterScene_2943234052(sceneName, conn);
	}

	// Token: 0x0600102B RID: 4139 RVA: 0x000689CC File Offset: 0x00066BCC
	private void RpcWriter___Observers_EnterSceneForAll_2166136261()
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
		base.SendObserversRpc(10U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x0600102C RID: 4140 RVA: 0x00068A75 File Offset: 0x00066C75
	private void RpcLogic___EnterSceneForAll_2166136261()
	{
		this.testMap = true;
	}

	// Token: 0x0600102D RID: 4141 RVA: 0x00068A80 File Offset: 0x00066C80
	private void RpcReader___Observers_EnterSceneForAll_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___EnterSceneForAll_2166136261();
	}

	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x0600102E RID: 4142 RVA: 0x00068AA0 File Offset: 0x00066CA0
	// (set) Token: 0x0600102F RID: 4143 RVA: 0x00068AA8 File Offset: 0x00066CA8
	public int SyncAccessor_sceneIndex
	{
		get
		{
			return this.sceneIndex;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.sceneIndex = value;
			}
			this.syncVar___sceneIndex.SetValue(value, value);
		}
	}

	// Token: 0x06001030 RID: 4144 RVA: 0x00068AE0 File Offset: 0x00066CE0
	public virtual bool ReadSyncVar___SceneMotor(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 == 1U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_roundAmount(this.syncVar___roundAmount.GetValue(true), true);
				return true;
			}
			int value = PooledReader0.ReadInt32(AutoPackType.Packed);
			this.sync___set_value_roundAmount(value, Boolean2);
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
				this.sync___set_value_sceneIndex(this.syncVar___sceneIndex.GetValue(true), true);
				return true;
			}
			int value2 = PooledReader0.ReadInt32(AutoPackType.Packed);
			this.sync___set_value_sceneIndex(value2, Boolean2);
			return true;
		}
	}

	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x06001031 RID: 4145 RVA: 0x00068B80 File Offset: 0x00066D80
	// (set) Token: 0x06001032 RID: 4146 RVA: 0x00068B88 File Offset: 0x00066D88
	public int SyncAccessor_roundAmount
	{
		get
		{
			return this.roundAmount;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.roundAmount = value;
			}
			this.syncVar___roundAmount.SetValue(value, value);
		}
	}

	// Token: 0x06001033 RID: 4147 RVA: 0x00068BBD File Offset: 0x00066DBD
	public virtual void Awake___UserLogic()
	{
		SceneMotor.Instance = this;
	}

	// Token: 0x04000E47 RID: 3655
	public static SceneMotor Instance;

	// Token: 0x04000E48 RID: 3656
	public bool firstToXWins;

	// Token: 0x04000E49 RID: 3657
	[Space]
	[SerializeField]
	public readonly List<string> PlayListMaps = new List<string>();

	// Token: 0x04000E4A RID: 3658
	public readonly Queue<string> PlayListMapsQueue = new Queue<string>();

	// Token: 0x04000E4B RID: 3659
	public readonly HashSet<string> PlayedMaps = new HashSet<string>();

	// Token: 0x04000E4C RID: 3660
	public List<string> mapsPlayed = new List<string>();

	// Token: 0x04000E4D RID: 3661
	[SerializeField]
	private string victoryScene = "VictoryScene";

	// Token: 0x04000E4E RID: 3662
	[SyncVar]
	public int sceneIndex;

	// Token: 0x04000E4F RID: 3663
	private string currentSceneName;

	// Token: 0x04000E50 RID: 3664
	[SerializeField]
	public GameObject _loaderCanvas;

	// Token: 0x04000E51 RID: 3665
	[SerializeField]
	public TextMeshProUGUI sceneText;

	// Token: 0x04000E52 RID: 3666
	private TMP_Dropdown roundAmountDropdown;

	// Token: 0x04000E53 RID: 3667
	[SyncVar]
	public int roundAmount;

	// Token: 0x04000E54 RID: 3668
	private bool canLoadIntoScene;

	// Token: 0x04000E55 RID: 3669
	[Space]
	[SerializeField]
	private GameObject explorationText;

	// Token: 0x04000E56 RID: 3670
	public bool inLoadingScreen;

	// Token: 0x04000E57 RID: 3671
	public bool testMap;

	// Token: 0x04000E58 RID: 3672
	public SyncVar<int> syncVar___sceneIndex;

	// Token: 0x04000E59 RID: 3673
	public SyncVar<int> syncVar___roundAmount;

	// Token: 0x04000E5A RID: 3674
	private bool dll;

	// Token: 0x04000E5B RID: 3675
	private bool dll;
}
