using System;
using UnityEngine;

// Token: 0x02000185 RID: 389
public class SparksExecutioner : MonoBehaviour
{
	// Token: 0x060010A4 RID: 4260 RVA: 0x0006B1E7 File Offset: 0x000693E7
	private void Start()
	{
		base.Invoke("Kill", this.Lifetime);
	}

	// Token: 0x060010A5 RID: 4261 RVA: 0x00002E6B File Offset: 0x0000106B
	private void Kill()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x04000EBF RID: 3775
	public float Lifetime = 1f;
}
