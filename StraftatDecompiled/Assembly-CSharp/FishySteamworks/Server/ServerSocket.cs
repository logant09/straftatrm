using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FishNet.Transporting;
using FishySteamworks.Client;
using Steamworks;

namespace FishySteamworks.Server
{
	// Token: 0x020001E7 RID: 487
	public class ServerSocket : CommonSocket
	{
		// Token: 0x060012C0 RID: 4800 RVA: 0x00075B79 File Offset: 0x00073D79
		internal RemoteConnectionState GetConnectionState(int connectionId)
		{
			if (this._steamConnections.Second.ContainsKey(connectionId))
			{
				return RemoteConnectionState.Started;
			}
			return RemoteConnectionState.Stopped;
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x00075B91 File Offset: 0x00073D91
		internal void ResetInvalidSocket()
		{
			if (this._socket == HSteamListenSocket.Invalid)
			{
				base.SetLocalConnectionState(LocalConnectionState.Stopped, true);
			}
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x00075BB0 File Offset: 0x00073DB0
		internal bool StartConnection(string address, ushort port, int maximumClients, bool peerToPeer)
		{
			try
			{
				if (this._onRemoteConnectionStateCallback == null)
				{
					this._onRemoteConnectionStateCallback = Callback<SteamNetConnectionStatusChangedCallback_t>.Create(new Callback<SteamNetConnectionStatusChangedCallback_t>.DispatchDelegate(this.OnRemoteConnectionState));
				}
				this.PeerToPeer = peerToPeer;
				byte[] array = (!peerToPeer) ? base.GetIPBytes(address) : null;
				this.PeerToPeer = peerToPeer;
				this.SetMaximumClients(maximumClients);
				this._nextConnectionId = 0;
				this._cachedConnectionIds.Clear();
				this._pendingAcceptedConnections.Clear();
				this._iteratingConnections = false;
				base.SetLocalConnectionState(LocalConnectionState.Starting, true);
				SteamNetworkingConfigValue_t[] array2;
				if (this.PeerToPeer && SteamLobby.DirectConnectionsOnly)
				{
					int @int = 6;
					array2 = new SteamNetworkingConfigValue_t[]
					{
						new SteamNetworkingConfigValue_t
						{
							m_eValue = ESteamNetworkingConfigValue.k_ESteamNetworkingConfig_P2P_Transport_ICE_Enable,
							m_eDataType = ESteamNetworkingConfigDataType.k_ESteamNetworkingConfig_Int32,
							m_val = new SteamNetworkingConfigValue_t.OptionValue
							{
								m_int32 = @int
							}
						},
						new SteamNetworkingConfigValue_t
						{
							m_eValue = ESteamNetworkingConfigValue.k_ESteamNetworkingConfig_P2P_Transport_SDR_Penalty,
							m_eDataType = ESteamNetworkingConfigDataType.k_ESteamNetworkingConfig_Int32,
							m_val = new SteamNetworkingConfigValue_t.OptionValue
							{
								m_int32 = int.MaxValue
							}
						}
					};
				}
				else
				{
					array2 = new SteamNetworkingConfigValue_t[0];
				}
				if (this.PeerToPeer)
				{
					this._socket = SteamNetworkingSockets.CreateListenSocketP2P(0, array2.Length, array2);
				}
				else
				{
					SteamNetworkingIPAddr steamNetworkingIPAddr = default(SteamNetworkingIPAddr);
					steamNetworkingIPAddr.Clear();
					if (array != null)
					{
						steamNetworkingIPAddr.SetIPv6(array, port);
					}
					this._socket = SteamNetworkingSockets.CreateListenSocketIP(ref steamNetworkingIPAddr, 0, array2);
				}
			}
			catch
			{
				base.SetLocalConnectionState(LocalConnectionState.Stopped, true);
				return false;
			}
			if (this._socket == HSteamListenSocket.Invalid)
			{
				base.SetLocalConnectionState(LocalConnectionState.Stopped, true);
				return false;
			}
			base.SetLocalConnectionState(LocalConnectionState.Started, true);
			return true;
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x00075D68 File Offset: 0x00073F68
		internal bool StopConnection()
		{
			if (this._socket != HSteamListenSocket.Invalid)
			{
				SteamNetworkingSockets.CloseListenSocket(this._socket);
				if (this._onRemoteConnectionStateCallback != null)
				{
					this._onRemoteConnectionStateCallback.Dispose();
					this._onRemoteConnectionStateCallback = null;
				}
				this._socket = HSteamListenSocket.Invalid;
			}
			this._pendingConnectionChanges.Clear();
			this._pendingAcceptedConnections.Clear();
			if (base.GetLocalConnectionState() == LocalConnectionState.Stopped)
			{
				return false;
			}
			base.SetLocalConnectionState(LocalConnectionState.Stopping, true);
			base.SetLocalConnectionState(LocalConnectionState.Stopped, true);
			return true;
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x00075DEC File Offset: 0x00073FEC
		internal bool StopConnection(int connectionId)
		{
			if (connectionId == 32767)
			{
				if (this._clientHost != null)
				{
					this._clientHost.StopConnection();
					return true;
				}
				return false;
			}
			else
			{
				HSteamNetConnection socket;
				if (this._steamConnections.Second.TryGetValue(connectionId, out socket))
				{
					return this.StopConnection(connectionId, socket);
				}
				this.Transport.NetworkManager.LogError(string.Format("Steam connection not found for connectionId {0}.", connectionId));
				return false;
			}
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x00075E58 File Offset: 0x00074058
		private bool StopConnection(int connectionId, HSteamNetConnection socket)
		{
			SteamNetworkingSockets.CloseConnection(socket, 0, string.Empty, false);
			if (!this._iteratingConnections)
			{
				this.RemoveConnection(connectionId);
			}
			else
			{
				this._pendingConnectionChanges.Add(new ServerSocket.ConnectionChange(connectionId));
			}
			return true;
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x00075E8B File Offset: 0x0007408B
		private bool IsOpen()
		{
			return PauseManager.Instance.inMainMenu || SteamLobby.Instance._allowMidMatchJoining;
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x00075EA8 File Offset: 0x000740A8
		private bool ShouldStopConnectionDueToFriendsOnlyLobbyAndPlayerNotBeingAFriend(ulong steamID)
		{
			if (SteamLobby.Instance.lobbyType != ELobbyType.k_ELobbyTypeFriendsOnly)
			{
				return false;
			}
			CSteamID steamIDFriend = new CSteamID(steamID);
			return !steamIDFriend.IsValid() || !SteamFriends.HasFriend(steamIDFriend, EFriendFlags.k_EFriendFlagImmediate);
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x00075EE1 File Offset: 0x000740E1
		private bool IsBanned(ulong steamID)
		{
			return SteamLobby.bannedPlayers.Contains(steamID);
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x00075EF0 File Offset: 0x000740F0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void OnRemoteConnectionState(SteamNetConnectionStatusChangedCallback_t args)
		{
			ulong steamID = args.m_info.m_identityRemote.GetSteamID64();
			if (args.m_info.m_eState == ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_Connecting)
			{
				if (!this.IsOpen())
				{
					this.Transport.NetworkManager.Log(string.Format("Incoming connection {0} was rejected because the lobby is closed.", steamID));
					SteamNetworkingSockets.CloseConnection(args.m_hConn, 0, "Lobby is closed", false);
					return;
				}
				if (this.ShouldStopConnectionDueToFriendsOnlyLobbyAndPlayerNotBeingAFriend(steamID))
				{
					this.Transport.NetworkManager.Log(string.Format("Incoming connection {0} was rejected because the lobby is friends-only and they are not a friend.", steamID));
					SteamNetworkingSockets.CloseConnection(args.m_hConn, 0, "Friends-only lobby", false);
					return;
				}
				if (this.IsBanned(steamID))
				{
					this.Transport.NetworkManager.Log(string.Format("Incoming connection {0} is banned.", steamID));
					SteamNetworkingSockets.CloseConnection(args.m_hConn, 0, "You are banned from this lobby", false);
					return;
				}
				if (SteamLobby.Instance.GetLobbyIndexFromSteamId(steamID) == 2147483647)
				{
					this.Transport.NetworkManager.Log(string.Format("Incoming connection {0} was rejected because they are not in the Steam lobby.", steamID));
					SteamNetworkingSockets.CloseConnection(args.m_hConn, 0, "Not in Steam lobby", false);
					return;
				}
				if (this._steamConnections.Count + this._pendingAcceptedConnections.Count >= this.GetMaximumClients())
				{
					this.Transport.NetworkManager.Log(string.Format("Incoming connection {0} was rejected because would exceed the maximum connection count.", steamID));
					SteamNetworkingSockets.CloseConnection(args.m_hConn, 0, "The Lobby is at Max Connection Count", false);
					return;
				}
				EResult eresult = SteamNetworkingSockets.AcceptConnection(args.m_hConn);
				if (eresult == EResult.k_EResultOK)
				{
					this._pendingAcceptedConnections.Add(args.m_hConn);
					this.Transport.NetworkManager.Log(string.Format("Accepting connection {0}", steamID));
				}
				else
				{
					this.Transport.NetworkManager.Log(string.Format("Connection {0} could not be accepted: {1}", steamID, eresult.ToString()));
				}
			}
			else if (args.m_info.m_eState == ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_Connected)
			{
				this._pendingAcceptedConnections.Remove(args.m_hConn);
				if (this.PeerToPeer && SteamLobby.DirectConnectionsOnly && (args.m_info.m_nFlags & 16) != 0)
				{
					this.Transport.NetworkManager.Log(string.Format("Incoming connection {0} was rejected because it is relayed and DirectConnectionsOnly is enabled.", steamID));
					SteamNetworkingSockets.CloseConnection(args.m_hConn, 0, "Direct connections only", false);
					return;
				}
				int num;
				if (this._cachedConnectionIds.Count <= 0)
				{
					int nextConnectionId = this._nextConnectionId;
					this._nextConnectionId = nextConnectionId + 1;
					num = nextConnectionId;
				}
				else
				{
					num = this._cachedConnectionIds.Dequeue();
				}
				int num2 = num;
				if (!this._iteratingConnections)
				{
					this.AddConnection(num2, args.m_hConn, args.m_info.m_identityRemote.GetSteamID());
				}
				else
				{
					this._pendingConnectionChanges.Add(new ServerSocket.ConnectionChange(num2, args.m_hConn, args.m_info.m_identityRemote.GetSteamID()));
				}
			}
			else if (args.m_info.m_eState == ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_ClosedByPeer || args.m_info.m_eState == ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_ProblemDetectedLocally)
			{
				this._pendingAcceptedConnections.Remove(args.m_hConn);
				int connectionId;
				if (this._steamConnections.TryGetValue(args.m_hConn, out connectionId))
				{
					this.StopConnection(connectionId, args.m_hConn);
				}
			}
			this.Transport.NetworkManager.Log(string.Format("Connection {0} state changed: {1}", steamID, args.m_info.m_eState.ToString()));
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x00076268 File Offset: 0x00074468
		private void AddConnection(int connectionId, HSteamNetConnection steamConnection, CSteamID steamId)
		{
			this._steamConnections.Add(steamConnection, connectionId);
			this._steamIds.Add(steamId, connectionId);
			this.Transport.NetworkManager.Log(string.Format("Client with SteamID {0} connected. Assigning connection id {1}", steamId.m_SteamID, connectionId));
			this.Transport.HandleRemoteConnectionState(new RemoteConnectionStateArgs(RemoteConnectionState.Started, connectionId, this.Transport.Index));
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x000762D8 File Offset: 0x000744D8
		private void RemoveConnection(int connectionId)
		{
			this._steamConnections.Remove(connectionId);
			this._steamIds.Remove(connectionId);
			this.Transport.NetworkManager.Log(string.Format("Client with ConnectionID {0} disconnected.", connectionId));
			this.Transport.HandleRemoteConnectionState(new RemoteConnectionStateArgs(RemoteConnectionState.Stopped, connectionId, this.Transport.Index));
			this._cachedConnectionIds.Enqueue(connectionId);
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x00076348 File Offset: 0x00074548
		internal void IterateOutgoing()
		{
			if (base.GetLocalConnectionState() != LocalConnectionState.Started)
			{
				return;
			}
			this._iteratingConnections = true;
			foreach (HSteamNetConnection hConn in this._steamConnections.FirstTypes)
			{
				SteamNetworkingSockets.FlushMessagesOnConnection(hConn);
			}
			this._iteratingConnections = false;
			this.ProcessPendingConnectionChanges();
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x000763B8 File Offset: 0x000745B8
		internal void IterateIncoming()
		{
			if (base.GetLocalConnectionState() == LocalConnectionState.Stopped || base.GetLocalConnectionState() == LocalConnectionState.Stopping)
			{
				return;
			}
			this._iteratingConnections = true;
			while (this._clientHostIncoming.Count > 0)
			{
				LocalPacket localPacket = this._clientHostIncoming.Dequeue();
				ArraySegment<byte> data = new ArraySegment<byte>(localPacket.Data, 0, localPacket.Length);
				this.Transport.HandleServerReceivedDataArgs(new ServerReceivedDataArgs(data, (Channel)localPacket.Channel, 32767, this.Transport.Index));
			}
			foreach (KeyValuePair<HSteamNetConnection, int> keyValuePair in this._steamConnections.First)
			{
				HSteamNetConnection key = keyValuePair.Key;
				int value = keyValuePair.Value;
				int num = SteamNetworkingSockets.ReceiveMessagesOnConnection(key, this.MessagePointers, 256);
				if (num > 0)
				{
					for (int i = 0; i < num; i++)
					{
						ArraySegment<byte> data2;
						byte channel;
						base.GetMessage(this.MessagePointers[i], this.InboundBuffer, out data2, out channel);
						this.Transport.HandleServerReceivedDataArgs(new ServerReceivedDataArgs(data2, (Channel)channel, value, this.Transport.Index));
					}
				}
			}
			this._iteratingConnections = false;
			this.ProcessPendingConnectionChanges();
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x000764FC File Offset: 0x000746FC
		private void ProcessPendingConnectionChanges()
		{
			foreach (ServerSocket.ConnectionChange connectionChange in this._pendingConnectionChanges)
			{
				if (connectionChange.IsConnect)
				{
					this.AddConnection(connectionChange.ConnectionId, connectionChange.SteamConnection, connectionChange.SteamId);
				}
				else
				{
					this.RemoveConnection(connectionChange.ConnectionId);
				}
			}
			this._pendingConnectionChanges.Clear();
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x00076584 File Offset: 0x00074784
		internal void SendToClient(byte channelId, ArraySegment<byte> segment, int connectionId)
		{
			if (base.GetLocalConnectionState() != LocalConnectionState.Started)
			{
				return;
			}
			if (connectionId == 32767)
			{
				if (this._clientHost != null)
				{
					LocalPacket packet = new LocalPacket(segment, channelId);
					this._clientHost.ReceivedFromLocalServer(packet);
				}
				return;
			}
			HSteamNetConnection hsteamNetConnection;
			if (this._steamConnections.TryGetValue(connectionId, out hsteamNetConnection))
			{
				EResult eresult = base.Send(hsteamNetConnection, segment, channelId);
				if (eresult == EResult.k_EResultNoConnection || eresult == EResult.k_EResultInvalidParam)
				{
					this.Transport.NetworkManager.Log(string.Format("Connection to {0} was lost.", connectionId));
					this.StopConnection(connectionId, hsteamNetConnection);
					return;
				}
				if (eresult != EResult.k_EResultOK)
				{
					this.Transport.NetworkManager.LogError("Could not send: " + eresult.ToString());
					return;
				}
			}
			else
			{
				this.Transport.NetworkManager.LogError(string.Format("ConnectionId {0} does not exist, data will not be sent.", connectionId));
			}
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x0007665C File Offset: 0x0007485C
		internal string GetConnectionAddress(int connectionId)
		{
			CSteamID csteamID;
			if (this._steamIds.TryGetValue(connectionId, out csteamID))
			{
				return csteamID.ToString();
			}
			this.Transport.NetworkManager.LogError(string.Format("ConnectionId {0} is invalid; address cannot be returned.", connectionId));
			return string.Empty;
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x000766AC File Offset: 0x000748AC
		internal void SetMaximumClients(int value)
		{
			this._maximumClients = Math.Min(value, 32766);
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x000766BF File Offset: 0x000748BF
		internal int GetMaximumClients()
		{
			return this._maximumClients;
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x000766C7 File Offset: 0x000748C7
		internal void SetClientHostSocket(ClientHostSocket socket)
		{
			this._clientHost = socket;
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x000766D0 File Offset: 0x000748D0
		internal void OnClientHostState(bool started)
		{
			FishySteamworks fishySteamworks = (FishySteamworks)this.Transport;
			CSteamID key = new CSteamID(fishySteamworks.LocalUserSteamID);
			if (!started && this._clientHostStarted)
			{
				base.ClearQueue(this._clientHostIncoming);
				this.Transport.HandleRemoteConnectionState(new RemoteConnectionStateArgs(RemoteConnectionState.Stopped, 32767, this.Transport.Index));
				this._steamIds.Remove(key);
			}
			else if (started)
			{
				this._steamIds[key] = 32767;
				this.Transport.HandleRemoteConnectionState(new RemoteConnectionStateArgs(RemoteConnectionState.Started, 32767, this.Transport.Index));
			}
			this._clientHostStarted = started;
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x00076778 File Offset: 0x00074978
		internal void ReceivedFromClientHost(LocalPacket packet)
		{
			if (!this._clientHostStarted)
			{
				return;
			}
			this._clientHostIncoming.Enqueue(packet);
		}

		// Token: 0x040010CE RID: 4302
		private BidirectionalDictionary<HSteamNetConnection, int> _steamConnections = new BidirectionalDictionary<HSteamNetConnection, int>();

		// Token: 0x040010CF RID: 4303
		private HashSet<HSteamNetConnection> _pendingAcceptedConnections = new HashSet<HSteamNetConnection>();

		// Token: 0x040010D0 RID: 4304
		private BidirectionalDictionary<CSteamID, int> _steamIds = new BidirectionalDictionary<CSteamID, int>();

		// Token: 0x040010D1 RID: 4305
		private int _maximumClients;

		// Token: 0x040010D2 RID: 4306
		private int _nextConnectionId;

		// Token: 0x040010D3 RID: 4307
		private HSteamListenSocket _socket = new HSteamListenSocket(0U);

		// Token: 0x040010D4 RID: 4308
		private Queue<LocalPacket> _clientHostIncoming = new Queue<LocalPacket>();

		// Token: 0x040010D5 RID: 4309
		private bool _clientHostStarted;

		// Token: 0x040010D6 RID: 4310
		private Callback<SteamNetConnectionStatusChangedCallback_t> _onRemoteConnectionStateCallback;

		// Token: 0x040010D7 RID: 4311
		private Queue<int> _cachedConnectionIds = new Queue<int>();

		// Token: 0x040010D8 RID: 4312
		private ClientHostSocket _clientHost;

		// Token: 0x040010D9 RID: 4313
		private bool _iteratingConnections;

		// Token: 0x040010DA RID: 4314
		private List<ServerSocket.ConnectionChange> _pendingConnectionChanges = new List<ServerSocket.ConnectionChange>();

		// Token: 0x020001E8 RID: 488
		public struct ConnectionChange
		{
			// Token: 0x1700012C RID: 300
			// (get) Token: 0x060012D7 RID: 4823 RVA: 0x000767F1 File Offset: 0x000749F1
			public bool IsConnect
			{
				get
				{
					return this.SteamId.IsValid();
				}
			}

			// Token: 0x060012D8 RID: 4824 RVA: 0x000767FE File Offset: 0x000749FE
			public ConnectionChange(int id)
			{
				this.ConnectionId = id;
				this.SteamId = CSteamID.Nil;
				this.SteamConnection = default(HSteamNetConnection);
			}

			// Token: 0x060012D9 RID: 4825 RVA: 0x0007681E File Offset: 0x00074A1E
			public ConnectionChange(int id, HSteamNetConnection steamConnection, CSteamID steamId)
			{
				this.ConnectionId = id;
				this.SteamConnection = steamConnection;
				this.SteamId = steamId;
			}

			// Token: 0x040010DB RID: 4315
			public int ConnectionId;

			// Token: 0x040010DC RID: 4316
			public HSteamNetConnection SteamConnection;

			// Token: 0x040010DD RID: 4317
			public CSteamID SteamId;
		}
	}
}
