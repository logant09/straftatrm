using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Goodgulf.Graphics;
using HeathenEngineering.SteamworksIntegration;
using HeathenEngineering.SteamworksIntegration.UI;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace HeathenEngineering.DEMO
{
	// Token: 0x020001C5 RID: 453
	[RequireComponent(typeof(LobbyManager))]
	public class LobbyChatUILogic : MonoBehaviour
	{
		// Token: 0x060011C0 RID: 4544 RVA: 0x00071712 File Offset: 0x0006F912
		private void Awake()
		{
			if (LobbyChatUILogic.Instance != null)
			{
				UnityEngine.Object.Destroy(this);
			}
			LobbyChatUILogic.Instance = this;
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x0007172D File Offset: 0x0006F92D
		private void OnDestroy()
		{
			if (LobbyChatUILogic.Instance == this)
			{
				LobbyChatUILogic.Instance = null;
			}
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x00071744 File Offset: 0x0006F944
		public void ClearChat()
		{
			foreach (IChatMessage chatMessage in this.chatMessages)
			{
				if (chatMessage.GameObject != null)
				{
					UnityEngine.Object.Destroy(chatMessage.GameObject);
				}
			}
			this.chatMessages.Clear();
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x000717B4 File Offset: 0x0006F9B4
		private void Start()
		{
			this.lobbyManager = base.GetComponent<LobbyManager>();
			this.lobbyManager.evtChatMsgReceived.AddListener(new UnityAction<LobbyChatMsg>(this.HandleChatMessage));
			this.inputField.onSubmit.AddListener(delegate(string _)
			{
				this.OnSendChatMessage();
			});
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x00071805 File Offset: 0x0006FA05
		private void OnDisable()
		{
			this.lobbyManager.evtChatMsgReceived.RemoveListener(new UnityAction<LobbyChatMsg>(this.HandleChatMessage));
			this.inputField.onSubmit.RemoveListener(delegate(string _)
			{
				this.OnSendChatMessage();
			});
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x00071840 File Offset: 0x0006FA40
		private void HandleChatMessage(LobbyChatMsg message)
		{
			if (message.lobby != this.lobbyManager.Lobby)
			{
				return;
			}
			ulong steamId = message.sender.SteamId;
			ClientInstance clientInstance = null;
			foreach (ClientInstance clientInstance2 in ClientInstance.playerInstances.Values)
			{
				if (clientInstance2.PlayerSteamID == steamId)
				{
					if (clientInstance2.textMuted)
					{
						return;
					}
					clientInstance = clientInstance2;
					break;
				}
			}
			if (clientInstance == null)
			{
				return;
			}
			Debug.Log(string.Format("Received chat message from {0} ({1}): {2}", clientInstance.PlayerName, message.sender.SteamId, message.Message));
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>((message.sender == UserData.Me) ? this.myChatTemplate : this.theirChatTemplate, this.messageRoot);
			gameObject.transform.SetAsLastSibling();
			IChatMessage component = gameObject.GetComponent<IChatMessage>();
			component.Initialize(message);
			SetUserName componentInChildren = gameObject.GetComponentInChildren<SetUserName>();
			if (componentInChildren != null)
			{
				componentInChildren.SetTheText(clientInstance.PlayerName);
			}
			if (this.forceShowMessages)
			{
				MatchChatLine component2 = gameObject.GetComponent<MatchChatLine>();
				if (component2 != null)
				{
					component2.ForceShow();
				}
			}
			if (this.chatMessages.Count > 0)
			{
				List<IChatMessage> list = this.chatMessages;
				int index = list.Count - 1;
				IChatMessage chatMessage = list[index];
				if (chatMessage.GameObject.activeInHierarchy && chatMessage.User == component.User)
				{
					component.IsExpanded = false;
				}
			}
			this.chatMessages.Add(component);
			while (this.chatMessages.Count > this.maxMessages)
			{
				UnityEngine.Object.Destroy(this.chatMessages[0].GameObject);
				this.chatMessages.RemoveAt(0);
			}
			base.StartCoroutine(this.ForceScrollDown());
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x00071A34 File Offset: 0x0006FC34
		private void OnSendChatMessage()
		{
			string text = this.inputField.text.Trim();
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			float time = Time.time;
			if (this.isLockedOut)
			{
				if (time < this.lockoutEndTime)
				{
					this.FakeChatMessage(string.Format(this.spamWarningMessage, Mathf.CeilToInt(this.lockoutEndTime - time)));
					return;
				}
				this.isLockedOut = false;
				this.recentMessageTimes.Clear();
			}
			while (this.recentMessageTimes.Count > 0 && time - this.recentMessageTimes.Peek() > this.spamWindow)
			{
				this.recentMessageTimes.Dequeue();
			}
			this.recentMessageTimes.Enqueue(time);
			if (this.recentMessageTimes.Count >= this.spamThreshold)
			{
				this.isLockedOut = true;
				this.lockoutEndTime = time + this.lockoutDuration;
				this.FakeChatMessage(string.Format(this.spamWarningMessage, Mathf.CeilToInt(this.lockoutEndTime - time)));
				return;
			}
			if (this.inQuickMatch && this.QuickMatchScript != null)
			{
				this.lobbyManager.Lobby = this.QuickMatchScript.Lobby;
			}
			this.lobbyManager.Lobby.SendChatMessage(FilterSystem.FilterString(text, true, 500));
			this.inputField.text = string.Empty;
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x00071B8C File Offset: 0x0006FD8C
		public void FakeChatMessage(string msg)
		{
			this.HandleChatMessage(new LobbyChatMsg
			{
				sender = UserData.Me,
				type = EChatEntryType.k_EChatEntryTypeChatMsg,
				lobby = this.lobbyManager.Lobby,
				data = Encoding.UTF8.GetBytes(msg)
			});
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x00071BE0 File Offset: 0x0006FDE0
		public void SendChatMessage(string msg)
		{
			this.lobbyManager.Lobby.SendChatMessage(FilterSystem.FilterString(msg, true, 500));
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x00071BFF File Offset: 0x0006FDFF
		private IEnumerator SelectInputField()
		{
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			this.inputField.Select();
			yield break;
		}

		// Token: 0x060011CA RID: 4554 RVA: 0x00071C0E File Offset: 0x0006FE0E
		private IEnumerator ForceScrollDown()
		{
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			this.scrollView.verticalNormalizedPosition = 0f;
			yield break;
		}

		// Token: 0x060011CB RID: 4555 RVA: 0x00071C20 File Offset: 0x0006FE20
		public void EnableForceShowMessages()
		{
			this.forceShowMessages = true;
			foreach (IChatMessage chatMessage in this.chatMessages)
			{
				MatchChatLine component = chatMessage.GameObject.GetComponent<MatchChatLine>();
				if (component != null)
				{
					component.ForceShow();
				}
			}
		}

		// Token: 0x060011CC RID: 4556 RVA: 0x00071C8C File Offset: 0x0006FE8C
		public void DisableForceShowMessages()
		{
			this.forceShowMessages = false;
			foreach (IChatMessage chatMessage in this.chatMessages)
			{
				MatchChatLine component = chatMessage.GameObject.GetComponent<MatchChatLine>();
				if (component != null)
				{
					component.DisableForceShow();
				}
			}
		}

		// Token: 0x04001033 RID: 4147
		public static LobbyChatUILogic Instance;

		// Token: 0x04001034 RID: 4148
		[SerializeField]
		private int maxMessages = 25;

		// Token: 0x04001035 RID: 4149
		[SerializeField]
		private GameObject chatPanel;

		// Token: 0x04001036 RID: 4150
		[SerializeField]
		private TMP_InputField inputField;

		// Token: 0x04001037 RID: 4151
		[SerializeField]
		private ScrollRect scrollView;

		// Token: 0x04001038 RID: 4152
		[SerializeField]
		private Transform messageRoot;

		// Token: 0x04001039 RID: 4153
		[SerializeField]
		private GameObject myChatTemplate;

		// Token: 0x0400103A RID: 4154
		[SerializeField]
		private GameObject theirChatTemplate;

		// Token: 0x0400103B RID: 4155
		private LobbyManager lobbyManager;

		// Token: 0x0400103C RID: 4156
		private readonly List<IChatMessage> chatMessages = new List<IChatMessage>();

		// Token: 0x0400103D RID: 4157
		private bool forceShowMessages;

		// Token: 0x0400103E RID: 4158
		private Queue<float> recentMessageTimes = new Queue<float>();

		// Token: 0x0400103F RID: 4159
		private int spamThreshold = 10;

		// Token: 0x04001040 RID: 4160
		private float spamWindow = 5f;

		// Token: 0x04001041 RID: 4161
		private bool isLockedOut;

		// Token: 0x04001042 RID: 4162
		private float lockoutEndTime;

		// Token: 0x04001043 RID: 4163
		private float lockoutDuration = 15f;

		// Token: 0x04001044 RID: 4164
		private string spamWarningMessage = "<color=#A00>[WARNING]</color> <color=grey>Stop spamming. Wait {0} seconds before trying again.</color>";

		// Token: 0x04001045 RID: 4165
		public bool inQuickMatch;

		// Token: 0x04001046 RID: 4166
		public QuickMatchLobbyControl QuickMatchScript;
	}
}
