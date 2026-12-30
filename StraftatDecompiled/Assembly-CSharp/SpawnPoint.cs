using System;
using UnityEngine;

// Token: 0x02000083 RID: 131
public class SpawnPoint : MonoBehaviour
{
	// Token: 0x17000076 RID: 118
	// (get) Token: 0x06000572 RID: 1394 RVA: 0x00023A97 File Offset: 0x00021C97
	public float Radius
	{
		get
		{
			return this._radius;
		}
	}

	// Token: 0x06000573 RID: 1395 RVA: 0x00023A9F File Offset: 0x00021C9F
	private void Awake()
	{
		if (this.snapToGround)
		{
			this.SnapToGround();
		}
	}

	// Token: 0x06000574 RID: 1396 RVA: 0x00023AB0 File Offset: 0x00021CB0
	private void SnapToGround()
	{
		RaycastHit raycastHit;
		if (Physics.Raycast(new Ray(base.transform.position, Vector3.down), out raycastHit, 10f))
		{
			base.transform.position = raycastHit.point + Vector3.up * 0.2f;
		}
	}

	// Token: 0x04000545 RID: 1349
	[Tooltip("Radius of this spawn point.")]
	[SerializeField]
	private float _radius = 3f;

	// Token: 0x04000546 RID: 1350
	[SerializeField]
	private bool snapToGround = true;
}
