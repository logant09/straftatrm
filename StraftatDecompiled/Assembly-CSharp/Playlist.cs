using System;

// Token: 0x020000F9 RID: 249
public class Playlist
{
	// Token: 0x06000C89 RID: 3209 RVA: 0x000568DC File Offset: 0x00054ADC
	public Playlist(string name, string[] maps, bool isPreset = false)
	{
		this.Name = name;
		this.Maps = maps;
	}

	// Token: 0x04000A77 RID: 2679
	public string Name;

	// Token: 0x04000A78 RID: 2680
	public string[] Maps;

	// Token: 0x04000A79 RID: 2681
	public bool IsPreset;
}
