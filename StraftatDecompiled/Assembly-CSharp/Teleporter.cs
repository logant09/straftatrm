using System;
using UnityEngine;

// Token: 0x02000086 RID: 134
public class Teleporter : MonoBehaviour
{
	// Token: 0x06000583 RID: 1411 RVA: 0x00023C28 File Offset: 0x00021E28
	private void Start()
	{
		if (this.anglesDifference == 0f && this.selfOrientation != null)
		{
			this.anglesDifference = Mathf.Abs(this.selfOrientation.eulerAngles.y) - Mathf.Abs(this.teleportPoint.eulerAngles.y);
		}
	}

	// Token: 0x04000548 RID: 1352
	public bool dontTranslateRotation;

	// Token: 0x04000549 RID: 1353
	[Space]
	public Transform teleportPoint;

	// Token: 0x0400054A RID: 1354
	public Transform selfOrientation;

	// Token: 0x0400054B RID: 1355
	public float propulsionPower = 10f;

	// Token: 0x0400054C RID: 1356
	public float propulsionDecel = 8f;

	// Token: 0x0400054D RID: 1357
	public float anglesDifference;
}
