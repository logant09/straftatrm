using System;
using UnityEngine;

// Token: 0x02000146 RID: 326
public class ToggleAudio : MonoBehaviour
{
	// Token: 0x06000F4E RID: 3918 RVA: 0x0006527F File Offset: 0x0006347F
	public void Toggle()
	{
		SoundManager.Instance.ToggleEffects();
		SoundManager.Instance.ToggleMusic();
	}

	// Token: 0x04000D83 RID: 3459
	[SerializeField]
	private bool _toggleMusic;

	// Token: 0x04000D84 RID: 3460
	[SerializeField]
	private bool _toggleEffects;
}
