using System;
using UnityEngine;

namespace UnityStandardAssets.Effects
{
	// Token: 0x020001D6 RID: 470
	public class SmokeParticles : MonoBehaviour
	{
		// Token: 0x06001241 RID: 4673 RVA: 0x000736D1 File Offset: 0x000718D1
		private void Start()
		{
			base.GetComponent<AudioSource>().clip = this.extinguishSounds[UnityEngine.Random.Range(0, this.extinguishSounds.Length)];
			base.GetComponent<AudioSource>().Play();
		}

		// Token: 0x04001084 RID: 4228
		public AudioClip[] extinguishSounds;
	}
}
