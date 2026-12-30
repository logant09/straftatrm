using System;
using FishNet.Managing;
using FishNet.Transporting;
using FishySteamworks.Client;
using FishySteamworks.Server;
using Steamworks;
using UnityEngine;

namespace FishySteamworks
{
	// Token: 0x020001E6 RID: 486
	public class FishySteamworks : Transport
	{
		// Token: 0x06001293 RID: 4755 RVA: 0x0007544C File Offset: 0x0007364C
		~FishySteamworks()
		{
			this.Shutdown();
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x00075478 File Offset: 0x00073678
		public override void Initialize(NetworkManager networkManager, int transportIndex)
		{
			base.Initialize(networkManager, transportIndex);
			this._client = new ClientSocket();
			this._clientHost = new ClientHostSocket();
			this._server = new ServerSocket();
			this.CreateChannelData();
			this._client.Initialize(this);
			this._clientHost.Initialize(this);
			this._server.Initialize(this);
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x000754D8 File Offset: 0x000736D8
		private void OnDestroy()
		{
			this.Shutdown();
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x000754E0 File Offset: 0x000736E0
		private void Update()
		{
			this._clientHost.CheckSetStarted();
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x000754ED File Offset: 0x000736ED
		private void CreateChannelData()
		{
			this._mtus = new int[]
			{
				1048576,
				1200
			};
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x0007550C File Offset: 0x0007370C
		private bool InitializeRelayNetworkAccess()
		{
			bool result;
			try
			{
				SteamNetworkingUtils.InitRelayNetworkAccess();
				if (this.IsNetworkAccessAvailable())
				{
					this.LocalUserSteamID = SteamUser.GetSteamID().m_SteamID;
				}
				this._shutdownCalled = false;
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x00075558 File Offset: 0x00073758
		public bool IsNetworkAccessAvailable()
		{
			bool result;
			try
			{
				InteropHelp.TestIfAvailableClient();
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x00075584 File Offset: 0x00073784
		public override string GetConnectionAddress(int connectionId)
		{
			return this._server.GetConnectionAddress(connectionId);
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600129B RID: 4763 RVA: 0x00075594 File Offset: 0x00073794
		// (remove) Token: 0x0600129C RID: 4764 RVA: 0x000755CC File Offset: 0x000737CC
		public override event Action<ClientConnectionStateArgs> OnClientConnectionState;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600129D RID: 4765 RVA: 0x00075604 File Offset: 0x00073804
		// (remove) Token: 0x0600129E RID: 4766 RVA: 0x0007563C File Offset: 0x0007383C
		public override event Action<ServerConnectionStateArgs> OnServerConnectionState;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600129F RID: 4767 RVA: 0x00075674 File Offset: 0x00073874
		// (remove) Token: 0x060012A0 RID: 4768 RVA: 0x000756AC File Offset: 0x000738AC
		public override event Action<RemoteConnectionStateArgs> OnRemoteConnectionState;

		// Token: 0x060012A1 RID: 4769 RVA: 0x000756E1 File Offset: 0x000738E1
		public override LocalConnectionState GetConnectionState(bool server)
		{
			if (server)
			{
				return this._server.GetLocalConnectionState();
			}
			return this._client.GetLocalConnectionState();
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x000756FD File Offset: 0x000738FD
		public override RemoteConnectionState GetConnectionState(int connectionId)
		{
			return this._server.GetConnectionState(connectionId);
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x0007570B File Offset: 0x0007390B
		public override void HandleClientConnectionState(ClientConnectionStateArgs connectionStateArgs)
		{
			Action<ClientConnectionStateArgs> onClientConnectionState = this.OnClientConnectionState;
			if (onClientConnectionState == null)
			{
				return;
			}
			onClientConnectionState(connectionStateArgs);
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x0007571E File Offset: 0x0007391E
		public override void HandleServerConnectionState(ServerConnectionStateArgs connectionStateArgs)
		{
			Action<ServerConnectionStateArgs> onServerConnectionState = this.OnServerConnectionState;
			if (onServerConnectionState == null)
			{
				return;
			}
			onServerConnectionState(connectionStateArgs);
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00075731 File Offset: 0x00073931
		public override void HandleRemoteConnectionState(RemoteConnectionStateArgs connectionStateArgs)
		{
			Action<RemoteConnectionStateArgs> onRemoteConnectionState = this.OnRemoteConnectionState;
			if (onRemoteConnectionState == null)
			{
				return;
			}
			onRemoteConnectionState(connectionStateArgs);
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x00075744 File Offset: 0x00073944
		public override void IterateIncoming(bool server)
		{
			if (server)
			{
				this._server.IterateIncoming();
				return;
			}
			this._client.IterateIncoming();
			this._clientHost.IterateIncoming();
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x0007576B File Offset: 0x0007396B
		public override void IterateOutgoing(bool server)
		{
			if (server)
			{
				this._server.IterateOutgoing();
				return;
			}
			this._client.IterateOutgoing();
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060012A8 RID: 4776 RVA: 0x00075788 File Offset: 0x00073988
		// (remove) Token: 0x060012A9 RID: 4777 RVA: 0x000757C0 File Offset: 0x000739C0
		public override event Action<ClientReceivedDataArgs> OnClientReceivedData;

		// Token: 0x060012AA RID: 4778 RVA: 0x000757F5 File Offset: 0x000739F5
		public override void HandleClientReceivedDataArgs(ClientReceivedDataArgs receivedDataArgs)
		{
			Action<ClientReceivedDataArgs> onClientReceivedData = this.OnClientReceivedData;
			if (onClientReceivedData == null)
			{
				return;
			}
			onClientReceivedData(receivedDataArgs);
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060012AB RID: 4779 RVA: 0x00075808 File Offset: 0x00073A08
		// (remove) Token: 0x060012AC RID: 4780 RVA: 0x00075840 File Offset: 0x00073A40
		public override event Action<ServerReceivedDataArgs> OnServerReceivedData;

		// Token: 0x060012AD RID: 4781 RVA: 0x00075875 File Offset: 0x00073A75
		public override void HandleServerReceivedDataArgs(ServerReceivedDataArgs receivedDataArgs)
		{
			Action<ServerReceivedDataArgs> onServerReceivedData = this.OnServerReceivedData;
			if (onServerReceivedData == null)
			{
				return;
			}
			onServerReceivedData(receivedDataArgs);
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00075888 File Offset: 0x00073A88
		public override void SendToServer(byte channelId, ArraySegment<byte> segment)
		{
			this._client.SendToServer(channelId, segment);
			this._clientHost.SendToServer(channelId, segment);
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x000758A4 File Offset: 0x00073AA4
		public override void SendToClient(byte channelId, ArraySegment<byte> segment, int connectionId)
		{
			this._server.SendToClient(channelId, segment, connectionId);
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x000758B4 File Offset: 0x00073AB4
		public override int GetMaximumClients()
		{
			return this._server.GetMaximumClients();
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x000758C1 File Offset: 0x00073AC1
		public override void SetMaximumClients(int value)
		{
			this._server.SetMaximumClients(value);
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x000758CF File Offset: 0x00073ACF
		public override void SetClientAddress(string address)
		{
			this._clientAddress = address;
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x000758D8 File Offset: 0x00073AD8
		public override void SetServerBindAddress(string address, IPAddressType addressType)
		{
			this._serverBindAddress = address;
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x000758E1 File Offset: 0x00073AE1
		public override void SetPort(ushort port)
		{
			this._port = port;
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x000758EA File Offset: 0x00073AEA
		public override bool StartConnection(bool server)
		{
			if (server)
			{
				return this.StartServer();
			}
			return this.StartClient(this._clientAddress);
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x00075902 File Offset: 0x00073B02
		public override bool StopConnection(bool server)
		{
			if (server)
			{
				return this.StopServer();
			}
			return this.StopClient();
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x00075914 File Offset: 0x00073B14
		public override bool StopConnection(int connectionId, bool immediately)
		{
			return this.StopClient(connectionId, immediately);
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x0007591E File Offset: 0x00073B1E
		public override void Shutdown()
		{
			if (this._shutdownCalled)
			{
				return;
			}
			this._shutdownCalled = true;
			this.StopConnection(false);
			this.StopConnection(true);
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x00075940 File Offset: 0x00073B40
		private bool StartServer()
		{
			if (!this.InitializeRelayNetworkAccess())
			{
				base.NetworkManager.LogError("RelayNetworkAccess could not be initialized.");
				return false;
			}
			if (!this.IsNetworkAccessAvailable())
			{
				base.NetworkManager.LogError("Server network access is not available.");
				return false;
			}
			this._server.ResetInvalidSocket();
			if (this._server.GetLocalConnectionState() != LocalConnectionState.Stopped)
			{
				base.NetworkManager.LogError("Server is already running.");
				return false;
			}
			bool flag = this._client.GetLocalConnectionState() > LocalConnectionState.Stopped;
			if (flag)
			{
				this._client.StopConnection();
			}
			bool flag2 = this._server.StartConnection(this._serverBindAddress, this._port, (int)this._maximumClients, this._peerToPeer);
			if (flag2 && flag)
			{
				this.StartConnection(false);
			}
			return flag2;
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x000759F9 File Offset: 0x00073BF9
		private bool StopServer()
		{
			return this._server != null && this._server.StopConnection();
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x00075A10 File Offset: 0x00073C10
		private bool StartClient(string address)
		{
			if (this._server.GetLocalConnectionState() == LocalConnectionState.Stopped)
			{
				if (this._client.GetLocalConnectionState() != LocalConnectionState.Stopped)
				{
					base.NetworkManager.LogError("Client is already running.");
					return false;
				}
				if (this._clientHost.GetLocalConnectionState() != LocalConnectionState.Stopped)
				{
					this._clientHost.StopConnection();
				}
				if (!this.InitializeRelayNetworkAccess())
				{
					base.NetworkManager.LogError("RelayNetworkAccess could not be initialized.");
					return false;
				}
				if (!this.IsNetworkAccessAvailable())
				{
					base.NetworkManager.LogError("Client network access is not available.");
					return false;
				}
				this._client.StartConnection(address, this._port, this._peerToPeer);
			}
			else
			{
				this._clientHost.StartConnection(this._server);
			}
			return true;
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x00075AC8 File Offset: 0x00073CC8
		private bool StopClient()
		{
			bool flag = false;
			if (this._client != null)
			{
				flag |= this._client.StopConnection();
			}
			if (this._clientHost != null)
			{
				flag |= this._clientHost.StopConnection();
			}
			return flag;
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x00075B04 File Offset: 0x00073D04
		private bool StopClient(int connectionId, bool immediately)
		{
			return this._server.StopConnection(connectionId);
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x00075B12 File Offset: 0x00073D12
		public override int GetMTU(byte channel)
		{
			if ((int)channel >= this._mtus.Length)
			{
				Debug.LogError(string.Format("Channel {0} is out of bounds.", channel));
				return 0;
			}
			return this._mtus[(int)channel];
		}

		// Token: 0x040010BD RID: 4285
		[NonSerialized]
		public ulong LocalUserSteamID;

		// Token: 0x040010BE RID: 4286
		[Tooltip("Address server should bind to.")]
		[SerializeField]
		private string _serverBindAddress = string.Empty;

		// Token: 0x040010BF RID: 4287
		[Tooltip("Port to use.")]
		[SerializeField]
		private ushort _port = 7770;

		// Token: 0x040010C0 RID: 4288
		[Tooltip("Maximum number of players which may be connected at once.")]
		[Range(1f, 65535f)]
		[SerializeField]
		private ushort _maximumClients = 9001;

		// Token: 0x040010C1 RID: 4289
		[Tooltip("True if using peer to peer socket.")]
		[SerializeField]
		private bool _peerToPeer;

		// Token: 0x040010C2 RID: 4290
		[Tooltip("Address client should connect to.")]
		[SerializeField]
		private string _clientAddress = string.Empty;

		// Token: 0x040010C3 RID: 4291
		private int[] _mtus;

		// Token: 0x040010C4 RID: 4292
		private ClientSocket _client;

		// Token: 0x040010C5 RID: 4293
		private ClientHostSocket _clientHost;

		// Token: 0x040010C6 RID: 4294
		private ServerSocket _server;

		// Token: 0x040010C7 RID: 4295
		private bool _shutdownCalled = true;

		// Token: 0x040010C8 RID: 4296
		internal const int CLIENT_HOST_ID = 32767;
	}
}
