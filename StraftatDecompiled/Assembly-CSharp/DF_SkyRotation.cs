using System;
using UnityEngine;

// Token: 0x0200002A RID: 42
public class DF_SkyRotation : MonoBehaviour
{
	// Token: 0x06000145 RID: 325 RVA: 0x00007F08 File Offset: 0x00006108
	private void Update()
	{
		RenderSettings.skybox.SetFloat("_Rotation", Time.time * this.skyboxRotationX);
		base.transform.Rotate(0f, -(Time.deltaTime * this.skyboxRotationX), 0f);
	}

	// Token: 0x04000107 RID: 263
	public float skyboxRotationX = 1.5f;
}
