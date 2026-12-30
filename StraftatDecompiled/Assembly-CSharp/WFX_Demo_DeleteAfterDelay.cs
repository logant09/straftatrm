using System;
using UnityEngine;

// Token: 0x02000193 RID: 403
public class WFX_Demo_DeleteAfterDelay : MonoBehaviour
{
	// Token: 0x060010D8 RID: 4312 RVA: 0x0006C7FB File Offset: 0x0006A9FB
	private void Update()
	{
		this.delay -= Time.deltaTime;
		if (this.delay < 0f)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04000F19 RID: 3865
	public float delay = 1f;
}
