using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ComputerysModdingUtilities;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Managing.Transporting;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Object.Synchronizing;
using FishNet.Serializing;
using FishNet.Serializing.Generated;
using FishNet.Transporting;
using FishySteamworks;
using HeathenEngineering.SteamworksIntegration;
using Steamworks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

// Token: 0x020000D5 RID: 213
public class ClientInstance : NetworkBehaviour
{
	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x06000B3E RID: 2878 RVA: 0x000500C8 File Offset: 0x0004E2C8
	public string PlayerNameTag
	{
		get
		{
			return string.Format("{{PLAYER_NAME}}:{{{0}}}", this.PlayerId);
		}
	}

	// Token: 0x06000B3F RID: 2879 RVA: 0x000500DF File Offset: 0x0004E2DF
	public static string ReplaceAllPlayerNameTags(string inputString)
	{
		return ClientInstance.PlayerNameTagRegex.Replace(inputString, delegate(Match match)
		{
			int key;
			ClientInstance clientInstance;
			if (int.TryParse(match.Groups[1].Value, out key) && ClientInstance.playerInstances.TryGetValue(key, out clientInstance))
			{
				return clientInstance.PlayerName;
			}
			return match.Value;
		});
	}

	// Token: 0x06000B40 RID: 2880 RVA: 0x0005010C File Offset: 0x0004E30C
	public override void OnStartClient()
	{
		base.OnStartClient();
		bool flag = this.transportManager.Transport == this.networkManager.gameObject.GetComponent<FishySteamworks>();
		if (base.IsServer)
		{
			this.SetSyncValues(base.GetComponent<NetworkObject>());
		}
		if (base.IsOwner)
		{
			this.playerControls = InputManager.inputActions;
			this.record = this.playerControls.Player.VoiceChat;
			this.record.Enable();
			ClientInstance.Instance = this;
			this.PlayerSpawner = base.GetComponent<PlayerManager>();
			this.pauseManager = PauseManager.Instance;
			if (!SteamLobby.Instance.isInExplorationMap)
			{
				SoundManager.Instance.PlaySound(this.joinSfx);
			}
			if (!flag)
			{
				this.PlayerSpawner.PopulateSpawnPoints();
				this.PlayerSpawner.TryRespawn();
				return;
			}
			LobbyController.Instance.LocalPlayerController = this;
			if (!base.IsServer)
			{
				PauseManager.Instance.WriteLog(PlayerNameGradientManager.Instance.GetPersonaName() + " joined the lobby");
			}
			if (base.IsServer)
			{
				GameManager.Instance.sync___set_value_playingTeams(SteamLobby.Instance.playingTeams, true);
				if (SteamLobby.Instance.playingTeams)
				{
					ScoreManager.Instance.Default2v2();
				}
			}
			this.UpdateNameGradientServer(PlayerNameGradientManager.Instance.selectedIndex);
			PlayerNameGradientManager.GradientChanged += this.UpdateNameGradientServer;
			this.ReportModsToServer(AssemblyScanner.AllModNames);
		}
		else if (flag)
		{
			if (InstanceFinder.TimeManager.ClientUptime > 0.5f)
			{
				SoundManager.Instance.PlaySound(this.joinSfx);
			}
			if (SteamLobby.Instance.isInExplorationMap && InstanceFinder.NetworkManager.IsServer && UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "MainMenu")
			{
				SceneMotor.Instance.LeaveMatchForAll(null);
				MenuController.Instance.OpenGame();
				SceneMotor.Instance.testMap = false;
			}
			base.StartCoroutine(this.AddPlayerToHistory(this));
		}
		this.alreadySpawned = true;
		Settings instance = Settings.Instance;
		if (instance == null)
		{
			return;
		}
		instance.OnPlayerJoin();
	}

	// Token: 0x06000B41 RID: 2881 RVA: 0x00050314 File Offset: 0x0004E514
	[ServerRpc]
	private void ReportModsToServer(string[] modNames)
	{
		this.RpcWriter___Server_ReportModsToServer_1782520955(modNames);
	}

	// Token: 0x06000B42 RID: 2882 RVA: 0x00050320 File Offset: 0x0004E520
	[ObserversRpc(ExcludeOwner = true)]
	private void ReceiveModsFromServer(string[] modNames)
	{
		this.RpcWriter___Observers_ReceiveModsFromServer_1782520955(modNames);
	}

	// Token: 0x06000B43 RID: 2883 RVA: 0x00050337 File Offset: 0x0004E537
	private IEnumerator AddPlayerToHistory(ClientInstance self)
	{
		yield return new WaitForSeconds(5f);
		if (self)
		{
			Settings.Instance.AddPlayerToHistory(self);
		}
		yield break;
	}

	// Token: 0x06000B44 RID: 2884 RVA: 0x00050346 File Offset: 0x0004E546
	private IEnumerator StopPlayerRunning(int id)
	{
		yield return new WaitForSeconds(1f);
		this.MenuAnimationServer(0, id);
		yield break;
	}

	// Token: 0x06000B45 RID: 2885 RVA: 0x0005035C File Offset: 0x0004E55C
	private void SetSyncValues(NetworkObject newPlayer)
	{
		NetworkConnection owner = newPlayer.Owner;
		ulong num;
		if (!ulong.TryParse(owner.GetAddress(), out num))
		{
			Debug.LogError("Failed to parse SteamID from connection address?!?!?, somthing is wrong, or I made a bad guess about how any of this undocumented shit works.");
			return;
		}
		Debug.Log(string.Format("A Player with the steamid: {0} joined in ({1}", num, SteamFriends.GetFriendPersonaName(new CSteamID(num))));
		int num2 = 0;
		while (ClientInstance.playerInstances.ContainsKey(num2))
		{
			num2++;
		}
		if (num2 >= SteamLobby.Instance.maxPlayers)
		{
			Debug.Log(string.Format("Lobby full, rejecting player {0} (wanted id {1}, max {2})", num, num2, SteamLobby.Instance.maxPlayers));
			GameManager.Instance.CmdKickPlayer(owner, "Lobby is full");
			return;
		}
		this.AddNewPlayer(owner, newPlayer, num2, num);
		this.UpdateOnClients(SteamLobby.Instance.maxPlayers);
		this.RunIntoLobby(num2);
		this.InitiateClient(owner, num2);
	}

	// Token: 0x06000B46 RID: 2886 RVA: 0x00050430 File Offset: 0x0004E630
	[ObserversRpc]
	private void UpdateOnClients(int maxPlayers)
	{
		this.RpcWriter___Observers_UpdateOnClients_3316948804(maxPlayers);
	}

	// Token: 0x06000B47 RID: 2887 RVA: 0x0005043C File Offset: 0x0004E63C
	[ContextMenu("UpdateOnClients")]
	public void UpdateOnClients()
	{
		LobbyController.Instance.UpdateLobbyName();
		LobbyController.Instance.UpdatePlayerList();
	}

	// Token: 0x06000B48 RID: 2888 RVA: 0x00050454 File Offset: 0x0004E654
	[ObserversRpc(BufferLast = true)]
	private void AddNewPlayer(NetworkConnection owner, NetworkObject newPlayer, int id, ulong steamid)
	{
		this.RpcWriter___Observers_AddNewPlayer_2166193949(owner, newPlayer, id, steamid);
	}

	// Token: 0x06000B49 RID: 2889 RVA: 0x00050477 File Offset: 0x0004E677
	[ServerRpc]
	public void UpdateNameGradientServer(int newGrad)
	{
		this.RpcWriter___Server_UpdateNameGradientServer_3316948804(newGrad);
	}

	// Token: 0x06000B4A RID: 2890 RVA: 0x00050483 File Offset: 0x0004E683
	[ObserversRpc]
	public void UpdateNameGradientClient(int newGrad)
	{
		this.RpcWriter___Observers_UpdateNameGradientClient_3316948804(newGrad);
	}

	// Token: 0x06000B4B RID: 2891 RVA: 0x00050490 File Offset: 0x0004E690
	[ObserversRpc]
	private void RunIntoLobby(int id)
	{
		this.RpcWriter___Observers_RunIntoLobby_3316948804(id);
	}

	// Token: 0x06000B4C RID: 2892 RVA: 0x000504A7 File Offset: 0x0004E6A7
	[TargetRpc]
	private void InitiateClient(NetworkConnection conn, int id)
	{
		this.RpcWriter___Target_InitiateClient_2681120339(conn, id);
	}

	// Token: 0x06000B4D RID: 2893 RVA: 0x000504B7 File Offset: 0x0004E6B7
	[ServerRpc(RequireOwnership = false)]
	public void UpdateServerMaxPlayers()
	{
		this.RpcWriter___Server_UpdateServerMaxPlayers_2166136261();
	}

	// Token: 0x06000B4E RID: 2894 RVA: 0x000504BF File Offset: 0x0004E6BF
	[ObserversRpc]
	private void UpdateObserversMaxPlayers(int maxPlayers)
	{
		this.RpcWriter___Observers_UpdateObserversMaxPlayers_3316948804(maxPlayers);
	}

	// Token: 0x06000B4F RID: 2895 RVA: 0x000504CB File Offset: 0x0004E6CB
	public void ChangeReady()
	{
		this.ServerSetPlayerReady();
	}

	// Token: 0x06000B50 RID: 2896 RVA: 0x000504D3 File Offset: 0x0004E6D3
	[ServerRpc(RequireOwnership = false)]
	private void ServerSetPlayerReady()
	{
		this.RpcWriter___Server_ServerSetPlayerReady_2166136261();
	}

	// Token: 0x06000B51 RID: 2897 RVA: 0x000504DB File Offset: 0x0004E6DB
	[ServerRpc(RequireOwnership = false)]
	public void ServerSetPlayerReadyState(bool state)
	{
		this.RpcWriter___Server_ServerSetPlayerReadyState_1140765316(state);
	}

	// Token: 0x06000B52 RID: 2898 RVA: 0x000504E7 File Offset: 0x0004E6E7
	[ObserversRpc(BufferLast = true)]
	private void PlayerReadyUpdate(bool newValue)
	{
		this.RpcWriter___Observers_PlayerReadyUpdate_1140765316(newValue);
	}

	// Token: 0x06000B53 RID: 2899 RVA: 0x000504F3 File Offset: 0x0004E6F3
	[ObserversRpc]
	private void PlayerReadyUpdated()
	{
		this.RpcWriter___Observers_PlayerReadyUpdated_2166136261();
	}

	// Token: 0x06000B54 RID: 2900 RVA: 0x000504FC File Offset: 0x0004E6FC
	private void OnDisable()
	{
		PlayerNameGradientManager.GradientChanged -= this.UpdateNameGradientServer;
		if (!PauseManager.Instance.inMainMenu || !PauseManager.Instance.inVictoryMenu)
		{
			GameManager.Instance.PlayerDisconnected(this.PlayerId);
		}
		SteamLobby.Instance.players.Remove(base.GetComponent<NetworkObject>());
		LobbyController.Instance.UpdatePlayerList();
		ClientInstance.playerInstances.Remove(this.PlayerId);
		if (this != LobbyController.Instance.LocalPlayerController)
		{
			return;
		}
		if (!SteamLobby.Instance.isInExplorationMap)
		{
			SoundManager.Instance.PlaySound(this.leaveSfx);
		}
		SteamLobby.Instance.LeaveSteamLobby(true);
		ClientInstance.playerInstances.Clear();
		this.record.Disable();
	}

	// Token: 0x06000B55 RID: 2901 RVA: 0x000505C4 File Offset: 0x0004E7C4
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000B56 RID: 2902 RVA: 0x000505E4 File Offset: 0x0004E7E4
	private void Update()
	{
		if (!base.IsOwner)
		{
			return;
		}
		this.VoiceChat();
		this.MenuAnimation();
		if (this.nonSteamworksTransport ? Input.GetKeyDown(KeyCode.G) : (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.Alpha9) && Application.isEditor))
		{
			this.PlayerSpawner.TryRespawn();
		}
	}

	// Token: 0x06000B57 RID: 2903 RVA: 0x00050641 File Offset: 0x0004E841
	[ServerRpc]
	public void DressAboubi(GameObject hat, int matIndex, int cigIndex, int id)
	{
		this.RpcWriter___Server_DressAboubi_2497120398(hat, matIndex, cigIndex, id);
	}

	// Token: 0x06000B58 RID: 2904 RVA: 0x0005065C File Offset: 0x0004E85C
	[ObserversRpc(BufferLast = true)]
	public void DressAboubiObservers(GameObject hat, int matIndex, int cigIndex, int id)
	{
		this.RpcWriter___Observers_DressAboubiObservers_2497120398(hat, matIndex, cigIndex, id);
	}

	// Token: 0x06000B59 RID: 2905 RVA: 0x0005067F File Offset: 0x0004E87F
	[ServerRpc]
	public void PlayVoiceChat(byte[] data)
	{
		this.RpcWriter___Server_PlayVoiceChat_3345084894(data);
	}

	// Token: 0x06000B5A RID: 2906 RVA: 0x0005068B File Offset: 0x0004E88B
	[ObserversRpc]
	public void PlayVoiceChatObservers(byte[] data)
	{
		this.RpcWriter___Observers_PlayVoiceChatObservers_3345084894(data);
	}

	// Token: 0x06000B5B RID: 2907 RVA: 0x00050698 File Offset: 0x0004E898
	private void VoiceChat()
	{
		if (!this.pauseManager.inMainMenu && Camera.main == null)
		{
			this.vstreamRecorder.IsRecording = false;
			return;
		}
		if (!Settings.Instance.enableVoiceChat || !this.vstreamRecorder)
		{
			return;
		}
		if (this.pauseManager.chatting)
		{
			return;
		}
		if (!Settings.Instance.enableVoiceChat)
		{
			this.vstreamRecorder.IsRecording = false;
			this.pauseManager.isRecording = false;
			return;
		}
		switch (Settings.Instance.voiceChatMode)
		{
		case VoiceChatMode.OpenMic:
			this.vstreamRecorder.IsRecording = true;
			this.pauseManager.isRecording = true;
			break;
		case VoiceChatMode.PushToTalk:
			if (this.record.ReadValue<float>() > 0.1f)
			{
				this.vstreamRecorder.IsRecording = true;
				this.pauseManager.isRecording = true;
			}
			else
			{
				this.vstreamRecorder.IsRecording = false;
				this.pauseManager.isRecording = false;
			}
			break;
		case VoiceChatMode.ToggleMute:
			if (!this.record.WasPressedThisFrame())
			{
				return;
			}
			this.vstreamRecorder.IsRecording = !this.vstreamRecorder.IsRecording;
			this.pauseManager.isRecording = this.vstreamRecorder.IsRecording;
			break;
		}
		if (this.SyncAccessor_IsTalking != this.vstreamRecorder.IsRecording)
		{
			this.SetTalking(this.vstreamRecorder.IsRecording);
		}
	}

	// Token: 0x06000B5C RID: 2908 RVA: 0x000507FC File Offset: 0x0004E9FC
	[ServerRpc(RunLocally = true)]
	public void SetTalking(bool isTalking)
	{
		this.RpcWriter___Server_SetTalking_1140765316(isTalking);
		this.RpcLogic___SetTalking_1140765316(isTalking);
	}

	// Token: 0x06000B5D RID: 2909 RVA: 0x00050812 File Offset: 0x0004EA12
	[ServerRpc(RunLocally = true)]
	public void SetTyping(bool isTyping)
	{
		this.RpcWriter___Server_SetTyping_1140765316(isTyping);
		this.RpcLogic___SetTyping_1140765316(isTyping);
	}

	// Token: 0x06000B5E RID: 2910 RVA: 0x00050828 File Offset: 0x0004EA28
	private void MenuAnimation()
	{
		for (int i = 0; i < 6; i++)
		{
			if (Input.GetKeyDown(KeyCode.Alpha1 + i))
			{
				this.MenuAnimationServer(i, this.PlayerId);
			}
		}
	}

	// Token: 0x06000B5F RID: 2911 RVA: 0x00050859 File Offset: 0x0004EA59
	[ServerRpc(RequireOwnership = false)]
	public void MenuAnimationServer(int index, int id)
	{
		this.RpcWriter___Server_MenuAnimationServer_1692629761(index, id);
	}

	// Token: 0x06000B60 RID: 2912 RVA: 0x0005086C File Offset: 0x0004EA6C
	[ObserversRpc]
	public void MenuAnimationObservers(int index, int id)
	{
		this.RpcWriter___Observers_MenuAnimationObservers_1692629761(index, id);
	}

	// Token: 0x06000B61 RID: 2913 RVA: 0x00050887 File Offset: 0x0004EA87
	public void KickSelf()
	{
		if (InstanceFinder.NetworkManager.IsServer)
		{
			return;
		}
		SteamLobby.Instance.LeaveLobby();
	}

	// Token: 0x06000B64 RID: 2916 RVA: 0x000508CC File Offset: 0x0004EACC
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_ClientInstance_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_ClientInstance_Assembly-CSharp.dll = true;
		this.syncVar___IsTyping = new SyncVar<bool>(this, 1U, WritePermission.ClientUnsynchronized, ReadPermission.Observers, -1f, Channel.Reliable, this.IsTyping);
		this.syncVar___IsTalking = new SyncVar<bool>(this, 0U, WritePermission.ClientUnsynchronized, ReadPermission.Observers, -1f, Channel.Reliable, this.IsTalking);
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_ReportModsToServer_1782520955));
		base.RegisterObserversRpc(1U, new ClientRpcDelegate(this.RpcReader___Observers_ReceiveModsFromServer_1782520955));
		base.RegisterObserversRpc(2U, new ClientRpcDelegate(this.RpcReader___Observers_UpdateOnClients_3316948804));
		base.RegisterObserversRpc(3U, new ClientRpcDelegate(this.RpcReader___Observers_AddNewPlayer_2166193949));
		base.RegisterServerRpc(4U, new ServerRpcDelegate(this.RpcReader___Server_UpdateNameGradientServer_3316948804));
		base.RegisterObserversRpc(5U, new ClientRpcDelegate(this.RpcReader___Observers_UpdateNameGradientClient_3316948804));
		base.RegisterObserversRpc(6U, new ClientRpcDelegate(this.RpcReader___Observers_RunIntoLobby_3316948804));
		base.RegisterTargetRpc(7U, new ClientRpcDelegate(this.RpcReader___Target_InitiateClient_2681120339));
		base.RegisterServerRpc(8U, new ServerRpcDelegate(this.RpcReader___Server_UpdateServerMaxPlayers_2166136261));
		base.RegisterObserversRpc(9U, new ClientRpcDelegate(this.RpcReader___Observers_UpdateObserversMaxPlayers_3316948804));
		base.RegisterServerRpc(10U, new ServerRpcDelegate(this.RpcReader___Server_ServerSetPlayerReady_2166136261));
		base.RegisterServerRpc(11U, new ServerRpcDelegate(this.RpcReader___Server_ServerSetPlayerReadyState_1140765316));
		base.RegisterObserversRpc(12U, new ClientRpcDelegate(this.RpcReader___Observers_PlayerReadyUpdate_1140765316));
		base.RegisterObserversRpc(13U, new ClientRpcDelegate(this.RpcReader___Observers_PlayerReadyUpdated_2166136261));
		base.RegisterServerRpc(14U, new ServerRpcDelegate(this.RpcReader___Server_DressAboubi_2497120398));
		base.RegisterObserversRpc(15U, new ClientRpcDelegate(this.RpcReader___Observers_DressAboubiObservers_2497120398));
		base.RegisterServerRpc(16U, new ServerRpcDelegate(this.RpcReader___Server_PlayVoiceChat_3345084894));
		base.RegisterObserversRpc(17U, new ClientRpcDelegate(this.RpcReader___Observers_PlayVoiceChatObservers_3345084894));
		base.RegisterServerRpc(18U, new ServerRpcDelegate(this.RpcReader___Server_SetTalking_1140765316));
		base.RegisterServerRpc(19U, new ServerRpcDelegate(this.RpcReader___Server_SetTyping_1140765316));
		base.RegisterServerRpc(20U, new ServerRpcDelegate(this.RpcReader___Server_MenuAnimationServer_1692629761));
		base.RegisterObserversRpc(21U, new ClientRpcDelegate(this.RpcReader___Observers_MenuAnimationObservers_1692629761));
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___ClientInstance));
	}

	// Token: 0x06000B65 RID: 2917 RVA: 0x00050B4C File Offset: 0x0004ED4C
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_ClientInstance_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_ClientInstance_Assembly-CSharp.dll = true;
		this.syncVar___IsTyping.SetRegistered();
		this.syncVar___IsTalking.SetRegistered();
	}

	// Token: 0x06000B66 RID: 2918 RVA: 0x00050B75 File Offset: 0x0004ED75
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000B67 RID: 2919 RVA: 0x00050B84 File Offset: 0x0004ED84
	private void RpcWriter___Server_ReportModsToServer_1782520955(string[] modNames)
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
		writer.Write___System.String[]FishNet.Serializing.Generated(modNames);
		base.SendServerRpc(0U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000B68 RID: 2920 RVA: 0x00050C85 File Offset: 0x0004EE85
	private void RpcLogic___ReportModsToServer_1782520955(string[] modNames)
	{
		this.ReceiveModsFromServer(modNames);
	}

	// Token: 0x06000B69 RID: 2921 RVA: 0x00050C90 File Offset: 0x0004EE90
	private void RpcReader___Server_ReportModsToServer_1782520955(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		string[] modNames = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___System.String[]FishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___ReportModsToServer_1782520955(modNames);
	}

	// Token: 0x06000B6A RID: 2922 RVA: 0x00050CD4 File Offset: 0x0004EED4
	private void RpcWriter___Observers_ReceiveModsFromServer_1782520955(string[] modNames)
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
		writer.Write___System.String[]FishNet.Serializing.Generated(modNames);
		base.SendObserversRpc(1U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000B6B RID: 2923 RVA: 0x00050D8C File Offset: 0x0004EF8C
	private void RpcLogic___ReceiveModsFromServer_1782520955(string[] modNames)
	{
		if (modNames.Length == 0)
		{
			Debug.Log(string.Format("Player {0} ({1}) has no mods.", this.PlayerName, this.PlayerSteamID));
			return;
		}
		string arg = string.Join(", ", modNames);
		Debug.Log(string.Format("Player {0} ({1}) has the following mods: {2}", this.PlayerName, this.PlayerSteamID, arg));
	}

	// Token: 0x06000B6C RID: 2924 RVA: 0x00050DEC File Offset: 0x0004EFEC
	private void RpcReader___Observers_ReceiveModsFromServer_1782520955(PooledReader PooledReader0, Channel channel)
	{
		string[] modNames = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___System.String[]FishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___ReceiveModsFromServer_1782520955(modNames);
	}

	// Token: 0x06000B6D RID: 2925 RVA: 0x00050E20 File Offset: 0x0004F020
	private void RpcWriter___Observers_UpdateOnClients_3316948804(int maxPlayers)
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
		writer.WriteInt32(maxPlayers, AutoPackType.Packed);
		base.SendObserversRpc(2U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000B6E RID: 2926 RVA: 0x00050EDB File Offset: 0x0004F0DB
	private void RpcLogic___UpdateOnClients_3316948804(int maxPlayers)
	{
		if (SteamLobby.Instance.players.Count > maxPlayers)
		{
			return;
		}
		SteamLobby.Instance.maxPlayers = maxPlayers;
		LobbyController.Instance.UpdateLobbyName();
		LobbyController.Instance.UpdatePlayerList();
	}

	// Token: 0x06000B6F RID: 2927 RVA: 0x00050F10 File Offset: 0x0004F110
	private void RpcReader___Observers_UpdateOnClients_3316948804(PooledReader PooledReader0, Channel channel)
	{
		int maxPlayers = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___UpdateOnClients_3316948804(maxPlayers);
	}

	// Token: 0x06000B70 RID: 2928 RVA: 0x00050F48 File Offset: 0x0004F148
	private void RpcWriter___Observers_AddNewPlayer_2166193949(NetworkConnection owner, NetworkObject newPlayer, int id, ulong steamid)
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
		writer.WriteNetworkConnection(owner);
		writer.WriteNetworkObject(newPlayer);
		writer.WriteInt32(id, AutoPackType.Packed);
		writer.WriteUInt64(steamid, AutoPackType.Packed);
		base.SendObserversRpc(3U, writer, channel, DataOrderType.Default, true, false, false);
		writer.Store();
	}

	// Token: 0x06000B71 RID: 2929 RVA: 0x00051030 File Offset: 0x0004F230
	private void RpcLogic___AddNewPlayer_2166193949(NetworkConnection owner, NetworkObject newPlayer, int id, ulong steamid)
	{
		if (!SteamLobby.Instance.ValidateSteamIDisInLobby(steamid))
		{
			Debug.LogError(string.Format("Player with SteamID {0} is not in the lobby! This should never happen, but if it does somebody cheating probly.", steamid));
			this.PlayerSteamID = 0UL;
		}
		else
		{
			this.PlayerSteamID = steamid;
		}
		this.PlayerId = id;
		this.ConnectionID = owner.ClientId;
		SteamLobby.Instance.players.Add(newPlayer);
		ClientInstance.playerInstances.Add(id, this);
		this.PlayerName = FilterSystem.FilterString(PlayerNameGradientManager.Instance.GetFriendPersonaName(this.PlayerSteamID, -1), this.PlayerSteamID == SteamUser.GetSteamID().m_SteamID, 500);
		base.gameObject.name = this.PlayerName;
		if (!owner.IsLocalClient)
		{
			VoiceChatUI.Instance.CreateVoiceChatUIObject(this);
		}
		Debug.Log(string.Format("Added new player | SteamID: {0} (reportedID: {1}), PlayerId: {2}, ConnectionID: {3}, PlayerName: {4}", new object[]
		{
			this.PlayerSteamID,
			steamid,
			this.PlayerId,
			this.ConnectionID,
			this.PlayerName
		}));
	}

	// Token: 0x06000B72 RID: 2930 RVA: 0x0005114C File Offset: 0x0004F34C
	private void RpcReader___Observers_AddNewPlayer_2166193949(PooledReader PooledReader0, Channel channel)
	{
		NetworkConnection owner = PooledReader0.ReadNetworkConnection();
		NetworkObject newPlayer = PooledReader0.ReadNetworkObject();
		int id = PooledReader0.ReadInt32(AutoPackType.Packed);
		ulong steamid = PooledReader0.ReadUInt64(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___AddNewPlayer_2166193949(owner, newPlayer, id, steamid);
	}

	// Token: 0x06000B73 RID: 2931 RVA: 0x000511BC File Offset: 0x0004F3BC
	private void RpcWriter___Server_UpdateNameGradientServer_3316948804(int newGrad)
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
		writer.WriteInt32(newGrad, AutoPackType.Packed);
		base.SendServerRpc(4U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000B74 RID: 2932 RVA: 0x000512C2 File Offset: 0x0004F4C2
	public void RpcLogic___UpdateNameGradientServer_3316948804(int newGrad)
	{
		this.UpdateNameGradientClient(newGrad);
	}

	// Token: 0x06000B75 RID: 2933 RVA: 0x000512CC File Offset: 0x0004F4CC
	private void RpcReader___Server_UpdateNameGradientServer_3316948804(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int newGrad = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___UpdateNameGradientServer_3316948804(newGrad);
	}

	// Token: 0x06000B76 RID: 2934 RVA: 0x00051314 File Offset: 0x0004F514
	private void RpcWriter___Observers_UpdateNameGradientClient_3316948804(int newGrad)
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
		writer.WriteInt32(newGrad, AutoPackType.Packed);
		base.SendObserversRpc(5U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000B77 RID: 2935 RVA: 0x000513CF File Offset: 0x0004F5CF
	public void RpcLogic___UpdateNameGradientClient_3316948804(int newGrad)
	{
		this.PlayerName = FilterSystem.FilterString(PlayerNameGradientManager.Instance.GetFriendPersonaName(this.PlayerSteamID, newGrad), this.PlayerSteamID == SteamUser.GetSteamID().m_SteamID, 500);
	}

	// Token: 0x06000B78 RID: 2936 RVA: 0x00051404 File Offset: 0x0004F604
	private void RpcReader___Observers_UpdateNameGradientClient_3316948804(PooledReader PooledReader0, Channel channel)
	{
		int newGrad = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___UpdateNameGradientClient_3316948804(newGrad);
	}

	// Token: 0x06000B79 RID: 2937 RVA: 0x0005143C File Offset: 0x0004F63C
	private void RpcWriter___Observers_RunIntoLobby_3316948804(int id)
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
		writer.WriteInt32(id, AutoPackType.Packed);
		base.SendObserversRpc(6U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000B7A RID: 2938 RVA: 0x000514F8 File Offset: 0x0004F6F8
	private void RpcLogic___RunIntoLobby_3316948804(int id)
	{
		AboubiPreviewLobby aboubiPreviewLobby = LobbyController.Instance.previews[id];
		if (!aboubiPreviewLobby)
		{
			Debug.LogError("Preview not found for player ID: " + id.ToString());
			return;
		}
		base.StartCoroutine(aboubiPreviewLobby.RunIntoLobby());
		base.StartCoroutine(this.StopPlayerRunning(id));
	}

	// Token: 0x06000B7B RID: 2939 RVA: 0x0005154C File Offset: 0x0004F74C
	private void RpcReader___Observers_RunIntoLobby_3316948804(PooledReader PooledReader0, Channel channel)
	{
		int id = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___RunIntoLobby_3316948804(id);
	}

	// Token: 0x06000B7C RID: 2940 RVA: 0x00051584 File Offset: 0x0004F784
	private void RpcWriter___Target_InitiateClient_2681120339(NetworkConnection conn, int id)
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
		writer.WriteInt32(id, AutoPackType.Packed);
		base.SendTargetRpc(7U, writer, channel, DataOrderType.Default, conn, false, true);
		writer.Store();
	}

	// Token: 0x06000B7D RID: 2941 RVA: 0x0005163E File Offset: 0x0004F83E
	private void RpcLogic___InitiateClient_2681120339(NetworkConnection conn, int id)
	{
		this.DressAboubi(CosmeticsManager.Instance.currenthat, CosmeticsManager.Instance.currentsuitIndex, CosmeticsManager.Instance.currentcigIndex, id);
		this.MenuAnimationServer(4, id);
	}

	// Token: 0x06000B7E RID: 2942 RVA: 0x00051670 File Offset: 0x0004F870
	private void RpcReader___Target_InitiateClient_2681120339(PooledReader PooledReader0, Channel channel)
	{
		int id = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___InitiateClient_2681120339(base.LocalConnection, id);
	}

	// Token: 0x06000B7F RID: 2943 RVA: 0x000516AC File Offset: 0x0004F8AC
	private void RpcWriter___Server_UpdateServerMaxPlayers_2166136261()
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

	// Token: 0x06000B80 RID: 2944 RVA: 0x00051746 File Offset: 0x0004F946
	public void RpcLogic___UpdateServerMaxPlayers_2166136261()
	{
		this.UpdateObserversMaxPlayers(SteamLobby.Instance.maxPlayers);
	}

	// Token: 0x06000B81 RID: 2945 RVA: 0x00051758 File Offset: 0x0004F958
	private void RpcReader___Server_UpdateServerMaxPlayers_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___UpdateServerMaxPlayers_2166136261();
	}

	// Token: 0x06000B82 RID: 2946 RVA: 0x00051778 File Offset: 0x0004F978
	private void RpcWriter___Observers_UpdateObserversMaxPlayers_3316948804(int maxPlayers)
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
		writer.WriteInt32(maxPlayers, AutoPackType.Packed);
		base.SendObserversRpc(9U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000B83 RID: 2947 RVA: 0x00051833 File Offset: 0x0004FA33
	private void RpcLogic___UpdateObserversMaxPlayers_3316948804(int maxPlayers)
	{
		SteamLobby.Instance.maxPlayers = maxPlayers;
	}

	// Token: 0x06000B84 RID: 2948 RVA: 0x00051840 File Offset: 0x0004FA40
	private void RpcReader___Observers_UpdateObserversMaxPlayers_3316948804(PooledReader PooledReader0, Channel channel)
	{
		int maxPlayers = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___UpdateObserversMaxPlayers_3316948804(maxPlayers);
	}

	// Token: 0x06000B85 RID: 2949 RVA: 0x00051878 File Offset: 0x0004FA78
	private void RpcWriter___Server_ServerSetPlayerReady_2166136261()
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
		base.SendServerRpc(10U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000B86 RID: 2950 RVA: 0x00051912 File Offset: 0x0004FB12
	private void RpcLogic___ServerSetPlayerReady_2166136261()
	{
		this.PlayerReadyUpdate(!this.Ready);
		this.PlayerReadyUpdated();
	}

	// Token: 0x06000B87 RID: 2951 RVA: 0x0005192C File Offset: 0x0004FB2C
	private void RpcReader___Server_ServerSetPlayerReady_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___ServerSetPlayerReady_2166136261();
	}

	// Token: 0x06000B88 RID: 2952 RVA: 0x0005194C File Offset: 0x0004FB4C
	private void RpcWriter___Server_ServerSetPlayerReadyState_1140765316(bool state)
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
		base.SendServerRpc(11U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000B89 RID: 2953 RVA: 0x000519F3 File Offset: 0x0004FBF3
	public void RpcLogic___ServerSetPlayerReadyState_1140765316(bool state)
	{
		this.PlayerReadyUpdate(state);
		this.PlayerReadyUpdated();
	}

	// Token: 0x06000B8A RID: 2954 RVA: 0x00051A04 File Offset: 0x0004FC04
	private void RpcReader___Server_ServerSetPlayerReadyState_1140765316(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		bool state = PooledReader0.ReadBoolean();
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___ServerSetPlayerReadyState_1140765316(state);
	}

	// Token: 0x06000B8B RID: 2955 RVA: 0x00051A38 File Offset: 0x0004FC38
	private void RpcWriter___Observers_PlayerReadyUpdate_1140765316(bool newValue)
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
		writer.WriteBoolean(newValue);
		base.SendObserversRpc(12U, writer, channel, DataOrderType.Default, true, false, false);
		writer.Store();
	}

	// Token: 0x06000B8C RID: 2956 RVA: 0x00051AEE File Offset: 0x0004FCEE
	private void RpcLogic___PlayerReadyUpdate_1140765316(bool newValue)
	{
		this.Ready = newValue;
	}

	// Token: 0x06000B8D RID: 2957 RVA: 0x00051AF8 File Offset: 0x0004FCF8
	private void RpcReader___Observers_PlayerReadyUpdate_1140765316(PooledReader PooledReader0, Channel channel)
	{
		bool newValue = PooledReader0.ReadBoolean();
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___PlayerReadyUpdate_1140765316(newValue);
	}

	// Token: 0x06000B8E RID: 2958 RVA: 0x00051B2C File Offset: 0x0004FD2C
	private void RpcWriter___Observers_PlayerReadyUpdated_2166136261()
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
		base.SendObserversRpc(13U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000B8F RID: 2959 RVA: 0x00051BD5 File Offset: 0x0004FDD5
	private void RpcLogic___PlayerReadyUpdated_2166136261()
	{
		LobbyController.Instance.UpdatePlayerList();
	}

	// Token: 0x06000B90 RID: 2960 RVA: 0x00051BE4 File Offset: 0x0004FDE4
	private void RpcReader___Observers_PlayerReadyUpdated_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___PlayerReadyUpdated_2166136261();
	}

	// Token: 0x06000B91 RID: 2961 RVA: 0x00051C04 File Offset: 0x0004FE04
	private void RpcWriter___Server_DressAboubi_2497120398(GameObject hat, int matIndex, int cigIndex, int id)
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
		writer.WriteGameObject(hat);
		writer.WriteInt32(matIndex, AutoPackType.Packed);
		writer.WriteInt32(cigIndex, AutoPackType.Packed);
		writer.WriteInt32(id, AutoPackType.Packed);
		base.SendServerRpc(14U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000B92 RID: 2962 RVA: 0x00051D3B File Offset: 0x0004FF3B
	public void RpcLogic___DressAboubi_2497120398(GameObject hat, int matIndex, int cigIndex, int id)
	{
		this.DressAboubiObservers(hat, matIndex, cigIndex, id);
	}

	// Token: 0x06000B93 RID: 2963 RVA: 0x00051D48 File Offset: 0x0004FF48
	private void RpcReader___Server_DressAboubi_2497120398(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject hat = PooledReader0.ReadGameObject();
		int matIndex = PooledReader0.ReadInt32(AutoPackType.Packed);
		int cigIndex = PooledReader0.ReadInt32(AutoPackType.Packed);
		int id = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___DressAboubi_2497120398(hat, matIndex, cigIndex, id);
	}

	// Token: 0x06000B94 RID: 2964 RVA: 0x00051DCC File Offset: 0x0004FFCC
	private void RpcWriter___Observers_DressAboubiObservers_2497120398(GameObject hat, int matIndex, int cigIndex, int id)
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
		writer.WriteGameObject(hat);
		writer.WriteInt32(matIndex, AutoPackType.Packed);
		writer.WriteInt32(cigIndex, AutoPackType.Packed);
		writer.WriteInt32(id, AutoPackType.Packed);
		base.SendObserversRpc(15U, writer, channel, DataOrderType.Default, true, false, false);
		writer.Store();
	}

	// Token: 0x06000B95 RID: 2965 RVA: 0x00051EB8 File Offset: 0x000500B8
	public void RpcLogic___DressAboubiObservers_2497120398(GameObject hat, int matIndex, int cigIndex, int id)
	{
		AboubiPreviewLobby aboubiPreviewLobby = LobbyController.Instance.previews[id];
		aboubiPreviewLobby.parentObj = base.gameObject;
		aboubiPreviewLobby.previewObject.SetActive(true);
		aboubiPreviewLobby.ChangeDress(hat, CosmeticsManager.Instance.mats[matIndex], CosmeticsManager.Instance.cigs[cigIndex]);
	}

	// Token: 0x06000B96 RID: 2966 RVA: 0x00051F08 File Offset: 0x00050108
	private void RpcReader___Observers_DressAboubiObservers_2497120398(PooledReader PooledReader0, Channel channel)
	{
		GameObject hat = PooledReader0.ReadGameObject();
		int matIndex = PooledReader0.ReadInt32(AutoPackType.Packed);
		int cigIndex = PooledReader0.ReadInt32(AutoPackType.Packed);
		int id = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___DressAboubiObservers_2497120398(hat, matIndex, cigIndex, id);
	}

	// Token: 0x06000B97 RID: 2967 RVA: 0x00051F7C File Offset: 0x0005017C
	private void RpcWriter___Server_PlayVoiceChat_3345084894(byte[] data)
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
		writer.WriteBytesAndSize(data);
		base.SendServerRpc(16U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000B98 RID: 2968 RVA: 0x0005207D File Offset: 0x0005027D
	public void RpcLogic___PlayVoiceChat_3345084894(byte[] data)
	{
		this.PlayVoiceChatObservers(data);
	}

	// Token: 0x06000B99 RID: 2969 RVA: 0x00052088 File Offset: 0x00050288
	private void RpcReader___Server_PlayVoiceChat_3345084894(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		byte[] data = PooledReader0.ReadBytesAndSizeAllocated();
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___PlayVoiceChat_3345084894(data);
	}

	// Token: 0x06000B9A RID: 2970 RVA: 0x000520CC File Offset: 0x000502CC
	private void RpcWriter___Observers_PlayVoiceChatObservers_3345084894(byte[] data)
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
		writer.WriteBytesAndSize(data);
		base.SendObserversRpc(17U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000B9B RID: 2971 RVA: 0x00052182 File Offset: 0x00050382
	public void RpcLogic___PlayVoiceChatObservers_3345084894(byte[] data)
	{
		if (!base.IsOwner)
		{
			this.vstream.PlayVoiceData(data);
		}
	}

	// Token: 0x06000B9C RID: 2972 RVA: 0x00052198 File Offset: 0x00050398
	private void RpcReader___Observers_PlayVoiceChatObservers_3345084894(PooledReader PooledReader0, Channel channel)
	{
		byte[] data = PooledReader0.ReadBytesAndSizeAllocated();
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___PlayVoiceChatObservers_3345084894(data);
	}

	// Token: 0x06000B9D RID: 2973 RVA: 0x000521CC File Offset: 0x000503CC
	private void RpcWriter___Server_SetTalking_1140765316(bool isTalking)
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
		writer.WriteBoolean(isTalking);
		base.SendServerRpc(18U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000B9E RID: 2974 RVA: 0x000522CD File Offset: 0x000504CD
	public void RpcLogic___SetTalking_1140765316(bool isTalking)
	{
		this.sync___set_value_IsTalking(isTalking, true);
	}

	// Token: 0x06000B9F RID: 2975 RVA: 0x000522D8 File Offset: 0x000504D8
	private void RpcReader___Server_SetTalking_1140765316(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		bool isTalking = PooledReader0.ReadBoolean();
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
		this.RpcLogic___SetTalking_1140765316(isTalking);
	}

	// Token: 0x06000BA0 RID: 2976 RVA: 0x00052328 File Offset: 0x00050528
	private void RpcWriter___Server_SetTyping_1140765316(bool isTyping)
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
		writer.WriteBoolean(isTyping);
		base.SendServerRpc(19U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000BA1 RID: 2977 RVA: 0x00052429 File Offset: 0x00050629
	public void RpcLogic___SetTyping_1140765316(bool isTyping)
	{
		this.sync___set_value_IsTyping(isTyping, true);
	}

	// Token: 0x06000BA2 RID: 2978 RVA: 0x00052434 File Offset: 0x00050634
	private void RpcReader___Server_SetTyping_1140765316(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		bool isTyping = PooledReader0.ReadBoolean();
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
		this.RpcLogic___SetTyping_1140765316(isTyping);
	}

	// Token: 0x06000BA3 RID: 2979 RVA: 0x00052484 File Offset: 0x00050684
	private void RpcWriter___Server_MenuAnimationServer_1692629761(int index, int id)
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
		writer.WriteInt32(index, AutoPackType.Packed);
		writer.WriteInt32(id, AutoPackType.Packed);
		base.SendServerRpc(20U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000BA4 RID: 2980 RVA: 0x00052542 File Offset: 0x00050742
	public void RpcLogic___MenuAnimationServer_1692629761(int index, int id)
	{
		this.MenuAnimationObservers(index, id);
	}

	// Token: 0x06000BA5 RID: 2981 RVA: 0x0005254C File Offset: 0x0005074C
	private void RpcReader___Server_MenuAnimationServer_1692629761(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int index = PooledReader0.ReadInt32(AutoPackType.Packed);
		int id = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___MenuAnimationServer_1692629761(index, id);
	}

	// Token: 0x06000BA6 RID: 2982 RVA: 0x00052598 File Offset: 0x00050798
	private void RpcWriter___Observers_MenuAnimationObservers_1692629761(int index, int id)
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
		writer.WriteInt32(index, AutoPackType.Packed);
		writer.WriteInt32(id, AutoPackType.Packed);
		base.SendObserversRpc(21U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000BA7 RID: 2983 RVA: 0x00052668 File Offset: 0x00050868
	public void RpcLogic___MenuAnimationObservers_1692629761(int index, int id)
	{
		Animator componentInChildren = LobbyController.Instance.previews[id].GetComponentInChildren<Animator>(true);
		switch (index)
		{
		case 0:
			componentInChildren.SetBool("Crouch", false);
			componentInChildren.SetBool("Slide", false);
			componentInChildren.SetFloat("MovementSpeed", 0f);
			componentInChildren.SetFloat("crouchMove", 0f);
			return;
		case 1:
			componentInChildren.SetBool("Crouch", true);
			componentInChildren.SetBool("Slide", false);
			componentInChildren.SetFloat("MovementSpeed", 0f);
			componentInChildren.SetFloat("crouchMove", 0f);
			return;
		case 2:
			componentInChildren.SetBool("Crouch", false);
			componentInChildren.SetBool("Slide", true);
			componentInChildren.SetFloat("MovementSpeed", 0f);
			componentInChildren.SetFloat("crouchMove", 0f);
			return;
		case 3:
			componentInChildren.SetBool("Crouch", false);
			componentInChildren.SetBool("Slide", false);
			componentInChildren.SetFloat("MovementSpeed", 0.5f);
			componentInChildren.SetFloat("crouchMove", 0f);
			return;
		case 4:
			componentInChildren.SetBool("Crouch", false);
			componentInChildren.SetBool("Slide", false);
			componentInChildren.SetFloat("MovementSpeed", 1f);
			componentInChildren.SetFloat("crouchMove", 0f);
			return;
		case 5:
			componentInChildren.SetBool("Crouch", true);
			componentInChildren.SetBool("Slide", false);
			componentInChildren.SetFloat("MovementSpeed", 0f);
			componentInChildren.SetFloat("crouchMove", 1f);
			return;
		default:
			return;
		}
	}

	// Token: 0x06000BA8 RID: 2984 RVA: 0x000527FC File Offset: 0x000509FC
	private void RpcReader___Observers_MenuAnimationObservers_1692629761(PooledReader PooledReader0, Channel channel)
	{
		int index = PooledReader0.ReadInt32(AutoPackType.Packed);
		int id = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___MenuAnimationObservers_1692629761(index, id);
	}

	// Token: 0x170000A1 RID: 161
	// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x00052848 File Offset: 0x00050A48
	// (set) Token: 0x06000BAA RID: 2986 RVA: 0x00052850 File Offset: 0x00050A50
	public bool SyncAccessor_IsTalking
	{
		get
		{
			return this.IsTalking;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.IsTalking = value;
			}
			this.syncVar___IsTalking.SetValue(value, value);
		}
	}

	// Token: 0x06000BAB RID: 2987 RVA: 0x00052888 File Offset: 0x00050A88
	public virtual bool ReadSyncVar___ClientInstance(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 == 1U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_IsTyping(this.syncVar___IsTyping.GetValue(true), true);
				return true;
			}
			bool value = PooledReader0.ReadBoolean();
			this.sync___set_value_IsTyping(value, Boolean2);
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
				this.sync___set_value_IsTalking(this.syncVar___IsTalking.GetValue(true), true);
				return true;
			}
			bool value2 = PooledReader0.ReadBoolean();
			this.sync___set_value_IsTalking(value2, Boolean2);
			return true;
		}
	}

	// Token: 0x170000A2 RID: 162
	// (get) Token: 0x06000BAC RID: 2988 RVA: 0x0005291E File Offset: 0x00050B1E
	// (set) Token: 0x06000BAD RID: 2989 RVA: 0x00052926 File Offset: 0x00050B26
	public bool SyncAccessor_IsTyping
	{
		get
		{
			return this.IsTyping;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.IsTyping = value;
			}
			this.syncVar___IsTyping.SetValue(value, value);
		}
	}

	// Token: 0x06000BAE RID: 2990 RVA: 0x0005295C File Offset: 0x00050B5C
	public virtual void Awake___UserLogic()
	{
		this.PlayerSpawner = base.GetComponent<PlayerManager>();
		this.networkManager = InstanceFinder.NetworkManager;
		this.transportManager = InstanceFinder.TransportManager;
		this.nonSteamworksTransport = (this.transportManager.Transport != this.networkManager.gameObject.GetComponent<FishySteamworks>());
	}

	// Token: 0x040009A1 RID: 2465
	public static ClientInstance Instance;

	// Token: 0x040009A2 RID: 2466
	public static Dictionary<int, ClientInstance> playerInstances = new Dictionary<int, ClientInstance>();

	// Token: 0x040009A3 RID: 2467
	public bool textMuted;

	// Token: 0x040009A4 RID: 2468
	public PlayerManager PlayerSpawner;

	// Token: 0x040009A5 RID: 2469
	public bool alreadySpawned;

	// Token: 0x040009A6 RID: 2470
	public int ConnectionID;

	// Token: 0x040009A7 RID: 2471
	[FormerlySerializedAs("PlayerIdNumber")]
	public int PlayerId = -1;

	// Token: 0x040009A8 RID: 2472
	public ulong PlayerSteamID;

	// Token: 0x040009A9 RID: 2473
	public string PlayerName;

	// Token: 0x040009AA RID: 2474
	private static readonly Regex PlayerNameTagRegex = new Regex("\\{PLAYER_NAME\\}:\\{(\\d+)\\}", RegexOptions.Compiled);

	// Token: 0x040009AB RID: 2475
	public bool Ready;

	// Token: 0x040009AC RID: 2476
	private NetworkManager networkManager;

	// Token: 0x040009AD RID: 2477
	private TransportManager transportManager;

	// Token: 0x040009AE RID: 2478
	private PauseManager pauseManager;

	// Token: 0x040009AF RID: 2479
	[HideInInspector]
	public bool nonSteamworksTransport;

	// Token: 0x040009B0 RID: 2480
	private UnityEngine.InputSystem.InputAction record;

	// Token: 0x040009B1 RID: 2481
	private PlayerControls playerControls;

	// Token: 0x040009B2 RID: 2482
	[SerializeField]
	private AudioClip joinSfx;

	// Token: 0x040009B3 RID: 2483
	[SerializeField]
	private AudioClip leaveSfx;

	// Token: 0x040009B4 RID: 2484
	[SerializeField]
	public VoiceStream vstream;

	// Token: 0x040009B5 RID: 2485
	[SerializeField]
	private VoiceRecorder vstreamRecorder;

	// Token: 0x040009B6 RID: 2486
	public AudioSource voiceChatSource;

	// Token: 0x040009B7 RID: 2487
	[SyncVar(WritePermissions = WritePermission.ClientUnsynchronized)]
	public bool IsTalking;

	// Token: 0x040009B8 RID: 2488
	[SyncVar(WritePermissions = WritePermission.ClientUnsynchronized)]
	public bool IsTyping;

	// Token: 0x040009B9 RID: 2489
	public SyncVar<bool> syncVar___IsTalking;

	// Token: 0x040009BA RID: 2490
	public SyncVar<bool> syncVar___IsTyping;

	// Token: 0x040009BB RID: 2491
	private bool dll;

	// Token: 0x040009BC RID: 2492
	private bool dll;
}
