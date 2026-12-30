using System;
using UnityEngine;

// Token: 0x02000045 RID: 69
public class SlopeDetectionFix : MonoBehaviour
{
	// Token: 0x06000355 RID: 853 RVA: 0x000023BA File Offset: 0x000005BA
	private void Start()
	{
	}

	// Token: 0x06000356 RID: 854 RVA: 0x0001A683 File Offset: 0x00018883
	private void Update()
	{
		base.transform.localPosition = this.cacouc.transform.localPosition + this.cacouc.transform.forward * this.dir;
	}

	// Token: 0x04000386 RID: 902
	[SerializeField]
	private GameObject cacouc;

	// Token: 0x04000387 RID: 903
	[SerializeField]
	private float dir = 1f;
}
