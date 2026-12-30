using System;
using UnityEngine;

// Token: 0x02000178 RID: 376
public class DoorGlassDemo : MonoBehaviour
{
	// Token: 0x0600107B RID: 4219 RVA: 0x00069B37 File Offset: 0x00067D37
	private void Update()
	{
		base.transform.Rotate(new Vector3(0f, 1f, 0f) * Time.deltaTime * this.Speed);
	}

	// Token: 0x04000E88 RID: 3720
	public float Speed = 1f;
}
