using System;
using UnityEngine;

// Token: 0x02000024 RID: 36
[RequireComponent(typeof(LineRenderer))]
[ExecuteAlways]
public class CableProceduralCurve : MonoBehaviour
{
	// Token: 0x0600012F RID: 303 RVA: 0x0000758C File Offset: 0x0000578C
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

	// Token: 0x06000130 RID: 304 RVA: 0x0000764C File Offset: 0x0000584C
	private void Draw()
	{
		for (int i = 0; i < this.pointsInLineRenderer; i++)
		{
			float num = (float)i / (float)(this.pointsInLineRenderer - 1);
			Vector3 b = this.vectorFromStartToEnd * num;
			Vector3 b2 = this.sagDirection * -this.curve.Evaluate(num);
			Vector3 position = base.transform.position + b + b2;
			this.line.SetPosition(i, position);
		}
	}

	// Token: 0x040000E4 RID: 228
	private LineRenderer line;

	// Token: 0x040000E5 RID: 229
	[SerializeField]
	private Transform endPointTransform;

	// Token: 0x040000E6 RID: 230
	[SerializeField]
	[Tooltip("Number of points per unit length, using the straight line from the start to the end transform.")]
	private float pointDensity = 3f;

	// Token: 0x040000E7 RID: 231
	[SerializeField]
	[Tooltip("Positive keys are applied downward on cable.  Recommended use is to have keys at 0 at the start and end of the curve.")]
	private AnimationCurve curve;

	// Token: 0x040000E8 RID: 232
	private int pointsInLineRenderer;

	// Token: 0x040000E9 RID: 233
	private Vector3 vectorFromStartToEnd;

	// Token: 0x040000EA RID: 234
	private Vector3 sagDirection;
}
