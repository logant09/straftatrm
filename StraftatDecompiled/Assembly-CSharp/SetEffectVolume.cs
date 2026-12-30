using System;
using UnityEngine;

// Token: 0x02000128 RID: 296
public class SetEffectVolume : MonoBehaviour
{
	// Token: 0x06000DF8 RID: 3576 RVA: 0x0005DE5C File Offset: 0x0005C05C
	private void Awake()
	{
		this.source = SoundManager.Instance._effectsSource;
		this.audio = base.GetComponent<AudioSource>();
	}

	// Token: 0x06000DF9 RID: 3577 RVA: 0x0005DE7A File Offset: 0x0005C07A
	private void Update()
	{
		if (this.audio.volume != this.source.volume)
		{
			this.audio.volume = this.source.volume;
		}
	}

	// Token: 0x04000C02 RID: 3074
	private AudioSource source;

	// Token: 0x04000C03 RID: 3075
	private AudioSource audio;
}
