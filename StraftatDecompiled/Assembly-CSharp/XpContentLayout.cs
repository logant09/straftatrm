using System;
using TMPro;
using UnityEngine;

// Token: 0x02000167 RID: 359
public class XpContentLayout : MonoBehaviour
{
	// Token: 0x06000FD8 RID: 4056 RVA: 0x00067468 File Offset: 0x00065668
	private void Start()
	{
		this.text.text = this.xpToUnlock.ToString() + "xp";
	}

	// Token: 0x04000E31 RID: 3633
	public int xpToUnlock;

	// Token: 0x04000E32 RID: 3634
	public TextMeshProUGUI text;
}
