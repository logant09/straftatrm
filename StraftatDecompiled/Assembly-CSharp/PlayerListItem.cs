using System;
using System.Collections.Generic;
using FishNet;
using FishNet.Connection;
using HeathenEngineering.SteamworksIntegration;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200010A RID: 266
public class PlayerListItem : MonoBehaviour
{
	// Token: 0x06000D2D RID: 3373 RVA: 0x00059B70 File Offset: 0x00057D70
	public void ChangeReadyStatus()
	{
		if (this.Ready)
		{
			this.PlayerReadyText.text = "ready";
			this.PlayerReadyText.color = this.readyColor;
			return;
		}
		this.PlayerReadyText.text = "not ready";
		this.PlayerReadyText.color = this.notreadyColor;
	}

	// Token: 0x06000D2E RID: 3374 RVA: 0x00059BC8 File Offset: 0x00057DC8
	private void Start()
	{
		this.pauseManager = PauseManager.Instance;
		this.lobbyController = LobbyController.Instance;
		this.thisUser = UserData.Get(this.PlayerSteamID);
		this.localSteamId = (ulong)SteamUser.GetSteamID();
		this.lobbyID = SteamLobby.Instance.CurrentLobbyID;
		if (!InstanceFinder.NetworkManager.IsServer)
		{
			this.kickbutton.SetActive(false);
			this.banbutton.SetActive(false);
		}
		if (InstanceFinder.NetworkManager.IsServer && this.localSteamId == this.PlayerSteamID)
		{
			this.kickbutton.SetActive(false);
			this.banbutton.SetActive(false);
		}
		if (InstanceFinder.NetworkManager.IsServer && this.localSteamId != this.PlayerSteamID && SceneMotor.Instance != null)
		{
			SceneMotor.Instance.CmdChangeRoundAmount();
		}
		if (this.localSteamId != this.PlayerSteamID)
		{
			this.teamIdDropdown.interactable = false;
		}
		if (this.localSteamId == this.PlayerSteamID)
		{
			this.mutebutton.SetActive(false);
			this.textmutebutton.SetActive(false);
		}
		this.DevloperIndicator.SetActive(false);
		this.DevloperText.text = PlayerListItem.DevloperIds.GetValueOrDefault(this.PlayerSteamID, "not a dev");
		this.ImageLoaded = Callback<AvatarImageLoaded_t>.Create(new Callback<AvatarImageLoaded_t>.DispatchDelegate(this.OnImageLoaded));
		EFriendRelationship friendRelationship = SteamFriends.GetFriendRelationship(this.thisUser);
		Debug.Log(string.Format("PlayerListItem: Friend relationship: {0}", friendRelationship));
		if (friendRelationship == EFriendRelationship.k_EFriendRelationshipFriend || this.localSteamId == this.PlayerSteamID)
		{
			this.addButton.SetActive(false);
		}
		this.teamIdDropdown.value = ScoreManager.Instance.GetTeamId(this.PlayerIdNumber);
		this.teamIdDropdown.gameObject.name = string.Format("TeamIdDropdownPlayer{0}", this.PlayerIdNumber);
		this.gameManager = GameManager.Instance;
		this.TrySetDev();
	}

	// Token: 0x06000D2F RID: 3375 RVA: 0x00059DBC File Offset: 0x00057FBC
	private void TrySetDev()
	{
		if (!PlayerListItem.DevloperIds.ContainsKey(this.PlayerSteamID))
		{
			return;
		}
		this.SetDev(SteamMatchmaking.GetLobbyMemberData((CSteamID)LobbyController.Instance.CurrentLobbyID, (CSteamID)this.PlayerSteamID, "ShowDev") == "true");
	}

	// Token: 0x06000D30 RID: 3376 RVA: 0x00059E10 File Offset: 0x00058010
	public void SetDev(bool active)
	{
		this.DevloperIndicator.SetActive(active);
	}

	// Token: 0x06000D31 RID: 3377 RVA: 0x00059E20 File Offset: 0x00058020
	private void Update()
	{
		this.cosmeticbutton.transform.localScale = (this.pauseManager.inMainMenu ? Vector3.one : Vector3.zero);
		bool flag = base.transform.parent.gameObject.name == "-- TAB SCREEN --";
		if (this.PlayerIdNumber > 0)
		{
			if (flag)
			{
				base.transform.position = this.lobbyController.tabclientPosition[this.PlayerIdNumber - 1].position;
			}
			else
			{
				base.transform.position = this.lobbyController.clientPosition[this.PlayerIdNumber - 1].position;
			}
		}
		if (this.gameManager)
		{
			this.teamIdDropdown.gameObject.SetActive(this.gameManager.SyncAccessor_playingTeams);
			if (InstanceFinder.NetworkManager.IsServer)
			{
				this.teamIdDropdown.interactable = !flag;
				return;
			}
			if (this.localSteamId == this.PlayerSteamID)
			{
				this.teamIdDropdown.interactable = !flag;
			}
		}
	}

	// Token: 0x06000D32 RID: 3378 RVA: 0x00059F30 File Offset: 0x00058130
	private void GetPlayerIcon()
	{
		int largeFriendAvatar = SteamFriends.GetLargeFriendAvatar((CSteamID)this.PlayerSteamID);
		if (largeFriendAvatar == -1)
		{
			return;
		}
		this.PlayerIcon.texture = this.GetSteamImageAsTexture(largeFriendAvatar);
	}

	// Token: 0x06000D33 RID: 3379 RVA: 0x00059F65 File Offset: 0x00058165
	public void CAcacas()
	{
		MenuController.Instance.ActivateMenu(MenuController.Instance.hatsMenu);
	}

	// Token: 0x06000D34 RID: 3380 RVA: 0x00059F7B File Offset: 0x0005817B
	public void SetPlayerValues()
	{
		this.PlayerNameText.text = this.PlayerName;
		this.ChangeReadyStatus();
		if (!this.AvatarReceived)
		{
			this.GetPlayerIcon();
		}
	}

	// Token: 0x06000D35 RID: 3381 RVA: 0x00059FA2 File Offset: 0x000581A2
	private void OnImageLoaded(AvatarImageLoaded_t callback)
	{
		if (callback.m_steamID.m_SteamID == this.PlayerSteamID)
		{
			this.PlayerIcon.texture = this.GetSteamImageAsTexture(callback.m_iImage);
			return;
		}
	}

	// Token: 0x06000D36 RID: 3382 RVA: 0x00059FD0 File Offset: 0x000581D0
	public void KickPlayer()
	{
		if (!GameManager.Instance)
		{
			return;
		}
		NetworkConnection networkConnection = null;
		for (int i = 0; i < SteamLobby.Instance.players.Count; i++)
		{
			if (SteamLobby.Instance.players[i].transform.GetComponent<ClientInstance>().ConnectionID == this.ConnectionID)
			{
				networkConnection = SteamLobby.Instance.players[i].Owner;
				break;
			}
		}
		if (networkConnection != null)
		{
			PauseManager.Instance.WriteLog(string.Format("{{PLAYER_NAME}}:{{{0}}} was kicked by the host", this.PlayerIdNumber));
			GameManager.Instance.CmdKickPlayer(networkConnection, "You got kicked");
			SteamLobby.Instance.RecordHostKick();
			return;
		}
		PauseManager.Instance.WriteOfflineLog("Kick Failed");
	}

	// Token: 0x06000D37 RID: 3383 RVA: 0x0005A098 File Offset: 0x00058298
	public void LobbyBan()
	{
		if (!GameManager.Instance)
		{
			return;
		}
		NetworkConnection networkConnection = null;
		for (int i = 0; i < SteamLobby.Instance.players.Count; i++)
		{
			if (SteamLobby.Instance.players[i].transform.GetComponent<ClientInstance>().ConnectionID == this.ConnectionID)
			{
				networkConnection = SteamLobby.Instance.players[i].Owner;
				break;
			}
		}
		if (networkConnection != null)
		{
			SteamLobby.Instance.AddLobbyBan(this.PlayerSteamID);
			PauseManager.Instance.WriteLog(string.Format("{{PLAYER_NAME}}:{{{0}}} was banned by the host", this.PlayerIdNumber));
			GameManager.Instance.CmdKickPlayer(networkConnection, "You've been banned from that lobby");
			return;
		}
		PauseManager.Instance.WriteOfflineLog("Lobby Ban Failed");
	}

	// Token: 0x06000D38 RID: 3384 RVA: 0x0005A168 File Offset: 0x00058368
	private Texture2D GetSteamImageAsTexture(int iImage)
	{
		Texture2D texture2D = null;
		uint num;
		uint num2;
		if (SteamUtils.GetImageSize(iImage, out num, out num2))
		{
			byte[] array = new byte[num * num2 * 4U];
			if (SteamUtils.GetImageRGBA(iImage, array, (int)(num * num2 * 4U)))
			{
				texture2D = new Texture2D((int)num, (int)num2, TextureFormat.RGBA32, false, true);
				texture2D.LoadRawTextureData(array);
				texture2D.Apply();
			}
		}
		this.AvatarReceived = true;
		return texture2D;
	}

	// Token: 0x06000D39 RID: 3385 RVA: 0x0005A1BC File Offset: 0x000583BC
	public void SwitchMute()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("ClientInstance"))
		{
			if (gameObject.GetComponent<ClientInstance>().PlayerSteamID == this.PlayerSteamID)
			{
				gameObject.GetComponent<AudioSource>().mute = !gameObject.GetComponent<AudioSource>().mute;
			}
		}
		this.muteImg.sprite = ((this.muteImg.sprite == this.mute) ? this.notmute : this.mute);
	}

	// Token: 0x06000D3A RID: 3386 RVA: 0x0005A244 File Offset: 0x00058444
	public void SwitchTextMute()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("ClientInstance");
		for (int i = 0; i < array.Length; i++)
		{
			ClientInstance component = array[i].GetComponent<ClientInstance>();
			if (component.PlayerSteamID == this.PlayerSteamID)
			{
				component.textMuted = !component.textMuted;
			}
		}
		this.textMuteImg.sprite = ((this.textMuteImg.sprite == this.textMute) ? this.textNotmute : this.textMute);
	}

	// Token: 0x06000D3B RID: 3387 RVA: 0x0005A2C1 File Offset: 0x000584C1
	private void OnEnable()
	{
		if (this.lobbyID == 0UL)
		{
			this.lobbyID = SteamLobby.Instance.CurrentLobbyID;
		}
		if (this.lobbyID != SteamLobby.Instance.CurrentLobbyID)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06000D3C RID: 3388 RVA: 0x0005A2F8 File Offset: 0x000584F8
	public void OnDropdownTeamIdEnabled()
	{
		if (ScoreManager.Instance != null && this.teamIdDropdown.value != ScoreManager.Instance.GetTeamId(this.PlayerIdNumber))
		{
			this.teamIdDropdown.value = ScoreManager.Instance.GetTeamId(this.PlayerIdNumber);
		}
	}

	// Token: 0x06000D3D RID: 3389 RVA: 0x0005A34A File Offset: 0x0005854A
	public void AddFriend()
	{
		SteamLobby.Instance.AddSteamFriend(this.thisUser);
	}

	// Token: 0x06000D3E RID: 3390 RVA: 0x0005A35C File Offset: 0x0005855C
	public void SetSelfTeamId(TMP_Dropdown dropdown)
	{
		if (ScoreManager.Instance == null)
		{
			return;
		}
		if (base.transform.parent.gameObject.name == "-- TAB SCREEN --")
		{
			return;
		}
		if (this.teamIdDropdown.value == ScoreManager.Instance.GetTeamId(this.PlayerIdNumber))
		{
			return;
		}
		if (LobbyController.Instance.LocalPlayerController.PlayerId != this.PlayerIdNumber && !InstanceFinder.NetworkManager.IsServer)
		{
			return;
		}
		ScoreManager.Instance.SetTeamIdServer(this.PlayerIdNumber, dropdown.value, null);
	}

	// Token: 0x06000D3F RID: 3391 RVA: 0x0005A3F2 File Offset: 0x000585F2
	public void OpenProfileInSteam()
	{
		SteamFriends.ActivateGameOverlayToUser("steamid", (CSteamID)this.PlayerSteamID);
	}

	// Token: 0x04000B2E RID: 2862
	public static readonly Dictionary<ulong, string> DevloperIds = new Dictionary<ulong, string>
	{
		{
			76561198299321868UL,
			"Developer"
		},
		{
			76561199176512752UL,
			"Developer"
		},
		{
			76561198044115100UL,
			"Developer"
		},
		{
			76561198025619453UL,
			"Mapper"
		},
		{
			76561198152302843UL,
			"Mapper"
		},
		{
			76561198099269397UL,
			"Mapper"
		},
		{
			76561198154188879UL,
			"Mapper"
		},
		{
			76561198275946398UL,
			"Cosmetic Creator"
		}
	};

	// Token: 0x04000B2F RID: 2863
	public string PlayerName;

	// Token: 0x04000B30 RID: 2864
	public int ConnectionID;

	// Token: 0x04000B31 RID: 2865
	public int PlayerIdNumber;

	// Token: 0x04000B32 RID: 2866
	public ulong PlayerSteamID;

	// Token: 0x04000B33 RID: 2867
	public bool AvatarReceived;

	// Token: 0x04000B34 RID: 2868
	private ulong lobbyID;

	// Token: 0x04000B35 RID: 2869
	public TextMeshProUGUI PlayerNameText;

	// Token: 0x04000B36 RID: 2870
	public GameObject DevloperIndicator;

	// Token: 0x04000B37 RID: 2871
	public TMP_Text DevloperText;

	// Token: 0x04000B38 RID: 2872
	public RawImage PlayerIcon;

	// Token: 0x04000B39 RID: 2873
	public TextMeshProUGUI PlayerReadyText;

	// Token: 0x04000B3A RID: 2874
	public bool Ready;

	// Token: 0x04000B3B RID: 2875
	protected Callback<AvatarImageLoaded_t> ImageLoaded;

	// Token: 0x04000B3C RID: 2876
	[SerializeField]
	private GameObject kickbutton;

	// Token: 0x04000B3D RID: 2877
	[SerializeField]
	private GameObject banbutton;

	// Token: 0x04000B3E RID: 2878
	[SerializeField]
	private GameObject cosmeticbutton;

	// Token: 0x04000B3F RID: 2879
	[SerializeField]
	private GameObject mutebutton;

	// Token: 0x04000B40 RID: 2880
	[SerializeField]
	private GameObject textmutebutton;

	// Token: 0x04000B41 RID: 2881
	[SerializeField]
	private GameObject addButton;

	// Token: 0x04000B42 RID: 2882
	[SerializeField]
	private TMP_Dropdown teamIdDropdown;

	// Token: 0x04000B43 RID: 2883
	[Space]
	[SerializeField]
	private Color readyColor;

	// Token: 0x04000B44 RID: 2884
	[SerializeField]
	private Color notreadyColor;

	// Token: 0x04000B45 RID: 2885
	private PauseManager pauseManager;

	// Token: 0x04000B46 RID: 2886
	private LobbyController lobbyController;

	// Token: 0x04000B47 RID: 2887
	private GameManager gameManager;

	// Token: 0x04000B48 RID: 2888
	private UserData thisUser;

	// Token: 0x04000B49 RID: 2889
	private ulong localSteamId;

	// Token: 0x04000B4A RID: 2890
	[Space]
	[SerializeField]
	private Image muteImg;

	// Token: 0x04000B4B RID: 2891
	[SerializeField]
	private Sprite mute;

	// Token: 0x04000B4C RID: 2892
	[SerializeField]
	private Sprite notmute;

	// Token: 0x04000B4D RID: 2893
	[Space]
	[SerializeField]
	private Image textMuteImg;

	// Token: 0x04000B4E RID: 2894
	[SerializeField]
	private Sprite textMute;

	// Token: 0x04000B4F RID: 2895
	[SerializeField]
	private Sprite textNotmute;
}
