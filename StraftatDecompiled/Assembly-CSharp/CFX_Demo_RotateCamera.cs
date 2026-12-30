using System;
using UnityEngine;

// Token: 0x0200018F RID: 399
public class CFX_Demo_RotateCamera : MonoBehaviour
{
	// Token: 0x060010BF RID: 4287 RVA: 0x0006BA4E File Offset: 0x00069C4E
	private void Update()
	{
		if (CFX_Demo_RotateCamera.rotating)
		{
			base.transform.RotateAround(this.rotationCenter.position, Vector3.up, this.speed * Time.deltaTime);
		}
	}

	// Token: 0x04000EF4 RID: 3828
	public static bool rotating = true;

	// Token: 0x04000EF5 RID: 3829
	public float speed = 30f;

	// Token: 0x04000EF6 RID: 3830
	public Transform rotationCenter;
}
