using System;
using UnityEngine;

// Token: 0x0200002D RID: 45
public class CameraShakeConstrains : MonoBehaviour
{
	// Token: 0x06000150 RID: 336 RVA: 0x000081A4 File Offset: 0x000063A4
	private void Update()
	{
		if (!this.rotateBack)
		{
			return;
		}
		base.transform.localRotation = Quaternion.Slerp(base.transform.localRotation, Quaternion.Euler(base.transform.localRotation.x, base.transform.localRotation.y, 0f), this.baseSpeed * Time.deltaTime);
	}

	// Token: 0x04000113 RID: 275
	[SerializeField]
	private float constrain = 0.1f;

	// Token: 0x04000114 RID: 276
	public float baseSpeed = 3f;

	// Token: 0x04000115 RID: 277
	public bool rotateBack;

	// Token: 0x04000116 RID: 278
	[SerializeField]
	private float highSpeed = 25f;
}
