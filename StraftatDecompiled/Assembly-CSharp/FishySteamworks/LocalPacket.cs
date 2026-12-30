using System;
using FishNet.Utility.Performance;

namespace FishySteamworks
{
	// Token: 0x020001E5 RID: 485
	internal struct LocalPacket
	{
		// Token: 0x06001292 RID: 4754 RVA: 0x000753F8 File Offset: 0x000735F8
		public LocalPacket(ArraySegment<byte> data, byte channel)
		{
			this.Data = ByteArrayPool.Retrieve(data.Count);
			this.Length = data.Count;
			Buffer.BlockCopy(data.Array, data.Offset, this.Data, 0, this.Length);
			this.Channel = channel;
		}

		// Token: 0x040010BA RID: 4282
		public byte[] Data;

		// Token: 0x040010BB RID: 4283
		public int Length;

		// Token: 0x040010BC RID: 4284
		public byte Channel;
	}
}
