using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000168 RID: 360
public class XpPopupInstance : MonoBehaviour
{
	// Token: 0x06000FDA RID: 4058 RVA: 0x0006748C File Offset: 0x0006568C
	private void Start()
	{
		SoundManager.Instance.PlaySound(this.spawnSfx);
		this.tempVfx = UnityEngine.Object.Instantiate<GameObject>(this.spawnVfx, GameObject.Find("XpPopupVfxPos").transform.position, Quaternion.identity);
		if (ProgressManager.Instance.instances[this.index].dlcExlusive)
		{
			this.dlcText.text = "DLC";
		}
		if (ProgressManager.Instance.instances[this.index].cosmetic != null)
		{
			this.titleText.text = "New Hat";
			this.img.texture = ProgressManager.Instance.instances[this.index].cosmetic.sprite.texture;
			this.text.text = ProgressManager.Instance.instances[this.index].cosmetic.cosmeticName;
			this.challengeText.text = (ProgressManager.Instance.instances[this.index].cosmetic.unlockWithXp ? ("Gain " + ProgressManager.Instance.instances[this.index].xpToUnlock.ToString() + " xp") : ProgressManager.Instance.instances[this.index].cosmetic.challengeDescription);
			return;
		}
		this.titleText.text = "New Map";
		this.text.text = ProgressManager.Instance.instances[this.index].maps[this.mapIndex];
		this.challengeText.text = "Gain " + ProgressManager.Instance.instances[this.index].xpToUnlock.ToString() + " xp";
		if (!Application.isEditor)
		{
			this.img.texture = (Texture2D)Resources.Load("MapSprites/" + this.text.text, typeof(Texture2D));
		}
	}

	// Token: 0x06000FDB RID: 4059 RVA: 0x00067695 File Offset: 0x00065895
	private void OnDisable()
	{
		if (this.tempVfx != null)
		{
			UnityEngine.Object.Destroy(this.tempVfx);
		}
	}

	// Token: 0x06000FDC RID: 4060 RVA: 0x000676B0 File Offset: 0x000658B0
	public void PassPopup()
	{
		this.clicked = true;
	}

	// Token: 0x06000FDD RID: 4061 RVA: 0x000676B9 File Offset: 0x000658B9
	public void SkipAll()
	{
		ProgressManager.Instance.skipAll = true;
	}

	// Token: 0x04000E33 RID: 3635
	public int index;

	// Token: 0x04000E34 RID: 3636
	public int mapIndex;

	// Token: 0x04000E35 RID: 3637
	public bool clicked;

	// Token: 0x04000E36 RID: 3638
	[SerializeField]
	private RawImage img;

	// Token: 0x04000E37 RID: 3639
	[SerializeField]
	private TextMeshProUGUI text;

	// Token: 0x04000E38 RID: 3640
	[SerializeField]
	private TextMeshProUGUI challengeText;

	// Token: 0x04000E39 RID: 3641
	[SerializeField]
	private TextMeshProUGUI titleText;

	// Token: 0x04000E3A RID: 3642
	[SerializeField]
	private TextMeshProUGUI dlcText;

	// Token: 0x04000E3B RID: 3643
	[SerializeField]
	private GameObject spawnVfx;

	// Token: 0x04000E3C RID: 3644
	[SerializeField]
	private AudioClip spawnSfx;

	// Token: 0x04000E3D RID: 3645
	private GameObject tempVfx;
}
