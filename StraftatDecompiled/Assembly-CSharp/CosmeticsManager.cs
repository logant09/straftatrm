using System;
using System.Collections;
using Newtonsoft.Json.Linq;
using UnityEngine;

// Token: 0x02000055 RID: 85
public class CosmeticsManager : MonoBehaviour, ISaveable
{
	// Token: 0x060003D1 RID: 977 RVA: 0x0001C62A File Offset: 0x0001A82A
	private void Awake()
	{
		if (CosmeticsManager.Instance == null)
		{
			CosmeticsManager.Instance = this;
			return;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x0001C64C File Offset: 0x0001A84C
	private void Start()
	{
		this.hatsChildren = this.hatsParent.GetComponentsInChildren<CosmeticInstance>();
		this.hats = new GameObject[this.hatsChildren.Length];
		for (int i = 0; i < this.hats.Length; i++)
		{
			this.hats[i] = this.hatsChildren[i].hat;
			this.hatsChildren[i].index = i;
		}
		this.suitsChildren = this.suitsParent.GetComponentsInChildren<CosmeticInstance>();
		this.cigsChildren = this.cigsParent.GetComponentsInChildren<CosmeticInstance>();
		base.StartCoroutine(this.DressAboubi());
		Debug.Log(string.Format("DLC Status: DLC0: {0}, DLC1: {1}", SteamLobby.ownDlc0, SteamLobby.ownDlc1));
	}

	// Token: 0x060003D3 RID: 979 RVA: 0x0001C708 File Offset: 0x0001A908
	public void UpdateUnlockable()
	{
		ProgressManager instance = ProgressManager.Instance;
		foreach (ProgressInstance progressInstance in instance.instances)
		{
			if (progressInstance.cosmetic != null && (float)progressInstance.xpToUnlock <= instance.xp)
			{
				progressInstance.cosmetic.Unlock();
			}
		}
	}

	// Token: 0x060003D4 RID: 980 RVA: 0x0001C75C File Offset: 0x0001A95C
	private IEnumerator DressAboubi()
	{
		yield return new WaitForSeconds(1f);
		this.LoadDress();
		yield break;
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x0001C76B File Offset: 0x0001A96B
	[ContextMenu("Load Dress")]
	private void LoadDress()
	{
		this.ChangeDress(this.suitsChildren[this.suitIndex]);
		this.ChangeDress(this.hatsChildren[this.hatIndex]);
		this.ChangeDress(this.cigsChildren[this.cigIndex]);
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x0001C7A6 File Offset: 0x0001A9A6
	private void Update()
	{
		if (PauseManager.Instance.inMainMenu && !this.inMenu)
		{
			this.inMenu = true;
			base.StartCoroutine(this.DressAboubi());
			return;
		}
		if (!PauseManager.Instance.inMainMenu)
		{
			this.inMenu = false;
		}
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x0001C7E4 File Offset: 0x0001A9E4
	public void ChangeDress(CosmeticInstance cosmeticInstance)
	{
		if (cosmeticInstance.isHat)
		{
			this.currenthat = cosmeticInstance.hat;
			this.hatIndex = cosmeticInstance.index;
		}
		else if (cosmeticInstance.isCig)
		{
			this.currentcigIndex = cosmeticInstance.index;
			this.cigIndex = cosmeticInstance.index;
		}
		else
		{
			this.currentsuitIndex = cosmeticInstance.index;
			this.suitIndex = cosmeticInstance.index;
		}
		this.hatIndex = (this.hatIndex + this.hatsChildren.Length) % this.hatsChildren.Length;
		this.suitIndex = (this.suitIndex + this.suitsChildren.Length) % this.suitsChildren.Length;
		this.cigIndex = (this.cigIndex + this.cigsChildren.Length) % this.cigsChildren.Length;
		AboubiPreview.Instance.ChangeDress(this.hatsChildren[this.hatIndex].hat, this.mats[this.suitIndex], this.cigs[this.cigIndex]);
		if (LobbyController.Instance.LocalPlayerController != null)
		{
			LobbyController.Instance.LocalPlayerController.DressAboubi(this.currenthat, this.currentsuitIndex, this.currentcigIndex, LobbyController.Instance.LocalPlayerController.PlayerId);
		}
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x0001C920 File Offset: 0x0001AB20
	public object SaveState()
	{
		return new CosmeticsManager.SaveData
		{
			hatIndexSaved = this.hatIndex,
			suitIndexSaved = this.suitIndex,
			cigIndexSaved = this.cigIndex
		};
	}

	// Token: 0x060003D9 RID: 985 RVA: 0x0001C964 File Offset: 0x0001AB64
	public void LoadState(JContainer state)
	{
		CosmeticsManager.SaveData saveData = state.ToObject<CosmeticsManager.SaveData>();
		this.hatIndex = saveData.hatIndexSaved;
		this.suitIndex = saveData.suitIndexSaved;
		this.cigIndex = saveData.cigIndexSaved;
	}

	// Token: 0x04000412 RID: 1042
	public static CosmeticsManager Instance;

	// Token: 0x04000413 RID: 1043
	[SerializeField]
	private Transform suitsParent;

	// Token: 0x04000414 RID: 1044
	[SerializeField]
	private Transform hatsParent;

	// Token: 0x04000415 RID: 1045
	[SerializeField]
	private Transform cigsParent;

	// Token: 0x04000416 RID: 1046
	public Material[] mats;

	// Token: 0x04000417 RID: 1047
	public Material[] fparmsMats;

	// Token: 0x04000418 RID: 1048
	public GameObject[] hats;

	// Token: 0x04000419 RID: 1049
	public GameObject[] cigs;

	// Token: 0x0400041A RID: 1050
	public int suitIndex;

	// Token: 0x0400041B RID: 1051
	public int hatIndex;

	// Token: 0x0400041C RID: 1052
	public int cigIndex;

	// Token: 0x0400041D RID: 1053
	private CosmeticInstance[] suitsChildren;

	// Token: 0x0400041E RID: 1054
	private CosmeticInstance[] hatsChildren;

	// Token: 0x0400041F RID: 1055
	private CosmeticInstance[] cigsChildren;

	// Token: 0x04000420 RID: 1056
	private bool inMenu;

	// Token: 0x04000421 RID: 1057
	private bool activate;

	// Token: 0x04000422 RID: 1058
	public GameObject currenthat;

	// Token: 0x04000423 RID: 1059
	public int currentsuitIndex;

	// Token: 0x04000424 RID: 1060
	public int currentcigIndex;

	// Token: 0x02000056 RID: 86
	[Serializable]
	private struct SaveData
	{
		// Token: 0x04000425 RID: 1061
		public int hatIndexSaved;

		// Token: 0x04000426 RID: 1062
		public int suitIndexSaved;

		// Token: 0x04000427 RID: 1063
		public int cigIndexSaved;
	}
}
