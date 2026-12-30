using System;
using UnityEngine;

namespace UnityStandardAssets.Effects
{
	// Token: 0x020001D2 RID: 466
	public class ExtinguishableParticleSystem : MonoBehaviour
	{
		// Token: 0x06001236 RID: 4662 RVA: 0x00073390 File Offset: 0x00071590
		private void Start()
		{
			this.m_Systems = base.GetComponentsInChildren<ParticleSystem>();
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x000733A0 File Offset: 0x000715A0
		public void Extinguish()
		{
			ParticleSystem[] systems = this.m_Systems;
			for (int i = 0; i < systems.Length; i++)
			{
				systems[i].emission.enabled = false;
			}
		}

		// Token: 0x04001078 RID: 4216
		public float multiplier = 1f;

		// Token: 0x04001079 RID: 4217
		private ParticleSystem[] m_Systems;
	}
}
