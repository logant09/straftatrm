using System;
using UnityEngine;

// Token: 0x02000109 RID: 265
public class PlayRandomSound : MonoBehaviour
{
	// Token: 0x06000D2A RID: 3370 RVA: 0x00059B1F File Offset: 0x00057D1F
	private void Awake()
	{
		this.audio = base.GetComponent<AudioSource>();
	}

	// Token: 0x06000D2B RID: 3371 RVA: 0x00059B30 File Offset: 0x00057D30
	private void Start()
	{
		int num = Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.menuTracks.Length));
		this.audio.clip = this.menuTracks[num];
		this.audio.Play();
	}

	// Token: 0x04000B2C RID: 2860
	[SerializeField]
	private AudioClip[] menuTracks;

	// Token: 0x04000B2D RID: 2861
	private AudioSource audio;
}
