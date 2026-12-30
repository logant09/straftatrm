using System;
using FishNet;
using FishNet.Broadcast;
using FishNet.Connection;
using FishNet.Transporting;
using TMPro;
using UnityEngine;

// Token: 0x020000D3 RID: 211
public class ChatBroadcast : MonoBehaviour
{
	// Token: 0x06000B37 RID: 2871 RVA: 0x0004FFB4 File Offset: 0x0004E1B4
	private void OnEnable()
	{
		InstanceFinder.ClientManager.RegisterBroadcast<ChatBroadcast.Message>(new Action<ChatBroadcast.Message>(this.OnMessageReceived));
		InstanceFinder.ServerManager.RegisterBroadcast<ChatBroadcast.Message>(new Action<NetworkConnection, ChatBroadcast.Message>(this.OnClientMessageReceived), true);
	}

	// Token: 0x06000B38 RID: 2872 RVA: 0x0004FFE3 File Offset: 0x0004E1E3
	private void OnDisable()
	{
		InstanceFinder.ClientManager.UnregisterBroadcast<ChatBroadcast.Message>(new Action<ChatBroadcast.Message>(this.OnMessageReceived));
		InstanceFinder.ServerManager.UnregisterBroadcast<ChatBroadcast.Message>(new Action<NetworkConnection, ChatBroadcast.Message>(this.OnClientMessageReceived));
	}

	// Token: 0x06000B39 RID: 2873 RVA: 0x00050011 File Offset: 0x0004E211
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Return))
		{
			this.SendMessage();
		}
	}

	// Token: 0x06000B3A RID: 2874 RVA: 0x00050024 File Offset: 0x0004E224
	private void SendMessage()
	{
		ChatBroadcast.Message message = new ChatBroadcast.Message
		{
			username = this.playerUsername.text,
			message = this.playerMessage.text
		};
		if (InstanceFinder.IsServer)
		{
			InstanceFinder.ServerManager.Broadcast<ChatBroadcast.Message>(message, true, Channel.Reliable);
		}
		if (InstanceFinder.IsClient)
		{
			InstanceFinder.ClientManager.Broadcast<ChatBroadcast.Message>(message, Channel.Reliable);
		}
	}

	// Token: 0x06000B3B RID: 2875 RVA: 0x00050086 File Offset: 0x0004E286
	private void OnMessageReceived(ChatBroadcast.Message msg)
	{
		UnityEngine.Object.Instantiate<GameObject>(this.msgElement, this.chatHolder).GetComponent<TextMeshProUGUI>().text = msg.username + " : " + msg.message;
	}

	// Token: 0x06000B3C RID: 2876 RVA: 0x000500B9 File Offset: 0x0004E2B9
	private void OnClientMessageReceived(NetworkConnection networkConnection, ChatBroadcast.Message msg)
	{
		InstanceFinder.ServerManager.Broadcast<ChatBroadcast.Message>(msg, true, Channel.Reliable);
	}

	// Token: 0x0400099B RID: 2459
	[SerializeField]
	private Transform chatHolder;

	// Token: 0x0400099C RID: 2460
	[SerializeField]
	private GameObject msgElement;

	// Token: 0x0400099D RID: 2461
	[SerializeField]
	private TMP_InputField playerUsername;

	// Token: 0x0400099E RID: 2462
	[SerializeField]
	private TMP_InputField playerMessage;

	// Token: 0x020000D4 RID: 212
	public struct Message : IBroadcast
	{
		// Token: 0x0400099F RID: 2463
		public string username;

		// Token: 0x040009A0 RID: 2464
		public string message;
	}
}
