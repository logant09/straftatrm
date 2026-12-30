using System;
using FishNet;
using HeathenEngineering.SteamworksIntegration;
using TMPro;
using UnityEngine;

// Token: 0x020000F4 RID: 244
public class LobbyInviteInstance : MonoBehaviour
{
	// Token: 0x06000C6E RID: 3182 RVA: 0x00056273 File Offset: 0x00054473
	private void Start()
	{
		this.text.text = this.lobbyName;
	}

	// Token: 0x06000C6F RID: 3183 RVA: 0x00056288 File Offset: 0x00054488
	public void Join()
	{
		if (InstanceFinder.NetworkManager.ServerManager.Started)
		{
			SteamLobby.Instance.LeaveLobby();
		}
		SteamLobby.Instance.DestroyInviteCards();
		if (this.lobbyID == 0UL)
		{
			return;
		}
		GameObject.Find("LobbyController").GetComponent<LobbyManager>().Join(this.lobbyID);
	}

	// Token: 0x06000C70 RID: 3184 RVA: 0x00002E6B File Offset: 0x0000106B
	public void Refuse()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x04000A5B RID: 2651
	public string lobbyName;

	// Token: 0x04000A5C RID: 2652
	public ulong lobbyID;

	// Token: 0x04000A5D RID: 2653
	[SerializeField]
	private TextMeshProUGUI text;
}
