using System;
using System.Diagnostics;
using System.Threading;
using FishNet.Transporting;
using Steamworks;
using UnityEngine;

namespace FishySteamworks.Client
{
	// Token: 0x020001EA RID: 490
	public class ClientSocket : CommonSocket
	{
		// Token: 0x060012E2 RID: 4834 RVA: 0x000769C4 File Offset: 0x00074BC4
		private void CheckTimeout()
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			do
			{
				if ((float)(stopwatch.ElapsedMilliseconds / 1000L) > this._connectTimeout)
				{
					this.StopConnection();
				}
				Thread.Sleep(50);
			}
			while (base.GetLocalConnectionState() == LocalConnectionState.Starting);
			stopwatch.Stop();
			this._timeoutThread.Abort();
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x00076A1C File Offset: 0x00074C1C
		internal bool StartConnection(string address, ushort port, bool peerToPeer)
		{
			try
			{
				if (this._onLocalConnectionStateCallback == null)
				{
					this._onLocalConnectionStateCallback = Callback<SteamNetConnectionStatusChangedCallback_t>.Create(new Callback<SteamNetConnectionStatusChangedCallback_t>.DispatchDelegate(this.OnLocalConnectionState));
				}
				this.PeerToPeer = peerToPeer;
				byte[] array = (!peerToPeer) ? base.GetIPBytes(address) : null;
				if (!peerToPeer && array == null)
				{
					base.SetLocalConnectionState(LocalConnectionState.Stopped, false);
					return false;
				}
				base.SetLocalConnectionState(LocalConnectionState.Starting, false);
				this._connectTimeout = Time.unscaledTime + 8000f;
				this._timeoutThread = new Thread(new ThreadStart(this.CheckTimeout));
				this._timeoutThread.Start();
				this._hostSteamID = new CSteamID(ulong.Parse(address));
				SteamNetworkingIdentity steamNetworkingIdentity = default(SteamNetworkingIdentity);
				steamNetworkingIdentity.SetSteamID(this._hostSteamID);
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
					array2 = new SteamNetworkingConfigValue_t[]
					{
						new SteamNetworkingConfigValue_t
						{
							m_eValue = ESteamNetworkingConfigValue.k_ESteamNetworkingConfig_P2P_Transport_ICE_Enable,
							m_eDataType = ESteamNetworkingConfigDataType.k_ESteamNetworkingConfig_Int32,
							m_val = new SteamNetworkingConfigValue_t.OptionValue
							{
								m_int32 = 0
							}
						}
					};
				}
				if (this.PeerToPeer)
				{
					this._socket = SteamNetworkingSockets.ConnectP2P(ref steamNetworkingIdentity, 0, array2.Length, array2);
				}
				else
				{
					SteamNetworkingIPAddr steamNetworkingIPAddr = default(SteamNetworkingIPAddr);
					steamNetworkingIPAddr.Clear();
					steamNetworkingIPAddr.SetIPv6(array, port);
					this._socket = SteamNetworkingSockets.ConnectByIPAddress(ref steamNetworkingIPAddr, array2.Length, array2);
				}
			}
			catch
			{
				base.SetLocalConnectionState(LocalConnectionState.Stopped, false);
				return false;
			}
			return true;
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x00076C24 File Offset: 0x00074E24
		private void OnLocalConnectionState(SteamNetConnectionStatusChangedCallback_t args)
		{
			if (args.m_info.m_eState == ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_Connected)
			{
				if (this.PeerToPeer && SteamLobby.DirectConnectionsOnly && (args.m_info.m_nFlags & 16) != 0)
				{
					this.Transport.NetworkManager.Log("Rejecting relayed connection because DirectConnectionsOnly is enabled.");
					SteamNetworkingSockets.CloseConnection(args.m_hConn, 0, "Direct connections only", false);
					this.StopConnection();
					return;
				}
				base.SetLocalConnectionState(LocalConnectionState.Started, false);
				return;
			}
			else
			{
				if (args.m_info.m_eState == ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_ClosedByPeer || args.m_info.m_eState == ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_ProblemDetectedLocally)
				{
					this.Transport.NetworkManager.Log("Connection was closed by peer, " + args.m_info.m_szEndDebug);
					string szEndDebug = args.m_info.m_szEndDebug;
					if (!string.IsNullOrEmpty(szEndDebug))
					{
						PauseManager.Instance.WriteOfflineLog(szEndDebug);
					}
					this.StopConnection();
					SteamLobby.Instance.LeaveLobby();
					return;
				}
				this.Transport.NetworkManager.Log("Connection state changed: " + args.m_info.m_eState.ToString() + " - " + args.m_info.m_szEndDebug);
				return;
			}
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x00076D50 File Offset: 0x00074F50
		internal bool StopConnection()
		{
			if (this._timeoutThread != null && this._timeoutThread.IsAlive)
			{
				this._timeoutThread.Abort();
			}
			if (this._socket != HSteamNetConnection.Invalid)
			{
				if (this._onLocalConnectionStateCallback != null)
				{
					this._onLocalConnectionStateCallback.Dispose();
					this._onLocalConnectionStateCallback = null;
				}
				SteamNetworkingSockets.CloseConnection(this._socket, 0, string.Empty, false);
				this._socket = HSteamNetConnection.Invalid;
			}
			if (base.GetLocalConnectionState() == LocalConnectionState.Stopped || base.GetLocalConnectionState() == LocalConnectionState.Stopping)
			{
				return false;
			}
			base.SetLocalConnectionState(LocalConnectionState.Stopping, false);
			base.SetLocalConnectionState(LocalConnectionState.Stopped, false);
			return true;
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x00076DEC File Offset: 0x00074FEC
		internal void IterateIncoming()
		{
			if (base.GetLocalConnectionState() != LocalConnectionState.Started)
			{
				return;
			}
			int num = SteamNetworkingSockets.ReceiveMessagesOnConnection(this._socket, this.MessagePointers, 256);
			if (num > 0)
			{
				for (int i = 0; i < num; i++)
				{
					ArraySegment<byte> data;
					byte channel;
					base.GetMessage(this.MessagePointers[i], this.InboundBuffer, out data, out channel);
					this.Transport.HandleClientReceivedDataArgs(new ClientReceivedDataArgs(data, (Channel)channel, this.Transport.Index));
				}
			}
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x00076E60 File Offset: 0x00075060
		internal void SendToServer(byte channelId, ArraySegment<byte> segment)
		{
			if (base.GetLocalConnectionState() != LocalConnectionState.Started)
			{
				return;
			}
			EResult eresult = base.Send(this._socket, segment, channelId);
			if (eresult == EResult.k_EResultNoConnection || eresult == EResult.k_EResultInvalidParam)
			{
				this.Transport.NetworkManager.Log("Connection to server was lost.");
				this.StopConnection();
				return;
			}
			if (eresult != EResult.k_EResultOK)
			{
				this.Transport.NetworkManager.LogError("Could not send: " + eresult.ToString());
			}
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x00076ED6 File Offset: 0x000750D6
		internal void IterateOutgoing()
		{
			if (base.GetLocalConnectionState() != LocalConnectionState.Started)
			{
				return;
			}
			SteamNetworkingSockets.FlushMessagesOnConnection(this._socket);
		}

		// Token: 0x040010E0 RID: 4320
		private Callback<SteamNetConnectionStatusChangedCallback_t> _onLocalConnectionStateCallback;

		// Token: 0x040010E1 RID: 4321
		private CSteamID _hostSteamID = CSteamID.Nil;

		// Token: 0x040010E2 RID: 4322
		private HSteamNetConnection _socket;

		// Token: 0x040010E3 RID: 4323
		private Thread _timeoutThread;

		// Token: 0x040010E4 RID: 4324
		private float _connectTimeout = -1f;

		// Token: 0x040010E5 RID: 4325
		private const float CONNECT_TIMEOUT_DURATION = 8000f;
	}
}
