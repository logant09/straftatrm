using System;
using FishNet.Object;
using UnityEngine;

// Token: 0x0200007C RID: 124
public class Pot : NetworkObject
{
	// Token: 0x0600053B RID: 1339 RVA: 0x00022EEB File Offset: 0x000210EB
	public void Die()
	{
		UnityEngine.Object.Destroy(base.gameObject);
		UnityEngine.Object.Instantiate<GameObject>(this.vfx, base.transform.position, Quaternion.Euler(-90f, 0f, 0f));
	}

	// Token: 0x0400052C RID: 1324
	[SerializeField]
	private GameObject vfx;
}
