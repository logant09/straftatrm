using System;
using System.Collections.Generic;
using FishNet.Transporting;
using FishNet.Utility.Performance;
using FishySteamworks.Server;

namespace FishySteamworks.Client
{
	// Token: 0x020001E9 RID: 489
	public class ClientHostSocket : CommonSocket
	{
		// Token: 0x060012DA RID: 4826 RVA: 0x00076835 File Offset: 0x00074A35
		internal void CheckSetStarted()
		{
			if (this._server != null && base.GetLocalConnectionState() == LocalConnectionState.Starting && this._server.GetLocalConnectionState() == LocalConnectionState.Started)
			{
				this.SetLocalConnectionState(LocalConnectionState.Started, false);
			}
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x0007685E File Offset: 0x00074A5E
		internal bool StartConnection(ServerSocket serverSocket)
		{
			this._server = serverSocket;
			this._server.SetClientHostSocket(this);
			if (this._server.GetLocalConnectionState() != LocalConnectionState.Started)
			{
				return false;
			}
			this.SetLocalConnectionState(LocalConnectionState.Starting, false);
			return true;
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x0007688C File Offset: 0x00074A8C
		protected override void SetLocalConnectionState(LocalConnectionState connectionState, bool server)
		{
			base.SetLocalConnectionState(connectionState, server);
			if (connectionState == LocalConnectionState.Started)
			{
				this._server.OnClientHostState(true);
				return;
			}
			this._server.OnClientHostState(false);
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x000768B3 File Offset: 0x00074AB3
		internal bool StopConnection()
		{
			if (base.GetLocalConnectionState() == LocalConnectionState.Stopped || base.GetLocalConnectionState() == LocalConnectionState.Stopping)
			{
				return false;
			}
			base.ClearQueue(this._incoming);
			this.SetLocalConnectionState(LocalConnectionState.Stopping, false);
			this.SetLocalConnectionState(LocalConnectionState.Stopped, false);
			this._server.SetClientHostSocket(null);
			return true;
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x000768F4 File Offset: 0x00074AF4
		internal void IterateIncoming()
		{
			if (base.GetLocalConnectionState() != LocalConnectionState.Started)
			{
				return;
			}
			while (this._incoming.Count > 0)
			{
				LocalPacket localPacket = this._incoming.Dequeue();
				ArraySegment<byte> data = new ArraySegment<byte>(localPacket.Data, 0, localPacket.Length);
				this.Transport.HandleClientReceivedDataArgs(new ClientReceivedDataArgs(data, (Channel)localPacket.Channel, this.Transport.Index));
				ByteArrayPool.Store(localPacket.Data);
			}
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x00076966 File Offset: 0x00074B66
		internal void ReceivedFromLocalServer(LocalPacket packet)
		{
			this._incoming.Enqueue(packet);
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x00076974 File Offset: 0x00074B74
		internal void SendToServer(byte channelId, ArraySegment<byte> segment)
		{
			if (base.GetLocalConnectionState() != LocalConnectionState.Started)
			{
				return;
			}
			if (this._server.GetLocalConnectionState() != LocalConnectionState.Started)
			{
				return;
			}
			LocalPacket packet = new LocalPacket(segment, channelId);
			this._server.ReceivedFromClientHost(packet);
		}

		// Token: 0x040010DE RID: 4318
		private ServerSocket _server;

		// Token: 0x040010DF RID: 4319
		private Queue<LocalPacket> _incoming = new Queue<LocalPacket>();
	}
}
