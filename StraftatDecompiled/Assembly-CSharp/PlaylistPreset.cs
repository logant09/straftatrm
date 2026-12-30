using System;
using UnityEngine;

// Token: 0x0200010E RID: 270
[CreateAssetMenu(fileName = "PlaylistPreset", menuName = "ComputeryStuff/PlaylistPreset", order = 1)]
public class PlaylistPreset : ScriptableObject
{
	// Token: 0x04000B5A RID: 2906
	public string Name;

	// Token: 0x04000B5B RID: 2907
	public string[] Maps;

	// Token: 0x04000B5C RID: 2908
	[Header("This will make the playlist only available if the player owns the DLC, you can include DLC exclusive maps in non-DLC playlists, but they will not show up if the player does not own the DLC.")]
	public bool IsDlcExclusive;
}
