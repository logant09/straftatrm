using System;
using TMPro;
using UnityEngine;

// Token: 0x02000021 RID: 33
public class LobbyIDHandler : MonoBehaviour
{
	// Token: 0x0600011D RID: 285 RVA: 0x00007150 File Offset: 0x00005350
	public void Awake()
	{
		this.lobbyIDText.text = this.text;
		this.UpdateText();
	}

	// Token: 0x0600011E RID: 286 RVA: 0x00007169 File Offset: 0x00005369
	public void ToggleLobbyIDText()
	{
		this.currentlyShowing = !this.currentlyShowing;
		this.UpdateText();
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00007180 File Offset: 0x00005380
	public void SetLobbyIDText(string lobbyID)
	{
		this.text = lobbyID;
		this.UpdateText();
	}

	// Token: 0x06000120 RID: 288 RVA: 0x0000718F File Offset: 0x0000538F
	private void UpdateText()
	{
		this.lobbyIDText.text = (this.currentlyShowing ? this.text : "Hidden");
	}

	// Token: 0x040000D4 RID: 212
	private string text = "Hidden";

	// Token: 0x040000D5 RID: 213
	private bool currentlyShowing;

	// Token: 0x040000D6 RID: 214
	public TMP_Text lobbyIDText;
}
