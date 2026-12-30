using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x02000152 RID: 338
public class MapInstanceButton : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	// Token: 0x06000F84 RID: 3972 RVA: 0x0006605F File Offset: 0x0006425F
	public void OnPointerEnter(PointerEventData eventData)
	{
		if (this.isExplore)
		{
			FloatingName.Instance.nameToShow = "Click to explore map";
			return;
		}
		FloatingName.Instance.nameToShow = (this.parentScript.selected ? "Click to remove map" : "Click to add map");
	}

	// Token: 0x06000F85 RID: 3973 RVA: 0x0001C60A File Offset: 0x0001A80A
	public void OnPointerExit(PointerEventData eventData)
	{
		FloatingName.Instance.nameToShow = "";
	}

	// Token: 0x04000DD8 RID: 3544
	[SerializeField]
	private bool isExplore;

	// Token: 0x04000DD9 RID: 3545
	[SerializeField]
	private MapInstance parentScript;
}
