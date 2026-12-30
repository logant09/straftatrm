using System;
using UnityEngine;

// Token: 0x0200015D RID: 349
public class SetActiveFromRef : MonoBehaviour
{
	// Token: 0x06000FB6 RID: 4022 RVA: 0x00066959 File Offset: 0x00064B59
	private void Update()
	{
		base.transform.localScale = (this.reference.activeSelf ? this.openScale : Vector3.zero);
	}

	// Token: 0x04000E04 RID: 3588
	[SerializeField]
	private GameObject reference;

	// Token: 0x04000E05 RID: 3589
	[SerializeField]
	private Vector3 openScale;
}
