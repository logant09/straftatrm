using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x02000126 RID: 294
public class SelectSceneInstance : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	// Token: 0x06000DED RID: 3565 RVA: 0x0005DB06 File Offset: 0x0005BD06
	private void Awake()
	{
		this.button = base.GetComponent<Button>();
		this.button.transform.GetComponentInChildren<TextMeshProUGUI>().text = this.sceneName;
	}

	// Token: 0x06000DEE RID: 3566 RVA: 0x0005DB30 File Offset: 0x0005BD30
	private void Start()
	{
		if (!Application.isEditor)
		{
			this.sprite = (Texture2D)Resources.Load("MapSprites/" + this.sceneName, typeof(Texture2D));
		}
		this.mapImg.texture = this.sprite;
		this.UpdateUI();
	}

	// Token: 0x06000DEF RID: 3567 RVA: 0x0005DB88 File Offset: 0x0005BD88
	public void UpdateUI()
	{
		this.button.transform.GetComponentInChildren<TextMeshProUGUI>().text = this.sceneName;
		ColorBlock colors = this.button.colors;
		colors.normalColor = (this.selected ? this.selectedColor : this.deselectedColor);
		colors.selectedColor = (this.selected ? this.selectedColor : this.deselectedColor);
		colors.disabledColor = (this.selected ? this.selectedColor : this.deselectedColor);
		this.button.colors = colors;
		base.transform.DOScale(this.selected ? Vector3.one : new Vector3(0.9f, 0.9f, 0.9f), 0.3f).SetEase(Ease.OutBounce);
	}

	// Token: 0x06000DF0 RID: 3568 RVA: 0x0005DC5C File Offset: 0x0005BE5C
	public void ChangeState()
	{
		this.selected = !this.selected;
		ColorBlock colors = this.button.colors;
		colors.normalColor = (this.selected ? this.selectedColor : this.deselectedColor);
		colors.selectedColor = (this.selected ? this.selectedColor : this.deselectedColor);
		colors.disabledColor = (this.selected ? this.selectedColor : this.deselectedColor);
		this.button.colors = colors;
		this.mapSelectionScript.UpdateScenes();
		base.transform.DOScale(this.selected ? Vector3.one : new Vector3(0.9f, 0.9f, 0.9f), 0.3f).SetEase(Ease.OutBounce);
	}

	// Token: 0x06000DF1 RID: 3569 RVA: 0x0005DD30 File Offset: 0x0005BF30
	public void SetState(bool state)
	{
		this.selected = state;
		ColorBlock colors = this.button.colors;
		colors.normalColor = (this.selected ? this.selectedColor : this.deselectedColor);
		colors.selectedColor = (this.selected ? this.selectedColor : this.deselectedColor);
		colors.disabledColor = (this.selected ? this.selectedColor : this.deselectedColor);
		this.button.colors = colors;
		base.transform.DOScale(this.selected ? Vector3.one : new Vector3(0.9f, 0.9f, 0.9f), 0.3f).SetEase(Ease.OutBounce);
	}

	// Token: 0x06000DF2 RID: 3570 RVA: 0x0005DDEE File Offset: 0x0005BFEE
	public void OnPointerEnter(PointerEventData eventData)
	{
		FloatingName.Instance.nameToShow = (this.selected ? "Unselect map" : "Select map");
	}

	// Token: 0x06000DF3 RID: 3571 RVA: 0x0001C60A File Offset: 0x0001A80A
	public void OnPointerExit(PointerEventData eventData)
	{
		FloatingName.Instance.nameToShow = "";
	}

	// Token: 0x04000BF8 RID: 3064
	public string sceneName;

	// Token: 0x04000BF9 RID: 3065
	public bool selected;

	// Token: 0x04000BFA RID: 3066
	[SerializeField]
	private Color selectedColor;

	// Token: 0x04000BFB RID: 3067
	[SerializeField]
	private Color deselectedColor;

	// Token: 0x04000BFC RID: 3068
	[SerializeField]
	private RawImage mapImg;

	// Token: 0x04000BFD RID: 3069
	private Button button;

	// Token: 0x04000BFE RID: 3070
	private Texture2D sprite;

	// Token: 0x04000BFF RID: 3071
	public MapSelection mapSelectionScript;
}
