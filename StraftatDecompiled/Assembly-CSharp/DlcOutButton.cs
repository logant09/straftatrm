using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x0200014E RID: 334
public class DlcOutButton : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	// Token: 0x06000F6D RID: 3949 RVA: 0x00065B59 File Offset: 0x00063D59
	private void Awake()
	{
		this.button = base.GetComponent<Button>();
	}

	// Token: 0x06000F6E RID: 3950 RVA: 0x000023BA File Offset: 0x000005BA
	private void Start()
	{
	}

	// Token: 0x06000F6F RID: 3951 RVA: 0x000023BA File Offset: 0x000005BA
	public void OnPointerEnter(PointerEventData eventData)
	{
	}

	// Token: 0x06000F70 RID: 3952 RVA: 0x000023BA File Offset: 0x000005BA
	public void OnPointerExit(PointerEventData eventData)
	{
	}

	// Token: 0x04000DBF RID: 3519
	private Button button;
}
