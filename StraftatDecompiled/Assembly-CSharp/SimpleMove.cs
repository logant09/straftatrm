using System;
using UnityEngine;

// Token: 0x02000184 RID: 388
public class SimpleMove : MonoBehaviour
{
	// Token: 0x060010A2 RID: 4258 RVA: 0x0006B16C File Offset: 0x0006936C
	private void Update()
	{
		base.transform.RotateAround(Vector3.zero, Vector3.up, Time.deltaTime * this.AngularSpeed);
		RaycastHit raycastHit;
		if (Physics.Raycast(new Ray(base.transform.position + Vector3.up, Vector3.down), out raycastHit))
		{
			base.transform.position = raycastHit.point;
		}
	}

	// Token: 0x04000EBE RID: 3774
	public float AngularSpeed = 1f;
}
