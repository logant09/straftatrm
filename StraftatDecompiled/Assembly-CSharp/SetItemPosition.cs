using System;
using UnityEngine;

// Token: 0x02000082 RID: 130
public class SetItemPosition : MonoBehaviour
{
	// Token: 0x0600056F RID: 1391 RVA: 0x000023BA File Offset: 0x000005BA
	private void Start()
	{
	}

	// Token: 0x06000570 RID: 1392 RVA: 0x00023A5F File Offset: 0x00021C5F
	private void Update()
	{
		base.transform.position = this.reference.transform.position;
		base.transform.rotation = this.reference.transform.rotation;
	}

	// Token: 0x04000544 RID: 1348
	public GameObject reference;
}
