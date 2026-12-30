using System;
using UnityEngine;

// Token: 0x02000080 RID: 128
public class Rotate : MonoBehaviour
{
	// Token: 0x0600054B RID: 1355 RVA: 0x000230D3 File Offset: 0x000212D3
	private void Update()
	{
		base.transform.Rotate(this.rotationAxis * this.rotationSpeed * Time.deltaTime);
	}

	// Token: 0x04000538 RID: 1336
	[SerializeField]
	private Vector3 rotationAxis = new Vector3(1f, 0f, 0f);

	// Token: 0x04000539 RID: 1337
	[SerializeField]
	private float rotationSpeed = 50f;
}
