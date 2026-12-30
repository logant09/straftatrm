using System;
using UnityEngine;

// Token: 0x02000065 RID: 101
public class HatPosition : MonoBehaviour
{
	// Token: 0x06000454 RID: 1108 RVA: 0x0001E108 File Offset: 0x0001C308
	private void Update()
	{
		if (base.transform.parent == null || this.reference == null)
		{
			return;
		}
		base.transform.position = this.reference.position;
		base.transform.rotation = this.reference.rotation;
	}

	// Token: 0x04000476 RID: 1142
	public Transform reference;
}
