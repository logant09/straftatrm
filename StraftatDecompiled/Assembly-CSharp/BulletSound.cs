using System;
using UnityEngine;

// Token: 0x0200009A RID: 154
public class BulletSound : MonoBehaviour
{
	// Token: 0x060006B4 RID: 1716 RVA: 0x0002B619 File Offset: 0x00029819
	private void Start()
	{
		base.GetComponent<AudioSource>().PlayOneShot(this.hitClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.hitClips.Length))]);
	}

	// Token: 0x04000623 RID: 1571
	[SerializeField]
	private AudioClip[] hitClips;
}
