using System;
using UnityEngine;

// Token: 0x0200012F RID: 303
public class SetVoiceChatVolume : MonoBehaviour
{
	// Token: 0x06000E22 RID: 3618 RVA: 0x0005EFC8 File Offset: 0x0005D1C8
	private void Start()
	{
		this.settings = Settings.Instance;
		if (base.GetComponent<AudioSource>() != null)
		{
			this.source = base.GetComponent<AudioSource>();
		}
	}

	// Token: 0x06000E23 RID: 3619 RVA: 0x0005EFEF File Offset: 0x0005D1EF
	private void Update()
	{
		if (this.source.volume != this.settings.voiceChatVolume)
		{
			this.source.volume = this.settings.voiceChatVolume;
		}
	}

	// Token: 0x04000C2F RID: 3119
	private Settings settings;

	// Token: 0x04000C30 RID: 3120
	private AudioSource source;
}
