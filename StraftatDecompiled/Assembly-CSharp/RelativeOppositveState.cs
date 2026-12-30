using System;
using UnityEngine;

// Token: 0x0200015A RID: 346
public class RelativeOppositveState : MonoBehaviour
{
	// Token: 0x06000FAD RID: 4013 RVA: 0x00066815 File Offset: 0x00064A15
	private void Update()
	{
		base.transform.localScale = ((this.obj.localScale == Vector3.one) ? Vector3.zero : Vector3.one);
	}

	// Token: 0x04000DFD RID: 3581
	[SerializeField]
	private Transform obj;
}
