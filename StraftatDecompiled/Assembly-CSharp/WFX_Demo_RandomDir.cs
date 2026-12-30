using System;
using UnityEngine;

// Token: 0x02000196 RID: 406
public class WFX_Demo_RandomDir : MonoBehaviour
{
	// Token: 0x060010F2 RID: 4338 RVA: 0x0006D370 File Offset: 0x0006B570
	private void Awake()
	{
		base.transform.eulerAngles = new Vector3(UnityEngine.Random.Range(this.min.x, this.max.x), UnityEngine.Random.Range(this.min.y, this.max.y), UnityEngine.Random.Range(this.min.z, this.max.z));
	}

	// Token: 0x04000F3D RID: 3901
	public Vector3 min = new Vector3(0f, 0f, 0f);

	// Token: 0x04000F3E RID: 3902
	public Vector3 max = new Vector3(0f, 360f, 0f);
}
