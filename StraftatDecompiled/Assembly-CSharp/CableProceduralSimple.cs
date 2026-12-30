using System;
using UnityEngine;

// Token: 0x02000027 RID: 39
[RequireComponent(typeof(LineRenderer))]
[ExecuteAlways]
public class CableProceduralSimple : MonoBehaviour
{
	// Token: 0x06000136 RID: 310 RVA: 0x0000785C File Offset: 0x00005A5C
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
	}

	// Token: 0x06000137 RID: 311 RVA: 0x00007915 File Offset: 0x00005B15
	private void Update()
	{
		this.Draw();
	}

	// Token: 0x06000138 RID: 312 RVA: 0x00007920 File Offset: 0x00005B20
	private void Draw()
	{
		if (!this.endPointTransform)
		{
			return;
		}
		int i = 0;
		this.swayValue += this.swayFrequency * Time.deltaTime;
		if (this.swayValue > 6.2831855f)
		{
			this.swayValue = 0f;
		}
		if (this.swayValue < 0f)
		{
			this.swayValue = 6.2831855f;
		}
		while (i < this.pointsInLineRenderer)
		{
			float num = (float)i / (float)(this.pointsInLineRenderer - 1);
			float d = Mathf.Sin(num * 3.1415927f);
			Vector3 b = this.vectorFromStartToEnd * num;
			Vector3 vector = this.sagDirection * this.sagAmplitude;
			Vector3 a = this.swayMultiplier * base.transform.TransformDirection(new Vector3(Mathf.Sin(this.swayValue) * this.swayXMultiplier, Mathf.Cos(2f * this.swayValue + 3.1415927f) * 0.5f * this.swayYMultiplier, 0f));
			Vector3 position = base.transform.position + b + (a + Vector3.ClampMagnitude(vector, this.sagAmplitude)) * d;
			this.line.SetPosition(i, position);
			i++;
		}
	}

	// Token: 0x040000F2 RID: 242
	private LineRenderer line;

	// Token: 0x040000F3 RID: 243
	[SerializeField]
	private Transform endPointTransform;

	// Token: 0x040000F4 RID: 244
	[SerializeField]
	[Tooltip("Number of points per unit length, using the straight line from the start to the end transform.")]
	private float pointDensity = 3f;

	// Token: 0x040000F5 RID: 245
	[SerializeField]
	private float sagAmplitude = 1f;

	// Token: 0x040000F6 RID: 246
	[SerializeField]
	private float swayMultiplier = 1f;

	// Token: 0x040000F7 RID: 247
	[SerializeField]
	private float swayXMultiplier = 1f;

	// Token: 0x040000F8 RID: 248
	[SerializeField]
	private float swayYMultiplier = 0.5f;

	// Token: 0x040000F9 RID: 249
	[SerializeField]
	private float swayFrequency = 1f;

	// Token: 0x040000FA RID: 250
	private int pointsInLineRenderer;

	// Token: 0x040000FB RID: 251
	private Vector3 vectorFromStartToEnd;

	// Token: 0x040000FC RID: 252
	private Vector3 sagDirection;

	// Token: 0x040000FD RID: 253
	private float swayValue;
}
