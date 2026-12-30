using System;
using UnityEngine;

// Token: 0x02000182 RID: 386
public class InfoBubble : MonoBehaviour
{
	// Token: 0x0600109B RID: 4251 RVA: 0x0006AE94 File Offset: 0x00069094
	private void Start()
	{
		this.startOffsetTarget = base.transform.position - this.TrackTarget.position;
	}

	// Token: 0x0600109C RID: 4252 RVA: 0x0006AEB8 File Offset: 0x000690B8
	private void Update()
	{
		Vector3 eulers = Mathf.Sin(this.WobbleFrequency * Time.timeSinceLevelLoad) * this.WobbleAxis * this.WobbleAmplitude;
		base.transform.Rotate(eulers);
		base.transform.position = this.TrackTarget.position + this.startOffsetTarget;
	}

	// Token: 0x04000EB9 RID: 3769
	public Vector3 WobbleAxis = Vector3.one;

	// Token: 0x04000EBA RID: 3770
	public float WobbleFrequency = 1f;

	// Token: 0x04000EBB RID: 3771
	public float WobbleAmplitude = 0.25f;

	// Token: 0x04000EBC RID: 3772
	public Transform TrackTarget;

	// Token: 0x04000EBD RID: 3773
	private Vector3 startOffsetTarget;
}
