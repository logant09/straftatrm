using System;
using UnityEngine;

// Token: 0x02000129 RID: 297
public struct MusicTrack
{
	// Token: 0x06000DFB RID: 3579 RVA: 0x0005DEAA File Offset: 0x0005C0AA
	public MusicTrack(string audioPath, string trackName, string artistName, int trackNumber, AudioType audioType)
	{
		this.AudioPath = audioPath;
		this.AudioType = audioType;
		this.ArtistName = artistName;
		this.TrackNumber = trackNumber;
		this.TrackName = trackName;
	}

	// Token: 0x04000C04 RID: 3076
	public readonly string AudioPath;

	// Token: 0x04000C05 RID: 3077
	public readonly string TrackName;

	// Token: 0x04000C06 RID: 3078
	public readonly string ArtistName;

	// Token: 0x04000C07 RID: 3079
	public readonly int TrackNumber;

	// Token: 0x04000C08 RID: 3080
	public readonly AudioType AudioType;
}
