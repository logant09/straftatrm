using System;
using UnityEngine;

// Token: 0x02000028 RID: 40
[RequireComponent(typeof(LineRenderer))]
[ExecuteAlways]
public class CableProceduralStatic : MonoBehaviour
{
	// Token: 0x0600013A RID: 314 RVA: 0x00007AC8 File Offset: 0x00005CC8
	private void Start()
	{
		this.line = base.GetComponent<LineRenderer>();
		if (!this.endPointTransform)
		{
			Debug.LogError("No Endpoint Transform assigned to Cable_Procedural component attached to " + base.gameObject.name);
			return;
		}
		this.vectorFromStartToEnd = this.endPointTransform.position - base.transform.position;
		base.transform.forward = this.vectorFromStartToEnd.normalized;
		this.pointsInLineRenderer = Mathf.FloorToInt(this.pointDensity * this.vectorFromStartToEnd.magnitude);
		this.line.positionCount = this.pointsInLineRenderer;
		this.sagDirection = Physics.gravity.normalized;
		this.Draw();
	}

	// Token: 0x0600013B RID: 315 RVA: 0x00007B88 File Offset: 0x00005D88
	private void Draw()
	{
		for (int i = 0; i < this.pointsInLineRenderer; i++)
		{
			float num = (float)i / (float)(this.pointsInLineRenderer - 1);
			float d = Mathf.Sin(num * 3.1415927f);
			Vector3 b = this.vectorFromStartToEnd * num;
			Vector3 vector = this.sagDirection * this.sagAmplitude;
			Vector3 position = base.transform.position + b + Vector3.ClampMagnitude(vector, this.sagAmplitude) * d;
			this.line.SetPosition(i, position);
		}
	}

	// Token: 0x040000FE RID: 254
	private LineRenderer line;

	// Token: 0x040000FF RID: 255
	[SerializeField]
	private Transform endPointTransform;

	// Token: 0x04000100 RID: 256
	[SerializeField]
	[Tooltip("Number of points per unit length, using the straight line from the start to the end transform.")]
	private float pointDensity = 3f;

	// Token: 0x04000101 RID: 257
	[SerializeField]
	private float sagAmplitude = 1f;

	// Token: 0x04000102 RID: 258
	private int pointsInLineRenderer;

	// Token: 0x04000103 RID: 259
	private Vector3 vectorFromStartToEnd;

	// Token: 0x04000104 RID: 260
	private Vector3 sagDirection;
}
