using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x02000149 RID: 329
public class BettaOutButton : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	// Token: 0x06000F58 RID: 3928 RVA: 0x00065440 File Offset: 0x00063640
	private void Awake()
	{
		this.button = base.GetComponent<Button>();
	}

	// Token: 0x06000F59 RID: 3929 RVA: 0x000023BA File Offset: 0x000005BA
	private void Start()
	{
	}

	// Token: 0x06000F5A RID: 3930 RVA: 0x000023BA File Offset: 0x000005BA
	public void OnPointerEnter(PointerEventData eventData)
	{
	}

	// Token: 0x06000F5B RID: 3931 RVA: 0x000023BA File Offset: 0x000005BA
	public void OnPointerExit(PointerEventData eventData)
	{
	}

	// Token: 0x04000D8F RID: 3471
	private Button button;
}
