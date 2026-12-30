using System;
using UnityEngine;

// Token: 0x0200012D RID: 301
public class SetMusicVolume : MonoBehaviour
{
	// Token: 0x06000E1C RID: 3612 RVA: 0x0005EF38 File Offset: 0x0005D138
	private void Awake()
	{
		this.source = SoundManager.Instance._musicSource;
		this.audio = base.GetComponent<AudioSource>();
	}

	// Token: 0x06000E1D RID: 3613 RVA: 0x0005EF56 File Offset: 0x0005D156
	private void Update()
	{
		if (this.audio.volume != this.source.volume)
		{
			this.audio.volume = this.source.volume;
		}
	}

	// Token: 0x04000C2B RID: 3115
	private AudioSource source;

	// Token: 0x04000C2C RID: 3116
	private AudioSource audio;
}
