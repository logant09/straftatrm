using System;
using UnityEngine;

// Token: 0x0200017A RID: 378
public class Trigger : MonoBehaviour
{
	// Token: 0x06001082 RID: 4226 RVA: 0x00069E70 File Offset: 0x00068070
	private void OnTriggerEnter(Collider Intruder)
	{
		if (Intruder.tag == "Player")
		{
			if (this.Glass)
			{
				this.Glass.Shatter(Vector2.zero, this.Glass.transform.forward);
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04000E98 RID: 3736
	public ShatterableGlass Glass;
}
