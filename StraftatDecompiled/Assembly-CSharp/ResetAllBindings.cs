using System;
using UnityEngine;

// Token: 0x0200011D RID: 285
public class ResetAllBindings : MonoBehaviour
{
	// Token: 0x06000DAA RID: 3498 RVA: 0x000023BA File Offset: 0x000005BA
	private void Start()
	{
	}

	// Token: 0x06000DAB RID: 3499 RVA: 0x0005BDF0 File Offset: 0x00059FF0
	public void ResetAll()
	{
		ReBindUI[] componentsInChildren = base.GetComponentsInChildren<ReBindUI>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].ResetBinding();
		}
	}
}
