using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x02000166 RID: 358
public class XpContentInstance : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	// Token: 0x06000FD3 RID: 4051 RVA: 0x000670E8 File Offset: 0x000652E8
	private void Start()
	{
		this.contentLayout = base.GetComponentInParent<XpContentLayout>();
		this.frame.color = (ProgressManager.Instance.instances[this.index].dlcExlusive ? this.DlcFrameColor : this.FrameColor);
		this.lockedText.color = (ProgressManager.Instance.instances[this.index].dlcExlusive ? this.DlcLockedTextColor : this.LockedTextColor);
		ProgressManager.Instance.xpContentInstances.Add(this);
		this.UpdateUI();
		if (ProgressManager.Instance.instances[this.index].cosmetic != null)
		{
			if (ProgressManager.Instance.instances[this.index].cosmetic.sprite)
			{
				this.img.texture = ProgressManager.Instance.instances[this.index].cosmetic.sprite.texture;
				return;
			}
		}
		else if (!Application.isEditor)
		{
			this.img.texture = (Texture2D)Resources.Load("MapSprites/" + ProgressManager.Instance.instances[this.index].maps[this.mapIndex], typeof(Texture2D));
		}
	}

	// Token: 0x06000FD4 RID: 4052 RVA: 0x00067234 File Offset: 0x00065434
	public void UpdateUI()
	{
		if (ProgressManager.Instance.instances[this.index].unlocked)
		{
			this.lockedText.text = (ProgressManager.Instance.instances[this.index].dlcExlusive ? "unlocked  DLC" : "unlocked");
			this.text.color = (ProgressManager.Instance.instances[this.index].dlcExlusive ? this.DlcunlockedColor : this.unlockedColor);
			if (ProgressManager.Instance.instances[this.index].cosmetic != null)
			{
				this.text.text = ProgressManager.Instance.instances[this.index].cosmetic.cosmeticName;
			}
			else
			{
				this.text.text = ProgressManager.Instance.instances[this.index].maps[this.mapIndex];
			}
			this.contentLayout.text.color = this.unlockedColor;
			return;
		}
		this.lockedText.text = (ProgressManager.Instance.instances[this.index].dlcExlusive ? "locked  DLC" : "locked");
		this.text.color = (ProgressManager.Instance.instances[this.index].dlcExlusive ? this.DlclockedColor : this.lockedColor);
		this.text.text = "???";
		this.contentLayout.text.color = this.lockedColor;
	}

	// Token: 0x06000FD5 RID: 4053 RVA: 0x000673C8 File Offset: 0x000655C8
	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!Application.isFocused)
		{
			return;
		}
		PauseManager.Instance.PlayMenuClip(PauseManager.Instance.genericMenuClip);
		if (ProgressManager.Instance.instances[this.index].dlcExlusive)
		{
			FloatingName.Instance.nameToShow = "DLC exclusive content";
		}
	}

	// Token: 0x06000FD6 RID: 4054 RVA: 0x00067418 File Offset: 0x00065618
	public void OnPointerExit(PointerEventData eventData)
	{
		if (!Application.isFocused)
		{
			return;
		}
		PauseManager.Instance.PlayMenuClip(PauseManager.Instance.genericMenuClip);
		if (ProgressManager.Instance.instances[this.index].dlcExlusive)
		{
			FloatingName.Instance.nameToShow = "";
		}
	}

	// Token: 0x04000E22 RID: 3618
	public int index;

	// Token: 0x04000E23 RID: 3619
	public int mapIndex;

	// Token: 0x04000E24 RID: 3620
	[SerializeField]
	private RawImage img;

	// Token: 0x04000E25 RID: 3621
	[SerializeField]
	private RawImage frame;

	// Token: 0x04000E26 RID: 3622
	[SerializeField]
	private Color unlockedColor;

	// Token: 0x04000E27 RID: 3623
	[SerializeField]
	private Color DlcunlockedColor;

	// Token: 0x04000E28 RID: 3624
	[SerializeField]
	private Color lockedColor;

	// Token: 0x04000E29 RID: 3625
	[SerializeField]
	private Color DlclockedColor;

	// Token: 0x04000E2A RID: 3626
	[SerializeField]
	private Color DlcFrameColor;

	// Token: 0x04000E2B RID: 3627
	[SerializeField]
	private Color DlcLockedTextColor;

	// Token: 0x04000E2C RID: 3628
	[SerializeField]
	private Color LockedTextColor;

	// Token: 0x04000E2D RID: 3629
	[SerializeField]
	private Color FrameColor;

	// Token: 0x04000E2E RID: 3630
	[SerializeField]
	private TextMeshProUGUI text;

	// Token: 0x04000E2F RID: 3631
	[SerializeField]
	private TextMeshProUGUI lockedText;

	// Token: 0x04000E30 RID: 3632
	private XpContentLayout contentLayout;
}
