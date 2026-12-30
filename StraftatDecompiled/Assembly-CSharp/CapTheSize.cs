using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000003 RID: 3
[ExecuteInEditMode]
public class CapTheSize : MonoBehaviour, ILayoutSelfController, ILayoutController
{
	// Token: 0x0600000C RID: 12 RVA: 0x00002777 File Offset: 0x00000977
	private void Awake()
	{
		this.rect = base.GetComponent<RectTransform>();
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00002785 File Offset: 0x00000985
	public void SetLayoutHorizontal()
	{
		this.LimitSize(0);
	}

	// Token: 0x0600000E RID: 14 RVA: 0x0000278E File Offset: 0x0000098E
	public void SetLayoutVertical()
	{
		this.LimitSize(1);
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00002798 File Offset: 0x00000998
	private void LimitSize(int axis)
	{
		if (this.rect.sizeDelta[axis] > this.maxSize[axis])
		{
			this.rect.SetSizeWithCurrentAnchors((RectTransform.Axis)axis, this.maxSize[axis]);
		}
	}

	// Token: 0x04000016 RID: 22
	public Vector2 maxSize = new Vector2(500f, 500f);

	// Token: 0x04000017 RID: 23
	private RectTransform rect;
}
