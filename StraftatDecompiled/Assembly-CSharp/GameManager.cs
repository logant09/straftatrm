using System;
using System.Collections;
using System.Collections.Generic;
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
using Steamworks;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020000ED RID: 237
public class GameManager : NetworkBehaviour
{
	// Token: 0x06000C04 RID: 3076 RVA: 0x00053C73 File Offset: 0x00051E73
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000C05 RID: 3077 RVA: 0x00053C87 File Offset: 0x00051E87
	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		if (scene.name == this.MainMenuSceneName)
		{
			this.ResetGame();
		}
	}

	// Token: 0x06000C06 RID: 3078 RVA: 0x00053CA4 File Offset: 0x00051EA4
	public void ResetGame()
	{
		Settings instance = Settings.Instance;
		if (instance != null)
		{
			instance.ResetAchievementGame();
		}
		this.competitiveMatch = null;
		ScoreManager.Instance.ResetScores();
		ScoreManager.Instance.ResetRound();
		if (this.waitForDrawCoroutine != null)
		{
			base.StopCoroutine(this.waitForDrawCoroutine);
		}
		this.waitForDrawCoroutine = null;
		this.alivePlayers.Clear();
		this.recentDeaths.Clear();
		this.timeTillStart = 4.2949673E+09f;
		this.sync___set_value_roundWasWon(false, true);
		if (base.IsServer)
		{
			this.sync___set_value_currentTakeGeneration(this.SyncAccessor_currentTakeGeneration + 1U, true);
		}
	}

	// Token: 0x06000C07 RID: 3079 RVA: 0x00053D37 File Offset: 0x00051F37
	[ServerRpc(RequireOwnership = false)]
	public void PlayerDied(int playerId, uint spawnGeneration)
	{
		this.RpcWriter___Server_PlayerDied_3140630784(playerId, spawnGeneration);
	}

	// Token: 0x06000C08 RID: 3080 RVA: 0x00053D48 File Offset: 0x00051F48
	private void RecordPlayerDeath(int playerId, uint spawnGeneration)
	{
		if (PauseManager.Instance && (PauseManager.Instance.inMainMenu || PauseManager.Instance.inVictoryMenu))
		{
			return;
		}
		if (spawnGeneration != this.SyncAccessor_currentTakeGeneration)
		{
			return;
		}
		if (this.alivePlayers.Contains(playerId))
		{
			this.alivePlayers.Remove(playerId);
		}
		this.recentDeaths.Add(new Death
		{
			PlayerId = playerId,
			TimeOfDeath = Time.time
		});
		if (this.GetAliveTeams().Length <= 1 && this.waitForDrawCoroutine == null)
		{
			this.waitForDrawCoroutine = base.StartCoroutine(this.WaitForDraw());
		}
	}

	// Token: 0x06000C09 RID: 3081 RVA: 0x00053DEC File Offset: 0x00051FEC
	private void Start()
	{
		if (base.IsServer)
		{
			if (SpawnerManager.Instance != null && RNGWeaponButton.toggle != null)
			{
				SpawnerManager.Instance.sync___set_value_randomiseWeapons(RNGWeaponButton.toggle.isOn, true);
			}
			this.sync___set_value_EnemyOutlinesEnabled(SteamLobby.Instance.enemyOutlineToggle.isOn, true);
			this.sync___set_value_FriendlyFireEnabled(SteamLobby.Instance.friendlyFireToggle.isOn, true);
		}
	}

	// Token: 0x06000C0A RID: 3082 RVA: 0x00053E5C File Offset: 0x0005205C
	public void StartGame()
	{
		this.ResetGame();
		if (base.IsServer)
		{
			if (SpawnerManager.Instance != null && RNGWeaponButton.toggle != null)
			{
				SpawnerManager.Instance.sync___set_value_randomiseWeapons(RNGWeaponButton.toggle.isOn, true);
			}
			this.sync___set_value_EnemyOutlinesEnabled(SteamLobby.Instance.enemyOutlineToggle.isOn, true);
			this.sync___set_value_FriendlyFireEnabled(SteamLobby.Instance.friendlyFireToggle.isOn, true);
			this.ConnectionsToStartGame.Clear();
			foreach (NetworkConnection item in base.Observers)
			{
				this.ConnectionsToStartGame.Add(item);
			}
			this.NetworkConnectionsReady.Clear();
			this.StartCompetitiveMatchTracking();
		}
	}

	// Token: 0x06000C0B RID: 3083 RVA: 0x00053F40 File Offset: 0x00052140
	private void StartCompetitiveMatchTracking()
	{
		if (SpawnerManager.Instance && SpawnerManager.Instance.SyncAccessor_randomiseWeapons)
		{
			Debug.Log("Competitive score: match not tracked because weapons are randomised.");
			this.RecordCompetitiveMatchStart(false, Array.Empty<CompetitiveScore.PlayerInfo>());
			return;
		}
		this.RecordCompetitiveMatchStart(this.SyncAccessor_playingTeams, GameManager.GetCompetitivePlayers());
	}

	// Token: 0x06000C0C RID: 3084 RVA: 0x00053F8D File Offset: 0x0005218D
	[ObserversRpc(RunLocally = true)]
	private void RecordCompetitiveMatchStart(bool isTeamsMode, CompetitiveScore.PlayerInfo[] players)
	{
		this.RpcWriter___Observers_RecordCompetitiveMatchStart_4024539471(isTeamsMode, players);
		this.RpcLogic___RecordCompetitiveMatchStart_4024539471(isTeamsMode, players);
	}

	// Token: 0x06000C0D RID: 3085 RVA: 0x00053FAB File Offset: 0x000521AB
	[ObserversRpc(RunLocally = true)]
	public void CompetitiveMatchEnded(int winningTeamId)
	{
		this.RpcWriter___Observers_CompetitiveMatchEnded_3316948804(winningTeamId);
		this.RpcLogic___CompetitiveMatchEnded_3316948804(winningTeamId);
	}

	// Token: 0x06000C0E RID: 3086 RVA: 0x00053FC1 File Offset: 0x000521C1
	[ObserversRpc(RunLocally = true)]
	public void CompetitiveMatchCancelled()
	{
		this.RpcWriter___Observers_CompetitiveMatchCancelled_2166136261();
		this.RpcLogic___CompetitiveMatchCancelled_2166136261();
	}

	// Token: 0x06000C0F RID: 3087 RVA: 0x00053FD0 File Offset: 0x000521D0
	private static CompetitiveScore.PlayerInfo[] GetCompetitivePlayers()
	{
		List<CompetitiveScore.PlayerInfo> list = new List<CompetitiveScore.PlayerInfo>();
		foreach (ClientInstance clientInstance in ClientInstance.playerInstances.Values)
		{
			int teamId;
			if (!ScoreManager.Instance.PlayerIdToTeamId.TryGetValue(clientInstance.PlayerId, out teamId))
			{
				Debug.LogWarning(string.Format("Competitive score: player {0} has no team, match will not be tracked.", clientInstance.PlayerId));
				return Array.Empty<CompetitiveScore.PlayerInfo>();
			}
			list.Add(new CompetitiveScore.PlayerInfo(clientInstance.PlayerSteamID, teamId));
		}
		return list.ToArray();
	}

	// Token: 0x06000C10 RID: 3088 RVA: 0x00054080 File Offset: 0x00052280
	public void Update()
	{
		if (base.IsOwner && Time.time - this.rttLastUpdated > 0.1f)
		{
			this.AddRoundTripTime(Time.time, (float)base.TimeManager.RoundTripTime / 1000f);
			this.rttLastUpdated = Time.time;
		}
		if (!base.IsServer)
		{
			return;
		}
		if (PauseManager.Instance.inMainMenu || PauseManager.Instance.inVictoryMenu)
		{
			return;
		}
		this.recentDeaths.RemoveAll((Death death) => Time.time - death.TimeOfDeath > 1f);
	}

	// Token: 0x06000C11 RID: 3089 RVA: 0x0005411D File Offset: 0x0005231D
	private IEnumerator WaitForDraw()
	{
		yield return null;
		Debug.Log("Waiting for draw...");
		this.ConnectionsToStartGame.Clear();
		foreach (NetworkConnection networkConnection in base.Observers)
		{
			if (networkConnection.IsActive)
			{
				this.ConnectionsToStartGame.Add(networkConnection);
			}
		}
		float elapsedTime = 0f;
		while (this.GetAliveTeams().Length != 0 && elapsedTime < 1f)
		{
			yield return null;
			elapsedTime += Time.deltaTime;
		}
		int[] aliveTeams = this.GetAliveTeams();
		if (aliveTeams.Length > 1)
		{
			Debug.Log("A player came back to life?? This should never happen!");
			this.waitForDrawCoroutine = null;
			yield break;
		}
		if (SceneMotor.Instance.testMap)
		{
			this.ProgressToNextTake();
			this.waitForDrawCoroutine = null;
			yield break;
		}
		Debug.Log(string.Format("aliveTeams length: {0}", aliveTeams.Length));
		if (aliveTeams.Length == 1)
		{
			int num = aliveTeams[0];
			ScoreManager.Instance.AddRoundScore(num, 1);
			List<int> playerIdsForTeam = ScoreManager.Instance.GetPlayerIdsForTeam(num);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < playerIdsForTeam.Count; i++)
			{
				int key = playerIdsForTeam[i];
				if (ClientInstance.playerInstances.ContainsKey(key))
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						"<color=#",
						PauseManager.Instance.selfNameLogColor,
						">",
						ClientInstance.playerInstances[key].PlayerNameTag,
						"</color>"
					}));
					if (i < playerIdsForTeam.Count - 2)
					{
						stringBuilder.Append(", ");
					}
					else if (i == playerIdsForTeam.Count - 2)
					{
						stringBuilder.Append(" and ");
					}
				}
			}
			stringBuilder.Append(" won the take");
			PauseManager.Instance.WriteLog(stringBuilder.ToString());
		}
		else
		{
			int[] array = (from death in this.recentDeaths
			select death.PlayerId).ToArray<int>();
			List<int> list = new List<int>();
			foreach (int playerId in array)
			{
				int teamId = ScoreManager.Instance.GetTeamId(playerId);
				if (!list.Contains(teamId))
				{
					ScoreManager.Instance.AddRoundScore(teamId, 1);
					list.Add(teamId);
				}
			}
			PauseManager.Instance.WriteLog("A draw happened, players: " + string.Join(", ", from id in array
			select string.Concat(new string[]
			{
				"<color=#",
				PauseManager.Instance.selfNameLogColor,
				">",
				ClientInstance.playerInstances[id].PlayerNameTag,
				"</color>"
			})) + " have scored a point for their teams.");
		}
		if (aliveTeams.Length == 1)
		{
			this.AchievementTakeResult(aliveTeams[0], Array.Empty<int>());
		}
		else
		{
			this.AchievementTakeResult(-1, (from death in this.recentDeaths
			select death.PlayerId).Distinct<int>().ToArray<int>());
		}
		int winningTeamId;
		bool isRoundWon = ScoreManager.Instance.CheckForRoundWin(out winningTeamId);
		this.UpdateMatchPointsHUD(isRoundWon ? winningTeamId : -1, ScoreManager.Instance.GetRoundScoreDictionary());
		yield return new WaitForSeconds(1f - elapsedTime);
		if (isRoundWon)
		{
			this.RoundWon(winningTeamId);
			List<int> playerIdsForTeam2 = ScoreManager.Instance.GetPlayerIdsForTeam(winningTeamId);
			StringBuilder stringBuilder2 = new StringBuilder();
			for (int k = 0; k < playerIdsForTeam2.Count; k++)
			{
				int key2 = playerIdsForTeam2[k];
				if (ClientInstance.playerInstances.ContainsKey(key2))
				{
					stringBuilder2.Append(string.Concat(new string[]
					{
						"<color=#",
						PauseManager.Instance.selfNameLogColor,
						">",
						ClientInstance.playerInstances[key2].PlayerNameTag,
						"</color>"
					}));
					if (k < playerIdsForTeam2.Count - 2)
					{
						stringBuilder2.Append(", ");
					}
					else if (k == playerIdsForTeam2.Count - 2)
					{
						stringBuilder2.Append(" and ");
					}
				}
			}
			stringBuilder2.Append(" won the round");
			PauseManager.Instance.WriteLog(stringBuilder2.ToString());
			RoundManager.Instance.CmdEndRound(winningTeamId);
			yield return new WaitForSeconds(4f);
			SceneMotor.Instance.ChangeNetworkScene();
		}
		else
		{
			yield return new WaitForSeconds(2f);
			this.ProgressToNextTake();
		}
		this.alivePlayers.Clear();
		foreach (ClientInstance clientInstance in ClientInstance.playerInstances.Values)
		{
			this.alivePlayers.Add(clientInstance.PlayerId);
		}
		this.waitForDrawCoroutine = null;
		yield break;
	}

	// Token: 0x06000C12 RID: 3090 RVA: 0x0005412C File Offset: 0x0005232C
	[ObserversRpc(RunLocally = true)]
	private void UpdateMatchPointsHUD(int winningTeamId, Dictionary<int, int> roundScores)
	{
		this.RpcWriter___Observers_UpdateMatchPointsHUD_1259646723(winningTeamId, roundScores);
		this.RpcLogic___UpdateMatchPointsHUD_1259646723(winningTeamId, roundScores);
	}

	// Token: 0x06000C13 RID: 3091 RVA: 0x0005414A File Offset: 0x0005234A
	[ObserversRpc(RunLocally = true)]
	private void AchievementTakeResult(int winningTeamId, int[] drawPlayers)
	{
		this.RpcWriter___Observers_AchievementTakeResult_451821701(winningTeamId, drawPlayers);
		this.RpcLogic___AchievementTakeResult_451821701(winningTeamId, drawPlayers);
	}

	// Token: 0x06000C14 RID: 3092 RVA: 0x00054168 File Offset: 0x00052368
	private void RoundWon(int winningTeamId)
	{
		ScoreManager.Instance.ResetRound();
		ScoreManager.Instance.AddPoints(winningTeamId, 1);
	}

	// Token: 0x06000C15 RID: 3093 RVA: 0x00054180 File Offset: 0x00052380
	public void ProgressToNextTake()
	{
		this.sync___set_value_currentTakeGeneration(this.SyncAccessor_currentTakeGeneration + 1U, true);
		ScoreManager.Instance.SetRoundIndex(ScoreManager.Instance.SyncAccessor_TakeIndex + 1);
		this.ObserversRoundSpawn();
	}

	// Token: 0x06000C16 RID: 3094 RVA: 0x000541AD File Offset: 0x000523AD
	[ServerRpc(RequireOwnership = false)]
	public void PlayerDisconnected(int playerId)
	{
		this.RpcWriter___Server_PlayerDisconnected_3316948804(playerId);
	}

	// Token: 0x06000C17 RID: 3095 RVA: 0x000541BC File Offset: 0x000523BC
	private int[] GetAliveTeams()
	{
		List<int> list = new List<int>();
		foreach (int playerId in this.alivePlayers)
		{
			int teamId = ScoreManager.Instance.GetTeamId(playerId);
			if (!list.Contains(teamId))
			{
				list.Add(teamId);
			}
		}
		return list.ToArray();
	}

	// Token: 0x06000C18 RID: 3096 RVA: 0x00054230 File Offset: 0x00052430
	public int[] GetConnectedTeams()
	{
		List<int> list = new List<int>();
		foreach (ClientInstance clientInstance in ClientInstance.playerInstances.Values)
		{
			int teamId = ScoreManager.Instance.GetTeamId(clientInstance.PlayerId);
			if (!list.Contains(teamId))
			{
				list.Add(teamId);
			}
		}
		return list.ToArray();
	}

	// Token: 0x06000C19 RID: 3097 RVA: 0x000542B0 File Offset: 0x000524B0
	[ObserversRpc(RunLocally = true)]
	public void ObserversRoundSpawn()
	{
		this.RpcWriter___Observers_ObserversRoundSpawn_2166136261();
		this.RpcLogic___ObserversRoundSpawn_2166136261();
	}

	// Token: 0x06000C1A RID: 3098 RVA: 0x000542BE File Offset: 0x000524BE
	public void CmdKickPlayer(NetworkConnection conn, string message = null)
	{
		this.KickPlayerTarget(conn, message);
		conn.Disconnect(false);
	}

	// Token: 0x06000C1B RID: 3099 RVA: 0x000542CF File Offset: 0x000524CF
	[TargetRpc]
	private void KickPlayerTarget(NetworkConnection conn, string message = null)
	{
		this.RpcWriter___Target_KickPlayerTarget_2971853958(conn, message);
	}

	// Token: 0x06000C1C RID: 3100 RVA: 0x000542E0 File Offset: 0x000524E0
	[ObserversRpc(RunLocally = true)]
	public void SetStartTime(float serverTimeTillStart)
	{
		this.RpcWriter___Observers_SetStartTime_431000436(serverTimeTillStart);
		this.RpcLogic___SetStartTime_431000436(serverTimeTillStart);
	}

	// Token: 0x06000C1D RID: 3101 RVA: 0x00054301 File Offset: 0x00052501
	public void RemoveNetworkConnection(NetworkConnection conn)
	{
		this.ConnectionsToStartGame.Remove(conn);
		this.NetworkConnectionsReady.Remove(conn);
	}

	// Token: 0x06000C1E RID: 3102 RVA: 0x00054320 File Offset: 0x00052520
	public void SteamIdLeftHandlerShit(CSteamID steamId)
	{
		if (!base.IsServer)
		{
			return;
		}
		foreach (ClientInstance clientInstance in ClientInstance.playerInstances.Values)
		{
			if (clientInstance.PlayerSteamID == steamId.m_SteamID)
			{
				this.RemoveNetworkConnection(clientInstance.Owner);
				clientInstance.Owner.Disconnect(true);
				break;
			}
		}
	}

	// Token: 0x06000C1F RID: 3103 RVA: 0x000543A4 File Offset: 0x000525A4
	public void ScrambleTeams(Dictionary<int, List<int>> originalTeamSetup)
	{
		if (!base.IsServer)
		{
			return;
		}
		int[] connectedTeams = this.GetConnectedTeams();
		if (connectedTeams.Length < 2)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int key in connectedTeams)
		{
			List<int> list = ScoreManager.Instance.TeamIdToPlayerIds[key];
			int num = 0;
			foreach (int key2 in list)
			{
				if (ClientInstance.playerInstances.ContainsKey(key2))
				{
					num++;
				}
			}
			if (num > 0)
			{
				dictionary[key] = num;
			}
		}
		for (int j = 0; j < 10; j++)
		{
			int[] array2 = (from x in ClientInstance.playerInstances.Keys
			orderby UnityEngine.Random.value
			select x).ToArray<int>();
			int num2 = 0;
			foreach (int num3 in connectedTeams)
			{
				int num4;
				if (dictionary.TryGetValue(num3, out num4))
				{
					for (int k = 0; k < num4; k++)
					{
						ScoreManager.Instance.SetTeamId(array2[num2], num3);
						num2++;
					}
				}
			}
			bool flag = false;
			foreach (int num5 in connectedTeams)
			{
				HashSet<int> hashSet = ScoreManager.Instance.GetPlayerIdsForTeam(num5).ToHashSet<int>();
				HashSet<int> equals = originalTeamSetup[num5].ToHashSet<int>();
				if (!hashSet.SetEquals(equals))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
	}

	// Token: 0x06000C20 RID: 3104 RVA: 0x00054538 File Offset: 0x00052738
	private void AddRoundTripTime(float time, float roundTripTime)
	{
		this.RoundTripTimes.Add(new GameManager.RoundTripTime(time, roundTripTime));
		this.RoundTripTimes.RemoveAll((GameManager.RoundTripTime rtt) => Time.time - rtt.Time > 10f);
	}

	// Token: 0x06000C21 RID: 3105 RVA: 0x00054578 File Offset: 0x00052778
	private float GetAverageRoundTripTime()
	{
		this.RoundTripTimes.RemoveAll((GameManager.RoundTripTime rtt) => Time.time - rtt.Time > 10f);
		if (this.RoundTripTimes.Count == 0)
		{
			return 0f;
		}
		float num = 0f;
		foreach (GameManager.RoundTripTime roundTripTime in this.RoundTripTimes)
		{
			num += roundTripTime.RTT;
		}
		return num / (float)this.RoundTripTimes.Count;
	}

	// Token: 0x06000C23 RID: 3107 RVA: 0x00054694 File Offset: 0x00052894
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_GameManager_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_GameManager_Assembly-CSharp.dll = true;
		this.syncVar___FriendlyFireEnabled = new SyncVar<bool>(this, 4U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.FriendlyFireEnabled);
		this.syncVar___EnemyOutlinesEnabled = new SyncVar<bool>(this, 3U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.EnemyOutlinesEnabled);
		this.syncVar___playingTeams = new SyncVar<bool>(this, 2U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.playingTeams);
		this.syncVar___currentTakeGeneration = new SyncVar<uint>(this, 1U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.currentTakeGeneration);
		this.syncVar___roundWasWon = new SyncVar<bool>(this, 0U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.roundWasWon);
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_PlayerDied_3140630784));
		base.RegisterObserversRpc(1U, new ClientRpcDelegate(this.RpcReader___Observers_RecordCompetitiveMatchStart_4024539471));
		base.RegisterObserversRpc(2U, new ClientRpcDelegate(this.RpcReader___Observers_CompetitiveMatchEnded_3316948804));
		base.RegisterObserversRpc(3U, new ClientRpcDelegate(this.RpcReader___Observers_CompetitiveMatchCancelled_2166136261));
		base.RegisterObserversRpc(4U, new ClientRpcDelegate(this.RpcReader___Observers_UpdateMatchPointsHUD_1259646723));
		base.RegisterObserversRpc(5U, new ClientRpcDelegate(this.RpcReader___Observers_AchievementTakeResult_451821701));
		base.RegisterServerRpc(6U, new ServerRpcDelegate(this.RpcReader___Server_PlayerDisconnected_3316948804));
		base.RegisterObserversRpc(7U, new ClientRpcDelegate(this.RpcReader___Observers_ObserversRoundSpawn_2166136261));
		base.RegisterTargetRpc(8U, new ClientRpcDelegate(this.RpcReader___Target_KickPlayerTarget_2971853958));
		base.RegisterObserversRpc(9U, new ClientRpcDelegate(this.RpcReader___Observers_SetStartTime_431000436));
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___GameManager));
	}

	// Token: 0x06000C24 RID: 3108 RVA: 0x00054884 File Offset: 0x00052A84
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_GameManager_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_GameManager_Assembly-CSharp.dll = true;
		this.syncVar___FriendlyFireEnabled.SetRegistered();
		this.syncVar___EnemyOutlinesEnabled.SetRegistered();
		this.syncVar___playingTeams.SetRegistered();
		this.syncVar___currentTakeGeneration.SetRegistered();
		this.syncVar___roundWasWon.SetRegistered();
	}

	// Token: 0x06000C25 RID: 3109 RVA: 0x000548D9 File Offset: 0x00052AD9
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000C26 RID: 3110 RVA: 0x000548E8 File Offset: 0x00052AE8
	private void RpcWriter___Server_PlayerDied_3140630784(int playerId, uint spawnGeneration)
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
		writer.WriteInt32(playerId, AutoPackType.Packed);
		writer.WriteUInt32(spawnGeneration, AutoPackType.Packed);
		base.SendServerRpc(0U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000C27 RID: 3111 RVA: 0x000549A6 File Offset: 0x00052BA6
	public void RpcLogic___PlayerDied_3140630784(int playerId, uint spawnGeneration)
	{
		this.RecordPlayerDeath(playerId, spawnGeneration);
	}

	// Token: 0x06000C28 RID: 3112 RVA: 0x000549B0 File Offset: 0x00052BB0
	private void RpcReader___Server_PlayerDied_3140630784(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int playerId = PooledReader0.ReadInt32(AutoPackType.Packed);
		uint spawnGeneration = PooledReader0.ReadUInt32(AutoPackType.Packed);
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___PlayerDied_3140630784(playerId, spawnGeneration);
	}

	// Token: 0x06000C29 RID: 3113 RVA: 0x000549FC File Offset: 0x00052BFC
	private void RpcWriter___Observers_RecordCompetitiveMatchStart_4024539471(bool isTeamsMode, CompetitiveScore.PlayerInfo[] players)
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
		writer.WriteBoolean(isTeamsMode);
		writer.Write___CompetitiveScore/PlayerInfo[]FishNet.Serializing.Generated(players);
		base.SendObserversRpc(1U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000C2A RID: 3114 RVA: 0x00054ABF File Offset: 0x00052CBF
	private void RpcLogic___RecordCompetitiveMatchStart_4024539471(bool isTeamsMode, CompetitiveScore.PlayerInfo[] players)
	{
		this.competitiveMatch = CompetitiveScore.BeginMatch(new CompetitiveScore.MatchSetup(isTeamsMode, players));
	}

	// Token: 0x06000C2B RID: 3115 RVA: 0x00054AD4 File Offset: 0x00052CD4
	private void RpcReader___Observers_RecordCompetitiveMatchStart_4024539471(PooledReader PooledReader0, Channel channel)
	{
		bool isTeamsMode = PooledReader0.ReadBoolean();
		CompetitiveScore.PlayerInfo[] players = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___CompetitiveScore/PlayerInfo[]FishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___RecordCompetitiveMatchStart_4024539471(isTeamsMode, players);
	}

	// Token: 0x06000C2C RID: 3116 RVA: 0x00054B20 File Offset: 0x00052D20
	private void RpcWriter___Observers_CompetitiveMatchEnded_3316948804(int winningTeamId)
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
		writer.WriteInt32(winningTeamId, AutoPackType.Packed);
		base.SendObserversRpc(2U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000C2D RID: 3117 RVA: 0x00054BDB File Offset: 0x00052DDB
	public void RpcLogic___CompetitiveMatchEnded_3316948804(int winningTeamId)
	{
		CompetitiveScore.EndMatch(this.competitiveMatch, winningTeamId);
	}

	// Token: 0x06000C2E RID: 3118 RVA: 0x00054BEC File Offset: 0x00052DEC
	private void RpcReader___Observers_CompetitiveMatchEnded_3316948804(PooledReader PooledReader0, Channel channel)
	{
		int winningTeamId = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___CompetitiveMatchEnded_3316948804(winningTeamId);
	}

	// Token: 0x06000C2F RID: 3119 RVA: 0x00054C2C File Offset: 0x00052E2C
	private void RpcWriter___Observers_CompetitiveMatchCancelled_2166136261()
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
		base.SendObserversRpc(3U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000C30 RID: 3120 RVA: 0x00054CD5 File Offset: 0x00052ED5
	public void RpcLogic___CompetitiveMatchCancelled_2166136261()
	{
		this.competitiveMatch = null;
	}

	// Token: 0x06000C31 RID: 3121 RVA: 0x00054CE0 File Offset: 0x00052EE0
	private void RpcReader___Observers_CompetitiveMatchCancelled_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___CompetitiveMatchCancelled_2166136261();
	}

	// Token: 0x06000C32 RID: 3122 RVA: 0x00054D0C File Offset: 0x00052F0C
	private void RpcWriter___Observers_UpdateMatchPointsHUD_1259646723(int winningTeamId, Dictionary<int, int> roundScores)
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
		writer.WriteInt32(winningTeamId, AutoPackType.Packed);
		writer.Write___System.Collections.Generic.Dictionary`2<System.Int32,System.Int32>FishNet.Serializing.Generated(roundScores);
		base.SendObserversRpc(4U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000C33 RID: 3123 RVA: 0x00054DD4 File Offset: 0x00052FD4
	private void RpcLogic___UpdateMatchPointsHUD_1259646723(int winningTeamId, Dictionary<int, int> roundScores)
	{
		ClientInstance instance = ClientInstance.Instance;
		if (instance == null)
		{
			return;
		}
		FirstPersonController player = instance.PlayerSpawner.player;
		if (player == null)
		{
			return;
		}
		player.matchPoitnsHUD.UpdateVisuals(winningTeamId, roundScores);
	}

	// Token: 0x06000C34 RID: 3124 RVA: 0x00054DFC File Offset: 0x00052FFC
	private void RpcReader___Observers_UpdateMatchPointsHUD_1259646723(PooledReader PooledReader0, Channel channel)
	{
		int winningTeamId = PooledReader0.ReadInt32(AutoPackType.Packed);
		Dictionary<int, int> roundScores = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___System.Collections.Generic.Dictionary`2<System.Int32,System.Int32>FishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___UpdateMatchPointsHUD_1259646723(winningTeamId, roundScores);
	}

	// Token: 0x06000C35 RID: 3125 RVA: 0x00054E50 File Offset: 0x00053050
	private void RpcWriter___Observers_AchievementTakeResult_451821701(int winningTeamId, int[] drawPlayers)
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
		writer.WriteInt32(winningTeamId, AutoPackType.Packed);
		writer.Write___System.Int32[]FishNet.Serializing.Generated(drawPlayers);
		base.SendObserversRpc(5U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000C36 RID: 3126 RVA: 0x00054F18 File Offset: 0x00053118
	private void RpcLogic___AchievementTakeResult_451821701(int winningTeamId, int[] drawPlayers)
	{
		Settings instance = Settings.Instance;
		if (instance == null)
		{
			return;
		}
		instance.RecordAchievementTake(winningTeamId, drawPlayers);
	}

	// Token: 0x06000C37 RID: 3127 RVA: 0x00054F2C File Offset: 0x0005312C
	private void RpcReader___Observers_AchievementTakeResult_451821701(PooledReader PooledReader0, Channel channel)
	{
		int winningTeamId = PooledReader0.ReadInt32(AutoPackType.Packed);
		int[] drawPlayers = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___System.Int32[]FishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___AchievementTakeResult_451821701(winningTeamId, drawPlayers);
	}

	// Token: 0x06000C38 RID: 3128 RVA: 0x00054F80 File Offset: 0x00053180
	private void RpcWriter___Server_PlayerDisconnected_3316948804(int playerId)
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
		writer.WriteInt32(playerId, AutoPackType.Packed);
		base.SendServerRpc(6U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000C39 RID: 3129 RVA: 0x0005502C File Offset: 0x0005322C
	public void RpcLogic___PlayerDisconnected_3316948804(int playerId)
	{
		this.RecordPlayerDeath(playerId, this.SyncAccessor_currentTakeGeneration);
	}

	// Token: 0x06000C3A RID: 3130 RVA: 0x0005503C File Offset: 0x0005323C
	private void RpcReader___Server_PlayerDisconnected_3316948804(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int playerId = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___PlayerDisconnected_3316948804(playerId);
	}

	// Token: 0x06000C3B RID: 3131 RVA: 0x00055074 File Offset: 0x00053274
	private void RpcWriter___Observers_ObserversRoundSpawn_2166136261()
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
		base.SendObserversRpc(7U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000C3C RID: 3132 RVA: 0x0005511D File Offset: 0x0005331D
	public void RpcLogic___ObserversRoundSpawn_2166136261()
	{
		PauseManager.Instance.InvokeBeforeSpawn();
		ClientInstance.Instance.PlayerSpawner.RoundSpawn();
	}

	// Token: 0x06000C3D RID: 3133 RVA: 0x00055138 File Offset: 0x00053338
	private void RpcReader___Observers_ObserversRoundSpawn_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___ObserversRoundSpawn_2166136261();
	}

	// Token: 0x06000C3E RID: 3134 RVA: 0x00055164 File Offset: 0x00053364
	private void RpcWriter___Target_KickPlayerTarget_2971853958(NetworkConnection conn, string message = null)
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
		writer.WriteString(message);
		base.SendTargetRpc(8U, writer, channel, DataOrderType.Default, conn, false, true);
		writer.Store();
	}

	// Token: 0x06000C3F RID: 3135 RVA: 0x00055219 File Offset: 0x00053419
	private void RpcLogic___KickPlayerTarget_2971853958(NetworkConnection conn, string message = null)
	{
		LobbyController.Instance.LocalPlayerController.KickSelf();
		if (!string.IsNullOrEmpty(message))
		{
			PauseManager.Instance.WriteOfflineLog(message);
		}
	}

	// Token: 0x06000C40 RID: 3136 RVA: 0x00055240 File Offset: 0x00053440
	private void RpcReader___Target_KickPlayerTarget_2971853958(PooledReader PooledReader0, Channel channel)
	{
		string message = PooledReader0.ReadString();
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___KickPlayerTarget_2971853958(base.LocalConnection, message);
	}

	// Token: 0x06000C41 RID: 3137 RVA: 0x00055278 File Offset: 0x00053478
	private void RpcWriter___Observers_SetStartTime_431000436(float serverTimeTillStart)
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
		writer.WriteSingle(serverTimeTillStart, AutoPackType.Unpacked);
		base.SendObserversRpc(9U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000C42 RID: 3138 RVA: 0x00055334 File Offset: 0x00053534
	public void RpcLogic___SetStartTime_431000436(float serverTimeTillStart)
	{
		float num = base.IsServer ? 0f : (this.GetAverageRoundTripTime() / 2f);
		this.timeTillStart = serverTimeTillStart - num;
		this.hasSetStartTime = true;
	}

	// Token: 0x06000C43 RID: 3139 RVA: 0x00055370 File Offset: 0x00053570
	private void RpcReader___Observers_SetStartTime_431000436(PooledReader PooledReader0, Channel channel)
	{
		float serverTimeTillStart = PooledReader0.ReadSingle(AutoPackType.Unpacked);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___SetStartTime_431000436(serverTimeTillStart);
	}

	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x06000C44 RID: 3140 RVA: 0x000553B0 File Offset: 0x000535B0
	// (set) Token: 0x06000C45 RID: 3141 RVA: 0x000553B8 File Offset: 0x000535B8
	public bool SyncAccessor_roundWasWon
	{
		get
		{
			return this.roundWasWon;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.roundWasWon = value;
			}
			this.syncVar___roundWasWon.SetValue(value, value);
		}
	}

	// Token: 0x06000C46 RID: 3142 RVA: 0x000553F0 File Offset: 0x000535F0
	public virtual bool ReadSyncVar___GameManager(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 == 4U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_FriendlyFireEnabled(this.syncVar___FriendlyFireEnabled.GetValue(true), true);
				return true;
			}
			bool value = PooledReader0.ReadBoolean();
			this.sync___set_value_FriendlyFireEnabled(value, Boolean2);
			return true;
		}
		else if (UInt321 == 3U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_EnemyOutlinesEnabled(this.syncVar___EnemyOutlinesEnabled.GetValue(true), true);
				return true;
			}
			bool value2 = PooledReader0.ReadBoolean();
			this.sync___set_value_EnemyOutlinesEnabled(value2, Boolean2);
			return true;
		}
		else if (UInt321 == 2U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_playingTeams(this.syncVar___playingTeams.GetValue(true), true);
				return true;
			}
			bool value3 = PooledReader0.ReadBoolean();
			this.sync___set_value_playingTeams(value3, Boolean2);
			return true;
		}
		else if (UInt321 == 1U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_currentTakeGeneration(this.syncVar___currentTakeGeneration.GetValue(true), true);
				return true;
			}
			uint value4 = PooledReader0.ReadUInt32(AutoPackType.Packed);
			this.sync___set_value_currentTakeGeneration(value4, Boolean2);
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
				this.sync___set_value_roundWasWon(this.syncVar___roundWasWon.GetValue(true), true);
				return true;
			}
			bool value5 = PooledReader0.ReadBoolean();
			this.sync___set_value_roundWasWon(value5, Boolean2);
			return true;
		}
	}

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x06000C47 RID: 3143 RVA: 0x00055557 File Offset: 0x00053757
	// (set) Token: 0x06000C48 RID: 3144 RVA: 0x0005555F File Offset: 0x0005375F
	public uint SyncAccessor_currentTakeGeneration
	{
		get
		{
			return this.currentTakeGeneration;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.currentTakeGeneration = value;
			}
			this.syncVar___currentTakeGeneration.SetValue(value, value);
		}
	}

	// Token: 0x170000AB RID: 171
	// (get) Token: 0x06000C49 RID: 3145 RVA: 0x00055594 File Offset: 0x00053794
	// (set) Token: 0x06000C4A RID: 3146 RVA: 0x0005559C File Offset: 0x0005379C
	public bool SyncAccessor_playingTeams
	{
		get
		{
			return this.playingTeams;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.playingTeams = value;
			}
			this.syncVar___playingTeams.SetValue(value, value);
		}
	}

	// Token: 0x170000AC RID: 172
	// (get) Token: 0x06000C4B RID: 3147 RVA: 0x000555D1 File Offset: 0x000537D1
	// (set) Token: 0x06000C4C RID: 3148 RVA: 0x000555D9 File Offset: 0x000537D9
	public bool SyncAccessor_EnemyOutlinesEnabled
	{
		get
		{
			return this.EnemyOutlinesEnabled;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.EnemyOutlinesEnabled = value;
			}
			this.syncVar___EnemyOutlinesEnabled.SetValue(value, value);
		}
	}

	// Token: 0x170000AD RID: 173
	// (get) Token: 0x06000C4D RID: 3149 RVA: 0x0005560E File Offset: 0x0005380E
	// (set) Token: 0x06000C4E RID: 3150 RVA: 0x00055616 File Offset: 0x00053816
	public bool SyncAccessor_FriendlyFireEnabled
	{
		get
		{
			return this.FriendlyFireEnabled;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.FriendlyFireEnabled = value;
			}
			this.syncVar___FriendlyFireEnabled.SetValue(value, value);
		}
	}

	// Token: 0x06000C4F RID: 3151 RVA: 0x0005564B File Offset: 0x0005384B
	public virtual void Awake___UserLogic()
	{
		if (!GameManager.Instance)
		{
			GameManager.Instance = this;
			UnityEngine.SceneManagement.SceneManager.sceneLoaded += this.OnSceneLoaded;
			base.StartCoroutine(CompetitiveScore.LoadBlacklist());
			return;
		}
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x04000A18 RID: 2584
	public static GameManager Instance;

	// Token: 0x04000A19 RID: 2585
	private CompetitiveScore.Match competitiveMatch;

	// Token: 0x04000A1A RID: 2586
	public string MainMenuSceneName = "MainMenu";

	// Token: 0x04000A1B RID: 2587
	public string VictorySceneName = "VictoryScene";

	// Token: 0x04000A1C RID: 2588
	public readonly HashSet<int> alivePlayers = new HashSet<int>();

	// Token: 0x04000A1D RID: 2589
	private readonly List<Death> recentDeaths = new List<Death>();

	// Token: 0x04000A1E RID: 2590
	[SyncVar]
	public bool roundWasWon;

	// Token: 0x04000A1F RID: 2591
	[SyncVar]
	public uint currentTakeGeneration;

	// Token: 0x04000A20 RID: 2592
	private float rttLastUpdated;

	// Token: 0x04000A21 RID: 2593
	private Coroutine waitForDrawCoroutine;

	// Token: 0x04000A22 RID: 2594
	public float timeTillStart = float.MinValue;

	// Token: 0x04000A23 RID: 2595
	public bool hasSetStartTime;

	// Token: 0x04000A24 RID: 2596
	public readonly HashSet<NetworkConnection> ConnectionsToStartGame = new HashSet<NetworkConnection>();

	// Token: 0x04000A25 RID: 2597
	public readonly HashSet<NetworkConnection> NetworkConnectionsReady = new HashSet<NetworkConnection>();

	// Token: 0x04000A26 RID: 2598
	[SyncVar]
	public bool playingTeams;

	// Token: 0x04000A27 RID: 2599
	[SyncVar]
	public bool EnemyOutlinesEnabled;

	// Token: 0x04000A28 RID: 2600
	[SyncVar]
	public bool FriendlyFireEnabled = true;

	// Token: 0x04000A29 RID: 2601
	private readonly List<GameManager.RoundTripTime> RoundTripTimes = new List<GameManager.RoundTripTime>();

	// Token: 0x04000A2A RID: 2602
	public SyncVar<bool> syncVar___roundWasWon;

	// Token: 0x04000A2B RID: 2603
	public SyncVar<uint> syncVar___currentTakeGeneration;

	// Token: 0x04000A2C RID: 2604
	public SyncVar<bool> syncVar___playingTeams;

	// Token: 0x04000A2D RID: 2605
	public SyncVar<bool> syncVar___EnemyOutlinesEnabled;

	// Token: 0x04000A2E RID: 2606
	public SyncVar<bool> syncVar___FriendlyFireEnabled;

	// Token: 0x04000A2F RID: 2607
	private bool dll;

	// Token: 0x04000A30 RID: 2608
	private bool dll;

	// Token: 0x020000EE RID: 238
	private struct RoundTripTime
	{
		// Token: 0x06000C50 RID: 3152 RVA: 0x00055685 File Offset: 0x00053885
		public RoundTripTime(float time, float roundTripTime)
		{
			this.Time = time;
			this.RTT = roundTripTime;
		}

		// Token: 0x04000A31 RID: 2609
		public readonly float Time;

		// Token: 0x04000A32 RID: 2610
		public readonly float RTT;
	}
}
