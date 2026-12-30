using System;
using UnityEngine;

// Token: 0x02000025 RID: 37
[RequireComponent(typeof(LineRenderer))]
[ExecuteAlways]
public class CableProceduralMultipoint : MonoBehaviour
{
	// Token: 0x06000132 RID: 306 RVA: 0x000076D8 File Offset: 0x000058D8
	private void Start()
	{
		this.line = base.GetComponent<LineRenderer>();
		this.line.positionCount = 0;
		if (this.cableSections.Length == 0)
		{
			Debug.LogError("No sections assigned to Cable_Procedural component attached to " + base.gameObject.name);
			return;
		}
		this.sagDirection = Physics.gravity.normalized;
		foreach (CableProceduralMultipoint.CableSection section in this.cableSections)
		{
			this.Draw(section);
		}
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00007754 File Offset: 0x00005954
	private void Draw(CableProceduralMultipoint.CableSection section)
	{
		Vector3 a = section.end.position - section.start.position;
		section.start.forward = a.normalized;
		int num = Mathf.FloorToInt(this.pointDensity * a.magnitude);
		for (int i = 0; i < num; i++)
		{
			float num2 = (float)i / (float)((num - 1 > 0) ? (num - 1) : 1);
			float d = Mathf.Sin(num2 * 3.1415927f);
			Vector3 b = a * num2;
			Vector3 a2 = this.sagDirection * section.sag;
			Vector3 position = section.start.position + b + a2 * d;
			this.line.positionCount++;
			this.line.SetPosition(this.line.positionCount - 1, position);
		}
	}

	// Token: 0x040000EB RID: 235
	private LineRenderer line;

	// Token: 0x040000EC RID: 236
	[SerializeField]
	[Tooltip("Series of points in cable.  If this transform is the desired start, add it to this array.")]
	private CableProceduralMultipoint.CableSection[] cableSections;

	// Token: 0x040000ED RID: 237
	[SerializeField]
	[Tooltip("Number of points per unit length, using the straight line from the start to the end transform.")]
	private float pointDensity = 3f;

	// Token: 0x040000EE RID: 238
	private Vector3 sagDirection;

	// Token: 0x02000026 RID: 38
	[Serializable]
	private class CableSection
	{
		// Token: 0x040000EF RID: 239
		public Transform start;

		// Token: 0x040000F0 RID: 240
		public Transform end;

		// Token: 0x040000F1 RID: 241
		public float sag;
	}
}
