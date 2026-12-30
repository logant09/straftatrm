using System;
using System.Collections;
using UnityEngine;

namespace UnitySA.Utility
{
	// Token: 0x020001B9 RID: 441
	[Serializable]
	public class LerpCtrlBob
	{
		// Token: 0x06001195 RID: 4501 RVA: 0x000708B5 File Offset: 0x0006EAB5
		public float Offset()
		{
			return this.m_Offset;
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x000708BD File Offset: 0x0006EABD
		public IEnumerator DoBobCycle()
		{
			float t = 0f;
			while (t < this.BobDuration)
			{
				this.m_Offset = Mathf.Lerp(0f, this.BobAmount, t / this.BobDuration);
				t += Time.deltaTime;
				yield return new WaitForFixedUpdate();
			}
			t = 0f;
			while (t < this.BobDuration)
			{
				this.m_Offset = Mathf.Lerp(this.BobAmount, 0f, t / this.BobDuration);
				t += Time.deltaTime;
				yield return new WaitForFixedUpdate();
			}
			this.m_Offset = 0f;
			yield break;
		}

		// Token: 0x04000FFC RID: 4092
		public float BobDuration;

		// Token: 0x04000FFD RID: 4093
		public float BobAmount;

		// Token: 0x04000FFE RID: 4094
		private float m_Offset;
	}
}
