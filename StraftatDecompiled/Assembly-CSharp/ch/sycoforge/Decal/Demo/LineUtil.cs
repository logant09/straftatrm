using System;
using System.Collections.Generic;
using UnityEngine;

namespace ch.sycoforge.Decal.Demo
{
	// Token: 0x020001BF RID: 447
	public static class LineUtil
	{
		// Token: 0x060011AA RID: 4522 RVA: 0x00070FC4 File Offset: 0x0006F1C4
		public static void DrawPath(float thickness, Material material, List<Vector3> path)
		{
			if (path == null || (path != null && path.Count < 2))
			{
				return;
			}
			if (thickness <= Mathf.Epsilon)
			{
				GL.Begin(1);
			}
			else
			{
				GL.Begin(7);
			}
			material.SetPass(0);
			GL.Color(Color.blue);
			Vector3 start = path[0];
			for (int i = 1; i < path.Count; i++)
			{
				Vector3 vector = path[i];
				LineUtil.DrawLine(thickness, start, vector);
				start = vector;
			}
			GL.End();
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x0007103C File Offset: 0x0006F23C
		private static void DrawLine(float thickness, Vector3 start, Vector3 end)
		{
			if (thickness <= Mathf.Epsilon)
			{
				GL.Vertex(start);
				GL.Vertex(end);
				return;
			}
			Camera main = Camera.main;
			Vector3 normalized = (end - start).normalized;
			Vector3 b = Vector3.Cross((start - main.transform.position).normalized, normalized) * (thickness / 2f);
			GL.Vertex(start - b);
			GL.Vertex(start + b);
			GL.Vertex(end + b);
			GL.Vertex(end - b);
		}
	}
}
