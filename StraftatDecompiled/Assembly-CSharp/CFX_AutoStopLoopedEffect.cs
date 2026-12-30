using System;
using UnityEngine;

// Token: 0x0200018D RID: 397
[RequireComponent(typeof(ParticleSystem))]
public class CFX_AutoStopLoopedEffect : MonoBehaviour
{
	// Token: 0x060010BA RID: 4282 RVA: 0x0006B920 File Offset: 0x00069B20
	private void OnEnable()
	{
		this.d = this.effectDuration;
	}

	// Token: 0x060010BB RID: 4283 RVA: 0x0006B930 File Offset: 0x00069B30
	private void Update()
	{
		if (this.d > 0f)
		{
			this.d -= Time.deltaTime;
			if (this.d <= 0f)
			{
				base.GetComponent<ParticleSystem>().Stop(true);
				CFX_Demo_Translate component = base.gameObject.GetComponent<CFX_Demo_Translate>();
				if (component != null)
				{
					component.enabled = false;
				}
			}
		}
	}

	// Token: 0x04000EF0 RID: 3824
	public float effectDuration = 2.5f;

	// Token: 0x04000EF1 RID: 3825
	private float d;
}
