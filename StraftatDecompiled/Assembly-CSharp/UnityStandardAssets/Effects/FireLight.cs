using System;
using UnityEngine;

namespace UnityStandardAssets.Effects
{
	// Token: 0x020001D3 RID: 467
	public class FireLight : MonoBehaviour
	{
		// Token: 0x06001239 RID: 4665 RVA: 0x000733E6 File Offset: 0x000715E6
		private void Start()
		{
			this.m_Rnd = UnityEngine.Random.value * 100f;
			this.m_Light = base.GetComponent<Light>();
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x00073408 File Offset: 0x00071608
		private void Update()
		{
			if (this.m_Burning)
			{
				this.m_Light.intensity = 2f * Mathf.PerlinNoise(this.m_Rnd + Time.time, this.m_Rnd + 1f + Time.time * 1f);
				float x = Mathf.PerlinNoise(this.m_Rnd + 0f + Time.time * 2f, this.m_Rnd + 1f + Time.time * 2f) - 0.5f;
				float y = Mathf.PerlinNoise(this.m_Rnd + 2f + Time.time * 2f, this.m_Rnd + 3f + Time.time * 2f) - 0.5f;
				float z = Mathf.PerlinNoise(this.m_Rnd + 4f + Time.time * 2f, this.m_Rnd + 5f + Time.time * 2f) - 0.5f;
				base.transform.localPosition = Vector3.up + new Vector3(x, y, z) * 1f;
			}
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x00073535 File Offset: 0x00071735
		public void Extinguish()
		{
			this.m_Burning = false;
			this.m_Light.enabled = false;
		}

		// Token: 0x0400107A RID: 4218
		private float m_Rnd;

		// Token: 0x0400107B RID: 4219
		private bool m_Burning = true;

		// Token: 0x0400107C RID: 4220
		private Light m_Light;
	}
}
