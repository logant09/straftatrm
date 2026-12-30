using System;
using UnityEngine;

namespace UnityStandardAssets.Effects
{
	// Token: 0x020001D4 RID: 468
	public class Hose : MonoBehaviour
	{
		// Token: 0x0600123D RID: 4669 RVA: 0x0007355C File Offset: 0x0007175C
		private void Update()
		{
			this.m_Power = Mathf.Lerp(this.m_Power, Input.GetMouseButton(0) ? this.maxPower : this.minPower, Time.deltaTime * this.changeSpeed);
			if (Input.GetKeyDown(KeyCode.Alpha1))
			{
				this.systemRenderer.enabled = !this.systemRenderer.enabled;
			}
			foreach (ParticleSystem particleSystem in this.hoseWaterSystems)
			{
				particleSystem.main.startSpeed = this.m_Power;
				particleSystem.emission.enabled = (this.m_Power > this.minPower * 1.1f);
			}
		}

		// Token: 0x0400107D RID: 4221
		public float maxPower = 20f;

		// Token: 0x0400107E RID: 4222
		public float minPower = 5f;

		// Token: 0x0400107F RID: 4223
		public float changeSpeed = 5f;

		// Token: 0x04001080 RID: 4224
		public ParticleSystem[] hoseWaterSystems;

		// Token: 0x04001081 RID: 4225
		public Renderer systemRenderer;

		// Token: 0x04001082 RID: 4226
		private float m_Power;
	}
}
