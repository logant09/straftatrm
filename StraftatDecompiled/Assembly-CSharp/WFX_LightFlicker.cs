using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200019D RID: 413
[RequireComponent(typeof(Light))]
public class WFX_LightFlicker : MonoBehaviour
{
	// Token: 0x0600110E RID: 4366 RVA: 0x0006D93C File Offset: 0x0006BB3C
	private void Start()
	{
		this.timer = this.time;
		base.StartCoroutine("Flicker");
	}

	// Token: 0x0600110F RID: 4367 RVA: 0x0006D956 File Offset: 0x0006BB56
	private IEnumerator Flicker()
	{
		for (;;)
		{
			base.GetComponent<Light>().enabled = !base.GetComponent<Light>().enabled;
			do
			{
				this.timer -= Time.deltaTime;
				yield return null;
			}
			while (this.timer > 0f);
			this.timer = this.time;
		}
		yield break;
	}

	// Token: 0x04000F58 RID: 3928
	public float time = 0.05f;

	// Token: 0x04000F59 RID: 3929
	private float timer;
}
