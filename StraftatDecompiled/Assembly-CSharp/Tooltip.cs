using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x02000160 RID: 352
public class Tooltip : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	// Token: 0x06000FBE RID: 4030 RVA: 0x00066B00 File Offset: 0x00064D00
	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!Application.isFocused)
		{
			return;
		}
		this.displayedText = this.customText;
		FloatingName.Instance.nameToShow = this.displayedText;
	}

	// Token: 0x06000FBF RID: 4031 RVA: 0x00066B26 File Offset: 0x00064D26
	public void OnPointerExit(PointerEventData eventData)
	{
		this.ClearTooltip();
	}

	// Token: 0x06000FC0 RID: 4032 RVA: 0x00066B26 File Offset: 0x00064D26
	private void OnDisable()
	{
		this.ClearTooltip();
	}

	// Token: 0x06000FC1 RID: 4033 RVA: 0x00066B2E File Offset: 0x00064D2E
	private void ClearTooltip()
	{
		if (FloatingName.Instance.nameToShow == this.displayedText)
		{
			FloatingName.Instance.nameToShow = "";
		}
	}

	// Token: 0x04000E0F RID: 3599
	[SerializeField]
	public string customText;

	// Token: 0x04000E10 RID: 3600
	private string displayedText;
}
