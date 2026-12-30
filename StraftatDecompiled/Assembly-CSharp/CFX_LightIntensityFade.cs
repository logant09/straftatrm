using System;
using UnityEngine;

// Token: 0x0200019A RID: 410
[RequireComponent(typeof(Light))]
public class CFX_LightIntensityFade : MonoBehaviour
{
	// Token: 0x060010FF RID: 4351 RVA: 0x0006D53B File Offset: 0x0006B73B
	private void Start()
	{
		this.baseIntensity = base.GetComponent<Light>().intensity;
	}

	// Token: 0x06001100 RID: 4352 RVA: 0x0006D54E File Offset: 0x0006B74E
	private void OnEnable()
	{
		this.p_lifetime = 0f;
		this.p_delay = this.delay;
		if (this.delay > 0f)
		{
			base.GetComponent<Light>().enabled = false;
		}
	}

	// Token: 0x06001101 RID: 4353 RVA: 0x0006D580 File Offset: 0x0006B780
	private void Update()
	{
		if (this.p_delay > 0f)
		{
			this.p_delay -= Time.deltaTime;
			if (this.p_delay <= 0f)
			{
				base.GetComponent<Light>().enabled = true;
			}
			return;
		}
		if (this.p_lifetime / this.duration < 1f)
		{
			base.GetComponent<Light>().intensity = Mathf.Lerp(this.baseIntensity, this.finalIntensity, this.p_lifetime / this.duration);
			this.p_lifetime += Time.deltaTime;
			return;
		}
		if (this.autodestruct)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04000F44 RID: 3908
	public float duration = 1f;

	// Token: 0x04000F45 RID: 3909
	public float delay;

	// Token: 0x04000F46 RID: 3910
	public float finalIntensity;

	// Token: 0x04000F47 RID: 3911
	private float baseIntensity;

	// Token: 0x04000F48 RID: 3912
	public bool autodestruct;

	// Token: 0x04000F49 RID: 3913
	private float p_lifetime;

	// Token: 0x04000F4A RID: 3914
	private float p_delay;
}
