using System;
using System.Collections.Generic;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Object.Synchronizing;
using FishNet.Serializing;
using FishNet.Transporting;
using TMPro;
using UnityEngine;

// Token: 0x02000081 RID: 129
public class ScoreManager : NetworkBehaviour
{
	// Token: 0x0600054D RID: 1357 RVA: 0x00023128 File Offset: 0x00021328
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600054E RID: 1358 RVA: 0x0002313C File Offset: 0x0002133C
	public int GetTeamId(int playerId)
	{
		int result;
		if (this.PlayerIdToTeamId.TryGetValue(playerId, out result))
		{
			return result;
		}
		this.SetTeamId(playerId, playerId);
		return playerId;
	}

	// Token: 0x0600054F RID: 1359 RVA: 0x00023164 File Offset: 0x00021364
	public List<int> GetPlayerIdsForTeam(int teamId)
	{
		List<int> result;
		if (this.TeamIdToPlayerIds.TryGetValue(teamId, out result))
		{
			return result;
		}
		return new List<int>();
	}

	// Token: 0x06000550 RID: 1360 RVA: 0x00023188 File Offset: 0x00021388
	public void SetTeamId(int playerId, int teamId)
	{
		int num;
		if (this.PlayerIdToTeamId.TryGetValue(playerId, out num))
		{
			if (num == teamId)
			{
				return;
			}
			List<int> collection;
			if (this.TeamIdToPlayerIds.TryGetValue(num, out collection))
			{
				List<int> list = new List<int>(collection);
				list.Remove(playerId);
				if (list.Count == 0)
				{
					this.TeamIdToPlayerIds.Remove(num);
				}
				else
				{
					this.TeamIdToPlayerIds[num] = list;
				}
			}
		}
		List<int> collection2;
		if (this.TeamIdToPlayerIds.TryGetValue(teamId, out collection2))
		{
			List<int> value = new List<int>(collection2)
			{
				playerId
			};
			this.TeamIdToPlayerIds[teamId] = value;
		}
		else
		{
			List<int> value2 = new List<int>
			{
				playerId
			};
			this.TeamIdToPlayerIds[teamId] = value2;
		}
		this.PlayerIdToTeamId[playerId] = teamId;
	}

	// Token: 0x06000551 RID: 1361 RVA: 0x00023245 File Offset: 0x00021445
	public void ResetTeams()
	{
		this.PlayerIdToTeamId.Clear();
		this.TeamIdToPlayerIds.Clear();
	}

	// Token: 0x06000552 RID: 1362 RVA: 0x0002325D File Offset: 0x0002145D
	public void Default2v2()
	{
		this.SetTeamId(0, 0);
		this.SetTeamId(1, 0);
		this.SetTeamId(2, 1);
		this.SetTeamId(3, 1);
	}

	// Token: 0x06000553 RID: 1363 RVA: 0x00023280 File Offset: 0x00021480
	[ServerRpc(RequireOwnership = false)]
	public void SetTeamIdServer(int playerId, int teamId, NetworkConnection conn = null)
	{
		this.RpcWriter___Server_SetTeamIdServer_4191121986(playerId, teamId, conn);
	}

	// Token: 0x06000554 RID: 1364 RVA: 0x0002329F File Offset: 0x0002149F
	[ObserversRpc]
	public void UpdateDropdown(int playerId, int teamId)
	{
		this.RpcWriter___Observers_UpdateDropdown_1692629761(playerId, teamId);
	}

	// Token: 0x06000555 RID: 1365 RVA: 0x000232AF File Offset: 0x000214AF
	public int GetPoints(int teamId)
	{
		return this.Points.GetValueOrDefault(teamId, 0);
	}

	// Token: 0x06000556 RID: 1366 RVA: 0x000232C0 File Offset: 0x000214C0
	public void AddPoints(int teamId, int score = 1)
	{
		if (!this.Points.TryAdd(teamId, score))
		{
			SyncDictionary<int, int> points = this.Points;
			points[teamId] += score;
		}
	}

	// Token: 0x06000557 RID: 1367 RVA: 0x000232F5 File Offset: 0x000214F5
	public void ResetScores()
	{
		this.Points.Clear();
	}

	// Token: 0x06000558 RID: 1368 RVA: 0x00023304 File Offset: 0x00021504
	public bool CheckForRoundWin(out int winningTeamId)
	{
		winningTeamId = -1;
		int num = 0;
		foreach (int num2 in this.TeamIdToPlayerIds.Keys)
		{
			int roundScore = this.GetRoundScore(num2);
			if (roundScore > num)
			{
				winningTeamId = num2;
				num = roundScore;
			}
			else if (roundScore == num)
			{
				winningTeamId = -1;
			}
		}
		return winningTeamId != -1 && num >= this.RoundScoreRequiredToWin;
	}

	// Token: 0x06000559 RID: 1369 RVA: 0x00023388 File Offset: 0x00021588
	public Dictionary<int, int> GetRoundScoreDictionary()
	{
		return this.RoundScore.GetCollection(false);
	}

	// Token: 0x0600055A RID: 1370 RVA: 0x00023396 File Offset: 0x00021596
	public int GetRoundScore(int playerId)
	{
		return this.RoundScore.GetValueOrDefault(playerId, 0);
	}

	// Token: 0x0600055B RID: 1371 RVA: 0x000233A8 File Offset: 0x000215A8
	public void AddRoundScore(int playerId, int score = 1)
	{
		if (!this.RoundScore.TryAdd(playerId, score))
		{
			SyncDictionary<int, int> roundScore = this.RoundScore;
			roundScore[playerId] += score;
		}
	}

	// Token: 0x0600055C RID: 1372 RVA: 0x000233DD File Offset: 0x000215DD
	public void ResetRound()
	{
		this.RoundScore.Clear();
		this.SetRoundIndex(0);
	}

	// Token: 0x0600055D RID: 1373 RVA: 0x000233F1 File Offset: 0x000215F1
	[ServerRpc(RequireOwnership = false, RunLocally = true)]
	public void SetRoundIndex(int n)
	{
		this.RpcWriter___Server_SetRoundIndex_3316948804(n);
		this.RpcLogic___SetRoundIndex_3316948804(n);
	}

	// Token: 0x0600055F RID: 1375 RVA: 0x00023444 File Offset: 0x00021644
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_ScoreManager_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_ScoreManager_Assembly-CSharp.dll = true;
		this.syncVar___TakeIndex = new SyncVar<int>(this, 4U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.TakeIndex);
		this.RoundScore.InitializeInstance(this, 3U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, true);
		this.Points.InitializeInstance(this, 2U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, true);
		this.TeamIdToPlayerIds.InitializeInstance(this, 1U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, true);
		this.PlayerIdToTeamId.InitializeInstance(this, 0U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, true);
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_SetTeamIdServer_4191121986));
		base.RegisterObserversRpc(1U, new ClientRpcDelegate(this.RpcReader___Observers_UpdateDropdown_1692629761));
		base.RegisterServerRpc(2U, new ServerRpcDelegate(this.RpcReader___Server_SetRoundIndex_3316948804));
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___ScoreManager));
	}

	// Token: 0x06000560 RID: 1376 RVA: 0x0002357C File Offset: 0x0002177C
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_ScoreManager_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_ScoreManager_Assembly-CSharp.dll = true;
		this.syncVar___TakeIndex.SetRegistered();
		this.RoundScore.SetRegistered();
		this.Points.SetRegistered();
		this.TeamIdToPlayerIds.SetRegistered();
		this.PlayerIdToTeamId.SetRegistered();
	}

	// Token: 0x06000561 RID: 1377 RVA: 0x000235D1 File Offset: 0x000217D1
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000562 RID: 1378 RVA: 0x000235E0 File Offset: 0x000217E0
	private void RpcWriter___Server_SetTeamIdServer_4191121986(int playerId, int teamId, NetworkConnection conn = null)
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
		writer.WriteInt32(teamId, AutoPackType.Packed);
		base.SendServerRpc(0U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000563 RID: 1379 RVA: 0x000236A0 File Offset: 0x000218A0
	public void RpcLogic___SetTeamIdServer_4191121986(int playerId, int teamId, NetworkConnection conn = null)
	{
		if (conn == null)
		{
			return;
		}
		if (!conn.IsHost)
		{
			if (PauseManager.Instance == null || !PauseManager.Instance.inMainMenu)
			{
				return;
			}
			ClientInstance clientInstance;
			if (!ClientInstance.playerInstances.TryGetValue(playerId, out clientInstance) || clientInstance.Owner != conn)
			{
				return;
			}
		}
		this.SetTeamId(playerId, teamId);
		this.UpdateDropdown(playerId, teamId);
	}

	// Token: 0x06000564 RID: 1380 RVA: 0x00023708 File Offset: 0x00021908
	private void RpcReader___Server_SetTeamIdServer_4191121986(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int playerId = PooledReader0.ReadInt32(AutoPackType.Packed);
		int teamId = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___SetTeamIdServer_4191121986(playerId, teamId, conn);
	}

	// Token: 0x06000565 RID: 1381 RVA: 0x00023758 File Offset: 0x00021958
	private void RpcWriter___Observers_UpdateDropdown_1692629761(int playerId, int teamId)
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
		writer.WriteInt32(playerId, AutoPackType.Packed);
		writer.WriteInt32(teamId, AutoPackType.Packed);
		base.SendObserversRpc(1U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000566 RID: 1382 RVA: 0x00023825 File Offset: 0x00021A25
	public void RpcLogic___UpdateDropdown_1692629761(int playerId, int teamId)
	{
		if (GameObject.Find(string.Format("TeamIdDropdownPlayer{0}", playerId)) != null)
		{
			GameObject.Find(string.Format("TeamIdDropdownPlayer{0}", playerId)).GetComponent<TMP_Dropdown>().value = teamId;
		}
	}

	// Token: 0x06000567 RID: 1383 RVA: 0x00023864 File Offset: 0x00021A64
	private void RpcReader___Observers_UpdateDropdown_1692629761(PooledReader PooledReader0, Channel channel)
	{
		int playerId = PooledReader0.ReadInt32(AutoPackType.Packed);
		int teamId = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___UpdateDropdown_1692629761(playerId, teamId);
	}

	// Token: 0x06000568 RID: 1384 RVA: 0x000238B0 File Offset: 0x00021AB0
	private void RpcWriter___Server_SetRoundIndex_3316948804(int n)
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
		writer.WriteInt32(n, AutoPackType.Packed);
		base.SendServerRpc(2U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000569 RID: 1385 RVA: 0x0002395C File Offset: 0x00021B5C
	public void RpcLogic___SetRoundIndex_3316948804(int n)
	{
		this.sync___set_value_TakeIndex(n, true);
	}

	// Token: 0x0600056A RID: 1386 RVA: 0x00023968 File Offset: 0x00021B68
	private void RpcReader___Server_SetRoundIndex_3316948804(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int n = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___SetRoundIndex_3316948804(n);
	}

	// Token: 0x17000075 RID: 117
	// (get) Token: 0x0600056B RID: 1387 RVA: 0x000239AB File Offset: 0x00021BAB
	// (set) Token: 0x0600056C RID: 1388 RVA: 0x000239B3 File Offset: 0x00021BB3
	public int SyncAccessor_TakeIndex
	{
		get
		{
			return this.TakeIndex;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.TakeIndex = value;
			}
			this.syncVar___TakeIndex.SetValue(value, value);
		}
	}

	// Token: 0x0600056D RID: 1389 RVA: 0x000239E8 File Offset: 0x00021BE8
	public virtual bool ReadSyncVar___ScoreManager(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 != 4U)
		{
			return false;
		}
		if (PooledReader0 == null)
		{
			this.sync___set_value_TakeIndex(this.syncVar___TakeIndex.GetValue(true), true);
			return true;
		}
		int value = PooledReader0.ReadInt32(AutoPackType.Packed);
		this.sync___set_value_TakeIndex(value, Boolean2);
		return true;
	}

	// Token: 0x0600056E RID: 1390 RVA: 0x00023A3F File Offset: 0x00021C3F
	public virtual void Awake___UserLogic()
	{
		if (!ScoreManager.Instance)
		{
			ScoreManager.Instance = this;
			return;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0400053A RID: 1338
	public static ScoreManager Instance;

	// Token: 0x0400053B RID: 1339
	[SyncObject(WritePermissions = WritePermission.ServerOnly)]
	public readonly SyncDictionary<int, int> PlayerIdToTeamId = new SyncDictionary<int, int>();

	// Token: 0x0400053C RID: 1340
	[SyncObject(WritePermissions = WritePermission.ServerOnly)]
	public readonly SyncDictionary<int, List<int>> TeamIdToPlayerIds = new SyncDictionary<int, List<int>>();

	// Token: 0x0400053D RID: 1341
	[SyncObject(WritePermissions = WritePermission.ServerOnly)]
	public readonly SyncDictionary<int, int> Points = new SyncDictionary<int, int>();

	// Token: 0x0400053E RID: 1342
	public int RoundScoreRequiredToWin = 5;

	// Token: 0x0400053F RID: 1343
	[SyncObject(WritePermissions = WritePermission.ServerOnly)]
	public readonly SyncDictionary<int, int> RoundScore = new SyncDictionary<int, int>();

	// Token: 0x04000540 RID: 1344
	[SyncVar]
	public int TakeIndex;

	// Token: 0x04000541 RID: 1345
	public SyncVar<int> syncVar___TakeIndex;

	// Token: 0x04000542 RID: 1346
	private bool dll;

	// Token: 0x04000543 RID: 1347
	private bool dll;
}
