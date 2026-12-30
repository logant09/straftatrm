using System;
using System.Text;
using ComputerysModdingUtilities;
using Steamworks;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000029 RID: 41
public class RichPresenceManager : MonoBehaviour
{
	// Token: 0x17000037 RID: 55
	// (get) Token: 0x0600013D RID: 317 RVA: 0x00007C37 File Offset: 0x00005E37
	// (set) Token: 0x0600013E RID: 318 RVA: 0x00007C3E File Offset: 0x00005E3E
	public static RichPresenceManager Instance { get; private set; }

	// Token: 0x0600013F RID: 319 RVA: 0x00007C48 File Offset: 0x00005E48
	private void Start()
	{
		if (RichPresenceManager.Instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		RichPresenceManager.Instance = this;
		SteamFriends.SetRichPresence("steam_display", "#Status_Raw");
		SteamFriends.SetRichPresence("status", "#Status_Raw");
		SceneManager.sceneLoaded += this.OnSceneLoaded;
		this.currentMapName = SceneManager.GetActiveScene().name;
		this.UpdateStatusFromGameState();
	}

	// Token: 0x06000140 RID: 320 RVA: 0x00007CBE File Offset: 0x00005EBE
	private void OnDestroy()
	{
		SceneManager.sceneLoaded -= this.OnSceneLoaded;
	}

	// Token: 0x06000141 RID: 321 RVA: 0x00007CD1 File Offset: 0x00005ED1
	public void SetStatusText(string status)
	{
		if (status.Length > 256)
		{
			status = status.Substring(0, 256);
		}
		SteamFriends.SetRichPresence("raw_text", status);
	}

	// Token: 0x06000142 RID: 322 RVA: 0x00007CFC File Offset: 0x00005EFC
	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		string name = scene.name;
		if (name == "EmptyScene" || name == "MovedObjectsHolder")
		{
			return;
		}
		this.currentMapName = scene.name;
		this.UpdateStatusFromGameState();
	}

	// Token: 0x06000143 RID: 323 RVA: 0x00007D40 File Offset: 0x00005F40
	public void UpdateStatusFromGameState()
	{
		if (!SteamLobby.Instance || SteamLobby.Instance.CurrentLobbyID == 0UL)
		{
			SteamFriends.SetRichPresence("steam_player_group", null);
			SteamFriends.SetRichPresence("steam_player_group_size", null);
			SteamFriends.SetRichPresence("connect", null);
			this.SetStatusText("In The Main Menu");
			return;
		}
		int numLobbyMembers = SteamMatchmaking.GetNumLobbyMembers((CSteamID)SteamLobby.Instance.CurrentLobbyID);
		if (SteamLobby.Instance.players.Count > 1)
		{
			SteamFriends.SetRichPresence("steam_player_group", SteamLobby.Instance.CurrentLobbyID.ToString());
			SteamFriends.SetRichPresence("steam_player_group_size", numLobbyMembers.ToString());
		}
		else
		{
			SteamFriends.SetRichPresence("steam_player_group", null);
			SteamFriends.SetRichPresence("steam_player_group_size", null);
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = this.currentMapName != "MainMenu";
		stringBuilder.Append(flag ? ("In Match: " + this.currentMapName) : "In a Lobby");
		int lobbyMemberLimit = SteamMatchmaking.GetLobbyMemberLimit((CSteamID)SteamLobby.Instance.CurrentLobbyID);
		stringBuilder.Append(string.Format(" ({0}/{1})", numLobbyMembers, lobbyMemberLimit));
		bool flag2 = false;
		if (numLobbyMembers < lobbyMemberLimit && (!flag || SteamMatchmaking.GetLobbyData((CSteamID)SteamLobby.Instance.CurrentLobbyID, "allowMidMatchJoining") == "True"))
		{
			flag2 = true;
		}
		SteamFriends.SetRichPresence("connect", flag2 ? SteamLobby.Instance.CurrentLobbyID.ToString() : null);
		if (flag && flag2)
		{
			stringBuilder.Append(" (Joinable)");
		}
		if (!string.IsNullOrEmpty(AssemblyScanner.MatchMakingKey))
		{
			stringBuilder.Append(" [MODDED]");
		}
		this.SetStatusText(stringBuilder.ToString());
	}

	// Token: 0x04000106 RID: 262
	private string currentMapName = string.Empty;
}
