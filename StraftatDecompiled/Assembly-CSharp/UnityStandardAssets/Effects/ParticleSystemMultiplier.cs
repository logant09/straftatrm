using System;
using UnityEngine;

namespace UnityStandardAssets.Effects
{
	// Token: 0x020001D5 RID: 469
	public class ParticleSystemMultiplier : MonoBehaviour
	{
		// Token: 0x0600123F RID: 4671 RVA: 0x0007363C File Offset: 0x0007183C
		private void Start()
		{
			foreach (ParticleSystem particleSystem in base.GetComponentsInChildren<ParticleSystem>())
			{
				ParticleSystem.MainModule main = particleSystem.main;
				main.startSizeMultiplier *= this.multiplier;
				main.startSpeedMultiplier *= this.multiplier;
				main.startLifetimeMultiplier *= Mathf.Lerp(this.multiplier, 1f, 0.5f);
				particleSystem.Clear();
				particleSystem.Play();
			}
		}

		// Token: 0x04001083 RID: 4227
		public float multiplier = 1f;
	}
}
