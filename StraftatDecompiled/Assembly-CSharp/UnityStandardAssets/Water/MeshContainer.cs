using System;
using UnityEngine;

namespace UnityStandardAssets.Water
{
	// Token: 0x020001DB RID: 475
	public class MeshContainer
	{
		// Token: 0x0600124D RID: 4685 RVA: 0x000738CD File Offset: 0x00071ACD
		public MeshContainer(Mesh m)
		{
			this.mesh = m;
			this.vertices = m.vertices;
			this.normals = m.normals;
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x000738F4 File Offset: 0x00071AF4
		public void Update()
		{
			this.mesh.vertices = this.vertices;
			this.mesh.normals = this.normals;
		}

		// Token: 0x04001089 RID: 4233
		public Mesh mesh;

		// Token: 0x0400108A RID: 4234
		public Vector3[] vertices;

		// Token: 0x0400108B RID: 4235
		public Vector3[] normals;
	}
}
