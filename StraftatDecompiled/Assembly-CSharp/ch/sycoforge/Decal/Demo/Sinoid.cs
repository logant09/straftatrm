using System;
using UnityEngine;

namespace ch.sycoforge.Decal.Demo
{
	// Token: 0x020001C2 RID: 450
	public class Sinoid : MonoBehaviour
	{
		// Token: 0x060011B4 RID: 4532 RVA: 0x000713D9 File Offset: 0x0006F5D9
		private void Start()
		{
			this.startPos = base.transform.position;
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x000713EC File Offset: 0x0006F5EC
		private void Update()
		{
			this.accuTime += Time.deltaTime;
			base.transform.position = this.startPos + Vector3.up * this.Amplitude * Mathf.Sin(this.accuTime * 2f * 3.1415927f * this.SineFreq);
			base.transform.Rotate((Vector3.up + Vector3.forward) * this.AngularVelocity * Time.deltaTime);
		}

		// Token: 0x0400101B RID: 4123
		public float AngularVelocity = 2f;

		// Token: 0x0400101C RID: 4124
		public float SineFreq = 0.2f;

		// Token: 0x0400101D RID: 4125
		public float Amplitude = 0.25f;

		// Token: 0x0400101E RID: 4126
		private float accuTime;

		// Token: 0x0400101F RID: 4127
		private Vector3 startPos;
	}
}
