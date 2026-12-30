using System;
using UnityEngine;

// Token: 0x0200018E RID: 398
public class CFX_Demo_RandomDir : MonoBehaviour
{
	// Token: 0x060010BD RID: 4285 RVA: 0x0006B9A4 File Offset: 0x00069BA4
	private void Awake()
	{
		base.transform.eulerAngles = new Vector3(UnityEngine.Random.Range(this.min.x, this.max.x), UnityEngine.Random.Range(this.min.y, this.max.y), UnityEngine.Random.Range(this.min.z, this.max.z));
	}

	// Token: 0x04000EF2 RID: 3826
	public Vector3 min = new Vector3(0f, 0f, 0f);

	// Token: 0x04000EF3 RID: 3827
	public Vector3 max = new Vector3(0f, 360f, 0f);
}
