using System;
using UnityEngine;

// Token: 0x0200002B RID: 43
public class CamPointPosition : MonoBehaviour
{
	// Token: 0x06000147 RID: 327 RVA: 0x000023BA File Offset: 0x000005BA
	private void Start()
	{
	}

	// Token: 0x06000148 RID: 328 RVA: 0x00007F5A File Offset: 0x0000615A
	private void Update()
	{
		base.transform.position = this.cam.transform.position + this.cam.transform.forward * 2f;
	}

	// Token: 0x04000108 RID: 264
	[SerializeField]
	private Transform cam;
}
