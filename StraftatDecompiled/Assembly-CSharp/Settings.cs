using System;
using System.Collections.Generic;
using System.Linq;
using FishNet;
using HeathenEngineering.SteamworksIntegration;
using HeathenEngineering.SteamworksIntegration.API;
using Newtonsoft.Json.Linq;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x02000130 RID: 304
public class Settings : MonoBehaviour, ISaveable
{
	// Token: 0x170000CE RID: 206
	// (get) Token: 0x06000E25 RID: 3621 RVA: 0x0005F020 File Offset: 0x0005D220
	private bool AchievementGameplay
	{
		get
		{
			return ClientInstance.Instance && ScoreManager.Instance && PauseManager.Instance && !PauseManager.Instance.inMainMenu && !PauseManager.Instance.inVictoryMenu && SceneMotor.Instance && !SceneMotor.Instance.testMap;
		}
	}

	// Token: 0x06000E26 RID: 3622 RVA: 0x0005F084 File Offset: 0x0005D284
	public void EarnAchievement(string name)
	{
		name = Settings.GetAchievementApiName(name);
		bool flag;
		SteamUserStats.GetAchievement(name, out flag);
		if (flag)
		{
			return;
		}
		this.SendAchievementUnlockText(name);
		SteamUserStats.SetAchievement(name);
		if (SteamUserStats.StoreStats())
		{
			this.statsDirty = false;
			this.nextStatsStoreTime = Time.unscaledTime + 5f;
			return;
		}
		this.statsDirty = true;
	}

	// Token: 0x06000E27 RID: 3623 RVA: 0x0005F0DC File Offset: 0x0005D2DC
	private void CheckAdditionalAchievements()
	{
		if (Time.unscaledTime < this.nextAchievementCheck)
		{
			return;
		}
		this.nextAchievementCheck = Time.unscaledTime + 1f;
		this.SyncPersistentAchievementProgress();
		if (this.statsDirty && Time.unscaledTime >= this.nextStatsStoreTime)
		{
			this.nextStatsStoreTime = Time.unscaledTime + 5f;
			if (SteamUserStats.StoreStats())
			{
				this.statsDirty = false;
			}
		}
	}

	// Token: 0x06000E28 RID: 3624 RVA: 0x0005F144 File Offset: 0x0005D344
	private void SyncPersistentAchievementProgress()
	{
		this.SyncAchievementProgress("Mindblower", (int)this.headshotsAmount, 10);
		this.SyncAchievementProgress("Fencer", this.achievementProgress.meleeKills, 10);
		this.SyncAchievementProgress("The Grind", (int)(this.gamesWon * 4f + this.roundsWon), 300);
		this.CheckWinStreakAchievements();
		int num;
		int arsenalProgress = this.GetArsenalProgress(out num);
		if (num != 0)
		{
			this.SyncAchievementProgress("Arsenal", arsenalProgress, num);
			if (arsenalProgress == num)
			{
				this.EarnAchievement("Arsenal");
			}
		}
	}

	// Token: 0x06000E29 RID: 3625 RVA: 0x0005F1D0 File Offset: 0x0005D3D0
	private void SyncAchievementProgress(string achievementName, int current, int target)
	{
		string pchName = Settings.GetAchievementApiName(achievementName) + "Progress";
		int num;
		SteamUserStats.GetStat(pchName, out num);
		int num2 = Math.Clamp(current, 0, target);
		if (num2 > num)
		{
			SteamUserStats.SetStat(pchName, num2);
			this.statsDirty = true;
			if (num2 >= target)
			{
				this.SendAchievementUnlockText(achievementName);
			}
		}
	}

	// Token: 0x06000E2A RID: 3626 RVA: 0x0005F21E File Offset: 0x0005D41E
	private static string GetAchievementApiName(string achievementName)
	{
		return achievementName.Replace(" ", "");
	}

	// Token: 0x06000E2B RID: 3627 RVA: 0x0005F230 File Offset: 0x0005D430
	private void CheckWinStreakAchievements()
	{
		if (this.achievementProgress.winStreak >= 3)
		{
			this.EarnAchievement("Professional");
		}
	}

	// Token: 0x06000E2C RID: 3628 RVA: 0x0005F24B File Offset: 0x0005D44B
	private void OnApplicationQuit()
	{
		if (SteamManager.Initialized && this.statsDirty)
		{
			SteamUserStats.StoreStats();
		}
	}

	// Token: 0x06000E2D RID: 3629 RVA: 0x0005F264 File Offset: 0x0005D464
	public void ResetAchievementGame()
	{
		this.achievementProgress.unfinishedGame = false;
		this.achievementGameActive = false;
		this.achievementGameFinished = false;
		this.perfectMaps = false;
		this.takeStartedAt = float.PositiveInfinity;
		this.achievementVictims.Clear();
		this.achievementHats.Clear();
		this.achievementParticipatingTeams.Clear();
	}

	// Token: 0x06000E2E RID: 3630 RVA: 0x0005F2C0 File Offset: 0x0005D4C0
	public void AchievementTakeStarted()
	{
		if (!this.AchievementGameplay)
		{
			return;
		}
		if (this.achievementGameFinished)
		{
			this.ResetAchievementGame();
		}
		this.takeStartedAt = Time.time;
		this.achievementVictims.Clear();
		this.achievementHats.Clear();
		foreach (ClientInstance clientInstance in ClientInstance.playerInstances.Values)
		{
			if (clientInstance)
			{
				this.achievementParticipatingTeams.Add(ScoreManager.Instance.GetTeamId(clientInstance.PlayerId));
			}
		}
		if (!this.achievementGameActive)
		{
			this.achievementGameActive = true;
			this.achievementProgress.unfinishedGame = true;
			bool flag;
			if (ScoreManager.Instance.SyncAccessor_TakeIndex == 0)
			{
				if (ScoreManager.Instance.Points.Values.All((int score) => score == 0))
				{
					flag = ScoreManager.Instance.RoundScore.Values.All((int score) => score == 0);
					goto IL_125;
				}
			}
			flag = false;
			IL_125:
			this.perfectMaps = flag;
		}
		this.OnPlayerJoin();
	}

	// Token: 0x06000E2F RID: 3631 RVA: 0x0005F410 File Offset: 0x0005D610
	public void OnPlayerJoin()
	{
		int num = Settings.CountFriendsInMatch();
		if (num >= 1)
		{
			this.EarnAchievement("Friendship");
		}
		if (num >= 3)
		{
			this.EarnAchievement("Friendslop");
		}
	}

	// Token: 0x06000E30 RID: 3632 RVA: 0x0005F434 File Offset: 0x0005D634
	private static int CountFriendsInMatch()
	{
		return (from p in ClientInstance.playerInstances.Values
		where p && p != ClientInstance.Instance
		select p.PlayerSteamID).Distinct<ulong>().Count((ulong id) => SteamFriends.GetFriendRelationship(new CSteamID(id)) == EFriendRelationship.k_EFriendRelationshipFriend);
	}

	// Token: 0x06000E31 RID: 3633 RVA: 0x0005F4BC File Offset: 0x0005D6BC
	public bool IsAchievementOpponent(PlayerHealth victim)
	{
		return this.AchievementGameplay && victim && victim.SyncAccessor_playerValues && victim.SyncAccessor_playerValues.SyncAccessor_playerClient && ScoreManager.Instance.GetTeamId(victim.SyncAccessor_playerValues.SyncAccessor_playerClient.PlayerId) != ScoreManager.Instance.GetTeamId(ClientInstance.Instance.PlayerId);
	}

	// Token: 0x06000E32 RID: 3634 RVA: 0x0005F530 File Offset: 0x0005D730
	public void RecordAchievementKill(PlayerHealth victim, string weaponName, bool melee = false)
	{
		if (!this.IsAchievementOpponent(victim) || !this.achievementVictims.Add(victim.SyncAccessor_playerValues.SyncAccessor_playerClient.PlayerId))
		{
			return;
		}
		float num = Time.time - this.takeStartedAt;
		if (num >= 0f && num <= 5f)
		{
			this.EarnAchievement("Reactor");
		}
		if (melee)
		{
			this.achievementProgress.meleeKills++;
		}
		string text = Settings.NormalizeAchievementWeapon(weaponName);
		if (text.Length == 0)
		{
			return;
		}
		if (!this.achievementProgress.weapons.Contains(text))
		{
			this.achievementProgress.weapons.Add(text);
		}
		int num2;
		int arsenalProgress = this.GetArsenalProgress(out num2);
		if (num2 > 0 && arsenalProgress == num2)
		{
			this.EarnAchievement("Arsenal");
		}
	}

	// Token: 0x06000E33 RID: 3635 RVA: 0x0005F5F4 File Offset: 0x0005D7F4
	private static string[] GetArsenalWeapons()
	{
		SpawnerManager.PopulateAllWeapons();
		return (from p in SpawnerManager.AllWeapons
		select p.GetComponent<ItemBehaviour>() into item
		where item != null
		select Settings.NormalizeAchievementWeapon(item.weaponName) into name
		where name.Length > 0 && !Settings.ArsenalUtilityItems.Contains(name)
		select name).Distinct<string>().ToArray<string>();
	}

	// Token: 0x06000E34 RID: 3636 RVA: 0x0005F6A5 File Offset: 0x0005D8A5
	private static string NormalizeAchievementWeapon(string name)
	{
		return (name ?? "").Trim().ToLowerInvariant();
	}

	// Token: 0x06000E35 RID: 3637 RVA: 0x0005F6BC File Offset: 0x0005D8BC
	private int GetArsenalProgress(out int target)
	{
		string[] arsenalWeapons = Settings.GetArsenalWeapons();
		target = arsenalWeapons.Length;
		if (target != 0)
		{
			return arsenalWeapons.Count(new Func<string, bool>(this.achievementProgress.weapons.Contains));
		}
		return 0;
	}

	// Token: 0x06000E36 RID: 3638 RVA: 0x0005F6F8 File Offset: 0x0005D8F8
	public void RecordAchievementHat(GameObject hat)
	{
		if (!this.AchievementGameplay || !hat)
		{
			return;
		}
		PlayerHealth componentInParent = hat.GetComponentInParent<PlayerHealth>();
		if (!componentInParent || !componentInParent.SyncAccessor_playerValues || !componentInParent.SyncAccessor_playerValues.SyncAccessor_playerClient || componentInParent.SyncAccessor_playerValues.SyncAccessor_playerClient == ClientInstance.Instance)
		{
			return;
		}
		if (this.achievementHats.Add(hat))
		{
			this.achievementProgress.hatsOff++;
			this.EarnAchievement("HatsOff");
		}
	}

	// Token: 0x06000E37 RID: 3639 RVA: 0x0005F788 File Offset: 0x0005D988
	public void RecordAchievementTake(int winningTeamId, int[] drawPlayers)
	{
		if (!this.AchievementGameplay || !this.achievementGameActive)
		{
			return;
		}
		if (winningTeamId < 0 && drawPlayers.Contains(ClientInstance.Instance.PlayerId))
		{
			this.achievementProgress.draws++;
			this.EarnAchievement("Artist");
		}
	}

	// Token: 0x06000E38 RID: 3640 RVA: 0x0005F7DA File Offset: 0x0005D9DA
	public void RecordAchievementMap(bool won)
	{
		if (!won)
		{
			this.perfectMaps = false;
		}
	}

	// Token: 0x06000E39 RID: 3641 RVA: 0x0005F7E8 File Offset: 0x0005D9E8
	public void CompleteAchievementGame()
	{
		if (!this.achievementGameActive || this.achievementGameFinished)
		{
			return;
		}
		this.achievementGameFinished = true;
		this.achievementProgress.unfinishedGame = false;
		int localTeam = ScoreManager.Instance.GetTeamId(ClientInstance.Instance.PlayerId);
		int points = ScoreManager.Instance.GetPoints(localTeam);
		int[] array = (from id in ScoreManager.Instance.TeamIdToPlayerIds.Keys
		where id != localTeam
		select id).Select(new Func<int, int>(ScoreManager.Instance.GetPoints)).ToArray<int>();
		if (array.Length == 0)
		{
			this.achievementProgress.winStreak = 0;
			return;
		}
		int num = array.Max();
		bool flag = points > num;
		this.achievementProgress.winStreak = (flag ? (this.achievementProgress.winStreak + 1) : 0);
		if (flag)
		{
			if (this.achievementParticipatingTeams.Any((int id) => id != localTeam && ScoreManager.Instance.GetPoints(id) == 0))
			{
				this.EarnAchievement("Unfair");
			}
			if (this.perfectMaps)
			{
				this.EarnAchievement("Blowout");
			}
			if (points - num == 1)
			{
				this.EarnAchievement("Close Match");
			}
			this.CheckWinStreakAchievements();
			return;
		}
		if (num - points == 1)
		{
			this.EarnAchievement("Just Short");
		}
	}

	// Token: 0x06000E3A RID: 3642 RVA: 0x0005F928 File Offset: 0x0005DB28
	private void Awake()
	{
		if (Settings.Instance == null)
		{
			Settings.Instance = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		if (PlayerPrefs.GetInt("firstTimeSave") != 256)
		{
			this.FirstTimeSetup();
		}
	}

	// Token: 0x06000E3B RID: 3643 RVA: 0x0005F978 File Offset: 0x0005DB78
	public void AddPlayerToHistory(ClientInstance player)
	{
		SteamFriends.SetPlayedWith((CSteamID)player.PlayerSteamID);
		string item = string.Concat(new string[]
		{
			player.PlayerName,
			" (SteamID : ",
			player.PlayerSteamID.ToString(),
			") (Time : ",
			DateTime.Now.ToString(),
			")"
		});
		this.recentlyPlayedWithPlayers.Insert(0, item);
		while (this.recentlyPlayedWithPlayers.Count > 500)
		{
			this.recentlyPlayedWithPlayers.RemoveAt(this.recentlyPlayedWithPlayers.Count - 1);
		}
	}

	// Token: 0x06000E3C RID: 3644 RVA: 0x0005FA1C File Offset: 0x0005DC1C
	public void CopyMatchHistory()
	{
		string text = "PLAYERNAME | STEAMID | DATE OF PLAY" + Environment.NewLine + Environment.NewLine;
		for (int i = 0; i < this.recentlyPlayedWithPlayers.Count; i++)
		{
			text = string.Concat(new string[]
			{
				text,
				i.ToString(),
				": ",
				this.recentlyPlayedWithPlayers[i],
				Environment.NewLine
			});
		}
		PauseManager.Instance.WriteOfflineLog("Match history copied to clipboard");
		GUIUtility.systemCopyBuffer = text;
	}

	// Token: 0x06000E3D RID: 3645 RVA: 0x0005FAA2 File Offset: 0x0005DCA2
	private void Start()
	{
		this.mapsManager = MapsManager.Instance;
		this.FirstTimeSetup();
	}

	// Token: 0x06000E3E RID: 3646 RVA: 0x0005FAB8 File Offset: 0x0005DCB8
	private void FirstTimeSetup()
	{
		if (PlayerPrefs.HasKey("toggleTwoAxis"))
		{
			this.toggleTwoAxis = (PlayerPrefs.GetInt("toggleTwoAxis") == 1);
		}
		if (PlayerPrefs.HasKey("invertMouseX"))
		{
			this.invertMouseX = (PlayerPrefs.GetInt("invertMouseX") == 1);
		}
		if (PlayerPrefs.HasKey("invertMouseY"))
		{
			this.invertMouseY = (PlayerPrefs.GetInt("invertMouseY") == 1);
		}
		if (PlayerPrefs.HasKey("sprintToggle"))
		{
			this.sprintToggle = (PlayerPrefs.GetInt("sprintToggle") == 1);
		}
		if (PlayerPrefs.HasKey("aimToggle"))
		{
			this.aimToggle = (PlayerPrefs.GetInt("aimToggle") == 1);
		}
		if (PlayerPrefs.HasKey("leanToggle"))
		{
			this.leanToggle = (PlayerPrefs.GetInt("leanToggle") == 1);
		}
		if (PlayerPrefs.HasKey("crouchToggle"))
		{
			this.crouchToggle = (PlayerPrefs.GetInt("crouchToggle") == 1);
		}
		if (PlayerPrefs.HasKey("reverseSprintBind"))
		{
			this.reverseSprintBind = (PlayerPrefs.GetInt("reverseSprintBind") == 1);
		}
		if (PlayerPrefs.HasKey("isFullscreen"))
		{
			this.isFullscreen = (PlayerPrefs.GetInt("isFullscreen") == 1);
		}
		if (PlayerPrefs.HasKey("enableVoiceChat"))
		{
			this.enableVoiceChat = (PlayerPrefs.GetInt("enableVoiceChat") == 1);
		}
		if (PlayerPrefs.HasKey("minimalistUi"))
		{
			this.minimalistUi = (PlayerPrefs.GetInt("minimalistUi") == 1);
		}
		if (PlayerPrefs.HasKey("motionBlur"))
		{
			this.motionBlur = (PlayerPrefs.GetInt("motionBlur") == 1);
		}
		if (PlayerPrefs.HasKey("inverseFireBinding"))
		{
			this.inverseFireBinding = (PlayerPrefs.GetInt("inverseFireBinding") == 1);
		}
		if (PlayerPrefs.HasKey("mouseSensitivity"))
		{
			this.mouseSensitivity = PlayerPrefs.GetFloat("mouseSensitivity");
		}
		if (PlayerPrefs.HasKey("mouseAimScopeSensitivity"))
		{
			this.mouseAimScopeSensitivity = PlayerPrefs.GetFloat("mouseAimScopeSensitivity");
		}
		if (PlayerPrefs.HasKey("mouseAimSensitivity"))
		{
			this.mouseAimSensitivity = PlayerPrefs.GetFloat("mouseAimSensitivity");
		}
		if (PlayerPrefs.HasKey("mouseXSensitivity"))
		{
			this.horizontalSensitivity = PlayerPrefs.GetFloat("mouseXSensitivity");
		}
		if (PlayerPrefs.HasKey("mouseYSensitivity"))
		{
			this.verticalSensitivity = PlayerPrefs.GetFloat("mouseYSensitivity");
		}
		if (PlayerPrefs.HasKey("fovValue"))
		{
			this.normalFovValue = PlayerPrefs.GetFloat("fovValue");
		}
		if (PlayerPrefs.HasKey("brightness"))
		{
			this.brightness = PlayerPrefs.GetFloat("brightness");
		}
		if (PlayerPrefs.HasKey("damageIntensity"))
		{
			this.damageIntensity = PlayerPrefs.GetFloat("damageIntensity");
		}
		if (PlayerPrefs.HasKey("voiceChatVolume"))
		{
			this.voiceChatVolume = PlayerPrefs.GetFloat("voiceChatVolume");
		}
		if (PlayerPrefs.HasKey("qualitySetting"))
		{
			this.qualitySetting = PlayerPrefs.GetInt("qualitySetting");
		}
		if (PlayerPrefs.HasKey("targetFps"))
		{
			this.targetFps = PlayerPrefs.GetInt("targetFps", 120);
		}
		if (PlayerPrefs.HasKey("targetFpsToggle"))
		{
			this.targetFpsToggle = (PlayerPrefs.GetInt("targetFpsToggle") == 1);
		}
		if (PlayerPrefs.HasKey("resolution"))
		{
			this.resolution = PlayerPrefs.GetInt("resolution", 0);
		}
		if (PlayerPrefs.HasKey("useVsync"))
		{
			this.useVsync = PlayerPrefs.GetInt("useVsync", 0);
		}
		if (PlayerPrefs.HasKey("exclusiveFullscreen"))
		{
			this.exclusiveFullscreen = (PlayerPrefs.GetInt("exclusiveFullscreen") == 1);
		}
		if (PlayerPrefs.HasKey("voiceChatMode"))
		{
			this.voiceChatMode = (VoiceChatMode)PlayerPrefs.GetInt("voiceChatMode");
		}
		if (PlayerPrefs.HasKey("reduceVFX"))
		{
			this.reduceVFX = (PlayerPrefs.GetInt("reduceVFX", 0) == 1);
		}
		if (PlayerPrefs.HasKey("inGameMusic"))
		{
			this.inGameMusic = (PlayerPrefs.GetInt("inGameMusic") == 1);
		}
		if (PlayerPrefs.HasKey("enableFixedCrosshair"))
		{
			this.enableFixedCrosshair = (PlayerPrefs.GetInt("enableFixedCrosshair") == 1);
		}
		if (PlayerPrefs.HasKey("showSpeedometer"))
		{
			this.showSpeedometer = (PlayerPrefs.GetInt("showSpeedometer") == 1);
		}
		if (PlayerPrefs.HasKey("disableCrosshair"))
		{
			this.disableCrosshair = (PlayerPrefs.GetInt("disableCrosshair") == 1);
		}
		if (PlayerPrefs.GetInt("firstTimeSave") == 256)
		{
			AudioListener.volume = PlayerPrefs.GetFloat("masterVolume");
			SoundManager.Instance._effectsSource.volume = PlayerPrefs.GetFloat("effectsVolume");
			SoundManager.Instance._musicSource.volume = PlayerPrefs.GetFloat("musicVolume");
			SoundManager.Instance._ambientSource.volume = PlayerPrefs.GetFloat("ambientVolume");
			SoundManager.Instance.menuMusicVolume = PlayerPrefs.GetFloat("menuMusicVolume");
		}
		if (!PlayerPrefs.HasKey("toggleTwoAxis"))
		{
			PlayerPrefs.SetInt("toggleTwoAxis", this.toggleTwoAxis ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("invertMouseX"))
		{
			PlayerPrefs.SetInt("invertMouseX", this.invertMouseX ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("invertMouseY"))
		{
			PlayerPrefs.SetInt("invertMouseY", this.invertMouseY ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("sprintToggle"))
		{
			PlayerPrefs.SetInt("sprintToggle", this.sprintToggle ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("aimToggle"))
		{
			PlayerPrefs.SetInt("aimToggle", this.aimToggle ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("leanToggle"))
		{
			PlayerPrefs.SetInt("leanToggle", this.leanToggle ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("crouchToggle"))
		{
			PlayerPrefs.SetInt("crouchToggle", this.crouchToggle ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("reverseSprintBind"))
		{
			PlayerPrefs.SetInt("reverseSprintBind", this.reverseSprintBind ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("isFullscreen"))
		{
			PlayerPrefs.SetInt("isFullscreen", this.isFullscreen ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("enableVoiceChat"))
		{
			PlayerPrefs.SetInt("enableVoiceChat", this.enableVoiceChat ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("minimalistUi"))
		{
			PlayerPrefs.SetInt("minimalistUi", this.minimalistUi ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("motionBlur"))
		{
			PlayerPrefs.SetInt("motionBlur", this.motionBlur ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("inverseFireBinding"))
		{
			PlayerPrefs.SetInt("inverseFireBinding", this.inverseFireBinding ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("mouseSensitivity"))
		{
			PlayerPrefs.SetFloat("mouseSensitivity", this.mouseSensitivity);
		}
		if (!PlayerPrefs.HasKey("mouseAimScopeSensitivity"))
		{
			PlayerPrefs.SetFloat("mouseAimScopeSensitivity", this.mouseAimScopeSensitivity);
		}
		if (!PlayerPrefs.HasKey("mouseAimSensitivity"))
		{
			PlayerPrefs.SetFloat("mouseAimSensitivity", this.mouseSensitivity);
		}
		if (!PlayerPrefs.HasKey("mouseXSensitivity"))
		{
			PlayerPrefs.SetFloat("mouseXSensitivity", this.horizontalSensitivity);
		}
		if (!PlayerPrefs.HasKey("mouseYSensitivity"))
		{
			PlayerPrefs.SetFloat("mouseYSensitivity", this.verticalSensitivity);
		}
		if (!PlayerPrefs.HasKey("fovValue"))
		{
			PlayerPrefs.SetFloat("fovValue", this.normalFovValue);
		}
		if (!PlayerPrefs.HasKey("brightness"))
		{
			PlayerPrefs.SetFloat("brightness", this.brightness);
		}
		if (!PlayerPrefs.HasKey("damageIntensity"))
		{
			PlayerPrefs.SetFloat("damageIntensity", this.damageIntensity);
		}
		if (!PlayerPrefs.HasKey("voiceChatVolume"))
		{
			PlayerPrefs.SetFloat("voiceChatVolume", this.voiceChatVolume);
		}
		if (!PlayerPrefs.HasKey("qualitySetting"))
		{
			PlayerPrefs.SetInt("qualitySetting", 3);
		}
		if (!PlayerPrefs.HasKey("targetFps"))
		{
			PlayerPrefs.SetInt("targetFps", 120);
		}
		if (!PlayerPrefs.HasKey("targetFpsToggle"))
		{
			PlayerPrefs.SetInt("targetFpsToggle", this.targetFpsToggle ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("resolution"))
		{
			PlayerPrefs.SetInt("resolution", 0);
		}
		if (!PlayerPrefs.HasKey("useVsync"))
		{
			PlayerPrefs.SetInt("useVsync", 0);
		}
		if (!PlayerPrefs.HasKey("exclusiveFullscreen"))
		{
			PlayerPrefs.SetInt("exclusiveFullscreen", this.exclusiveFullscreen ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("voiceChatMode"))
		{
			PlayerPrefs.SetInt("voiceChatMode", (int)this.voiceChatMode);
		}
		if (!PlayerPrefs.HasKey("reduceVFX"))
		{
			PlayerPrefs.SetInt("reduceVFX", this.reduceVFX ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("inGameMusic"))
		{
			PlayerPrefs.SetInt("inGameMusic", this.inGameMusic ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("enableFixedCrosshair"))
		{
			PlayerPrefs.SetInt("enableFixedCrosshair", this.enableFixedCrosshair ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("showSpeedometer"))
		{
			PlayerPrefs.SetInt("showSpeedometer", this.showSpeedometer ? 1 : 0);
		}
		if (!PlayerPrefs.HasKey("disableCrosshair"))
		{
			PlayerPrefs.SetInt("disableCrosshair", this.disableCrosshair ? 1 : 0);
		}
		if (PlayerPrefs.GetInt("firstTimeSave") != 256)
		{
			PlayerPrefs.SetInt("firstTimeSave", 256);
			PlayerPrefs.SetFloat("masterVolume", 1f);
			PlayerPrefs.SetFloat("effectsVolume", 1f);
			PlayerPrefs.SetFloat("musicVolume", 1f);
			PlayerPrefs.SetFloat("ambientVolume", 1f);
			PlayerPrefs.SetFloat("menuMusicVolume", 0.6f);
		}
		PlayerPrefs.Save();
		if (this.targetFpsToggle)
		{
			if (Application.targetFrameRate != this.targetFps && this.targetFps > 30)
			{
				Application.targetFrameRate = this.targetFps;
				return;
			}
		}
		else
		{
			Application.targetFrameRate = -1;
		}
	}

	// Token: 0x06000E3F RID: 3647 RVA: 0x00060448 File Offset: 0x0005E648
	private void Update()
	{
		if (QualitySettings.vSyncCount != this.useVsync)
		{
			QualitySettings.vSyncCount = this.useVsync;
		}
		this.SteamAchievementsCheck();
		this.CheckAdditionalAchievements();
		if (SceneManager.GetActiveScene().name == "MainMenu")
		{
			this.tauntsAmountText.text = "taunts : " + this.tauntsAmount.ToString();
			this.killsAmountText.text = "kills : " + this.killsAmount.ToString();
			this.deathsAmountText.text = "deaths : " + this.deathsAmount.ToString();
			this.suicidesAmountText.text = "suicides : " + this.suicidesAmount.ToString();
			this.bodyshotsAmountText.text = "bodyshots : " + this.bodyshotsAmount.ToString();
			this.headshotsAmountText.text = "headshots : " + this.headshotsAmount.ToString();
			this.timeSpentInGameText.text = "time spent in game : " + string.Concat(new string[]
			{
				Mathf.Floor(this.timeSpentInGame / 3600f).ToString(),
				":",
				((int)(this.timeSpentInGame / 60f % 60f)).ToString(),
				":",
				((int)(this.timeSpentInGame % 60f)).ToString()
			}).ToString() + " hours";
			this.timeSpentInAirText.text = "time spent in air : " + string.Concat(new string[]
			{
				((int)Mathf.Floor(this.timeSpentInAir / 3600f)).ToString(),
				":",
				((int)(this.timeSpentInAir / 60f % 60f)).ToString(),
				":",
				((int)(this.timeSpentInAir % 60f)).ToString()
			}).ToString() + " hours";
			this.timeSpentOnGroundText.text = "time spent on ground : " + string.Concat(new string[]
			{
				((int)Mathf.Floor(this.timeSpentOnGround / 3600f)).ToString(),
				":",
				((int)(this.timeSpentOnGround / 60f % 60f)).ToString(),
				":",
				((int)(this.timeSpentOnGround % 60f)).ToString()
			}).ToString() + " hours";
			this.roundsWonText.text = "rounds won : " + this.roundsWon.ToString();
			this.roundsLostText.text = "rounds lost : " + this.roundsLost.ToString();
			this.roundsPlayedText.text = "rounds played : " + this.roundsPlayed.ToString();
			this.gamesLostText.text = "games lost : " + this.gamesLost.ToString();
			this.gamesWonText.text = "games won : " + this.gamesWon.ToString();
			this.gamesPlayedText.text = "games played : " + this.gamesPlayed.ToString();
			this.mapsUnlockedText.text = "maps unlocked : " + this.mapsManager.unlockedMaps.Length.ToString() + "/" + this.mapsManager.allMaps.Length.ToString();
		}
		if (this.localPlayer == null)
		{
			return;
		}
		if (this.toggleTwoAxis)
		{
			this.localPlayer.lookSpeedX = this.horizontalSensitivity;
			this.localPlayer.lookSpeedY = this.verticalSensitivity;
		}
		else
		{
			this.localPlayer.lookSpeedX = this.mouseSensitivity;
			this.localPlayer.lookSpeedY = this.mouseSensitivity;
			this.localPlayer.lookSpeedAim = this.mouseAimScopeSensitivity;
			this.localPlayer.lookSpeedAimNoScope = this.mouseAimSensitivity;
		}
		this.localPlayer.sprintToggle = this.sprintToggle;
		this.localPlayer.aimToggle = this.aimToggle;
		this.localPlayer.leanToggle = this.leanToggle;
		this.localPlayer.invertX = this.invertMouseX;
		this.localPlayer.invertY = this.invertMouseY;
		this.localPlayer.crouchToggle = this.crouchToggle;
		this.localPlayer.reverseSprintBind = this.reverseSprintBind;
	}

	// Token: 0x06000E40 RID: 3648 RVA: 0x000608F8 File Offset: 0x0005EAF8
	public void UpdateElo()
	{
		int num = (int)(this.gamesWon * 4f + this.roundsWon);
		if (num > 150000)
		{
			this.leaderboardManager.ForceScore(int.MinValue);
			return;
		}
		this.leaderboardManager.UploadScore(num);
	}

	// Token: 0x06000E41 RID: 3649 RVA: 0x0006093F File Offset: 0x0005EB3F
	public void ChangeVoiceChatVolume(Slider _slider)
	{
		this.voiceChatVolume = _slider.value;
		PlayerPrefs.SetFloat("voiceChatVolume", this.voiceChatVolume);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E42 RID: 3650 RVA: 0x00060962 File Offset: 0x0005EB62
	public void ChangeMouseSensitivity(Slider _slider)
	{
		this.mouseSensitivity = _slider.value;
		PlayerPrefs.SetFloat("mouseSensitivity", this.mouseSensitivity);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E43 RID: 3651 RVA: 0x00060985 File Offset: 0x0005EB85
	public void ChangeAimScopeMouseSensitivity(Slider _slider)
	{
		this.mouseAimScopeSensitivity = _slider.value;
		PlayerPrefs.SetFloat("mouseAimScopeSensitivity", this.mouseAimScopeSensitivity);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E44 RID: 3652 RVA: 0x000609A8 File Offset: 0x0005EBA8
	public void ChangeAimMouseSensitivity(Slider _slider)
	{
		this.mouseAimSensitivity = _slider.value;
		PlayerPrefs.SetFloat("mouseAimSensitivity", this.mouseAimSensitivity);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E45 RID: 3653 RVA: 0x000609CB File Offset: 0x0005EBCB
	public void ChangeMouseXSensitivity(Slider _slider)
	{
		this.horizontalSensitivity = _slider.value;
		PlayerPrefs.SetFloat("mouseXSensitivity", this.horizontalSensitivity);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E46 RID: 3654 RVA: 0x000609EE File Offset: 0x0005EBEE
	public void ChangeMouseYSensitivity(Slider _slider)
	{
		this.verticalSensitivity = _slider.value;
		PlayerPrefs.SetFloat("mouseYSensitivity", this.verticalSensitivity);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E47 RID: 3655 RVA: 0x00060A11 File Offset: 0x0005EC11
	public void ChangeFov(Slider _slider)
	{
		this.normalFovValue = _slider.value;
		PlayerPrefs.SetFloat("fovValue", this.normalFovValue);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E48 RID: 3656 RVA: 0x00060A34 File Offset: 0x0005EC34
	public void ChangeBrightness(Slider _slider)
	{
		this.brightness = _slider.value;
		PlayerPrefs.SetFloat("brightness", this.brightness);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E49 RID: 3657 RVA: 0x00060A57 File Offset: 0x0005EC57
	public void ChangeDamageIntensity(Slider _slider)
	{
		this.damageIntensity = _slider.value;
		PlayerPrefs.SetFloat("damageIntensity", this.damageIntensity);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E4A RID: 3658 RVA: 0x00060A7A File Offset: 0x0005EC7A
	public void ToggleTwoAxisMouse(Toggle _toggle)
	{
		this.toggleTwoAxis = _toggle.isOn;
		PlayerPrefs.SetInt("toggleTwoAxis", this.toggleTwoAxis ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E4B RID: 3659 RVA: 0x00060AA3 File Offset: 0x0005ECA3
	public void ToggleVerticalInvert(Toggle _toggle)
	{
		this.invertMouseY = _toggle.isOn;
		PlayerPrefs.SetInt("invertMouseY", this.invertMouseY ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E4C RID: 3660 RVA: 0x00060ACC File Offset: 0x0005ECCC
	public void ToggleHorizontalInvert(Toggle _toggle)
	{
		this.invertMouseX = _toggle.isOn;
		PlayerPrefs.SetInt("invertMouseX", this.invertMouseX ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E4D RID: 3661 RVA: 0x00060AF5 File Offset: 0x0005ECF5
	public void ToggleSprint(Toggle _toggle)
	{
		this.sprintToggle = _toggle.isOn;
		PlayerPrefs.SetInt("sprintToggle", this.sprintToggle ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E4E RID: 3662 RVA: 0x00060B1E File Offset: 0x0005ED1E
	public void ToggleAim(Toggle _toggle)
	{
		this.aimToggle = _toggle.isOn;
		PlayerPrefs.SetInt("aimToggle", this.aimToggle ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E4F RID: 3663 RVA: 0x00060B47 File Offset: 0x0005ED47
	public void ToggleLean(Toggle _toggle)
	{
		this.leanToggle = _toggle.isOn;
		PlayerPrefs.SetInt("leanToggle", this.leanToggle ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E50 RID: 3664 RVA: 0x00060B70 File Offset: 0x0005ED70
	public void ToggleCrouch(Toggle _toggle)
	{
		this.crouchToggle = _toggle.isOn;
		PlayerPrefs.SetInt("crouchToggle", this.crouchToggle ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E51 RID: 3665 RVA: 0x00060B99 File Offset: 0x0005ED99
	public void ToggleReverseSprintBind(Toggle _toggle)
	{
		this.reverseSprintBind = _toggle.isOn;
		PlayerPrefs.SetInt("reverseSprintBind", this.reverseSprintBind ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E52 RID: 3666 RVA: 0x00060BC4 File Offset: 0x0005EDC4
	public void ToggleMinimalistUi(Toggle _toggle)
	{
		this.minimalistUi = _toggle.isOn;
		PlayerPrefs.SetInt("minimalistUi", this.minimalistUi ? 1 : 0);
		if (this.localPlayer && this.qualitySetting != 0)
		{
			this.localPlayer.transform.GetComponent<PlayerSetup>().HideHUD(this.minimalistUi);
		}
		PlayerPrefs.Save();
	}

	// Token: 0x06000E53 RID: 3667 RVA: 0x00060C28 File Offset: 0x0005EE28
	public void ToggleMotionBlur(Toggle _toggle)
	{
		this.motionBlur = _toggle.isOn;
		PlayerPrefs.SetInt("motionBlur", this.motionBlur ? 1 : 0);
		if (this.localPlayer)
		{
			this.localPlayer.transform.GetComponent<PlayerSetup>().ChangeMotionBlur(this.motionBlur);
		}
		PlayerPrefs.Save();
	}

	// Token: 0x06000E54 RID: 3668 RVA: 0x00060C84 File Offset: 0x0005EE84
	public void InverseFireBinding(Toggle _toggle)
	{
		this.inverseFireBinding = _toggle.isOn;
		PlayerPrefs.SetInt("inverseFireBinding", this.inverseFireBinding ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E55 RID: 3669 RVA: 0x00060CAD File Offset: 0x0005EEAD
	public void ChangeFullscreen(Toggle _toggle)
	{
		this.isFullscreen = _toggle.isOn;
		Screen.fullScreen = this.isFullscreen;
		PlayerPrefs.SetInt("isFullscreen", this.isFullscreen ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E56 RID: 3670 RVA: 0x00060CE1 File Offset: 0x0005EEE1
	public void ChangeVSync(Toggle _toggle)
	{
		this.useVsync = (_toggle.isOn ? 1 : 0);
		PlayerPrefs.SetInt("useVsync", this.useVsync);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E57 RID: 3671 RVA: 0x00060D0A File Offset: 0x0005EF0A
	public void ChangeVoiceChat(Toggle _toggle)
	{
		this.enableVoiceChat = _toggle.isOn;
		PlayerPrefs.SetInt("enableVoiceChat", this.enableVoiceChat ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E58 RID: 3672 RVA: 0x00060D33 File Offset: 0x0005EF33
	public void ChangePushToTalk(int _dropdown)
	{
		this.voiceChatMode = (VoiceChatMode)_dropdown;
		PlayerPrefs.SetInt("voiceChatMode", (int)this.voiceChatMode);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E59 RID: 3673 RVA: 0x00060D51 File Offset: 0x0005EF51
	public void EnableFixedCrosshair(Toggle _toggle)
	{
		this.enableFixedCrosshair = _toggle.isOn;
		PlayerPrefs.SetInt("enableFixedCrosshair", this.enableFixedCrosshair ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E5A RID: 3674 RVA: 0x00060D7A File Offset: 0x0005EF7A
	public void EnableSpeedometer(Toggle _toggle)
	{
		this.showSpeedometer = _toggle.isOn;
		PlayerPrefs.SetInt("showSpeedometer", this.showSpeedometer ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E5B RID: 3675 RVA: 0x00060DA3 File Offset: 0x0005EFA3
	public void DisableCrosshair(Toggle _toggle)
	{
		this.disableCrosshair = _toggle.isOn;
		PlayerPrefs.SetInt("disableCrosshair", this.disableCrosshair ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E5C RID: 3676 RVA: 0x00060DCC File Offset: 0x0005EFCC
	public void InGameMusic(Toggle _toggle)
	{
		this.inGameMusic = _toggle.isOn;
		PlayerPrefs.SetInt("inGameMusic", this.inGameMusic ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E5D RID: 3677 RVA: 0x00060DF8 File Offset: 0x0005EFF8
	public void ChangeExclusiveFullscreen(Toggle _toggle)
	{
		this.exclusiveFullscreen = _toggle.isOn;
		PlayerPrefs.SetInt("exclusiveFullscreen", this.exclusiveFullscreen ? 1 : 0);
		if (this.isFullscreen)
		{
			Screen.fullScreenMode = (this.exclusiveFullscreen ? FullScreenMode.ExclusiveFullScreen : FullScreenMode.FullScreenWindow);
		}
		PlayerPrefs.Save();
	}

	// Token: 0x06000E5E RID: 3678 RVA: 0x00060E45 File Offset: 0x0005F045
	public void ChangeResolution(int index)
	{
		this.resolution = index;
		PlayerPrefs.SetInt("resolution", this.resolution);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E5F RID: 3679 RVA: 0x00060E64 File Offset: 0x0005F064
	public void ChangeFrameRate(TMP_InputField _inputField)
	{
		int num;
		try
		{
			num = int.Parse(_inputField.text);
		}
		catch
		{
			num = 120;
			_inputField.text = "120";
		}
		if (num < 30)
		{
			num = 30;
			_inputField.SetTextWithoutNotify("30");
		}
		PlayerPrefs.SetInt("targetFps", num);
		PlayerPrefs.Save();
		this.targetFps = num;
		if (this.targetFpsToggle)
		{
			Application.targetFrameRate = num;
			return;
		}
		Application.targetFrameRate = -1;
	}

	// Token: 0x06000E60 RID: 3680 RVA: 0x00060EE0 File Offset: 0x0005F0E0
	public void ChangeTargetFpsToggle(Toggle _toggle)
	{
		this.targetFpsToggle = _toggle.isOn;
		PlayerPrefs.SetInt("targetFpsToggle", this.targetFpsToggle ? 1 : 0);
		PlayerPrefs.Save();
		if (this.targetFpsToggle)
		{
			Application.targetFrameRate = this.targetFps;
			return;
		}
		Application.targetFrameRate = -1;
	}

	// Token: 0x06000E61 RID: 3681 RVA: 0x00060F2E File Offset: 0x0005F12E
	public void ReduceVFX(Toggle _toggle)
	{
		this.reduceVFX = _toggle.isOn;
		PlayerPrefs.SetInt("reduceVFX", this.reduceVFX ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E62 RID: 3682 RVA: 0x00060F58 File Offset: 0x0005F158
	public void SetQualityLevelDropdown()
	{
		int value = this.qualityDropdown.value;
		QualitySettings.SetQualityLevel(value, true);
		this.qualitySetting = this.qualityDropdown.value;
		if (this.qualitySetting == 0 && this.localPlayer)
		{
			this.localPlayer.transform.GetComponent<PlayerSetup>().HideHUD(true);
		}
		else if (this.localPlayer)
		{
			this.localPlayer.transform.GetComponent<PlayerSetup>().HideHUD(false);
		}
		PlayerPrefs.SetInt("qualitySetting", value);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E63 RID: 3683 RVA: 0x00060FEC File Offset: 0x0005F1EC
	public void SteamAchievementsCheck()
	{
		if (this.rocketJumps > 0f && !this.rocketJumpsHat.acquired)
		{
			if (!this.rocketJumpsHatAch.IsAchieved)
			{
				this.rocketJumpsHatAch.Unlock();
				StatsAndAchievements.Client.StoreStats();
				this.SendAchievementUnlockText("Rocket Jump");
			}
			this.rocketJumpsHat.acquired = true;
		}
		if (this.windowsBroken > 19f && !this.windowsBrokenHat.acquired)
		{
			if (!this.windowsBrokenHatAch.IsAchieved)
			{
				this.windowsBrokenHatAch.Unlock();
				StatsAndAchievements.Client.StoreStats();
				this.SendAchievementUnlockText("Broken Windows");
			}
			this.windowsBrokenHat.acquired = true;
		}
		if (this.headshotsAmount > 0f && !this.headshotHat.acquired)
		{
			if (!this.headshotHatAch.IsAchieved)
			{
				this.headshotHatAch.Unlock();
				StatsAndAchievements.Client.StoreStats();
				this.SendAchievementUnlockText("Headshot");
			}
			this.headshotHat.acquired = true;
		}
		if (this.ragdollsThrownAway > 0f && !this.ragdollsThrownAwayHat.acquired)
		{
			if (!this.ragdollsThrownAwayHatAch.IsAchieved)
			{
				this.ragdollsThrownAwayHatAch.Unlock();
				StatsAndAchievements.Client.StoreStats();
				this.SendAchievementUnlockText("Body Toss");
			}
			this.ragdollsThrownAwayHat.acquired = true;
		}
		if (this.noscope > 0f && !this.noscopeHat.acquired)
		{
			if (!this.noscopeHatAch.IsAchieved)
			{
				this.noscopeHatAch.Unlock();
				StatsAndAchievements.Client.StoreStats();
				this.SendAchievementUnlockText("Noscope");
			}
			this.noscopeHat.acquired = true;
		}
		if (this.propKills > 0f && !this.propKillsHat.acquired)
		{
			if (!this.propKillsHatAch.IsAchieved)
			{
				this.propKillsHatAch.Unlock();
				StatsAndAchievements.Client.StoreStats();
				this.SendAchievementUnlockText("Props Kill");
			}
			this.propKillsHat.acquired = true;
		}
		if (this.taserShots > 0f && !this.taserShotsHat.acquired)
		{
			if (!this.taserShotsHatAch.IsAchieved)
			{
				this.taserShotsHatAch.Unlock();
				StatsAndAchievements.Client.StoreStats();
				this.SendAchievementUnlockText("Taser Shot");
			}
			this.taserShotsHat.acquired = true;
		}
		if (this.potsBroken > 49f && !this.potsBrokenHat.acquired)
		{
			if (!this.potsBrokenHatAch.IsAchieved)
			{
				this.potsBrokenHatAch.Unlock();
				StatsAndAchievements.Client.StoreStats();
				this.SendAchievementUnlockText("Broken Pots");
			}
			this.potsBrokenHat.acquired = true;
		}
		if (this.gamesPlayed > 4f && !this.fiveGamesHat.acquired)
		{
			if (!this.fiveGamesHatAch.IsAchieved)
			{
				this.fiveGamesHatAch.Unlock();
				StatsAndAchievements.Client.StoreStats();
				this.SendAchievementUnlockText("Straftat Gamer");
			}
			this.fiveGamesHat.acquired = true;
		}
		if (this.killsAmount > 42f && !this.killsHat.acquired)
		{
			if (!this.killsHatAch.IsAchieved)
			{
				this.killsHatAch.Unlock();
				StatsAndAchievements.Client.StoreStats();
				this.SendAchievementUnlockText("Straftat Killer");
			}
			this.killsHat.acquired = true;
		}
	}

	// Token: 0x06000E64 RID: 3684 RVA: 0x0006130F File Offset: 0x0005F50F
	public void IncreaseRoundsWon()
	{
		this.roundsWon += 1f;
	}

	// Token: 0x06000E65 RID: 3685 RVA: 0x00061323 File Offset: 0x0005F523
	public void IncreaseRoundsPlayed()
	{
		this.roundsPlayed += 1f;
	}

	// Token: 0x06000E66 RID: 3686 RVA: 0x00061337 File Offset: 0x0005F537
	public void IncreaseGamesPlayed()
	{
		this.gamesPlayed += 1f;
	}

	// Token: 0x06000E67 RID: 3687 RVA: 0x0006134B File Offset: 0x0005F54B
	public void IncreaseGamesWon()
	{
		this.gamesWon += 1f;
	}

	// Token: 0x06000E68 RID: 3688 RVA: 0x0006135F File Offset: 0x0005F55F
	public void IncreaseMapsUnlocked()
	{
		this.mapsUnlocked += 1f;
	}

	// Token: 0x06000E69 RID: 3689 RVA: 0x00061373 File Offset: 0x0005F573
	public void IncreaseTauntsAmount()
	{
		this.tauntsAmount += 1f;
	}

	// Token: 0x06000E6A RID: 3690 RVA: 0x00061387 File Offset: 0x0005F587
	public void IncreaseKillsAmount()
	{
		this.killsAmount += 1f;
	}

	// Token: 0x06000E6B RID: 3691 RVA: 0x0006139B File Offset: 0x0005F59B
	public void IncreaseDeathsAmount()
	{
		this.deathsAmount += 1f;
	}

	// Token: 0x06000E6C RID: 3692 RVA: 0x000613AF File Offset: 0x0005F5AF
	public void IncreaseSuicidesAmount()
	{
		this.suicidesAmount += 1f;
	}

	// Token: 0x06000E6D RID: 3693 RVA: 0x000613C3 File Offset: 0x0005F5C3
	public void IncreaseBodyshotsAmount()
	{
		this.bodyshotsAmount += 1f;
	}

	// Token: 0x06000E6E RID: 3694 RVA: 0x000613D7 File Offset: 0x0005F5D7
	public void IncreaseHeadshotsAmount()
	{
		this.headshotsAmount += 1f;
	}

	// Token: 0x06000E6F RID: 3695 RVA: 0x000613EB File Offset: 0x0005F5EB
	public void IncreaseGamesLost()
	{
		this.gamesLost += 1f;
	}

	// Token: 0x06000E70 RID: 3696 RVA: 0x000613FF File Offset: 0x0005F5FF
	public void IncreaseRoundsLost()
	{
		this.roundsLost += 1f;
	}

	// Token: 0x06000E71 RID: 3697 RVA: 0x00061414 File Offset: 0x0005F614
	public object SaveState()
	{
		return new Settings.SaveData
		{
			achievementProgress = this.achievementProgress,
			tauntsAmount = this.tauntsAmount,
			killsAmount = this.killsAmount,
			deathsAmount = this.deathsAmount,
			suicidesAmount = this.suicidesAmount,
			bodyshotsAmount = this.bodyshotsAmount,
			headshotsAmount = this.headshotsAmount,
			roundsWon = this.roundsWon,
			roundsLost = this.roundsLost,
			roundsPlayed = this.roundsPlayed,
			gamesWon = this.gamesWon,
			gamesLost = this.gamesLost,
			gamesPlayed = this.gamesPlayed,
			timeSpentInGame = this.timeSpentInGame,
			timeSpentInAir = this.timeSpentInAir,
			timeSpentOnGround = this.timeSpentOnGround,
			mapsUnlocked = this.mapsUnlocked,
			rocketJumps = this.rocketJumps,
			windowsBroken = this.windowsBroken,
			ragdollsThrownAway = this.ragdollsThrownAway,
			taserShots = this.taserShots,
			propKills = this.propKills,
			potsBroken = this.potsBroken,
			noscope = this.noscope,
			recentlyPlayedWithPlayers = this.recentlyPlayedWithPlayers
		};
	}

	// Token: 0x06000E72 RID: 3698 RVA: 0x00061574 File Offset: 0x0005F774
	public void LoadState(JContainer state)
	{
		Settings.SaveData saveData = state.ToObject<Settings.SaveData>();
		this.achievementProgress = (saveData.achievementProgress ?? new Settings.AchievementProgress());
		this.achievementProgress.unfinishedGame = false;
		Settings.AchievementProgress achievementProgress = this.achievementProgress;
		if (achievementProgress.weapons == null)
		{
			achievementProgress.weapons = new List<string>();
		}
		this.tauntsAmount = saveData.tauntsAmount;
		this.killsAmount = saveData.killsAmount;
		this.deathsAmount = saveData.deathsAmount;
		this.suicidesAmount = saveData.suicidesAmount;
		this.bodyshotsAmount = saveData.bodyshotsAmount;
		this.headshotsAmount = saveData.headshotsAmount;
		this.roundsWon = saveData.roundsWon;
		this.roundsLost = saveData.roundsLost;
		this.roundsPlayed = saveData.roundsPlayed;
		this.gamesWon = saveData.gamesWon;
		this.gamesLost = saveData.gamesLost;
		this.gamesPlayed = saveData.gamesPlayed;
		this.timeSpentInGame = saveData.timeSpentInGame;
		this.timeSpentInAir = saveData.timeSpentInAir;
		this.timeSpentOnGround = saveData.timeSpentOnGround;
		this.mapsUnlocked = saveData.mapsUnlocked;
		this.rocketJumps = saveData.rocketJumps;
		this.windowsBroken = saveData.windowsBroken;
		this.ragdollsThrownAway = saveData.ragdollsThrownAway;
		this.taserShots = saveData.taserShots;
		this.propKills = saveData.propKills;
		this.potsBroken = saveData.potsBroken;
		this.noscope = saveData.noscope;
		this.recentlyPlayedWithPlayers = (saveData.recentlyPlayedWithPlayers ?? new List<string>());
		this.UpdateElo();
	}

	// Token: 0x06000E73 RID: 3699 RVA: 0x000616F2 File Offset: 0x0005F8F2
	public void ChangeTeammateOutline(string color)
	{
		PlayerPrefs.Save();
	}

	// Token: 0x06000E74 RID: 3700 RVA: 0x000616F2 File Offset: 0x0005F8F2
	public void ChangeEnemyOutline(string color)
	{
		PlayerPrefs.Save();
	}

	// Token: 0x06000E75 RID: 3701 RVA: 0x000616FC File Offset: 0x0005F8FC
	public void SendAchievementUnlockText(string achievementName)
	{
		if (InstanceFinder.NetworkManager.IsOffline)
		{
			string text = FilterSystem.FilterString(PlayerNameGradientManager.Instance.GetPersonaName(), true, 500);
			string text2 = string.Concat(new string[]
			{
				"<b>",
				text,
				"</b> has unlocked: <color=#FFD700><b>",
				achievementName,
				"</b></color>"
			});
			PauseManager.Instance.WriteOfflineLog(text2);
			return;
		}
		string playerNameTag = ClientInstance.Instance.PlayerNameTag;
		string text3 = string.Concat(new string[]
		{
			"<b>",
			playerNameTag,
			"</b> has unlocked: <color=#FFD700><b>",
			achievementName,
			"</b></color>"
		});
		PauseManager.Instance.WriteLog(text3);
	}

	// Token: 0x04000C31 RID: 3121
	public Settings.AchievementProgress achievementProgress = new Settings.AchievementProgress();

	// Token: 0x04000C32 RID: 3122
	private bool statsDirty;

	// Token: 0x04000C33 RID: 3123
	private float nextStatsStoreTime;

	// Token: 0x04000C34 RID: 3124
	private readonly HashSet<int> achievementVictims = new HashSet<int>();

	// Token: 0x04000C35 RID: 3125
	private readonly HashSet<GameObject> achievementHats = new HashSet<GameObject>();

	// Token: 0x04000C36 RID: 3126
	private readonly HashSet<int> achievementParticipatingTeams = new HashSet<int>();

	// Token: 0x04000C37 RID: 3127
	private float nextAchievementCheck;

	// Token: 0x04000C38 RID: 3128
	private float takeStartedAt = float.PositiveInfinity;

	// Token: 0x04000C39 RID: 3129
	private bool achievementGameActive;

	// Token: 0x04000C3A RID: 3130
	private bool achievementGameFinished;

	// Token: 0x04000C3B RID: 3131
	private bool perfectMaps;

	// Token: 0x04000C3C RID: 3132
	private static readonly HashSet<string> ArsenalUtilityItems = new HashSet<string>
	{
		"flashlight",
		"propeller",
		"repulsar",
		"taser",
		"stun grenade",
		"stun mine"
	};

	// Token: 0x04000C3D RID: 3133
	public static Settings Instance;

	// Token: 0x04000C3E RID: 3134
	public FirstPersonController localPlayer;

	// Token: 0x04000C3F RID: 3135
	private MapsManager mapsManager;

	// Token: 0x04000C40 RID: 3136
	public List<string> recentlyPlayedWithPlayers = new List<string>();

	// Token: 0x04000C41 RID: 3137
	[Header("Player settings")]
	public bool toggleTwoAxis;

	// Token: 0x04000C42 RID: 3138
	public bool invertMouseX;

	// Token: 0x04000C43 RID: 3139
	public bool invertMouseY;

	// Token: 0x04000C44 RID: 3140
	public bool sprintToggle;

	// Token: 0x04000C45 RID: 3141
	public bool aimToggle;

	// Token: 0x04000C46 RID: 3142
	public bool leanToggle;

	// Token: 0x04000C47 RID: 3143
	public bool crouchToggle;

	// Token: 0x04000C48 RID: 3144
	public bool reverseSprintBind;

	// Token: 0x04000C49 RID: 3145
	public bool inverseFireBinding;

	// Token: 0x04000C4A RID: 3146
	public float mouseSensitivity = 2f;

	// Token: 0x04000C4B RID: 3147
	public float mouseAimScopeSensitivity = 0.8f;

	// Token: 0x04000C4C RID: 3148
	public float mouseAimSensitivity = 2f;

	// Token: 0x04000C4D RID: 3149
	public float horizontalSensitivity = 2f;

	// Token: 0x04000C4E RID: 3150
	public float verticalSensitivity = 2f;

	// Token: 0x04000C4F RID: 3151
	public float normalFovValue = 75f;

	// Token: 0x04000C50 RID: 3152
	public float brightness = 1f;

	// Token: 0x04000C51 RID: 3153
	public float damageIntensity = 1f;

	// Token: 0x04000C52 RID: 3154
	public bool disableCrosshair;

	// Token: 0x04000C53 RID: 3155
	public bool enableFixedCrosshair;

	// Token: 0x04000C54 RID: 3156
	public bool showSpeedometer;

	// Token: 0x04000C55 RID: 3157
	[Header("Audio settings")]
	public float voiceChatVolume = 1f;

	// Token: 0x04000C56 RID: 3158
	public bool enableVoiceChat = true;

	// Token: 0x04000C57 RID: 3159
	public VoiceChatMode voiceChatMode = VoiceChatMode.PushToTalk;

	// Token: 0x04000C58 RID: 3160
	public bool inGameMusic;

	// Token: 0x04000C59 RID: 3161
	[Header("Application settings")]
	public int useVsync;

	// Token: 0x04000C5A RID: 3162
	public bool isFullscreen = true;

	// Token: 0x04000C5B RID: 3163
	public bool exclusiveFullscreen;

	// Token: 0x04000C5C RID: 3164
	public bool minimalistUi;

	// Token: 0x04000C5D RID: 3165
	public bool motionBlur;

	// Token: 0x04000C5E RID: 3166
	public int targetFps = 120;

	// Token: 0x04000C5F RID: 3167
	public bool targetFpsToggle;

	// Token: 0x04000C60 RID: 3168
	public bool reduceVFX;

	// Token: 0x04000C61 RID: 3169
	[Space]
	[SerializeField]
	private LeaderboardManager leaderboardManager;

	// Token: 0x04000C62 RID: 3170
	[Space]
	[SerializeField]
	private TMP_Dropdown qualityDropdown;

	// Token: 0x04000C63 RID: 3171
	public int resolution;

	// Token: 0x04000C64 RID: 3172
	public int qualitySetting = 3;

	// Token: 0x04000C65 RID: 3173
	[Space]
	[Header("Stats")]
	public float tauntsAmount;

	// Token: 0x04000C66 RID: 3174
	public float killsAmount;

	// Token: 0x04000C67 RID: 3175
	public float deathsAmount;

	// Token: 0x04000C68 RID: 3176
	public float suicidesAmount;

	// Token: 0x04000C69 RID: 3177
	public float bodyshotsAmount;

	// Token: 0x04000C6A RID: 3178
	public float headshotsAmount;

	// Token: 0x04000C6B RID: 3179
	public float roundsWon;

	// Token: 0x04000C6C RID: 3180
	public float roundsLost;

	// Token: 0x04000C6D RID: 3181
	public float roundsPlayed;

	// Token: 0x04000C6E RID: 3182
	public float gamesWon;

	// Token: 0x04000C6F RID: 3183
	public float gamesLost;

	// Token: 0x04000C70 RID: 3184
	public float gamesPlayed;

	// Token: 0x04000C71 RID: 3185
	public float timeSpentInGame;

	// Token: 0x04000C72 RID: 3186
	public float timeSpentInAir;

	// Token: 0x04000C73 RID: 3187
	public float timeSpentOnGround;

	// Token: 0x04000C74 RID: 3188
	public float mapsUnlocked;

	// Token: 0x04000C75 RID: 3189
	[Header("Challenges Stats")]
	public float rocketJumps;

	// Token: 0x04000C76 RID: 3190
	public float windowsBroken;

	// Token: 0x04000C77 RID: 3191
	public float ragdollsThrownAway;

	// Token: 0x04000C78 RID: 3192
	public float taserShots;

	// Token: 0x04000C79 RID: 3193
	public float propKills;

	// Token: 0x04000C7A RID: 3194
	public float potsBroken;

	// Token: 0x04000C7B RID: 3195
	public float noscope;

	// Token: 0x04000C7C RID: 3196
	[Header("Texts")]
	[SerializeField]
	private TextMeshProUGUI tauntsAmountText;

	// Token: 0x04000C7D RID: 3197
	[SerializeField]
	private TextMeshProUGUI killsAmountText;

	// Token: 0x04000C7E RID: 3198
	[SerializeField]
	private TextMeshProUGUI deathsAmountText;

	// Token: 0x04000C7F RID: 3199
	[SerializeField]
	private TextMeshProUGUI suicidesAmountText;

	// Token: 0x04000C80 RID: 3200
	[SerializeField]
	private TextMeshProUGUI bodyshotsAmountText;

	// Token: 0x04000C81 RID: 3201
	[SerializeField]
	private TextMeshProUGUI headshotsAmountText;

	// Token: 0x04000C82 RID: 3202
	[SerializeField]
	private TextMeshProUGUI timeSpentInGameText;

	// Token: 0x04000C83 RID: 3203
	[SerializeField]
	private TextMeshProUGUI timeSpentInAirText;

	// Token: 0x04000C84 RID: 3204
	[SerializeField]
	private TextMeshProUGUI timeSpentOnGroundText;

	// Token: 0x04000C85 RID: 3205
	[SerializeField]
	private TextMeshProUGUI roundsWonText;

	// Token: 0x04000C86 RID: 3206
	[SerializeField]
	private TextMeshProUGUI roundsLostText;

	// Token: 0x04000C87 RID: 3207
	[SerializeField]
	private TextMeshProUGUI roundsPlayedText;

	// Token: 0x04000C88 RID: 3208
	[SerializeField]
	private TextMeshProUGUI gamesWonText;

	// Token: 0x04000C89 RID: 3209
	[SerializeField]
	private TextMeshProUGUI gamesLostText;

	// Token: 0x04000C8A RID: 3210
	[SerializeField]
	private TextMeshProUGUI gamesPlayedText;

	// Token: 0x04000C8B RID: 3211
	[SerializeField]
	private TextMeshProUGUI mapsUnlockedText;

	// Token: 0x04000C8C RID: 3212
	[Header("Challenges Hats")]
	public CosmeticInstance rocketJumpsHat;

	// Token: 0x04000C8D RID: 3213
	public CosmeticInstance windowsBrokenHat;

	// Token: 0x04000C8E RID: 3214
	public CosmeticInstance headshotHat;

	// Token: 0x04000C8F RID: 3215
	public CosmeticInstance ragdollsThrownAwayHat;

	// Token: 0x04000C90 RID: 3216
	public CosmeticInstance taserShotsHat;

	// Token: 0x04000C91 RID: 3217
	public CosmeticInstance noscopeHat;

	// Token: 0x04000C92 RID: 3218
	public CosmeticInstance propKillsHat;

	// Token: 0x04000C93 RID: 3219
	public CosmeticInstance potsBrokenHat;

	// Token: 0x04000C94 RID: 3220
	public CosmeticInstance fiveGamesHat;

	// Token: 0x04000C95 RID: 3221
	public CosmeticInstance killsHat;

	// Token: 0x04000C96 RID: 3222
	public AchievementObject rocketJumpsHatAch;

	// Token: 0x04000C97 RID: 3223
	public AchievementObject windowsBrokenHatAch;

	// Token: 0x04000C98 RID: 3224
	public AchievementObject headshotHatAch;

	// Token: 0x04000C99 RID: 3225
	public AchievementObject ragdollsThrownAwayHatAch;

	// Token: 0x04000C9A RID: 3226
	public AchievementObject taserShotsHatAch;

	// Token: 0x04000C9B RID: 3227
	public AchievementObject noscopeHatAch;

	// Token: 0x04000C9C RID: 3228
	public AchievementObject propKillsHatAch;

	// Token: 0x04000C9D RID: 3229
	public AchievementObject potsBrokenHatAch;

	// Token: 0x04000C9E RID: 3230
	public AchievementObject fiveGamesHatAch;

	// Token: 0x04000C9F RID: 3231
	public AchievementObject killsHatAch;

	// Token: 0x02000131 RID: 305
	[Serializable]
	public class AchievementProgress
	{
		// Token: 0x04000CA0 RID: 3232
		public int meleeKills;

		// Token: 0x04000CA1 RID: 3233
		public int hatsOff;

		// Token: 0x04000CA2 RID: 3234
		public int draws;

		// Token: 0x04000CA3 RID: 3235
		public int winStreak;

		// Token: 0x04000CA4 RID: 3236
		public bool unfinishedGame;

		// Token: 0x04000CA5 RID: 3237
		public List<string> weapons = new List<string>();
	}

	// Token: 0x02000132 RID: 306
	[Serializable]
	public struct SaveData
	{
		// Token: 0x04000CA6 RID: 3238
		public Settings.AchievementProgress achievementProgress;

		// Token: 0x04000CA7 RID: 3239
		public float tauntsAmount;

		// Token: 0x04000CA8 RID: 3240
		public float killsAmount;

		// Token: 0x04000CA9 RID: 3241
		public float deathsAmount;

		// Token: 0x04000CAA RID: 3242
		public float suicidesAmount;

		// Token: 0x04000CAB RID: 3243
		public float bodyshotsAmount;

		// Token: 0x04000CAC RID: 3244
		public float headshotsAmount;

		// Token: 0x04000CAD RID: 3245
		public float roundsWon;

		// Token: 0x04000CAE RID: 3246
		public float roundsLost;

		// Token: 0x04000CAF RID: 3247
		public float roundsPlayed;

		// Token: 0x04000CB0 RID: 3248
		public float gamesWon;

		// Token: 0x04000CB1 RID: 3249
		public float gamesLost;

		// Token: 0x04000CB2 RID: 3250
		public float gamesPlayed;

		// Token: 0x04000CB3 RID: 3251
		public float timeSpentInGame;

		// Token: 0x04000CB4 RID: 3252
		public float timeSpentInAir;

		// Token: 0x04000CB5 RID: 3253
		public float timeSpentOnGround;

		// Token: 0x04000CB6 RID: 3254
		public float mapsUnlocked;

		// Token: 0x04000CB7 RID: 3255
		public float rocketJumps;

		// Token: 0x04000CB8 RID: 3256
		public float windowsBroken;

		// Token: 0x04000CB9 RID: 3257
		public float ragdollsThrownAway;

		// Token: 0x04000CBA RID: 3258
		public float taserShots;

		// Token: 0x04000CBB RID: 3259
		public float propKills;

		// Token: 0x04000CBC RID: 3260
		public float potsBroken;

		// Token: 0x04000CBD RID: 3261
		public float noscope;

		// Token: 0x04000CBE RID: 3262
		public List<string> recentlyPlayedWithPlayers;
	}
}
