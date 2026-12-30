using System;
using UnityEngine;

// Token: 0x0200012E RID: 302
public class SetPlayerVolume : MonoBehaviour
{
	// Token: 0x06000E1F RID: 3615 RVA: 0x0005EF86 File Offset: 0x0005D186
	private void Awake()
	{
		this.source = SoundManager.Instance._effectsSource;
	}

	// Token: 0x06000E20 RID: 3616 RVA: 0x0005EF98 File Offset: 0x0005D198
	private void Update()
	{
		if (this.audio.volume != this.source.volume)
		{
			this.audio.volume = this.source.volume;
		}
	}

	// Token: 0x04000C2D RID: 3117
	private AudioSource source;

	// Token: 0x04000C2E RID: 3118
	[SerializeField]
	private AudioSource audio;
}
