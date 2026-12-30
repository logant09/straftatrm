using System;
using UnityEngine;

// Token: 0x02000044 RID: 68
public class Slope : MonoBehaviour
{
	// Token: 0x06000352 RID: 850 RVA: 0x0001A51F File Offset: 0x0001871F
	private void Awake()
	{
		this.controller = base.GetComponent<FirstPersonController>();
	}

	// Token: 0x06000353 RID: 851 RVA: 0x0001A530 File Offset: 0x00018730
	private void Update()
	{
		this.rearCast = Physics.Raycast(this.rearRayPos.position, -Vector3.up, out this.rearHit, float.PositiveInfinity, this.layerMask);
		this.frontCast = Physics.Raycast(this.frontRayPos.position, -Vector3.up, out this.frontHit, float.PositiveInfinity, this.layerMask);
		this.middleCast = Physics.Raycast(base.transform.position, -Vector3.up, out this.middleHit, float.PositiveInfinity, this.layerMask);
		this.surfaceAngle = Vector3.Angle(this.middleHit.normal, Vector3.up);
		if (this.frontHit.distance < this.rearHit.distance)
		{
			this.flatSurface = false;
			this.uphill = true;
			this.downhill = false;
			return;
		}
		if (this.frontHit.distance > this.rearHit.distance)
		{
			this.flatSurface = false;
			this.downhill = true;
			this.uphill = false;
			return;
		}
		if (this.frontHit.distance == this.rearHit.distance)
		{
			this.flatSurface = true;
			this.uphill = false;
			this.downhill = false;
		}
	}

	// Token: 0x04000378 RID: 888
	public Transform rearRayPos;

	// Token: 0x04000379 RID: 889
	public Transform frontRayPos;

	// Token: 0x0400037A RID: 890
	public LayerMask layerMask;

	// Token: 0x0400037B RID: 891
	private FirstPersonController controller;

	// Token: 0x0400037C RID: 892
	public float surfaceAngle;

	// Token: 0x0400037D RID: 893
	public bool uphill;

	// Token: 0x0400037E RID: 894
	public bool downhill;

	// Token: 0x0400037F RID: 895
	public bool flatSurface;

	// Token: 0x04000380 RID: 896
	private RaycastHit rearHit;

	// Token: 0x04000381 RID: 897
	private bool rearCast;

	// Token: 0x04000382 RID: 898
	private RaycastHit frontHit;

	// Token: 0x04000383 RID: 899
	private bool frontCast;

	// Token: 0x04000384 RID: 900
	private RaycastHit middleHit;

	// Token: 0x04000385 RID: 901
	private bool middleCast;
}
