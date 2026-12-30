using System;
using System.Collections.Generic;
using System.Linq;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000F3 RID: 243
public class LobbyController : MonoBehaviour
{
	// Token: 0x06000C64 RID: 3172 RVA: 0x00055DC5 File Offset: 0x00053FC5
	private void Awake()
	{
		if (LobbyController.Instance == null)
		{
			LobbyController.Instance = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			return;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000C65 RID: 3173 RVA: 0x00055DF1 File Offset: 0x00053FF1
	private void Start()
	{
		this.manager = SteamLobby.Instance;
	}

	// Token: 0x06000C66 RID: 3174 RVA: 0x00055DFE File Offset: 0x00053FFE
	public void ReadyPlayer()
	{
		this.LocalPlayerController.ChangeReady();
	}

	// Token: 0x06000C67 RID: 3175 RVA: 0x00055E0C File Offset: 0x0005400C
	public void UpdateButton()
	{
		string text = this.LocalPlayerController.Ready ? "Unready" : "Ready !";
		if (this.ReadyButtonText.text != text)
		{
			this.ReadyButtonText.text = text;
		}
	}

	// Token: 0x06000C68 RID: 3176 RVA: 0x00055E52 File Offset: 0x00054052
	private bool HasEnoughPlayers()
	{
		return SteamLobby.Instance.players.Count >= 2 || Application.isEditor;
	}

	// Token: 0x06000C69 RID: 3177 RVA: 0x00055E6D File Offset: 0x0005406D
	private void Update()
	{
		if (this.LocalPlayerController == null)
		{
			return;
		}
		this.UpdatePlayerList();
		this.UpdateButton();
	}

	// Token: 0x06000C6A RID: 3178 RVA: 0x00055E8C File Offset: 0x0005408C
	public void UpdateLobbyName()
	{
		this.CurrentLobbyID = this.manager.CurrentLobbyID;
		this.LobbyNameText.text = SteamMatchmaking.GetLobbyData(new CSteamID(this.CurrentLobbyID), "name");
		this.LobbyNameText.text = FilterSystem.FilterString(this.LobbyNameText.text, false, 500);
	}

	// Token: 0x06000C6B RID: 3179 RVA: 0x00055EEC File Offset: 0x000540EC
	public void UpdatePlayerList()
	{
		int num = 0;
		int[] array = new int[ClientInstance.playerInstances.Count];
		int num2 = 0;
		foreach (KeyValuePair<int, ClientInstance> keyValuePair in ClientInstance.playerInstances)
		{
			int i;
			ClientInstance clientInstance;
			keyValuePair.Deconstruct(out i, out clientInstance);
			int num3 = i;
			ClientInstance clientInstance2 = clientInstance;
			array[num2] = clientInstance2.PlayerId;
			num2++;
			PlayerListItems playerListItems;
			if (!this.PlayerIdToListItem.TryGetValue(num3, out playerListItems))
			{
				this.CreateNewObjects(num3, clientInstance2);
			}
			else
			{
				playerListItems.PlayerListItem.PlayerName = clientInstance2.PlayerName;
				playerListItems.PlayerListItemTab.PlayerName = clientInstance2.PlayerName;
				playerListItems.PlayerListItem.Ready = clientInstance2.Ready;
				playerListItems.PlayerListItemTab.Ready = clientInstance2.Ready;
				playerListItems.PlayerListItem.SetPlayerValues();
				playerListItems.PlayerListItemTab.SetPlayerValues();
			}
			if (clientInstance2.Ready)
			{
				num++;
			}
		}
		foreach (int num4 in this.PlayerIdToListItem.Keys.ToArray<int>())
		{
			if (!array.Contains(num4))
			{
				PlayerListItems playerListItems2 = this.PlayerIdToListItem[num4];
				this.PlayerIdToListItem.Remove(num4);
				UnityEngine.Object.Destroy(playerListItems2.PlayerListItem.gameObject);
				UnityEngine.Object.Destroy(playerListItems2.PlayerListItemTab.gameObject);
			}
		}
		bool flag = num == this.manager.players.Count && this.HasEnoughPlayers() && this.LocalPlayerController.IsServer;
		this.StartGameButton.interactable = flag;
		SteamLobby.Instance.AllReady = flag;
	}

	// Token: 0x06000C6C RID: 3180 RVA: 0x000560B8 File Offset: 0x000542B8
	private void CreateNewObjects(int playerId, ClientInstance clientInstance)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.PlayerListItemPrefab, this.PlayerListViewContent.transform, true);
		GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(this.PlayerListItemPrefab, this.tabScreen, true);
		if (playerId == 0)
		{
			gameObject.transform.position = this.hostPosition.position;
			gameObject2.transform.position = this.tabhostPosition.position;
		}
		else
		{
			int num = Mathf.Clamp(clientInstance.PlayerId - 1, 0, this.clientPosition.Length - 1);
			gameObject.transform.position = this.clientPosition[num].position;
			gameObject2.transform.position = this.tabclientPosition[num].position;
		}
		gameObject.transform.localScale = Vector3.one;
		gameObject2.transform.localScale = Vector3.one;
		PlayerListItem component = gameObject.GetComponent<PlayerListItem>();
		PlayerListItem component2 = gameObject2.GetComponent<PlayerListItem>();
		component.PlayerName = clientInstance.PlayerName;
		component2.PlayerName = clientInstance.PlayerName;
		component.ConnectionID = clientInstance.ConnectionID;
		component2.ConnectionID = clientInstance.ConnectionID;
		component.PlayerIdNumber = clientInstance.PlayerId;
		component2.PlayerIdNumber = clientInstance.PlayerId;
		component.PlayerSteamID = clientInstance.PlayerSteamID;
		component2.PlayerSteamID = clientInstance.PlayerSteamID;
		component.Ready = clientInstance.Ready;
		component2.Ready = clientInstance.Ready;
		component.SetPlayerValues();
		component2.SetPlayerValues();
		PlayerListItems value = new PlayerListItems
		{
			PlayerListItem = component,
			PlayerListItemTab = component2
		};
		this.Steamidtolistiem[clientInstance.PlayerSteamID] = value;
		this.PlayerIdToListItem[playerId] = value;
	}

	// Token: 0x04000A4A RID: 2634
	public static LobbyController Instance;

	// Token: 0x04000A4B RID: 2635
	public TextMeshProUGUI LobbyNameText;

	// Token: 0x04000A4C RID: 2636
	[SerializeField]
	private Transform hostPosition;

	// Token: 0x04000A4D RID: 2637
	public Transform[] clientPosition;

	// Token: 0x04000A4E RID: 2638
	[SerializeField]
	private Transform tabhostPosition;

	// Token: 0x04000A4F RID: 2639
	public Transform[] tabclientPosition;

	// Token: 0x04000A50 RID: 2640
	[Space]
	public AboubiPreviewLobby[] previews;

	// Token: 0x04000A51 RID: 2641
	[Space]
	public GameObject PlayerListViewContent;

	// Token: 0x04000A52 RID: 2642
	public GameObject PlayerListItemPrefab;

	// Token: 0x04000A53 RID: 2643
	public ulong CurrentLobbyID;

	// Token: 0x04000A54 RID: 2644
	private Dictionary<int, PlayerListItems> PlayerIdToListItem = new Dictionary<int, PlayerListItems>();

	// Token: 0x04000A55 RID: 2645
	public Dictionary<ulong, PlayerListItems> Steamidtolistiem = new Dictionary<ulong, PlayerListItems>();

	// Token: 0x04000A56 RID: 2646
	public ClientInstance LocalPlayerController;

	// Token: 0x04000A57 RID: 2647
	[SerializeField]
	private Button StartGameButton;

	// Token: 0x04000A58 RID: 2648
	[SerializeField]
	private TextMeshProUGUI ReadyButtonText;

	// Token: 0x04000A59 RID: 2649
	private SteamLobby manager;

	// Token: 0x04000A5A RID: 2650
	[Space]
	[SerializeField]
	private Transform tabScreen;
}
