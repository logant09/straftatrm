using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using ComputerysModdingUtilities;
using FishNet;
using FishNet.Managing;
using FishNet.Object;
using FishySteamworks;
using HeathenEngineering.DEMO;
using HeathenEngineering.SteamworksIntegration;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

// Token: 0x0200013A RID: 314
public class SteamLobby : MonoBehaviour
{
	// Token: 0x06000EBD RID: 3773 RVA: 0x00062728 File Offset: 0x00060928
	public void SetQuickMatchFilterString(int value)
	{
		switch (value)
		{
		case 0:
			this.QuickMatchFilterString = "All";
			return;
		case 1:
			this.QuickMatchFilterString = "Teams";
			return;
		case 2:
			this.QuickMatchFilterString = "FFA";
			return;
		case 3:
			this.QuickMatchFilterString = "1v1";
			return;
		default:
			return;
		}
	}

	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x06000EBE RID: 3774 RVA: 0x0006277B File Offset: 0x0006097B
	private static PauseManager PauseManager
	{
		get
		{
			return PauseManager.Instance;
		}
	}

	// Token: 0x170000D3 RID: 211
	// (get) Token: 0x06000EBF RID: 3775 RVA: 0x00062782 File Offset: 0x00060982
	private static NetworkManager Manager
	{
		get
		{
			return InstanceFinder.NetworkManager;
		}
	}

	// Token: 0x06000EC0 RID: 3776 RVA: 0x00062789 File Offset: 0x00060989
	private void Awake()
	{
		this.versionText.text = "Version 1.4.9f";
		if (SteamLobby.Instance == null)
		{
			SteamLobby.Instance = this;
		}
	}

	// Token: 0x06000EC1 RID: 3777 RVA: 0x000627B0 File Offset: 0x000609B0
	private void Start()
	{
		if (this.lobbyManager == null)
		{
			this.lobbyManager = GameObject.Find("LobbyController").GetComponent<LobbyManager>();
		}
		AssemblyScanner.CreateMatchMakingKey();
		if (!string.IsNullOrEmpty(AssemblyScanner.MatchMakingKey))
		{
			StringBuilder stringBuilder = new StringBuilder("Incompatible mods detected: ");
			foreach (string str in AssemblyScanner.IncompatibleAssemblyNamesTrimmed)
			{
				stringBuilder.Append(str + ", ");
			}
			PauseManager.Instance.ShowInfoPopup(string.Format("Non-vanilla friendly mods detected, you will be using a separate matchmaking pool for this session.\n{0}", stringBuilder));
		}
		if (SteamLobby.DirectConnectionsOnly)
		{
			AssemblyScanner.AppendToMatchMakingKey("directonly");
			Debug.Log("IS USING DirectConnectionsOnly");
		}
		this.localSteamUser = (ulong)SteamUser.GetSteamID();
		this.LobbyCreated = Callback<LobbyCreated_t>.Create(new Callback<LobbyCreated_t>.DispatchDelegate(this.OnLobbyCreated));
		this.JoinRequest = Callback<GameLobbyJoinRequested_t>.Create(new Callback<GameLobbyJoinRequested_t>.DispatchDelegate(this.OnJoinRequest));
		this.LobbyEntered = Callback<LobbyEnter_t>.Create(new Callback<LobbyEnter_t>.DispatchDelegate(this.OnLobbyEntered));
		this.LobbyInvited = Callback<LobbyInvite_t>.Create(new Callback<LobbyInvite_t>.DispatchDelegate(this.OnInviteReceived));
		this.LobbyKicked = Callback<LobbyKicked_t>.Create(new Callback<LobbyKicked_t>.DispatchDelegate(this.OnLobbyKicked));
		this.LobbyList = Callback<LobbyMatchList_t>.Create(new Callback<LobbyMatchList_t>.DispatchDelegate(this.OnGetLobbyList));
		this.LobbyDataUpdated = Callback<LobbyDataUpdate_t>.Create(new Callback<LobbyDataUpdate_t>.DispatchDelegate(this.OnGetLobbyData));
		this.LobbyChatUpdate = Callback<LobbyChatUpdate_t>.Create(new Callback<LobbyChatUpdate_t>.DispatchDelegate(this.OnLobbyChatUpdate));
		this.RichPresenceJoinRequested = Callback<GameRichPresenceJoinRequested_t>.Create(new Callback<GameRichPresenceJoinRequested_t>.DispatchDelegate(this.OnRichPresenceJoinRequested));
		this.lobbyManager.searchArguments.stringFilters[0] = new StringFilter
		{
			key = "version",
			value = "Version 1.4.9f" + AssemblyScanner.MatchMakingKey
		};
		this.lobbyManager.createArguments.metadata[0] = new MetadataTempalate
		{
			key = "version",
			value = "Version 1.4.9f" + AssemblyScanner.MatchMakingKey
		};
		this.lobbyManager.createArguments.slots = this.maxPlayers;
		this.lastActivityTime = Time.time;
		base.StartCoroutine(this.FetchLobbyBlockList());
	}

	// Token: 0x06000EC2 RID: 3778 RVA: 0x000629EC File Offset: 0x00060BEC
	private static bool HasLaunchArgument(string argument)
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			if (string.Equals(commandLineArgs[i], argument, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000EC3 RID: 3779 RVA: 0x00062A1C File Offset: 0x00060C1C
	private IEnumerator FetchLobbyBlockList()
	{
		string uri = "https://raw.githubusercontent.com/C0mputery/StraftatLeaderboardWhitelist/main/LobbyBlockList";
		using (UnityWebRequest request = UnityWebRequest.Get(uri))
		{
			yield return request.SendWebRequest();
			if (request.result == UnityWebRequest.Result.Success)
			{
				string[] array = request.downloadHandler.text.Split(new char[]
				{
					'\r',
					'\n'
				}, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					ulong item;
					if (ulong.TryParse(array[i].Trim(), out item))
					{
						SteamLobby.blockedLobbies.Add(item);
					}
				}
				Debug.Log(string.Format("Fetched {0} blocked lobbies.", SteamLobby.blockedLobbies.Count));
			}
			else
			{
				Debug.LogWarning("Failed to fetch lobby block list: " + request.error);
			}
		}
		UnityWebRequest request = null;
		yield break;
		yield break;
	}

	// Token: 0x06000EC4 RID: 3780 RVA: 0x00062A24 File Offset: 0x00060C24
	private void OnRichPresenceJoinRequested(GameRichPresenceJoinRequested_t callback)
	{
		ulong value;
		if (!ulong.TryParse(callback.m_rgchConnect, out value))
		{
			Debug.LogError("Failed to parse lobby ID from rich presence join request.......................................................................................................................................................................................................................................");
			return;
		}
		if (!this.inSteamLobby)
		{
			SteamMatchmaking.JoinLobby((CSteamID)value);
			return;
		}
		this.LeaveLobby();
		base.StartCoroutine(this.JoinRichPresenceLobbyWithDelayyyyy((CSteamID)value));
	}

	// Token: 0x06000EC5 RID: 3781 RVA: 0x00062A7A File Offset: 0x00060C7A
	private IEnumerator JoinRichPresenceLobbyWithDelayyyyy(CSteamID lobbyId)
	{
		yield return new WaitUntil(() => SteamLobby.Manager.IsOffline);
		yield return new WaitForSeconds(0.3f);
		SteamMatchmaking.JoinLobby(lobbyId);
		yield break;
	}

	// Token: 0x06000EC6 RID: 3782 RVA: 0x00062A8C File Offset: 0x00060C8C
	private void AFKTimerThing()
	{
		if (Input.GetAxis("Mouse X") != 0f || Input.GetAxis("Mouse Y") != 0f || Input.anyKeyDown || Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2))
		{
			this.lastActivityTime = Time.time;
			return;
		}
		if (Time.time - this.lastActivityTime <= 150f)
		{
			return;
		}
		SteamLobby.PauseManager.ShowInfoPopup("You have been removed from the lobby's waiting room due to inactivity. (AFK for 2.5 minutes)");
		this.LeaveLobby();
	}

	// Token: 0x06000EC7 RID: 3783 RVA: 0x00062B10 File Offset: 0x00060D10
	private void Update()
	{
		if (this._fishySteamworks == null && SteamLobby.Manager != null)
		{
			this._fishySteamworks = SteamLobby.Manager.GetComponent<FishySteamworks>();
		}
		this.CooldownTimer -= Time.deltaTime;
		if (this.findingQuickMatchLobby && !this.inSteamLobby && this.CooldownTimer <= 0f)
		{
			this.findingQuickMatchLobby = false;
			this.Create();
		}
		if (this.MatchmakingBanner.activeSelf && this.players.Count >= 2)
		{
			this.MatchmakingBanner.SetActive(false);
		}
		if (this.LobbyIdTextInfo.activeSelf != this.inSteamLobby)
		{
			this.LobbyIdTextInfo.SetActive(this.inSteamLobby);
		}
		if (this.LobbyTypeDropdownBeforeLobbyGameObject.activeSelf == this.inSteamLobby)
		{
			this.LobbyTypeDropdownBeforeLobbyGameObject.SetActive(!this.inSteamLobby);
		}
		if (this.ServerNameObject.activeSelf == this.inSteamLobby)
		{
			this.ServerNameObject.SetActive(!this.inSteamLobby);
		}
		if (this.MaxPlayersObject.activeSelf == this.inSteamLobby)
		{
			this.MaxPlayersObject.SetActive(!this.inSteamLobby);
		}
		if (this.QuickMatchFilter.activeSelf == this.inSteamLobby)
		{
			this.QuickMatchFilter.SetActive(!this.inSteamLobby);
		}
		if (this.PSAObject.activeSelf == this.inSteamLobby)
		{
			this.PSAObject.SetActive(!this.inSteamLobby);
		}
		if (this.InviteButton.activeSelf != (SteamLobby.Manager.IsServer && this.players.Count < this.maxPlayers))
		{
			this.InviteButton.SetActive(SteamLobby.Manager.IsServer && this.players.Count < this.maxPlayers);
		}
		if (this.inSteamLobby && !SteamLobby.Manager.IsOffline && SteamLobby.Manager.IsServer)
		{
			if (!SteamLobby.PauseManager.inMainMenu && !this._allowMidMatchJoining)
			{
				if (this.lobbyType != ELobbyType.k_ELobbyTypePrivate)
				{
					this.stupidHack = new ELobbyType?(this.lobbyType);
					this.SetLobbyType(ELobbyType.k_ELobbyTypePrivate);
				}
			}
			else
			{
				if (this.stupidHack != null)
				{
					this.SetLobbyType(this.stupidHack.Value);
					this.stupidHack = null;
				}
				if (this.lobbyType != this.GetLobbyType(this.LobbyTypeDropdown) && !this.privateLobby)
				{
					this.SetLobbyType(this.LobbyTypeDropdown);
				}
			}
		}
		if (this.players.Count > this.maxPlayers && LobbyController.Instance.LocalPlayerController != null)
		{
			int count = this.players.Count;
			for (int i = this.maxPlayers; i < count; i++)
			{
				if (LobbyController.Instance.LocalPlayerController == this.players[i].GetComponent<ClientInstance>())
				{
					this.KickSelf();
				}
			}
		}
		if (SteamLobby.Manager.IsServer && SteamLobby.PauseManager.inMainMenu && this.inSteamLobby && this.lobbyType == ELobbyType.k_ELobbyTypePublic)
		{
			this.AFKTimerThing();
		}
		else
		{
			this.lastActivityTime = Time.time;
		}
		if (this.inSteamLobby)
		{
			this.RefreshLobbySettingsDataIfChanged();
		}
		if (Input.GetKeyDown(KeyCode.F3) && PlayerListItem.DevloperIds.ContainsKey(SteamUser.GetSteamID().m_SteamID))
		{
			this.showDev = !this.showDev;
			if (this.inSteamLobby)
			{
				SteamMatchmaking.SetLobbyMemberData((CSteamID)this.CurrentLobbyID, "ShowDev", this.showDev ? "true" : "false");
			}
			SteamLobby.PauseManager.WriteOfflineLog(this.showDev ? "Dev indicator shown" : "Dev indicator hidden");
		}
	}

	// Token: 0x06000EC8 RID: 3784 RVA: 0x00062ED4 File Offset: 0x000610D4
	public void SetMaxPlayers(TMP_Dropdown _dropdown)
	{
		this.maxPlayers = _dropdown.value + 2;
		this.lobbyManager.createArguments.slots = this.maxPlayers;
		InstanceFinder.TransportManager.Transport.SetMaximumClients(this.maxPlayers - 1);
		this._fishySteamworks.SetMaximumClients(this.maxPlayers - 1);
		if (this.inSteamLobby)
		{
			SteamMatchmaking.SetLobbyMemberLimit(new CSteamID(this.CurrentLobbyID), this.maxPlayers);
			this.UpdatePlayerCountDisplay();
			if (LobbyController.Instance.LocalPlayerController != null)
			{
				LobbyController.Instance.LocalPlayerController.UpdateServerMaxPlayers();
			}
			this.SetGamemodeString();
		}
	}

	// Token: 0x06000EC9 RID: 3785 RVA: 0x00062F7C File Offset: 0x0006117C
	public void SetAllowMidMatchJoining(bool value)
	{
		this._allowMidMatchJoining = value;
		if (this.inSteamLobby)
		{
			SteamMatchmaking.SetLobbyData(new CSteamID(this.CurrentLobbyID), "allowMidMatchJoining", this._allowMidMatchJoining ? "True" : "False");
		}
		this.midMatchJoiningToggle.SetIsOnWithoutNotify(this._allowMidMatchJoining);
	}

	// Token: 0x06000ECA RID: 3786 RVA: 0x00062FD3 File Offset: 0x000611D3
	public void CreateLobbyDirect()
	{
		this.lobbyManager.Create();
	}

	// Token: 0x06000ECB RID: 3787 RVA: 0x00062FE0 File Offset: 0x000611E0
	public void Create()
	{
		if (this.inSteamLobby)
		{
			this.LeaveLobby();
			base.StartCoroutine(this.CreateLobbyWithDelay());
		}
		else
		{
			this.CreateLobbyDirect();
		}
		this.CooldownTimer = 5f;
	}

	// Token: 0x06000ECC RID: 3788 RVA: 0x00063010 File Offset: 0x00061210
	private IEnumerator CreateLobbyWithDelay()
	{
		yield return new WaitUntil(() => SteamLobby.Manager.IsOffline);
		yield return new WaitForSeconds(0.4f);
		this.CreateLobbyDirect();
		yield break;
	}

	// Token: 0x06000ECD RID: 3789 RVA: 0x00063020 File Offset: 0x00061220
	public void EnterExplorationMap(string mapName)
	{
		if (!SteamLobby.Manager.IsOffline && !SteamLobby.Manager.IsServer)
		{
			SteamLobby.PauseManager.WriteOfflineLog("Only the host can start exploration mode");
			return;
		}
		this.isInExplorationMap = true;
		if (!this.inSteamLobby)
		{
			this.privateLobby = true;
		}
		this.mapsManager.inExplorationMap = true;
		base.StartCoroutine(this.EnterMap(mapName));
	}

	// Token: 0x06000ECE RID: 3790 RVA: 0x00063085 File Offset: 0x00061285
	private IEnumerator EnterMap(string name)
	{
		yield return new WaitForSeconds(0.2f);
		if (!this.inSteamLobby)
		{
			this.CreateLobbyDirect();
			this.SetLobbyType(ELobbyType.k_ELobbyTypePrivate);
			this.SetAllowMidMatchJoining(false);
		}
		yield return new WaitUntil(() => SceneMotor.Instance != null);
		yield return new WaitForSeconds(0.3f);
		this.SetLobbyType(ELobbyType.k_ELobbyTypePrivate);
		SceneMotor.Instance.EnterScene(name, null);
		yield break;
	}

	// Token: 0x06000ECF RID: 3791 RVA: 0x0006309B File Offset: 0x0006129B
	public void SetLobbyType(TMP_Dropdown dropdown)
	{
		this.SetLobbyType(dropdown.value);
	}

	// Token: 0x06000ED0 RID: 3792 RVA: 0x000630A9 File Offset: 0x000612A9
	public void SetLobbyType(ELobbyType newLobbyType)
	{
		this.lobbyType = newLobbyType;
		this.UpdateLobbyType();
	}

	// Token: 0x06000ED1 RID: 3793 RVA: 0x000630B8 File Offset: 0x000612B8
	public void SetLobbyType(int value)
	{
		switch (value)
		{
		case 0:
			this.lobbyType = ELobbyType.k_ELobbyTypePublic;
			break;
		case 1:
			this.lobbyType = ELobbyType.k_ELobbyTypeFriendsOnly;
			break;
		case 2:
			this.lobbyType = ELobbyType.k_ELobbyTypePrivate;
			break;
		}
		this.UpdateLobbyType();
	}

	// Token: 0x06000ED2 RID: 3794 RVA: 0x000630F0 File Offset: 0x000612F0
	public ELobbyType GetLobbyType(TMP_Dropdown dropdown)
	{
		switch (dropdown.value)
		{
		case 0:
			return ELobbyType.k_ELobbyTypePublic;
		case 1:
			return ELobbyType.k_ELobbyTypeFriendsOnly;
		case 2:
			return ELobbyType.k_ELobbyTypePrivate;
		default:
			return ELobbyType.k_ELobbyTypePublic;
		}
	}

	// Token: 0x06000ED3 RID: 3795 RVA: 0x00063120 File Offset: 0x00061320
	public void UpdateLobbyType()
	{
		if (!this.inSteamLobby)
		{
			return;
		}
		SteamMatchmaking.SetLobbyType(new CSteamID(this.CurrentLobbyID), this.lobbyType);
		int num;
		switch (this.lobbyType)
		{
		case ELobbyType.k_ELobbyTypePrivate:
			num = 2;
			break;
		case ELobbyType.k_ELobbyTypeFriendsOnly:
			num = 1;
			break;
		case ELobbyType.k_ELobbyTypePublic:
			num = 0;
			break;
		default:
			num = 0;
			break;
		}
		int valueWithoutNotify = num;
		this.LobbyTypeDropdown.SetValueWithoutNotify(valueWithoutNotify);
	}

	// Token: 0x06000ED4 RID: 3796 RVA: 0x00063184 File Offset: 0x00061384
	public void SetGamemode(TMP_Dropdown dropdown)
	{
		this.SetGamemode(dropdown.value);
	}

	// Token: 0x06000ED5 RID: 3797 RVA: 0x00063194 File Offset: 0x00061394
	public void SetGamemode(int value)
	{
		this.playingTeams = (value != 0);
		if (InstanceFinder.NetworkManager.IsServer)
		{
			if (GameManager.Instance != null)
			{
				GameManager.Instance.sync___set_value_playingTeams(this.playingTeams, true);
				ScoreManager.Instance.ResetTeams();
				if (this.playingTeams)
				{
					ScoreManager.Instance.Default2v2();
				}
			}
			if (this.inSteamLobby)
			{
				this.SetGamemodeString();
			}
		}
	}

	// Token: 0x06000ED6 RID: 3798 RVA: 0x00063200 File Offset: 0x00061400
	public void SetGamemodeString()
	{
		if (this.maxPlayers == 2)
		{
			SteamMatchmaking.SetLobbyData(new CSteamID(this.CurrentLobbyID), "gamemode", "1v1");
			return;
		}
		SteamMatchmaking.SetLobbyData(new CSteamID(this.CurrentLobbyID), "gamemode", this.playingTeams ? "Teams" : "FFA");
	}

	// Token: 0x06000ED7 RID: 3799 RVA: 0x0006325C File Offset: 0x0006145C
	private static bool CurrentRandomizerSetting()
	{
		return RNGWeaponButton.toggle != null && RNGWeaponButton.toggle.isOn;
	}

	// Token: 0x06000ED8 RID: 3800 RVA: 0x00063277 File Offset: 0x00061477
	private static bool CurrentSwapperSetting()
	{
		return WeaponRemapper.SelectedPreset != null;
	}

	// Token: 0x06000ED9 RID: 3801 RVA: 0x00063281 File Offset: 0x00061481
	private bool CurrentOutlinesSetting()
	{
		return this.enemyOutlineToggle != null && this.enemyOutlineToggle.isOn;
	}

	// Token: 0x06000EDA RID: 3802 RVA: 0x0006329E File Offset: 0x0006149E
	private bool CurrentFriendlyFireSetting()
	{
		return this.friendlyFireToggle != null && this.friendlyFireToggle.isOn;
	}

	// Token: 0x06000EDB RID: 3803 RVA: 0x000632BB File Offset: 0x000614BB
	private static string BoolToLobbyString(bool value)
	{
		if (!value)
		{
			return "false";
		}
		return "true";
	}

	// Token: 0x06000EDC RID: 3804 RVA: 0x000632CC File Offset: 0x000614CC
	public void UpdateLobbySettingsData()
	{
		if (!this.inSteamLobby || this.CurrentLobbyID == 0UL || !this.isLobbyOwner)
		{
			return;
		}
		CSteamID steamIDLobby = new CSteamID(this.CurrentLobbyID);
		this.lastSentRandomizer = SteamLobby.CurrentRandomizerSetting();
		this.lastSentSwapper = SteamLobby.CurrentSwapperSetting();
		this.lastSentOutlines = this.CurrentOutlinesSetting();
		this.lastSentFriendlyFire = this.CurrentFriendlyFireSetting();
		this.lastSentMidMatch = !SteamLobby.PauseManager.inMainMenu;
		this.lastSentKickCount = this.hostKickCount;
		this.lastSentBanCount = SteamLobby.bannedPlayers.Count;
		SteamMatchmaking.SetLobbyData(steamIDLobby, "UsingRandomizer", SteamLobby.BoolToLobbyString(this.lastSentRandomizer));
		SteamMatchmaking.SetLobbyData(steamIDLobby, "UsingCustomSwapper", SteamLobby.BoolToLobbyString(this.lastSentSwapper));
		SteamMatchmaking.SetLobbyData(steamIDLobby, "UsingOutlines", SteamLobby.BoolToLobbyString(this.lastSentOutlines));
		SteamMatchmaking.SetLobbyData(steamIDLobby, "UsingFriendlyFire", SteamLobby.BoolToLobbyString(this.lastSentFriendlyFire));
		SteamMatchmaking.SetLobbyData(steamIDLobby, "MidMatch", SteamLobby.BoolToLobbyString(this.lastSentMidMatch));
		SteamMatchmaking.SetLobbyData(steamIDLobby, "HostKickCount", this.lastSentKickCount.ToString(CultureInfo.InvariantCulture));
		SteamMatchmaking.SetLobbyData(steamIDLobby, "BannedPlayerCount", this.lastSentBanCount.ToString(CultureInfo.InvariantCulture));
		this.lobbySettingsInitialized = true;
	}

	// Token: 0x06000EDD RID: 3805 RVA: 0x0006340C File Offset: 0x0006160C
	private void RefreshLobbySettingsDataIfChanged()
	{
		if (!this.inSteamLobby || this.CurrentLobbyID == 0UL || !this.isLobbyOwner)
		{
			return;
		}
		bool flag = SteamLobby.CurrentRandomizerSetting();
		bool flag2 = SteamLobby.CurrentSwapperSetting();
		bool flag3 = this.CurrentOutlinesSetting();
		bool flag4 = this.CurrentFriendlyFireSetting();
		if (this.lobbySettingsInitialized && flag == this.lastSentRandomizer && flag2 == this.lastSentSwapper && flag3 == this.lastSentOutlines && flag4 == this.lastSentFriendlyFire && !SteamLobby.PauseManager.inMainMenu == this.lastSentMidMatch && this.hostKickCount == this.lastSentKickCount && SteamLobby.bannedPlayers.Count == this.lastSentBanCount)
		{
			return;
		}
		this.UpdateLobbySettingsData();
	}

	// Token: 0x06000EDE RID: 3806 RVA: 0x000634B4 File Offset: 0x000616B4
	public void SetStartAutomatically(Toggle toggle)
	{
		this.startAutomatically = toggle.isOn;
		if (this.startAutomatically)
		{
			this.AutomaticStart();
			return;
		}
		base.StopCoroutine(this.WaitForAllToConnectCoroutine);
	}

	// Token: 0x06000EDF RID: 3807 RVA: 0x000634DD File Offset: 0x000616DD
	public void AutomaticStart()
	{
		this.WaitForAllToConnectCoroutine = this.WaitForAllToConnect();
		base.StartCoroutine(this.WaitForAllToConnectCoroutine);
	}

	// Token: 0x06000EE0 RID: 3808 RVA: 0x000634F8 File Offset: 0x000616F8
	private IEnumerator WaitForAllToConnect()
	{
		yield return new WaitUntil(() => this.AllReady && this.players.Count >= 2);
		if (SteamLobby.Manager.IsServer)
		{
			SteamLobby.PauseManager.StartGameSteam();
		}
		yield break;
	}

	// Token: 0x06000EE1 RID: 3809 RVA: 0x00063508 File Offset: 0x00061708
	public void SetHUDActive(bool active)
	{
		foreach (MenuHUDTween menuHUDTween in this.lobby3D)
		{
			if (active)
			{
				menuHUDTween.SetEnabled();
			}
			else
			{
				menuHUDTween.SetDisabled();
			}
		}
	}

	// Token: 0x06000EE2 RID: 3810 RVA: 0x00063540 File Offset: 0x00061740
	private void RefreshLobbyOwnership()
	{
		bool flag = this.CurrentLobbyID != 0UL && SteamMatchmaking.GetLobbyOwner((CSteamID)this.CurrentLobbyID) == this.localSteamUser;
		if (flag != this.isLobbyOwner)
		{
			this.lobbySettingsInitialized = false;
		}
		this.isLobbyOwner = flag;
	}

	// Token: 0x06000EE3 RID: 3811 RVA: 0x00063590 File Offset: 0x00061790
	private void OnLobbyCreated(LobbyCreated_t callback)
	{
		if (callback.m_eResult != EResult.k_EResultOK)
		{
			SteamLobby.PauseManager.WriteOfflineLog("Failed to create lobby: " + Enum.GetName(typeof(EResult), callback.m_eResult));
			return;
		}
		Debug.Log("Lobby Created");
		this.lastActivityTime = Time.time;
		this.CurrentLobbyID = callback.m_ulSteamIDLobby;
		this.isLobbyOwner = true;
		this.lobbySettingsInitialized = false;
		this.inSteamLobby = true;
		if (!this.privateLobby)
		{
			this.LobbyTypeDropdown.value = this.LobbyTypeDropdownBeforeLobby.value;
			this.SetLobbyType(this.LobbyTypeDropdown);
			this.SetGamemode(this.GamemodeDropdown);
		}
		this.SetMaxPlayers(this.MaxPlayersDropdown);
		this.DestroyInviteCards();
		this.LobbyWindow.SetActive(true);
		this.HostButton.SetActive(false);
		this.StopButton.SetActive(true);
		this.SetHUDActive(true);
		SteamMatchmaking.SetLobbyData(new CSteamID(callback.m_ulSteamIDLobby), "HostAddress", SteamUser.GetSteamID().ToString());
		SteamMatchmaking.SetLobbyData(new CSteamID(callback.m_ulSteamIDLobby), "ownDlc0", SteamLobby.ownDlc0 ? "True" : "False");
		SteamMatchmaking.SetLobbyData(new CSteamID(callback.m_ulSteamIDLobby), "allowMidMatchJoining", this._allowMidMatchJoining ? "True" : "False");
		this.SetGamemodeString();
		this.UpdateLobbySettingsData();
		if (!this.privateLobby)
		{
			string text = (this.lobbyName == "") ? (PlayerNameGradientManager.Instance.GetPersonaName() + "'s lobby") : this.lobbyName;
			text = FilterSystem.FilterString(text, true, 500);
			SteamMatchmaking.SetLobbyData(new CSteamID(callback.m_ulSteamIDLobby), "name", text);
		}
		else
		{
			SteamMatchmaking.SetLobbyData(new CSteamID(callback.m_ulSteamIDLobby), "name", "private");
			SteamMatchmaking.SetLobbyType(new CSteamID(callback.m_ulSteamIDLobby), ELobbyType.k_ELobbyTypePrivate);
		}
		this.LobbyNameText.text = SteamMatchmaking.GetLobbyData(new CSteamID(callback.m_ulSteamIDLobby), "name");
		this.lobbyIdText.SetLobbyIDText(callback.m_ulSteamIDLobby.ToString());
		this._fishySteamworks.SetClientAddress(SteamUser.GetSteamID().ToString());
		if (!this._fishySteamworks.StartConnection(true))
		{
			Debug.LogError("Failed to start FishySteamworks connection");
			this.LeaveLobby();
			return;
		}
		GameObject go = UnityEngine.Object.Instantiate<GameObject>(this._sceneMotorPrefab, base.transform.position, Quaternion.identity);
		InstanceFinder.ServerManager.Spawn(go, null);
		if (this.startAutomatically)
		{
			this.AutomaticStart();
		}
	}

	// Token: 0x06000EE4 RID: 3812 RVA: 0x0006383A File Offset: 0x00061A3A
	private void OnJoinRequest(GameLobbyJoinRequested_t callback)
	{
		Debug.Log("JoinRequest");
		if (this.inSteamLobby)
		{
			this.LeaveLobby();
		}
		SteamMatchmaking.RequestLobbyData(callback.m_steamIDLobby);
		SteamMatchmaking.JoinLobby(callback.m_steamIDLobby);
	}

	// Token: 0x06000EE5 RID: 3813 RVA: 0x0006386C File Offset: 0x00061A6C
	public void UpdatePlayerCountDisplay()
	{
		SteamMatchmaking.SetLobbyData(new CSteamID(this.CurrentLobbyID), "playerCount", this.players.Count.ToString());
		SteamMatchmaking.SetLobbyData(new CSteamID(this.CurrentLobbyID), "maxPlayers", this.maxPlayers.ToString());
	}

	// Token: 0x06000EE6 RID: 3814 RVA: 0x000638C3 File Offset: 0x00061AC3
	public void RecordHostKick()
	{
		if (!SteamLobby.Manager.IsServer)
		{
			return;
		}
		this.hostKickCount++;
		this.UpdateLobbySettingsData();
	}

	// Token: 0x06000EE7 RID: 3815 RVA: 0x000638E6 File Offset: 0x00061AE6
	public void AddLobbyBan(ulong player)
	{
		if (!SteamLobby.Manager.IsServer)
		{
			return;
		}
		SteamMatchmaking.SetLobbyData(new CSteamID(this.CurrentLobbyID), player.ToString(), "banned");
		SteamLobby.bannedPlayers.Add(player);
		this.UpdateLobbySettingsData();
	}

	// Token: 0x06000EE8 RID: 3816 RVA: 0x00063924 File Offset: 0x00061B24
	private void OnLobbyEntered(LobbyEnter_t callback)
	{
		RichPresenceManager.Instance.UpdateStatusFromGameState();
		if (callback.m_EChatRoomEnterResponse != 1U)
		{
			SteamLobby.PauseManager.WriteOfflineLog("Failed to join lobby: " + Enum.GetName(typeof(EChatRoomEnterResponse), callback.m_EChatRoomEnterResponse));
			this.LeaveLobby();
			return;
		}
		Debug.Log("Lobby Entered");
		this.lastActivityTime = Time.time;
		if (this.lobbyManager.Lobby != (CSteamID)callback.m_ulSteamIDLobby)
		{
			this.lobbyManager.Lobby = (CSteamID)callback.m_ulSteamIDLobby;
			Debug.Log("steam overlay invite join");
		}
		if (SteamMatchmaking.GetLobbyData((CSteamID)callback.m_ulSteamIDLobby, "version") != "Version 1.4.9f" + AssemblyScanner.MatchMakingKey)
		{
			SteamLobby.PauseManager.WriteOfflineLog("Version mismatch, make sure you and the host are on the same version and have the same mods installed.");
			this.LeaveLobby();
			return;
		}
		if (SteamMatchmaking.GetLobbyData((CSteamID)callback.m_ulSteamIDLobby, SteamUser.GetSteamID().ToString()) == "banned")
		{
			SteamLobby.PauseManager.WriteOfflineLog("You are banned from this lobby.");
			this.LeaveLobby();
			return;
		}
		this.DestroyInviteCards();
		if (!MenuController.Instance.playMenu.activeSelf && !this.isInExplorationMap)
		{
			MenuController.Instance.OpenGame();
		}
		this.CurrentLobbyID = callback.m_ulSteamIDLobby;
		this.RefreshLobbyOwnership();
		SteamMatchmaking.SetLobbyMemberData((CSteamID)this.CurrentLobbyID, "ShowDev", this.showDev ? "true" : "false");
		SteamLobby.PauseManager.ShowInviteViewport(false, this.invitePopupViewport);
		this.LobbyWindow.SetActive(true);
		this.LobbiesBrowser.SetActive(false);
		this.SetHUDActive(true);
		if (!SteamLobby.Manager.IsServer)
		{
			this.HostButton.SetActive(true);
			this.StopButton.SetActive(false);
		}
		this.LobbyNameText.text = SteamMatchmaking.GetLobbyData(new CSteamID(this.CurrentLobbyID), "name");
		this.LobbyNameText.text = FilterSystem.FilterString(this.LobbyNameText.text, false, 500);
		this.lobbyIdText.SetLobbyIDText(callback.m_ulSteamIDLobby.ToString());
		this.HostAddress = SteamMatchmaking.GetLobbyData(new CSteamID(this.CurrentLobbyID), "HostAddress");
		this._fishySteamworks.SetClientAddress(this.HostAddress);
		if (!this._fishySteamworks.StartConnection(false))
		{
			Debug.LogError("Failed to start FishySteamworks connection");
			this.LeaveLobby();
			return;
		}
		this.inSteamLobby = true;
	}

	// Token: 0x06000EE9 RID: 3817 RVA: 0x00063BB8 File Offset: 0x00061DB8
	private void OnInviteReceived(LobbyInvite_t result)
	{
		string friendPersonaName = SteamFriends.GetFriendPersonaName((CSteamID)result.m_ulSteamIDUser);
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.lobbyInviteInstance, this.invitePopupViewport.position, Quaternion.identity, this.invitePopupViewport.transform);
		if (gameObject == null)
		{
			Debug.LogError("Failed to invite to lobby???");
		}
		LobbyInviteInstance component = gameObject.GetComponent<LobbyInviteInstance>();
		component.lobbyName = friendPersonaName;
		component.lobbyID = result.m_ulSteamIDLobby;
		SteamLobby.PauseManager.ShowInviteViewport(true, this.invitePopupViewport);
	}

	// Token: 0x06000EEA RID: 3818 RVA: 0x00063C38 File Offset: 0x00061E38
	private void OnGetLobbyData(LobbyDataUpdate_t result)
	{
		CSteamID csteamID = (CSteamID)result.m_ulSteamIDLobby;
		if (this.inSteamLobby && result.m_ulSteamIDLobby == this.CurrentLobbyID && result.m_ulSteamIDMember == this.CurrentLobbyID && result.m_bSuccess != 0)
		{
			this.RefreshLobbyOwnership();
		}
		PlayerListItems playerListItems;
		if (this.inSteamLobby && result.m_ulSteamIDLobby == this.CurrentLobbyID && result.m_ulSteamIDMember != result.m_ulSteamIDLobby && PlayerListItem.DevloperIds.ContainsKey(result.m_ulSteamIDMember) && LobbyController.Instance.Steamidtolistiem.TryGetValue(result.m_ulSteamIDMember, out playerListItems))
		{
			bool dev = SteamMatchmaking.GetLobbyMemberData(csteamID, (CSteamID)result.m_ulSteamIDMember, "ShowDev") == "true";
			if (playerListItems.PlayerListItem == null || playerListItems.PlayerListItemTab == null)
			{
				return;
			}
			playerListItems.PlayerListItem.SetDev(dev);
			playerListItems.PlayerListItemTab.SetDev(dev);
		}
		if (SteamLobby.blockedLobbies.Contains(result.m_ulSteamIDLobby))
		{
			Debug.Log(string.Format("Blocked lobby {0}, name: {1}", result.m_ulSteamIDLobby, SteamMatchmaking.GetLobbyData(csteamID, "name")));
			return;
		}
		if (SteamMatchmaking.GetLobbyData(csteamID, SteamUser.GetSteamID().ToString()) == "banned")
		{
			return;
		}
		int lobbyMemberLimit = SteamMatchmaking.GetLobbyMemberLimit(csteamID);
		int numLobbyMembers = SteamMatchmaking.GetNumLobbyMembers(csteamID);
		if (lobbyMemberLimit > 4 || numLobbyMembers < 1)
		{
			return;
		}
		LobbiesListManager.Instance.DisplayLobbyWithData(csteamID);
		if (this.findingQuickMatchLobby && !this.inSteamLobby)
		{
			if (this.QuickMatchFilterString != "All")
			{
				string lobbyData = SteamMatchmaking.GetLobbyData(csteamID, "gamemode");
				if (this.QuickMatchFilterString != lobbyData)
				{
					return;
				}
			}
			this.findingQuickMatchLobby = false;
			this.JoinLobby(csteamID);
		}
	}

	// Token: 0x06000EEB RID: 3819 RVA: 0x00063DFD File Offset: 0x00061FFD
	private void OnLobbyKicked(LobbyKicked_t callback)
	{
		this.LeaveLobby();
	}

	// Token: 0x06000EEC RID: 3820 RVA: 0x00063E08 File Offset: 0x00062008
	private void OnLobbyChatUpdate(LobbyChatUpdate_t callback)
	{
		if (this.inSteamLobby && callback.m_ulSteamIDLobby == this.CurrentLobbyID)
		{
			this.RefreshLobbyOwnership();
		}
		if ((callback.m_rgfChatMemberStateChange & 2U) != 0U)
		{
			Debug.Log("Player Left");
			CSteamID csteamID = (CSteamID)callback.m_ulSteamIDUserChanged;
			string friendPersonaName = SteamFriends.GetFriendPersonaName(csteamID);
			if (this.HostAddress == csteamID.ToString())
			{
				SteamLobby.PauseManager.WriteOfflineLog("The Host (" + friendPersonaName + ") left the lobby");
				this.LeaveLobby();
			}
			else
			{
				SteamLobby.PauseManager.WriteOfflineLog(friendPersonaName + " left the lobby");
				GameManager.Instance.SteamIdLeftHandlerShit(csteamID);
			}
			if (ClientInstance.Instance.IsServer && !SteamLobby.PauseManager.inMainMenu && GameManager.Instance.GetConnectedTeams().Length <= 1)
			{
				this.LeaveMatch();
			}
		}
		RichPresenceManager.Instance.UpdateStatusFromGameState();
	}

	// Token: 0x06000EED RID: 3821 RVA: 0x00063EEE File Offset: 0x000620EE
	private void OnApplicationQuit()
	{
		if (this.inSteamLobby)
		{
			this.LeaveMatch();
		}
	}

	// Token: 0x06000EEE RID: 3822 RVA: 0x00063EFE File Offset: 0x000620FE
	public void JoinLobby(CSteamID lobbyID)
	{
		if (this.inSteamLobby)
		{
			this.LeaveLobby();
		}
		base.StartCoroutine(this.JoinLobbyWithDelay(lobbyID));
	}

	// Token: 0x06000EEF RID: 3823 RVA: 0x00063F1C File Offset: 0x0006211C
	private IEnumerator JoinLobbyWithDelay(CSteamID lobbyID)
	{
		this.LobbiesBrowser.SetActive(false);
		yield return new WaitUntil(() => SteamLobby.Manager.IsOffline);
		yield return new WaitForSeconds(0.3f);
		this.lobbyManager.Join(lobbyID);
		yield break;
	}

	// Token: 0x06000EF0 RID: 3824 RVA: 0x00063F32 File Offset: 0x00062132
	public void JoinLobbyAuth(CSteamID lobbyID)
	{
		this.JoinLobby(lobbyID);
	}

	// Token: 0x06000EF1 RID: 3825 RVA: 0x00063F3C File Offset: 0x0006213C
	public void LeaveSteamLobby(bool reloadMenu = true)
	{
		this.isLobbyOwner = false;
		this.lobbySettingsInitialized = false;
		if (this.startAutomatically && this.WaitForAllToConnectCoroutine != null)
		{
			base.StopCoroutine(this.WaitForAllToConnectCoroutine);
		}
		this._fishySteamworks.Shutdown();
		if (reloadMenu)
		{
			base.StartCoroutine(this.ReloadNetworkManagerCoroutine());
		}
		if (this.CurrentLobbyID != 0UL)
		{
			SteamMatchmaking.LeaveLobby(new CSteamID(this.CurrentLobbyID));
			this.CurrentLobbyID = 0UL;
		}
	}

	// Token: 0x06000EF2 RID: 3826 RVA: 0x00063FAE File Offset: 0x000621AE
	private IEnumerator ReloadNetworkManagerCoroutine()
	{
		yield return new WaitUntil(() => SteamLobby.Manager.IsOffline);
		yield return new WaitUntil(() => !this.inSteamLobby);
		yield return new WaitForSeconds(0.2f);
		this.ReloadNetworkManager();
		yield break;
	}

	// Token: 0x06000EF3 RID: 3827 RVA: 0x00063FC0 File Offset: 0x000621C0
	public void RunQuickMatch()
	{
		this.CooldownTimer = 5f;
		if (this.inSteamLobby)
		{
			this.LeaveLobby();
			this.findingQuickMatchLobby = false;
			this.MatchmakingBanner.SetActive(false);
			return;
		}
		if (this.findingQuickMatchLobby)
		{
			this.CancelQuickMatch();
			return;
		}
		this.MatchmakingBanner.SetActive(true);
		this.findingQuickMatchLobby = true;
		this.GetLobbiesList();
	}

	// Token: 0x06000EF4 RID: 3828 RVA: 0x00064022 File Offset: 0x00062222
	public void CancelQuickMatch()
	{
		this.findingQuickMatchLobby = false;
		if (this.inSteamLobby)
		{
			this.LeaveLobby();
		}
		this.MatchmakingBanner.SetActive(false);
	}

	// Token: 0x06000EF5 RID: 3829 RVA: 0x00064048 File Offset: 0x00062248
	public void JoinLobbyWithText(TMP_InputField text)
	{
		ulong value = Convert.ToUInt64(text.text);
		this.lobbyManager.Join((CSteamID)value);
		this.LobbiesBrowser.SetActive(false);
	}

	// Token: 0x06000EF6 RID: 3830 RVA: 0x00064083 File Offset: 0x00062283
	public void SetLobbyName(TMP_InputField text)
	{
		this.lobbyName = FilterSystem.FilterString(text.text, true, 500);
	}

	// Token: 0x06000EF7 RID: 3831 RVA: 0x0006409C File Offset: 0x0006229C
	public void LeaveLobby()
	{
		SteamLobby.bannedPlayers.Clear();
		this.hostKickCount = 0;
		SteamLobby.PauseManager.serverStarted = false;
		this.MatchmakingBanner.SetActive(false);
		if (LobbyChatUILogic.Instance != null)
		{
			LobbyChatUILogic.Instance.ClearChat();
		}
		SteamLobby.PauseManager.WriteOfflineLog("You left the lobby");
		SaveLoadSystem.Instance.Save();
		this._fishySteamworks.StopConnection(SteamLobby.Manager.IsServer);
		if (!SteamLobby.PauseManager.inMainMenu)
		{
			SceneManager.LoadScene("MainMenu");
		}
		this.LobbyWindow.SetActive(false);
		this.lobbyIdText.SetLobbyIDText("Not In a Lobby");
		this.HostButton.SetActive(true);
		this.StopButton.SetActive(false);
		this.MapSelectionWindow.transform.localScale = Vector3.zero;
		this.MapSelectionWindow3D.SetDisabled();
		this.ReadyTextScript.SetState(true);
		this.SetHUDActive(false);
		this.inSteamLobby = false;
		this.findingQuickMatchLobby = false;
		this.privateLobby = false;
		this.isInExplorationMap = false;
		this.lobbySettingsInitialized = false;
		this.LeaveSteamLobby(false);
	}

	// Token: 0x06000EF8 RID: 3832 RVA: 0x000641C0 File Offset: 0x000623C0
	private void ReloadNetworkManager()
	{
		GameObject gameObject = GameObject.Find("NetworkManager");
		if (gameObject)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
		SceneManager.LoadScene("MainMenu");
	}

	// Token: 0x06000EF9 RID: 3833 RVA: 0x000641F0 File Offset: 0x000623F0
	public void LeaveMatch()
	{
		if (this.players.Count > 2 && !InstanceFinder.NetworkManager.IsServer)
		{
			this.LeaveLobby();
			return;
		}
		if (SceneMotor.Instance != null)
		{
			if (SteamLobby.Manager.IsServer)
			{
				SceneMotor.Instance.SetSceneIdToZero(null);
			}
			if (SceneMotor.Instance.testMap)
			{
				SceneMotor.Instance.testMap = false;
				if (this.privateLobby)
				{
					this.LeaveLobby();
					return;
				}
			}
		}
		if (SteamLobby.PauseManager.inMainMenu)
		{
			return;
		}
		SaveLoadSystem.Instance.Save();
		if (LobbyChatUILogic.Instance != null)
		{
			LobbyChatUILogic.Instance.ClearChat();
		}
		if (!SteamLobby.Manager.IsOffline)
		{
			SteamLobby.PauseManager.WriteLog(LobbyController.Instance.LocalPlayerController.PlayerNameTag + " returned to main menu");
		}
		if (SceneMotor.Instance != null)
		{
			SceneMotor.Instance.LeaveMatchForAll(null);
		}
		else
		{
			SceneManager.LoadScene("MainMenu");
		}
		this.privateLobby = false;
		this.isInExplorationMap = false;
	}

	// Token: 0x06000EFA RID: 3834 RVA: 0x000642F7 File Offset: 0x000624F7
	public void KickSelf()
	{
		LobbyController.Instance.LocalPlayerController.KickSelf();
		SteamLobby.PauseManager.WriteOfflineLog("Lobby is full");
	}

	// Token: 0x06000EFB RID: 3835 RVA: 0x00064318 File Offset: 0x00062518
	public void DestroyInviteCards()
	{
		foreach (object obj in this.invitePopupViewport)
		{
			UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
	}

	// Token: 0x06000EFC RID: 3836 RVA: 0x00064374 File Offset: 0x00062574
	public void GetLobbiesList()
	{
		if (this.lobbyIDs.Count > 0)
		{
			this.lobbyIDs.Clear();
		}
		if (LobbiesListManager.Instance.listOfLobbies.Count > 0)
		{
			LobbiesListManager.Instance.DestroyLobbies();
		}
		this.lobbyManager.Search(100);
	}

	// Token: 0x06000EFD RID: 3837 RVA: 0x000643C4 File Offset: 0x000625C4
	private void OnGetLobbyList(LobbyMatchList_t result)
	{
		if (this.lobbyIDs.Count > 0)
		{
			this.lobbyIDs.Clear();
		}
		if (LobbiesListManager.Instance.listOfLobbies.Count > 0)
		{
			LobbiesListManager.Instance.DestroyLobbies();
		}
		int num = 0;
		while ((long)num < (long)((ulong)result.m_nLobbiesMatching))
		{
			CSteamID lobbyByIndex = SteamMatchmaking.GetLobbyByIndex(num);
			this.lobbyIDs.Add(lobbyByIndex);
			SteamMatchmaking.RequestLobbyData(lobbyByIndex);
			num++;
		}
	}

	// Token: 0x06000EFE RID: 3838 RVA: 0x00064433 File Offset: 0x00062633
	public void OpenDLCStorePage()
	{
		SteamFriends.ActivateGameOverlayToStore((AppId_t)3153370U, EOverlayToStoreFlag.k_EOverlayToStoreFlag_None);
	}

	// Token: 0x06000EFF RID: 3839 RVA: 0x00064445 File Offset: 0x00062645
	public void OpenSupporterDLCStorePage()
	{
		SteamFriends.ActivateGameOverlayToStore((AppId_t)3868930U, EOverlayToStoreFlag.k_EOverlayToStoreFlag_None);
	}

	// Token: 0x06000F00 RID: 3840 RVA: 0x00064458 File Offset: 0x00062658
	public void OpenFriendChat(string inputField)
	{
		uint num;
		if (!uint.TryParse(inputField, out num))
		{
			return;
		}
		if (!UserData.Get(num).IsValid)
		{
			return;
		}
		SteamFriends.ActivateGameOverlayToUser("chat", (CSteamID)((ulong)num));
	}

	// Token: 0x06000F01 RID: 3841 RVA: 0x00064494 File Offset: 0x00062694
	public void JoinFriendLobby(string inputField)
	{
		uint accountId;
		if (!uint.TryParse(inputField, out accountId))
		{
			return;
		}
		UserData userData = UserData.Get(accountId);
		if (!userData.IsValid)
		{
			return;
		}
		FriendGameInfo friendGameInfo;
		userData.GetGamePlayed(out friendGameInfo);
		this.JoinLobby(friendGameInfo.Lobby);
	}

	// Token: 0x06000F02 RID: 3842 RVA: 0x000644DC File Offset: 0x000626DC
	public void InviteFriendToLobby(string inputField)
	{
		uint num;
		if (!uint.TryParse(inputField, out num))
		{
			return;
		}
		UserData userData = UserData.Get(num);
		if (!userData.IsValid)
		{
			return;
		}
		SteamLobby.PauseManager.WriteOfflineLog("Invited " + userData.Name + " to lobby");
		SteamFriends.InviteUserToGame((CSteamID)((ulong)num), this.CurrentLobbyID.ToString());
	}

	// Token: 0x06000F03 RID: 3843 RVA: 0x0006453D File Offset: 0x0006273D
	public void AddSteamFriend(UserData user)
	{
		if (!user.IsValid)
		{
			return;
		}
		SteamFriends.ActivateGameOverlayToUser("friendadd", user);
	}

	// Token: 0x06000F04 RID: 3844 RVA: 0x0006455C File Offset: 0x0006275C
	public bool CanJoinFriend(string inputField)
	{
		uint num;
		if (!uint.TryParse(inputField, out num))
		{
			return false;
		}
		UserData userData = UserData.Get(num);
		if (!userData.IsValid)
		{
			return false;
		}
		if (num == this.localSteamUser.FriendId)
		{
			return false;
		}
		FriendGameInfo friendGameInfo;
		bool gamePlayed = userData.GetGamePlayed(out friendGameInfo);
		bool flag = (ulong)friendGameInfo.Lobby.SteamId > 0UL;
		return gamePlayed && flag;
	}

	// Token: 0x06000F05 RID: 3845 RVA: 0x000645BC File Offset: 0x000627BC
	public bool CanInviteFriend(string inputField)
	{
		uint num;
		if (!uint.TryParse(inputField, out num))
		{
			return false;
		}
		UserData userData = UserData.Get(num);
		if (!userData.IsValid)
		{
			return false;
		}
		if (num == this.localSteamUser.FriendId)
		{
			return false;
		}
		if (this.players.Count <= 1)
		{
			return this.inSteamLobby && SteamLobby.Manager.IsServer;
		}
		return this.players[1].GetComponent<ClientInstance>().PlayerSteamID != userData.SteamId && this.inSteamLobby && SteamLobby.Manager.IsServer;
	}

	// Token: 0x06000F06 RID: 3846 RVA: 0x0006464F File Offset: 0x0006284F
	public ulong GetSteamIdFromLobbyIndex(int index)
	{
		return (ulong)SteamMatchmaking.GetLobbyMemberByIndex(new CSteamID(this.CurrentLobbyID), index);
	}

	// Token: 0x06000F07 RID: 3847 RVA: 0x00064668 File Offset: 0x00062868
	public bool ValidateSteamIDisInLobby(ulong steamId)
	{
		int numLobbyMembers = SteamMatchmaking.GetNumLobbyMembers(new CSteamID(this.CurrentLobbyID));
		for (int i = 0; i < numLobbyMembers; i++)
		{
			if ((ulong)SteamMatchmaking.GetLobbyMemberByIndex(new CSteamID(this.CurrentLobbyID), i) == steamId)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000F08 RID: 3848 RVA: 0x000646B0 File Offset: 0x000628B0
	public int GetLobbyIndexFromSteamId(ulong steamId)
	{
		int numLobbyMembers = SteamMatchmaking.GetNumLobbyMembers(new CSteamID(this.CurrentLobbyID));
		for (int i = 0; i < numLobbyMembers; i++)
		{
			if ((ulong)SteamMatchmaking.GetLobbyMemberByIndex(new CSteamID(this.CurrentLobbyID), i) == steamId)
			{
				return i;
			}
		}
		return int.MaxValue;
	}

	// Token: 0x06000F09 RID: 3849 RVA: 0x000646FA File Offset: 0x000628FA
	public void OpenSteamInviteUI()
	{
		SteamFriends.ActivateGameOverlayInviteDialog((CSteamID)this.CurrentLobbyID);
	}

	// Token: 0x04000CF2 RID: 3314
	public const string GameVersion = "Version 1.4.9f";

	// Token: 0x04000CF3 RID: 3315
	public const string LobbyDataKeySwapper = "UsingCustomSwapper";

	// Token: 0x04000CF4 RID: 3316
	public const string LobbyDataKeyRandomizer = "UsingRandomizer";

	// Token: 0x04000CF5 RID: 3317
	public const string LobbyDataKeyOutlines = "UsingOutlines";

	// Token: 0x04000CF6 RID: 3318
	public const string LobbyDataKeyFriendlyFire = "UsingFriendlyFire";

	// Token: 0x04000CF7 RID: 3319
	public const string LobbyDataKeyMidMatch = "MidMatch";

	// Token: 0x04000CF8 RID: 3320
	public const string LobbyDataKeyKickCount = "HostKickCount";

	// Token: 0x04000CF9 RID: 3321
	public const string LobbyDataKeyBanCount = "BannedPlayerCount";

	// Token: 0x04000CFA RID: 3322
	private const string DirectConnectionsOnlyLaunchArg = "--DoDirectConnections";

	// Token: 0x04000CFB RID: 3323
	private const string DirectConnectionsOnlyMatchmakingSuffix = "directonly";

	// Token: 0x04000CFC RID: 3324
	public static readonly bool DirectConnectionsOnly = SteamLobby.HasLaunchArgument("--DoDirectConnections");

	// Token: 0x04000CFD RID: 3325
	protected Callback<LobbyCreated_t> LobbyCreated;

	// Token: 0x04000CFE RID: 3326
	protected Callback<GameLobbyJoinRequested_t> JoinRequest;

	// Token: 0x04000CFF RID: 3327
	protected Callback<LobbyEnter_t> LobbyEntered;

	// Token: 0x04000D00 RID: 3328
	protected Callback<LobbyMatchList_t> LobbyList;

	// Token: 0x04000D01 RID: 3329
	protected Callback<LobbyDataUpdate_t> LobbyDataUpdated;

	// Token: 0x04000D02 RID: 3330
	protected Callback<LobbyInvite_t> LobbyInvited;

	// Token: 0x04000D03 RID: 3331
	protected Callback<LobbyKicked_t> LobbyKicked;

	// Token: 0x04000D04 RID: 3332
	protected Callback<LobbyChatUpdate_t> LobbyChatUpdate;

	// Token: 0x04000D05 RID: 3333
	protected Callback<GameRichPresenceJoinRequested_t> RichPresenceJoinRequested;

	// Token: 0x04000D06 RID: 3334
	[Header("Lobby Settings")]
	public int maxPlayers = 4;

	// Token: 0x04000D07 RID: 3335
	public bool _allowMidMatchJoining = true;

	// Token: 0x04000D08 RID: 3336
	[Header("Current State (don't touch)")]
	public UserData localSteamUser;

	// Token: 0x04000D09 RID: 3337
	public ulong CurrentLobbyID;

	// Token: 0x04000D0A RID: 3338
	public bool inSteamLobby;

	// Token: 0x04000D0B RID: 3339
	public bool playingTeams;

	// Token: 0x04000D0C RID: 3340
	public bool findingQuickMatchLobby;

	// Token: 0x04000D0D RID: 3341
	public List<CSteamID> lobbyIDs = new List<CSteamID>();

	// Token: 0x04000D0E RID: 3342
	public List<NetworkObject> players = new List<NetworkObject>();

	// Token: 0x04000D0F RID: 3343
	private float CooldownTimer;

	// Token: 0x04000D10 RID: 3344
	private float lastActivityTime;

	// Token: 0x04000D11 RID: 3345
	public static bool ownDlc0 = false;

	// Token: 0x04000D12 RID: 3346
	public static bool ownDlc1 = false;

	// Token: 0x04000D13 RID: 3347
	public static HashSet<ulong> blockedLobbies = new HashSet<ulong>();

	// Token: 0x04000D14 RID: 3348
	public LobbyManager lobbyManager;

	// Token: 0x04000D15 RID: 3349
	public string QuickMatchFilterString = "All";

	// Token: 0x04000D16 RID: 3350
	[Header("GameObject References")]
	[SerializeField]
	private FishySteamworks _fishySteamworks;

	// Token: 0x04000D17 RID: 3351
	[SerializeField]
	private GameObject _sceneMotorPrefab;

	// Token: 0x04000D18 RID: 3352
	public GameObject ShutdownWindow;

	// Token: 0x04000D19 RID: 3353
	public GameObject LobbyTypeDropdownBeforeLobbyGameObject;

	// Token: 0x04000D1A RID: 3354
	public GameObject ServerNameObject;

	// Token: 0x04000D1B RID: 3355
	public GameObject MaxPlayersObject;

	// Token: 0x04000D1C RID: 3356
	public GameObject MapSelectionWindow;

	// Token: 0x04000D1D RID: 3357
	public GameObject QuickMatchFilter;

	// Token: 0x04000D1E RID: 3358
	public TMP_Dropdown LobbyTypeDropdown;

	// Token: 0x04000D1F RID: 3359
	public TMP_Dropdown LobbyTypeDropdownBeforeLobby;

	// Token: 0x04000D20 RID: 3360
	public TMP_Dropdown MaxPlayersDropdown;

	// Token: 0x04000D21 RID: 3361
	public TMP_Dropdown GamemodeDropdown;

	// Token: 0x04000D22 RID: 3362
	public Toggle enemyOutlineToggle;

	// Token: 0x04000D23 RID: 3363
	public Toggle friendlyFireToggle;

	// Token: 0x04000D24 RID: 3364
	public AlphaYoyo ReadyTextScript;

	// Token: 0x04000D25 RID: 3365
	public MenuHUDTween MapSelectionWindow3D;

	// Token: 0x04000D26 RID: 3366
	public GameObject LobbyWindow;

	// Token: 0x04000D27 RID: 3367
	public GameObject LobbiesBrowser;

	// Token: 0x04000D28 RID: 3368
	public GameObject MatchmakingBanner;

	// Token: 0x04000D29 RID: 3369
	public GameObject MatchmakingController;

	// Token: 0x04000D2A RID: 3370
	public GameObject HostButton;

	// Token: 0x04000D2B RID: 3371
	public GameObject StopButton;

	// Token: 0x04000D2C RID: 3372
	public GameObject InviteButton;

	// Token: 0x04000D2D RID: 3373
	public GameObject lobbyInviteInstance;

	// Token: 0x04000D2E RID: 3374
	public GameObject LobbyIdTextInfo;

	// Token: 0x04000D2F RID: 3375
	public Transform invitePopupViewport;

	// Token: 0x04000D30 RID: 3376
	public TextMeshProUGUI LobbyNameText;

	// Token: 0x04000D31 RID: 3377
	public LobbyIDHandler lobbyIdText;

	// Token: 0x04000D32 RID: 3378
	public TextMeshProUGUI versionText;

	// Token: 0x04000D33 RID: 3379
	[SerializeField]
	private MenuHUDTween[] lobby3D;

	// Token: 0x04000D34 RID: 3380
	public static SteamLobby Instance;

	// Token: 0x04000D35 RID: 3381
	[Space]
	[SerializeField]
	private MapsManager mapsManager;

	// Token: 0x04000D36 RID: 3382
	public GameObject PSAObject;

	// Token: 0x04000D37 RID: 3383
	private ELobbyType? stupidHack;

	// Token: 0x04000D38 RID: 3384
	public Toggle midMatchJoiningToggle;

	// Token: 0x04000D39 RID: 3385
	private bool privateLobby;

	// Token: 0x04000D3A RID: 3386
	[FormerlySerializedAs("isTestingMap")]
	[HideInInspector]
	public bool isInExplorationMap;

	// Token: 0x04000D3B RID: 3387
	public bool startAutomatically;

	// Token: 0x04000D3C RID: 3388
	[Space]
	public string lobbyName;

	// Token: 0x04000D3D RID: 3389
	public ELobbyType lobbyType;

	// Token: 0x04000D3E RID: 3390
	private bool isLobbyOwner;

	// Token: 0x04000D3F RID: 3391
	private bool lobbySettingsInitialized;

	// Token: 0x04000D40 RID: 3392
	private bool lastSentRandomizer;

	// Token: 0x04000D41 RID: 3393
	private bool lastSentSwapper;

	// Token: 0x04000D42 RID: 3394
	private bool lastSentOutlines;

	// Token: 0x04000D43 RID: 3395
	private bool lastSentFriendlyFire;

	// Token: 0x04000D44 RID: 3396
	private bool lastSentMidMatch;

	// Token: 0x04000D45 RID: 3397
	private int hostKickCount;

	// Token: 0x04000D46 RID: 3398
	private int lastSentKickCount;

	// Token: 0x04000D47 RID: 3399
	private int lastSentBanCount;

	// Token: 0x04000D48 RID: 3400
	private IEnumerator WaitForAllToConnectCoroutine;

	// Token: 0x04000D49 RID: 3401
	[HideInInspector]
	public bool AllReady;

	// Token: 0x04000D4A RID: 3402
	public static readonly HashSet<ulong> bannedPlayers = new HashSet<ulong>();

	// Token: 0x04000D4B RID: 3403
	private bool showDev;

	// Token: 0x04000D4C RID: 3404
	private string HostAddress;

	// Token: 0x04000D4D RID: 3405
	private bool inviteInfo;
}
