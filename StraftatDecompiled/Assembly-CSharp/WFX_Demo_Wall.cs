using System;
using UnityEngine;

// Token: 0x02000197 RID: 407
public class WFX_Demo_Wall : MonoBehaviour
{
	// Token: 0x060010F4 RID: 4340 RVA: 0x0006D41C File Offset: 0x0006B61C
	private void OnMouseDown()
	{
		RaycastHit raycastHit = default(RaycastHit);
		if (base.GetComponent<Collider>().Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out raycastHit, 9999f))
		{
			GameObject gameObject = this.demo.spawnParticle();
			gameObject.transform.position = raycastHit.point;
			gameObject.transform.rotation = Quaternion.FromToRotation(Vector3.forward, raycastHit.normal);
		}
	}

	// Token: 0x04000F3F RID: 3903
	public WFX_Demo_New demo;
}
