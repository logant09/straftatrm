using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x02000155 RID: 341
public class ModelButtonHandler : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
{
	// Token: 0x06000F94 RID: 3988 RVA: 0x00066477 File Offset: 0x00064677
	public void OnPointerEnter(PointerEventData eventData)
	{
		this.button.Hover();
	}

	// Token: 0x06000F95 RID: 3989 RVA: 0x00066484 File Offset: 0x00064684
	public void OnPointerDown(PointerEventData eventData)
	{
		this.button.Press();
	}

	// Token: 0x06000F96 RID: 3990 RVA: 0x00066491 File Offset: 0x00064691
	public void OnPointerExit(PointerEventData eventData)
	{
		this.button.Leave();
	}

	// Token: 0x06000F97 RID: 3991 RVA: 0x0006649E File Offset: 0x0006469E
	public void OnPointerUp(PointerEventData eventData)
	{
		this.button.Release();
	}

	// Token: 0x06000F98 RID: 3992 RVA: 0x000664AB File Offset: 0x000646AB
	public void OnSelect(BaseEventData eventData)
	{
		if (PauseManager.Instance.gamepad)
		{
			this.button.Hover();
		}
	}

	// Token: 0x06000F99 RID: 3993 RVA: 0x000664C4 File Offset: 0x000646C4
	public void OnDeselect(BaseEventData eventData)
	{
		if (PauseManager.Instance.gamepad)
		{
			this.button.Leave();
		}
	}

	// Token: 0x04000DEE RID: 3566
	[SerializeField]
	private ModelButtonTween button;
}
