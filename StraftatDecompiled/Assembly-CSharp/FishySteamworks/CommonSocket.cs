using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using FishNet.Transporting;
using FishNet.Utility.Performance;
using Steamworks;

namespace FishySteamworks
{
	// Token: 0x020001E4 RID: 484
	public abstract class CommonSocket
	{
		// Token: 0x06001289 RID: 4745 RVA: 0x00075177 File Offset: 0x00073377
		internal LocalConnectionState GetLocalConnectionState()
		{
			return this._connectionState;
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x00075180 File Offset: 0x00073380
		protected virtual void SetLocalConnectionState(LocalConnectionState connectionState, bool server)
		{
			if (connectionState == this._connectionState)
			{
				return;
			}
			this._connectionState = connectionState;
			if (server)
			{
				this.Transport.HandleServerConnectionState(new ServerConnectionStateArgs(connectionState, this.Transport.Index));
				return;
			}
			this.Transport.HandleClientConnectionState(new ClientConnectionStateArgs(connectionState, this.Transport.Index));
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x000751DC File Offset: 0x000733DC
		internal virtual void Initialize(Transport t)
		{
			this.Transport = t;
			int num = this.Transport.GetMTU(0);
			num = Math.Max(num, this.Transport.GetMTU(1));
			this.InboundBuffer = new byte[num];
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x0007521C File Offset: 0x0007341C
		protected byte[] GetIPBytes(string address)
		{
			if (string.IsNullOrEmpty(address))
			{
				return null;
			}
			IPAddress ipaddress;
			if (!IPAddress.TryParse(address, out ipaddress))
			{
				this.Transport.NetworkManager.LogError("Could not parse address " + address + " to IPAddress.");
				return null;
			}
			return ipaddress.GetAddressBytes();
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x00075268 File Offset: 0x00073468
		protected EResult Send(HSteamNetConnection steamConnection, ArraySegment<byte> segment, byte channelId)
		{
			if (segment.Array.Length - 1 <= segment.Offset + segment.Count)
			{
				byte[] array = segment.Array;
				Array.Resize<byte>(ref array, array.Length + 1);
				array[array.Length - 1] = channelId;
			}
			else
			{
				segment.Array[segment.Offset + segment.Count] = channelId;
			}
			segment = new ArraySegment<byte>(segment.Array, segment.Offset, segment.Count + 1);
			GCHandle gchandle = GCHandle.Alloc(segment.Array, GCHandleType.Pinned);
			IntPtr pData = gchandle.AddrOfPinnedObject() + segment.Offset;
			int nSendFlags = (channelId == 1) ? 0 : 8;
			long num;
			EResult eresult = SteamNetworkingSockets.SendMessageToConnection(steamConnection, pData, (uint)segment.Count, nSendFlags, out num);
			if (eresult != EResult.k_EResultOK)
			{
				this.Transport.NetworkManager.LogWarning(string.Format("Send issue: {0}", eresult));
			}
			gchandle.Free();
			return eresult;
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x00075354 File Offset: 0x00073554
		internal void ClearQueue(ConcurrentQueue<LocalPacket> queue)
		{
			LocalPacket localPacket;
			while (queue.TryDequeue(out localPacket))
			{
				ByteArrayPool.Store(localPacket.Data);
			}
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x00075378 File Offset: 0x00073578
		internal void ClearQueue(Queue<LocalPacket> queue)
		{
			while (queue.Count > 0)
			{
				ByteArrayPool.Store(queue.Dequeue().Data);
			}
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x00075398 File Offset: 0x00073598
		protected void GetMessage(IntPtr ptr, byte[] buffer, out ArraySegment<byte> segment, out byte channel)
		{
			SteamNetworkingMessage_t steamNetworkingMessage_t = Marshal.PtrToStructure<SteamNetworkingMessage_t>(ptr);
			int cbSize = steamNetworkingMessage_t.m_cbSize;
			Marshal.Copy(steamNetworkingMessage_t.m_pData, buffer, 0, cbSize);
			SteamNetworkingMessage_t.Release(ptr);
			channel = buffer[cbSize - 1];
			segment = new ArraySegment<byte>(buffer, 0, cbSize - 1);
		}

		// Token: 0x040010B4 RID: 4276
		private LocalConnectionState _connectionState;

		// Token: 0x040010B5 RID: 4277
		protected bool PeerToPeer;

		// Token: 0x040010B6 RID: 4278
		protected Transport Transport;

		// Token: 0x040010B7 RID: 4279
		protected IntPtr[] MessagePointers = new IntPtr[256];

		// Token: 0x040010B8 RID: 4280
		protected byte[] InboundBuffer;

		// Token: 0x040010B9 RID: 4281
		protected const int MAX_MESSAGES = 256;
	}
}
