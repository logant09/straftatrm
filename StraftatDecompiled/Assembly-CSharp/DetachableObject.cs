using System;
using FishNet.Object;
using UnityEngine;

// Token: 0x02000058 RID: 88
public class DetachableObject : NetworkObject
{
	// Token: 0x060003E1 RID: 993 RVA: 0x0001CA06 File Offset: 0x0001AC06
	private new void Start()
	{
		this.rb = base.GetComponent<Rigidbody>();
		this.rb.isKinematic = true;
	}

	// Token: 0x060003E2 RID: 994 RVA: 0x0001CA20 File Offset: 0x0001AC20
	public void Detach(Vector3 hitNormal, Vector3 direction)
	{
		this.rb.isKinematic = false;
		base.gameObject.layer = 18;
		base.transform.SetParent(null);
		UnityEngine.Object.Instantiate<GameObject>(this.vfx, base.transform.position, Quaternion.LookRotation(hitNormal));
		this.rb.AddForce(direction * this.ejectForce, ForceMode.Impulse);
	}

	// Token: 0x0400042B RID: 1067
	[SerializeField]
	private GameObject vfx;

	// Token: 0x0400042C RID: 1068
	[SerializeField]
	private float ejectForce = 4f;

	// Token: 0x0400042D RID: 1069
	private Rigidbody rb;
}
