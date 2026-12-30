using System;
using System.Collections.Generic;
using System.Text;
using Steamworks;
using UnityEngine;

// Token: 0x02000143 RID: 323
public class LobbiesListManager : MonoBehaviour
{
	// Token: 0x06000F40 RID: 3904 RVA: 0x00064DF2 File Offset: 0x00062FF2
	private void Awake()
	{
		if (LobbiesListManager.Instance == null)
		{
			LobbiesListManager.Instance = this;
		}
	}

	// Token: 0x06000F41 RID: 3905 RVA: 0x00064E07 File Offset: 0x00063007
	public void GetListOfLobbies()
	{
		if (!this.lobbyListContent.activeInHierarchy)
		{
			return;
		}
		SteamLobby.Instance.GetLobbiesList();
	}

	// Token: 0x06000F42 RID: 3906 RVA: 0x00064E24 File Offset: 0x00063024
	public void DestroyLobbies()
	{
		foreach (GameObject obj in this.listOfLobbies)
		{
			UnityEngine.Object.Destroy(obj);
		}
		this.listOfLobbies.Clear();
	}

	// Token: 0x06000F43 RID: 3907 RVA: 0x00064E80 File Offset: 0x00063080
	public void DisplayLobbyWithData(CSteamID lobbyID)
	{
		string lobbyData = SteamMatchmaking.GetLobbyData(lobbyID, "gamemode");
		if (this.gamemodeFilter != "All" && this.gamemodeFilter != lobbyData)
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.lobbyDataItemPrefab, this.lobbyListContent.transform, true);
		LobbyDataEntry component = gameObject.GetComponent<LobbyDataEntry>();
		component.lobbyID = lobbyID;
		component.lobbyName = SteamMatchmaking.GetLobbyData(lobbyID, "name");
		component.lobbyName = FilterSystem.FilterString(component.lobbyName, false, 500);
		component.ownDlc0 = SteamMatchmaking.GetLobbyData(lobbyID, "ownDlc0");
		component.gamemode = FilterSystem.FilterString(lobbyData, false, 500);
		component.playerCount = SteamMatchmaking.GetNumLobbyMembers(lobbyID);
		component.maxPlayers = SteamMatchmaking.GetLobbyMemberLimit(lobbyID);
		component.tooltipText = this.GetTooltipText(component.lobbyID);
		component.RenderLobby();
		gameObject.transform.localScale = Vector3.one;
		this.listOfLobbies.Add(gameObject);
	}

	// Token: 0x06000F44 RID: 3908 RVA: 0x00064F78 File Offset: 0x00063178
	public string GetTooltipText(CSteamID lobbyID)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Mid Match: ");
		stringBuilder.AppendLine(LobbiesListManager.IsLobbyFlagEnabled(lobbyID, "MidMatch") ? "true" : "false");
		stringBuilder.Append("Using Swapper: ");
		stringBuilder.AppendLine(LobbiesListManager.IsLobbyFlagEnabled(lobbyID, "UsingCustomSwapper") ? "true" : "false");
		stringBuilder.Append("Using Randomizer: ");
		stringBuilder.AppendLine(LobbiesListManager.IsLobbyFlagEnabled(lobbyID, "UsingRandomizer") ? "true" : "false");
		stringBuilder.Append("Using Outlines: ");
		stringBuilder.AppendLine(LobbiesListManager.IsLobbyFlagEnabled(lobbyID, "UsingOutlines") ? "true" : "false");
		stringBuilder.Append("Friendly Fire: ");
		stringBuilder.AppendLine(LobbiesListManager.IsLobbyFlagEnabled(lobbyID, "UsingFriendlyFire") ? "true" : "false");
		stringBuilder.Append("Host Kicks: ");
		stringBuilder.AppendLine(LobbiesListManager.GetLobbyCount(lobbyID, "HostKickCount").ToString());
		stringBuilder.Append("Banned Players: ");
		stringBuilder.AppendLine(LobbiesListManager.GetLobbyCount(lobbyID, "BannedPlayerCount").ToString());
		return stringBuilder.ToString();
	}

	// Token: 0x06000F45 RID: 3909 RVA: 0x000650B7 File Offset: 0x000632B7
	private static bool IsLobbyFlagEnabled(CSteamID lobbyID, string key)
	{
		return string.Equals(SteamMatchmaking.GetLobbyData(lobbyID, key), "true", StringComparison.OrdinalIgnoreCase);
	}

	// Token: 0x06000F46 RID: 3910 RVA: 0x000650CC File Offset: 0x000632CC
	private static int GetLobbyCount(CSteamID lobbyID, string key)
	{
		int num;
		if (!int.TryParse(SteamMatchmaking.GetLobbyData(lobbyID, key), out num) || num < 0)
		{
			return 0;
		}
		return num;
	}

	// Token: 0x06000F47 RID: 3911 RVA: 0x000650F0 File Offset: 0x000632F0
	public void SetGamemodeFilter(string filter)
	{
		this.gamemodeFilter = filter;
		this.GetListOfLobbies();
	}

	// Token: 0x04000D6B RID: 3435
	public static LobbiesListManager Instance;

	// Token: 0x04000D6C RID: 3436
	public GameObject lobbyDataItemPrefab;

	// Token: 0x04000D6D RID: 3437
	public GameObject lobbyListContent;

	// Token: 0x04000D6E RID: 3438
	public GameObject lobbiesButton;

	// Token: 0x04000D6F RID: 3439
	public GameObject hostButton;

	// Token: 0x04000D70 RID: 3440
	public List<GameObject> listOfLobbies = new List<GameObject>();

	// Token: 0x04000D71 RID: 3441
	public string gamemodeFilter = "All";
}
