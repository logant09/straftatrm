using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x020000F5 RID: 245
public class MapInstance : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	// Token: 0x06000C72 RID: 3186 RVA: 0x000562DD File Offset: 0x000544DD
	private void Awake()
	{
		base.transform.GetComponentInChildren<TextMeshProUGUI>().text = this.name;
	}

	// Token: 0x06000C73 RID: 3187 RVA: 0x000562F8 File Offset: 0x000544F8
	private void Start()
	{
		this.sprite = (Texture2D)Resources.Load("MapSprites/" + this.name, typeof(Texture2D));
		this.img.texture = this.sprite;
		this.UpdateUI();
	}

	// Token: 0x06000C74 RID: 3188 RVA: 0x00056348 File Offset: 0x00054548
	public void UpdateUI()
	{
		base.transform.GetComponentInChildren<TextMeshProUGUI>().text = this.name;
		this.addText.text = ((!this.selected) ? "+" : "-");
		ColorBlock colors = this.button.colors;
		colors.normalColor = (this.selected ? this.selectedColor : this.deselectedColor);
		colors.selectedColor = (this.selected ? this.selectedColor : this.deselectedColor);
		colors.disabledColor = (this.selected ? this.selectedColor : this.deselectedColor);
		this.button.colors = colors;
	}

	// Token: 0x06000C75 RID: 3189 RVA: 0x000563FC File Offset: 0x000545FC
	public void ChangeState()
	{
		this.selected = !this.selected;
		this.addText.text = ((!this.selected) ? "+" : "-");
		ColorBlock colors = this.button.colors;
		colors.normalColor = (this.selected ? this.selectedColor : this.deselectedColor);
		colors.selectedColor = (this.selected ? this.selectedColor : this.deselectedColor);
		colors.disabledColor = (this.selected ? this.selectedColor : this.deselectedColor);
		this.button.colors = colors;
		MapsManager.Instance.ChangeMapsState(this.name);
	}

	// Token: 0x06000C76 RID: 3190 RVA: 0x000564B6 File Offset: 0x000546B6
	public void OpenMap()
	{
		SteamLobby.Instance.EnterExplorationMap(this.name);
	}

	// Token: 0x06000C77 RID: 3191 RVA: 0x000564C8 File Offset: 0x000546C8
	public void OnPointerEnter(PointerEventData eventData)
	{
		MapsManager.Instance.ChangePicture(this.sprite, this.name);
	}

	// Token: 0x06000C78 RID: 3192 RVA: 0x000023BA File Offset: 0x000005BA
	public void OnPointerExit(PointerEventData eventData)
	{
	}

	// Token: 0x06000C79 RID: 3193 RVA: 0x000564E0 File Offset: 0x000546E0
	private void OnDisable()
	{
		MapsManager.Instance.ChangePicture(null, "");
	}

	// Token: 0x04000A5E RID: 2654
	public new string name;

	// Token: 0x04000A5F RID: 2655
	public bool selected;

	// Token: 0x04000A60 RID: 2656
	[Space]
	public Transform mapsViewport;

	// Token: 0x04000A61 RID: 2657
	public Transform mapsAddedViewport;

	// Token: 0x04000A62 RID: 2658
	[Space]
	[SerializeField]
	private Color selectedColor;

	// Token: 0x04000A63 RID: 2659
	[SerializeField]
	private Color deselectedColor;

	// Token: 0x04000A64 RID: 2660
	[SerializeField]
	private TextMeshProUGUI addText;

	// Token: 0x04000A65 RID: 2661
	[SerializeField]
	private Texture2D sprite;

	// Token: 0x04000A66 RID: 2662
	[SerializeField]
	private RawImage img;

	// Token: 0x04000A67 RID: 2663
	[SerializeField]
	private Button button;
}
