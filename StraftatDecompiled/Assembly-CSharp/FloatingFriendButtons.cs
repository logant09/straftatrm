using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000EB RID: 235
public class FloatingFriendButtons : MonoBehaviour
{
	// Token: 0x06000BFD RID: 3069 RVA: 0x00053AF6 File Offset: 0x00051CF6
	private void Start()
	{
		this.pauseManager = PauseManager.Instance;
	}

	// Token: 0x06000BFE RID: 3070 RVA: 0x00053B04 File Offset: 0x00051D04
	private void Update()
	{
		if (!this.pauseManager.inMainMenu && this.display.activeSelf)
		{
			this.display.SetActive(false);
		}
		if (this.display.activeSelf && (Vector3.Distance(base.transform.position, Input.mousePosition) > 200f || Input.mouseScrollDelta != Vector2.zero))
		{
			this.display.SetActive(false);
		}
	}

	// Token: 0x06000BFF RID: 3071 RVA: 0x00053B80 File Offset: 0x00051D80
	public void Spawn(TMP_InputField text)
	{
		base.transform.position = text.transform.position + Vector3.up * this.offsetY;
		this.display.SetActive(true);
		this.currentEntry = text.text;
		this.joinButton.interactable = SteamLobby.Instance.CanJoinFriend(this.currentEntry);
		this.inviteButton.interactable = SteamLobby.Instance.CanInviteFriend(this.currentEntry);
	}

	// Token: 0x06000C00 RID: 3072 RVA: 0x00053C06 File Offset: 0x00051E06
	public void OpenFriendChat()
	{
		this.display.SetActive(false);
		SteamLobby.Instance.OpenFriendChat(this.currentEntry);
	}

	// Token: 0x06000C01 RID: 3073 RVA: 0x00053C24 File Offset: 0x00051E24
	public void JoinFriendLobby()
	{
		this.display.SetActive(false);
		SteamLobby.Instance.JoinFriendLobby(this.currentEntry);
	}

	// Token: 0x06000C02 RID: 3074 RVA: 0x00053C42 File Offset: 0x00051E42
	public void InviteFriendToLobby()
	{
		this.display.SetActive(false);
		SteamLobby.Instance.InviteFriendToLobby(this.currentEntry);
	}

	// Token: 0x04000A10 RID: 2576
	[SerializeField]
	private float offsetY = 18f;

	// Token: 0x04000A11 RID: 2577
	[SerializeField]
	private Button joinButton;

	// Token: 0x04000A12 RID: 2578
	[SerializeField]
	private Button inviteButton;

	// Token: 0x04000A13 RID: 2579
	public string currentEntry;

	// Token: 0x04000A14 RID: 2580
	public GameObject display;

	// Token: 0x04000A15 RID: 2581
	private PauseManager pauseManager;
}
