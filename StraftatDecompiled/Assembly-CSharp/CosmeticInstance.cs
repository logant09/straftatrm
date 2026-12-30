using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x02000054 RID: 84
public class CosmeticInstance : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	// Token: 0x060003C9 RID: 969 RVA: 0x0001C358 File Offset: 0x0001A558
	private void Start()
	{
		base.transform.Find("Image").GetComponent<Image>().sprite = this.sprite;
		this.img = base.transform.Find("Image").GetComponent<Image>();
		this.button = base.GetComponent<Button>();
		if (this.unlockWithXp)
		{
			foreach (ProgressInstance progressInstance in ProgressManager.Instance.instances)
			{
				if (progressInstance.cosmetic != null && progressInstance.cosmetic == this)
				{
					this.challengeDescription = "Reach " + progressInstance.xpToUnlock.ToString() + " xp to unlock";
				}
			}
		}
		this.img.color = (this.acquired ? this.unlockedColor : this.lockedColor);
		if (SteamLobby.ownDlc0 && this.unlockWithDlc)
		{
			this.Unlock();
		}
		if (SteamLobby.ownDlc1 && this.unlockWithSupporterDlc)
		{
			this.Unlock();
		}
	}

	// Token: 0x060003CA RID: 970 RVA: 0x0001C458 File Offset: 0x0001A658
	private void OnEnable()
	{
		if (SteamLobby.ownDlc0 && this.unlockWithDlc)
		{
			this.Unlock();
		}
		if (SteamLobby.ownDlc1 && this.unlockWithSupporterDlc)
		{
			this.Unlock();
		}
	}

	// Token: 0x060003CB RID: 971 RVA: 0x0001C484 File Offset: 0x0001A684
	public void ChangeDress()
	{
		CosmeticsManager.Instance.ChangeDress(this);
	}

	// Token: 0x060003CC RID: 972 RVA: 0x0001C494 File Offset: 0x0001A694
	private void Update()
	{
		this.button.interactable = this.acquired;
		if (this.img != null)
		{
			this.img.color = (this.acquired ? this.unlockedColor : this.lockedColor);
		}
	}

	// Token: 0x060003CD RID: 973 RVA: 0x0001C4E1 File Offset: 0x0001A6E1
	public void Unlock()
	{
		this.acquired = true;
	}

	// Token: 0x060003CE RID: 974 RVA: 0x0001C4EC File Offset: 0x0001A6EC
	public void OnPointerEnter(PointerEventData eventData)
	{
		if (this.unlockWithSupporterDlc)
		{
			if (!this.acquired)
			{
				FloatingName.Instance.nameToShow = "Get the Supporter Edition DLC !";
				return;
			}
			if (this.isHat)
			{
				FloatingName.Instance.nameToShow = "Supporter DLC Hat unlocked !";
				return;
			}
			if (this.isCig)
			{
				FloatingName.Instance.nameToShow = "Supporter DLC Cig unlocked !";
				return;
			}
			FloatingName.Instance.nameToShow = "Supporter DLC Suit unlocked !";
			return;
		}
		else if (this.unlockWithDlc)
		{
			if (!this.acquired)
			{
				FloatingName.Instance.nameToShow = "Get the DLC !";
				return;
			}
			if (this.isHat)
			{
				FloatingName.Instance.nameToShow = "DLC Hat unlocked !";
				return;
			}
			if (this.isCig)
			{
				FloatingName.Instance.nameToShow = "DLC Cig unlocked !";
				return;
			}
			FloatingName.Instance.nameToShow = "DLC Suit unlocked !";
			return;
		}
		else
		{
			if (!this.acquired)
			{
				FloatingName.Instance.nameToShow = this.challengeDescription;
				return;
			}
			FloatingName.Instance.nameToShow = ((this.challengeDescription != "") ? ("<s>" + this.challengeDescription + "</s> Done!") : "");
			return;
		}
	}

	// Token: 0x060003CF RID: 975 RVA: 0x0001C60A File Offset: 0x0001A80A
	public void OnPointerExit(PointerEventData eventData)
	{
		FloatingName.Instance.nameToShow = "";
	}

	// Token: 0x04000402 RID: 1026
	public bool isHat = true;

	// Token: 0x04000403 RID: 1027
	public bool isCig;

	// Token: 0x04000404 RID: 1028
	public GameObject hat;

	// Token: 0x04000405 RID: 1029
	private Button button;

	// Token: 0x04000406 RID: 1030
	public Sprite sprite;

	// Token: 0x04000407 RID: 1031
	public bool acquired;

	// Token: 0x04000408 RID: 1032
	private Image img;

	// Token: 0x04000409 RID: 1033
	[Space]
	public string challengeDescription;

	// Token: 0x0400040A RID: 1034
	[Space]
	public string cosmeticName;

	// Token: 0x0400040B RID: 1035
	[Space]
	public int index;

	// Token: 0x0400040C RID: 1036
	[Space]
	public bool unlockWithXp;

	// Token: 0x0400040D RID: 1037
	public bool unlockWithDlc;

	// Token: 0x0400040E RID: 1038
	public bool unlockWithSupporterDlc;

	// Token: 0x0400040F RID: 1039
	public bool unlockWithChallenge;

	// Token: 0x04000410 RID: 1040
	[Space]
	[SerializeField]
	private Color unlockedColor;

	// Token: 0x04000411 RID: 1041
	[SerializeField]
	private Color lockedColor;
}
