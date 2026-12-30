using System;
using UnityEngine;

// Token: 0x02000127 RID: 295
[DefaultExecutionOrder(10000)]
public class SetAmbientVolume : MonoBehaviour
{
	// Token: 0x06000DF5 RID: 3573 RVA: 0x0005DE0E File Offset: 0x0005C00E
	private void Awake()
	{
		this.source = SoundManager.Instance._ambientSource;
		this.audio = base.GetComponent<AudioSource>();
	}

	// Token: 0x06000DF6 RID: 3574 RVA: 0x0005DE2C File Offset: 0x0005C02C
	private void Update()
	{
		if (this.audio.volume != this.source.volume)
		{
			this.audio.volume = this.source.volume;
		}
	}

	// Token: 0x04000C00 RID: 3072
	private AudioSource source;

	// Token: 0x04000C01 RID: 3073
	private AudioSource audio;
}
