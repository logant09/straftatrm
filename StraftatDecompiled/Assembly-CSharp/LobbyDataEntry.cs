using System;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000144 RID: 324
public class LobbyDataEntry : MonoBehaviour
{
	// Token: 0x06000F49 RID: 3913 RVA: 0x00065120 File Offset: 0x00063320
	public void RenderLobby()
	{
		this.DlcStar.SetActive(false);
		this.DlcFrame.SetActive(false);
		if (this.lobbyID == new CSteamID(SteamLobby.Instance.CurrentLobbyID))
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		if (this.lobbyName == "private")
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		this.lobbyNameText.text = ((this.lobbyName == "") ? "Empty" : this.lobbyName);
		if (this.ownDlc0 == "True")
		{
			this.background.color = this.bgColor;
			this.lobbyNameText.color = this.textColor;
			this.DlcStar.SetActive(true);
			this.DlcFrame.SetActive(true);
		}
		this.playerCountText.text = this.playerCount.ToString() + "/" + this.maxPlayers.ToString();
		this.gamemodeText.text = this.gamemode;
		base.GetComponent<Tooltip>().customText = this.tooltipText;
	}

	// Token: 0x06000F4A RID: 3914 RVA: 0x0006524C File Offset: 0x0006344C
	public void JoinLobby()
	{
		SteamLobby.Instance.JoinLobbyAuth(this.lobbyID);
	}

	// Token: 0x04000D72 RID: 3442
	public CSteamID lobbyID;

	// Token: 0x04000D73 RID: 3443
	public string lobbyName;

	// Token: 0x04000D74 RID: 3444
	public string ownDlc0;

	// Token: 0x04000D75 RID: 3445
	public string gamemode;

	// Token: 0x04000D76 RID: 3446
	public int playerCount;

	// Token: 0x04000D77 RID: 3447
	public int maxPlayers;

	// Token: 0x04000D78 RID: 3448
	public TextMeshProUGUI lobbyNameText;

	// Token: 0x04000D79 RID: 3449
	public TextMeshProUGUI playerCountText;

	// Token: 0x04000D7A RID: 3450
	public TextMeshProUGUI gamemodeText;

	// Token: 0x04000D7B RID: 3451
	[SerializeField]
	private Image background;

	// Token: 0x04000D7C RID: 3452
	[SerializeField]
	private Color bgColor;

	// Token: 0x04000D7D RID: 3453
	[SerializeField]
	private Color textColor;

	// Token: 0x04000D7E RID: 3454
	[SerializeField]
	private GameObject DlcStar;

	// Token: 0x04000D7F RID: 3455
	[SerializeField]
	private GameObject DlcFrame;

	// Token: 0x04000D80 RID: 3456
	public string tooltipText;
}
