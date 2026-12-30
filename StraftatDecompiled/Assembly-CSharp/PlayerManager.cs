using System;
using System.Collections;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Managing.Scened;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

// Token: 0x02000077 RID: 119
public class PlayerManager : NetworkBehaviour
{
	// Token: 0x060004F3 RID: 1267 RVA: 0x00021675 File Offset: 0x0001F875
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060004F4 RID: 1268 RVA: 0x00021689 File Offset: 0x0001F889
	private void OnEnable()
	{
		InstanceFinder.SceneManager.OnLoadStart += this.OnLoadSceneStart;
		InstanceFinder.SceneManager.OnLoadEnd += this.OnLoadSceneEnd;
	}

	// Token: 0x060004F5 RID: 1269 RVA: 0x000216B7 File Offset: 0x0001F8B7
	private void Start()
	{
		this.mapsManager = MapsManager.Instance;
	}

	// Token: 0x060004F6 RID: 1270 RVA: 0x000216C4 File Offset: 0x0001F8C4
	private void Update()
	{
		if (!base.IsOwner)
		{
			return;
		}
		if (this.SpawnedObject && PauseManager.Instance.inMainMenu)
		{
			this.SpawnedObject.SetActive(false);
			this.DespawnServer(this.SpawnedObject);
		}
		if (this.waitForRoundStartCoroutine != null && PauseManager.Instance.inMainMenu)
		{
			base.StopCoroutine(this.waitForRoundStartCoroutine);
			GameManager.Instance.hasSetStartTime = false;
			this.waitForRoundStartCoroutine = null;
		}
	}

	// Token: 0x060004F7 RID: 1271 RVA: 0x0002173D File Offset: 0x0001F93D
	public void WaitForRoundStartCoroutineStart()
	{
		if (this.waitForRoundStartCoroutine != null)
		{
			Debug.LogWarning("WaitForRoundStartCoroutine already running, stopping it before starting a new one.");
			base.StopCoroutine(this.waitForRoundStartCoroutine);
		}
		this.waitForRoundStartCoroutine = base.StartCoroutine(this.WaitForRoundStart());
	}

	// Token: 0x060004F8 RID: 1272 RVA: 0x0002176F File Offset: 0x0001F96F
	public IEnumerator WaitForRoundStart()
	{
		if (this.ClientScript.nonSteamworksTransport || SceneMotor.Instance.testMap || PauseManager.Instance.inVictoryMenu || PauseManager.Instance.inMainMenu)
		{
			this.SetPlayerMove(true);
			PauseManager.Instance.InvokeRoundStarted();
			Debug.Log(string.Format("Skipping round start... nonSteamworksTransport: {0}, testMap: {1}, inVictoryMenu: {2}, inMainMenu: {3}", new object[]
			{
				this.ClientScript.nonSteamworksTransport,
				this.mapsManager.inExplorationMap,
				PauseManager.Instance.inVictoryMenu,
				PauseManager.Instance.inMainMenu
			}));
			this.waitForRoundStartCoroutine = null;
			yield break;
		}
		this.SetPlayerMove(false);
		yield return new WaitForSeconds(0.5f);
		this.IncrementReadyPlayers(null);
		if (base.IsServer)
		{
			this.CheckTimer = -10f;
			while (!GameManager.Instance.ConnectionsToStartGame.SetEquals(GameManager.Instance.NetworkConnectionsReady))
			{
				this.CheckTimer += Time.deltaTime;
				if (this.CheckTimer >= 7.5f)
				{
					Debug.LogWarning("Connection check timeout reached, proceeding with the round start.");
					break;
				}
				yield return null;
				GameManager.Instance.ConnectionsToStartGame.RemoveWhere((NetworkConnection c) => !c.IsActive);
				GameManager.Instance.NetworkConnectionsReady.RemoveWhere((NetworkConnection c) => !GameManager.Instance.ConnectionsToStartGame.Contains(c));
			}
			GameManager.Instance.ConnectionsToStartGame.Clear();
			GameManager.Instance.NetworkConnectionsReady.Clear();
			float num = (ScoreManager.Instance.SyncAccessor_TakeIndex == 0) ? 3f : 1.2f;
			num += 0.25f;
			GameManager.Instance.SetStartTime(num);
		}
		else
		{
			while (!GameManager.Instance.hasSetStartTime)
			{
				yield return null;
			}
		}
		GameManager.Instance.hasSetStartTime = false;
		PauseManager.Instance.startRound = true;
		PauseManager.Instance.StartRoundDelay(GameManager.Instance.timeTillStart);
		double elapsedTime = 0.0;
		while (elapsedTime < (double)GameManager.Instance.timeTillStart)
		{
			elapsedTime += (double)Time.deltaTime;
			yield return null;
		}
		Settings instance = Settings.Instance;
		if (instance != null)
		{
			instance.AchievementTakeStarted();
		}
		this.SetPlayerMove(true);
		PauseManager.Instance.startRound = false;
		this.player.setupScript.EnableTaserEffectServer();
		string str = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
		Debug.Log("CAN MOVE at Current Time: " + str);
		this.waitForRoundStartCoroutine = null;
		yield break;
	}

	// Token: 0x060004F9 RID: 1273 RVA: 0x0002177E File Offset: 0x0001F97E
	[ServerRpc(RequireOwnership = false)]
	public void IncrementReadyPlayers(NetworkConnection conn = null)
	{
		this.RpcWriter___Server_IncrementReadyPlayers_328543758(conn);
	}

	// Token: 0x060004FA RID: 1274 RVA: 0x0002178A File Offset: 0x0001F98A
	[ServerRpc(RequireOwnership = false, RunLocally = true)]
	public void SetPlayerMove(bool state)
	{
		this.RpcWriter___Server_SetPlayerMove_1140765316(state);
		this.RpcLogic___SetPlayerMove_1140765316(state);
	}

	// Token: 0x060004FB RID: 1275 RVA: 0x000217A0 File Offset: 0x0001F9A0
	public void OnLoadSceneStart(SceneLoadStartEventArgs args)
	{
		if (this.SpawnedObject)
		{
			base.Despawn(this.SpawnedObject, null);
		}
	}

	// Token: 0x060004FC RID: 1276 RVA: 0x000217D0 File Offset: 0x0001F9D0
	public void PopulateSpawnPoints()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("Spawnpoints");
		this.SpawnPoint1v1 = (gameObject ? gameObject.GetComponentsInChildren<SpawnPoint>() : Array.Empty<SpawnPoint>());
		GameObject gameObject2 = GameObject.FindGameObjectWithTag("Spawnpoints4Player");
		this.SpawnPoint4v4 = (gameObject2 ? gameObject2.GetComponentsInChildren<SpawnPoint>() : Array.Empty<SpawnPoint>());
		this.SetActiveSpawnPoints();
	}

	// Token: 0x060004FD RID: 1277 RVA: 0x00021830 File Offset: 0x0001FA30
	public void SetActiveSpawnPoints()
	{
		if (this.ClientScript.nonSteamworksTransport)
		{
			this.CurrentSpawnPoints = this.SpawnPoint1v1;
			return;
		}
		if (SteamLobby.Instance.players.Count > 2)
		{
			if (this.SpawnPoint4v4.Length != 0)
			{
				this.CurrentSpawnPoints = this.SpawnPoint4v4;
				return;
			}
			Debug.LogError("No spawn points found for 4+ players! Falling back to 1v1 spawn points.");
		}
		this.CurrentSpawnPoints = this.SpawnPoint1v1;
	}

	// Token: 0x060004FE RID: 1278 RVA: 0x00021898 File Offset: 0x0001FA98
	public void OnLoadSceneEnd(SceneLoadEndEventArgs args)
	{
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MainMenu" && !PauseManager.Instance.inMainMenu)
		{
			this.ClientScript.ServerSetPlayerReadyState(false);
			Debug.Log("main menu player manager");
		}
		if (this.SpawnedObject != null)
		{
			return;
		}
		this.PopulateSpawnPoints();
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "EmptyScene")
		{
			PauseManager.Instance.InvokeBeforeSpawn();
			this.NewSceneSpawn();
		}
	}

	// Token: 0x060004FF RID: 1279 RVA: 0x00021920 File Offset: 0x0001FB20
	public void TryRespawn()
	{
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MainMenu")
		{
			return;
		}
		if (!base.IsOwner)
		{
			return;
		}
		AnimResetOnRound[] array = UnityEngine.Object.FindObjectsOfType<AnimResetOnRound>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].StartNewRound();
		}
		this.CmdRespawn();
		PauseManager.Instance.startRound = false;
	}

	// Token: 0x06000500 RID: 1280 RVA: 0x00021980 File Offset: 0x0001FB80
	private Transform ReturnSpawnPoint()
	{
		if (this.CurrentSpawnPoints.Length == 0)
		{
			return null;
		}
		PlayerManager.Shuffle(this.CurrentSpawnPoints);
		foreach (SpawnPoint spawnPoint in this.CurrentSpawnPoints)
		{
			if (spawnPoint.gameObject.activeInHierarchy && Physics.OverlapSphereNonAlloc(spawnPoint.transform.position, spawnPoint.Radius, null, 5) == 0)
			{
				return spawnPoint.transform;
			}
		}
		return this.CurrentSpawnPoints[0].transform;
	}

	// Token: 0x06000501 RID: 1281 RVA: 0x000219F8 File Offset: 0x0001FBF8
	private static void Shuffle(SpawnPoint[] spawnPoints)
	{
		for (int i = 0; i < spawnPoints.Length; i++)
		{
			SpawnPoint spawnPoint = spawnPoints[i];
			int num = UnityEngine.Random.Range(i, spawnPoints.Length);
			spawnPoints[i] = spawnPoints[num];
			spawnPoints[num] = spawnPoint;
		}
	}

	// Token: 0x06000502 RID: 1282 RVA: 0x00021A2C File Offset: 0x0001FC2C
	[ServerRpc]
	private void CmdRespawn()
	{
		this.RpcWriter___Server_CmdRespawn_2166136261();
	}

	// Token: 0x06000503 RID: 1283 RVA: 0x00021A40 File Offset: 0x0001FC40
	public void NewSceneSpawn()
	{
		if (!base.IsOwner)
		{
			return;
		}
		SaveLoadSystem.Instance.Save();
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MainMenu")
		{
			return;
		}
		this.StartTrigger = true;
		if (SceneMotor.Instance && !SceneMotor.Instance.testMap)
		{
			Settings.Instance.IncreaseRoundsPlayed();
		}
		base.StartCoroutine(SceneMotor.Instance.StartGameClients());
		this.CmdNewSceneSpawn(CosmeticsManager.Instance.currentsuitIndex, CosmeticsManager.Instance.currentcigIndex);
	}

	// Token: 0x06000504 RID: 1284 RVA: 0x00021AD0 File Offset: 0x0001FCD0
	[ServerRpc]
	private void CmdNewSceneSpawn(int suitIndex, int cigIndex)
	{
		this.RpcWriter___Server_CmdNewSceneSpawn_1692629761(suitIndex, cigIndex);
	}

	// Token: 0x06000505 RID: 1285 RVA: 0x00021AEC File Offset: 0x0001FCEC
	public void RoundSpawn()
	{
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MainMenu")
		{
			return;
		}
		if (!base.IsOwner)
		{
			return;
		}
		this.StartTrigger = true;
		this.CmdNewRoundSpawn(CosmeticsManager.Instance.currentsuitIndex, CosmeticsManager.Instance.currentcigIndex);
	}

	// Token: 0x06000506 RID: 1286 RVA: 0x00021B40 File Offset: 0x0001FD40
	[ServerRpc]
	private void CmdNewRoundSpawn(int suitIndex, int cigIndex)
	{
		this.RpcWriter___Server_CmdNewRoundSpawn_1692629761(suitIndex, cigIndex);
	}

	// Token: 0x06000507 RID: 1287 RVA: 0x00021B5C File Offset: 0x0001FD5C
	private void SpawnPlayer(int suitIndex, int cigIndex)
	{
		this.SetActiveSpawnPoints();
		SpawnPoint spawnPoint;
		if (SteamLobby.Instance.players.Count <= 2)
		{
			int num = (this.ClientScript.PlayerId == 0) ? 0 : 1;
			spawnPoint = this.CurrentSpawnPoints[(ScoreManager.Instance.SyncAccessor_TakeIndex + num) % this.CurrentSpawnPoints.Length];
		}
		else
		{
			int[] connectedTeams = GameManager.Instance.GetConnectedTeams();
			if (connectedTeams.Length == 2 && ScoreManager.Instance.GetPlayerIdsForTeam(connectedTeams[0]).Count == 2 && ScoreManager.Instance.GetPlayerIdsForTeam(connectedTeams[1]).Count == 2)
			{
				int teamId = ScoreManager.Instance.GetTeamId(this.ClientScript.PlayerId);
				Array.Sort<int>(connectedTeams);
				int num2 = Array.IndexOf<int>(connectedTeams, teamId);
				int num3 = ScoreManager.Instance.TeamIdToPlayerIds[teamId].IndexOf(this.ClientScript.PlayerId);
				int num4 = (ScoreManager.Instance.SyncAccessor_TakeIndex + num2 + num3 * 2) % this.CurrentSpawnPoints.Length;
				spawnPoint = this.CurrentSpawnPoints[num4];
			}
			else
			{
				spawnPoint = this.CurrentSpawnPoints[(ScoreManager.Instance.SyncAccessor_TakeIndex + this.ClientScript.PlayerId) % this.CurrentSpawnPoints.Length];
			}
		}
		this.SpawnPlayer(suitIndex, cigIndex, spawnPoint.transform.position, Quaternion.Euler(0f, spawnPoint.transform.eulerAngles.y, 0f));
	}

	// Token: 0x06000508 RID: 1288 RVA: 0x00021CC0 File Offset: 0x0001FEC0
	private void SpawnPlayer(int suitIndex, int cigIndex, Vector3 position, Quaternion rotation)
	{
		if (GameManager.Instance != null)
		{
			GameManager.Instance.alivePlayers.Add(this.ClientScript.PlayerId);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.characterPrefab, position, rotation);
		gameObject.GetComponent<PlayerHealth>().sync___set_value_spawnGeneration(GameManager.Instance.SyncAccessor_currentTakeGeneration, true);
		this.SpawnedObject = gameObject;
		this.player = gameObject.GetComponent<FirstPersonController>();
		gameObject.GetComponentInChildren<VisualInfo>().name.text = this.ClientScript.PlayerName;
		gameObject.GetComponent<PlayerValues>().sync___set_value_playerClient(this.ClientScript, true);
		PlayerSetup component = gameObject.GetComponent<PlayerSetup>();
		component.sync___set_value_mat(suitIndex, true);
		component.sync___set_value_cig(cigIndex, true);
		base.Spawn(gameObject, base.Owner);
	}

	// Token: 0x06000509 RID: 1289 RVA: 0x00021D7C File Offset: 0x0001FF7C
	private void UnsubscribeFromInput()
	{
		this.player.move.Disable();
		this.player.moveUp.Disable();
		this.player.jump.Disable();
		this.player.run.Disable();
		this.player.lookY.Disable();
		this.player.lookX.Disable();
		this.player.crouch.Disable();
		this.player.leanLeft.Disable();
		this.player.leanRight.Disable();
		this.player.jump.performed -= this.player.Jump;
		this.player.crouch.performed -= this.player.Slide;
		this.player.crouch.started -= this.player.SetCrouch;
		this.player.crouch.canceled -= this.player.SetCrouch;
		this.player.crouch.canceled -= this.player.SlideEnd;
	}

	// Token: 0x0600050A RID: 1290 RVA: 0x00021EC0 File Offset: 0x000200C0
	[ServerRpc]
	private void DespawnServer(GameObject obj)
	{
		this.RpcWriter___Server_DespawnServer_1934289915(obj);
	}

	// Token: 0x0600050C RID: 1292 RVA: 0x00021F08 File Offset: 0x00020108
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_PlayerManager_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_PlayerManager_Assembly-CSharp.dll = true;
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_IncrementReadyPlayers_328543758));
		base.RegisterServerRpc(1U, new ServerRpcDelegate(this.RpcReader___Server_SetPlayerMove_1140765316));
		base.RegisterServerRpc(2U, new ServerRpcDelegate(this.RpcReader___Server_CmdRespawn_2166136261));
		base.RegisterServerRpc(3U, new ServerRpcDelegate(this.RpcReader___Server_CmdNewSceneSpawn_1692629761));
		base.RegisterServerRpc(4U, new ServerRpcDelegate(this.RpcReader___Server_CmdNewRoundSpawn_1692629761));
		base.RegisterServerRpc(5U, new ServerRpcDelegate(this.RpcReader___Server_DespawnServer_1934289915));
	}

	// Token: 0x0600050D RID: 1293 RVA: 0x00021FB0 File Offset: 0x000201B0
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_PlayerManager_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_PlayerManager_Assembly-CSharp.dll = true;
	}

	// Token: 0x0600050E RID: 1294 RVA: 0x00021FC3 File Offset: 0x000201C3
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600050F RID: 1295 RVA: 0x00021FD4 File Offset: 0x000201D4
	private void RpcWriter___Server_IncrementReadyPlayers_328543758(NetworkConnection conn = null)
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

	// Token: 0x06000510 RID: 1296 RVA: 0x0002206E File Offset: 0x0002026E
	public void RpcLogic___IncrementReadyPlayers_328543758(NetworkConnection conn = null)
	{
		GameManager.Instance.NetworkConnectionsReady.Add(conn);
		this.CheckTimer = 0f;
	}

	// Token: 0x06000511 RID: 1297 RVA: 0x0002208C File Offset: 0x0002028C
	private void RpcReader___Server_IncrementReadyPlayers_328543758(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___IncrementReadyPlayers_328543758(conn);
	}

	// Token: 0x06000512 RID: 1298 RVA: 0x000220B0 File Offset: 0x000202B0
	private void RpcWriter___Server_SetPlayerMove_1140765316(bool state)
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
		writer.WriteBoolean(state);
		base.SendServerRpc(1U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000513 RID: 1299 RVA: 0x00022157 File Offset: 0x00020357
	public void RpcLogic___SetPlayerMove_1140765316(bool state)
	{
		this.player.sync___set_value_canMove(state, true);
	}

	// Token: 0x06000514 RID: 1300 RVA: 0x00022168 File Offset: 0x00020368
	private void RpcReader___Server_SetPlayerMove_1140765316(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		bool state = PooledReader0.ReadBoolean();
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___SetPlayerMove_1140765316(state);
	}

	// Token: 0x06000515 RID: 1301 RVA: 0x000221A8 File Offset: 0x000203A8
	private void RpcWriter___Server_CmdRespawn_2166136261()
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
		base.SendServerRpc(2U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000516 RID: 1302 RVA: 0x0002229C File Offset: 0x0002049C
	private void RpcLogic___CmdRespawn_2166136261()
	{
		if (this.SpawnedObject != null)
		{
			this.UnsubscribeFromInput();
			base.Despawn(this.SpawnedObject, null);
		}
		Transform transform = this.ReturnSpawnPoint();
		if (transform)
		{
			this.SpawnPlayer(CosmeticsManager.Instance.currentsuitIndex, CosmeticsManager.Instance.currentcigIndex, transform.position, Quaternion.Euler(0f, transform.eulerAngles.y, 0f));
			return;
		}
		Debug.LogError("All spawns are occupied.");
	}

	// Token: 0x06000517 RID: 1303 RVA: 0x00022328 File Offset: 0x00020528
	private void RpcReader___Server_CmdRespawn_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___CmdRespawn_2166136261();
	}

	// Token: 0x06000518 RID: 1304 RVA: 0x0002235C File Offset: 0x0002055C
	private void RpcWriter___Server_CmdNewSceneSpawn_1692629761(int suitIndex, int cigIndex)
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
		writer.WriteInt32(suitIndex, AutoPackType.Packed);
		writer.WriteInt32(cigIndex, AutoPackType.Packed);
		base.SendServerRpc(3U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000519 RID: 1305 RVA: 0x00022474 File Offset: 0x00020674
	private void RpcLogic___CmdNewSceneSpawn_1692629761(int suitIndex, int cigIndex)
	{
		if (PauseManager.Instance && PauseManager.Instance.inMainMenu)
		{
			return;
		}
		if (this.SpawnedObject)
		{
			this.UnsubscribeFromInput();
			this.SpawnedObject.SetActive(false);
			base.Despawn(this.SpawnedObject, null);
		}
		this.SpawnPlayer(suitIndex, cigIndex);
	}

	// Token: 0x0600051A RID: 1306 RVA: 0x000224D8 File Offset: 0x000206D8
	private void RpcReader___Server_CmdNewSceneSpawn_1692629761(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int suitIndex = PooledReader0.ReadInt32(AutoPackType.Packed);
		int cigIndex = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___CmdNewSceneSpawn_1692629761(suitIndex, cigIndex);
	}

	// Token: 0x0600051B RID: 1307 RVA: 0x00022538 File Offset: 0x00020738
	private void RpcWriter___Server_CmdNewRoundSpawn_1692629761(int suitIndex, int cigIndex)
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
		writer.WriteInt32(suitIndex, AutoPackType.Packed);
		writer.WriteInt32(cigIndex, AutoPackType.Packed);
		base.SendServerRpc(4U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x0600051C RID: 1308 RVA: 0x00022650 File Offset: 0x00020850
	private void RpcLogic___CmdNewRoundSpawn_1692629761(int suitIndex, int cigIndex)
	{
		if (this.SpawnedObject != null)
		{
			this.UnsubscribeFromInput();
			this.SpawnedObject.SetActive(false);
			base.Despawn(this.SpawnedObject, null);
		}
		this.SpawnPlayer(suitIndex, cigIndex);
	}

	// Token: 0x0600051D RID: 1309 RVA: 0x0002269C File Offset: 0x0002089C
	private void RpcReader___Server_CmdNewRoundSpawn_1692629761(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int suitIndex = PooledReader0.ReadInt32(AutoPackType.Packed);
		int cigIndex = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___CmdNewRoundSpawn_1692629761(suitIndex, cigIndex);
	}

	// Token: 0x0600051E RID: 1310 RVA: 0x000226FC File Offset: 0x000208FC
	private void RpcWriter___Server_DespawnServer_1934289915(GameObject obj)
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
		writer.WriteGameObject(obj);
		base.SendServerRpc(5U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x0600051F RID: 1311 RVA: 0x00022800 File Offset: 0x00020A00
	private void RpcLogic___DespawnServer_1934289915(GameObject obj)
	{
		if (obj)
		{
			base.Despawn(obj, null);
		}
	}

	// Token: 0x06000520 RID: 1312 RVA: 0x00022828 File Offset: 0x00020A28
	private void RpcReader___Server_DespawnServer_1934289915(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___DespawnServer_1934289915(obj);
	}

	// Token: 0x06000521 RID: 1313 RVA: 0x0002286A File Offset: 0x00020A6A
	public virtual void Awake___UserLogic()
	{
		this.ClientScript = base.GetComponent<ClientInstance>();
		this.PopulateSpawnPoints();
	}

	// Token: 0x04000509 RID: 1289
	[Tooltip("Character prefab to spawn.")]
	[FormerlySerializedAs("_characterPrefab")]
	[SerializeField]
	private GameObject characterPrefab;

	// Token: 0x0400050A RID: 1290
	private GameObject SpawnedObject;

	// Token: 0x0400050B RID: 1291
	private SpawnPoint[] CurrentSpawnPoints = Array.Empty<SpawnPoint>();

	// Token: 0x0400050C RID: 1292
	private SpawnPoint[] SpawnPoint1v1 = Array.Empty<SpawnPoint>();

	// Token: 0x0400050D RID: 1293
	private SpawnPoint[] SpawnPoint4v4 = Array.Empty<SpawnPoint>();

	// Token: 0x0400050E RID: 1294
	private ClientInstance ClientScript;

	// Token: 0x0400050F RID: 1295
	[HideInInspector]
	public FirstPersonController player;

	// Token: 0x04000510 RID: 1296
	private MapsManager mapsManager;

	// Token: 0x04000511 RID: 1297
	private bool StartTrigger = true;

	// Token: 0x04000512 RID: 1298
	public Coroutine waitForRoundStartCoroutine;

	// Token: 0x04000513 RID: 1299
	private const float ConnectionCheckTimeout = 7.5f;

	// Token: 0x04000514 RID: 1300
	private float CheckTimer;

	// Token: 0x04000515 RID: 1301
	private bool dll;

	// Token: 0x04000516 RID: 1302
	private bool dll;
}
