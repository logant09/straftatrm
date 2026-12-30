using System;
using UnityEngine;

// Token: 0x020000C9 RID: 201
public class MenuAnimation : MonoBehaviour
{
	// Token: 0x06000B16 RID: 2838 RVA: 0x000023BA File Offset: 0x000005BA
	private void Start()
	{
	}

	// Token: 0x06000B17 RID: 2839 RVA: 0x0004FA3D File Offset: 0x0004DC3D
	private void Update()
	{
		this.cube.Rotate(this.axis * this.speed * Time.deltaTime);
	}

	// Token: 0x0400098E RID: 2446
	[SerializeField]
	private Transform cube;

	// Token: 0x0400098F RID: 2447
	[SerializeField]
	private float speed = -16f;

	// Token: 0x04000990 RID: 2448
	[SerializeField]
	private Vector3 axis;
}
