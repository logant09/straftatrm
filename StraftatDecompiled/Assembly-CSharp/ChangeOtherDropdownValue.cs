using System;
using TMPro;
using UnityEngine;

// Token: 0x0200014A RID: 330
public class ChangeOtherDropdownValue : MonoBehaviour
{
	// Token: 0x06000F5D RID: 3933 RVA: 0x0006544E File Offset: 0x0006364E
	private void Start()
	{
		if (base.GetComponent<TMP_Dropdown>() != null)
		{
			this.self = base.GetComponent<TMP_Dropdown>();
		}
	}

	// Token: 0x06000F5E RID: 3934 RVA: 0x0006546A File Offset: 0x0006366A
	public void ChangeDropdownValue(TMP_Dropdown dropdown)
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		dropdown.value = this.self.value;
	}

	// Token: 0x04000D90 RID: 3472
	private TMP_Dropdown self;
}
