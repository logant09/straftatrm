using System;
using FishNet.Managing.Client;
using FishNet.Transporting;
using Steamworks;
using UnityEngine;

// Token: 0x020000D9 RID: 217
[RequireComponent(typeof(ClientManager))]
public class ClientManagerLogger : MonoBehaviour
{
	// Token: 0x06000BBE RID: 3006 RVA: 0x00052AF4 File Offset: 0x00050CF4
	private void Awake()
	{
		this.ClientManager = base.GetComponent<ClientManager>();
		this.ClientManager.OnClientConnectionState += this.OnClientConnectionStateChanged;
		this.ClientManager.OnRemoteConnectionState += this.OnRemoteConnectionStateChanged;
		this.ClientManager.OnAuthenticated += this.OnAuthenticated;
	}

	// Token: 0x06000BBF RID: 3007 RVA: 0x00052B54 File Offset: 0x00050D54
	private void OnDestroy()
	{
		if (this.ClientManager == null)
		{
			return;
		}
		this.ClientManager.OnClientConnectionState -= this.OnClientConnectionStateChanged;
		this.ClientManager.OnRemoteConnectionState -= this.OnRemoteConnectionStateChanged;
		this.ClientManager.OnAuthenticated -= this.OnAuthenticated;
	}

	// Token: 0x06000BC0 RID: 3008 RVA: 0x00052BB8 File Offset: 0x00050DB8
	private void OnClientConnectionStateChanged(ClientConnectionStateArgs args)
	{
		switch (args.ConnectionState)
		{
		case LocalConnectionState.Stopped:
			Debug.LogWarning("[FishNet] Client stopped.");
			if (SteamLobby.Instance.CurrentLobbyID != 0UL)
			{
				SteamMatchmaking.LeaveLobby(new CSteamID(SteamLobby.Instance.CurrentLobbyID));
			}
			SteamLobby.Instance.CurrentLobbyID = 0UL;
			return;
		case LocalConnectionState.Starting:
			Debug.Log("[FishNet] Client is starting.");
			return;
		case LocalConnectionState.Started:
			Debug.Log("[FishNet] Client started.");
			return;
		case LocalConnectionState.Stopping:
			Debug.LogWarning("[FishNet] Client is stopping.");
			return;
		default:
			return;
		}
	}

	// Token: 0x06000BC1 RID: 3009 RVA: 0x00052C3C File Offset: 0x00050E3C
	private void OnRemoteConnectionStateChanged(RemoteConnectionStateArgs args)
	{
		Debug.Log(string.Format("[FishNet] Remote client {0} state changed: {1}.", args.ConnectionId, args.ConnectionState));
		if (args.ConnectionState == RemoteConnectionState.Stopped)
		{
			Debug.LogWarning(string.Format("[FishNet] Remote client {0} disconnected.", args.ConnectionId));
		}
	}

	// Token: 0x06000BC2 RID: 3010 RVA: 0x00052C90 File Offset: 0x00050E90
	private void OnAuthenticated()
	{
		Debug.Log("[FishNet] Client successfully authenticated.");
	}

	// Token: 0x040009C6 RID: 2502
	private ClientManager ClientManager;
}
