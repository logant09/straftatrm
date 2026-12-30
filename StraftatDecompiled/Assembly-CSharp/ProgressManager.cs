using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x02000111 RID: 273
public class ProgressManager : MonoBehaviour, ISaveable
{
	// Token: 0x06000D57 RID: 3415 RVA: 0x0005A784 File Offset: 0x00058984
	private void Awake()
	{
		if (ProgressManager.Instance == null)
		{
			ProgressManager.Instance = this;
		}
		for (int i = 0; i < this.instances.Length; i++)
		{
			this.instances[i].index = i;
		}
		int num = SceneManager.sceneCountInBuildSettings - 6;
		string[] array = new string[num];
		for (int j = 0; j < num; j++)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(j + 6));
			array[j] = fileNameWithoutExtension;
		}
		List<string> list = new List<string>();
		list.AddRange(this.instances[0].maps);
		foreach (string text in this.instances[0].maps)
		{
			if (text.ToLower().EndsWith("_alt"))
			{
				list.Remove(text);
			}
		}
		foreach (string text2 in array)
		{
			if (text2.ToLower().EndsWith("_alt"))
			{
				list.Add(text2);
			}
		}
		this.instances[0].maps = list.ToArray();
	}

	// Token: 0x06000D58 RID: 3416 RVA: 0x0005A8A3 File Offset: 0x00058AA3
	private void Start()
	{
		this.pauseManager = PauseManager.Instance;
		base.StartCoroutine(this.BootupPopups());
		base.StartCoroutine(this.UIBootupCoroutine());
	}

	// Token: 0x06000D59 RID: 3417 RVA: 0x0005A8CA File Offset: 0x00058ACA
	private IEnumerator UIBootupCoroutine()
	{
		yield return new WaitForSeconds(0.1f);
		this.UIBootup();
		yield break;
	}

	// Token: 0x06000D5A RID: 3418 RVA: 0x0005A8D9 File Offset: 0x00058AD9
	private IEnumerator BootupPopups()
	{
		yield return new WaitForSeconds(2f);
		this.RunAllPopups();
		yield break;
	}

	// Token: 0x06000D5B RID: 3419 RVA: 0x0005A8E8 File Offset: 0x00058AE8
	private void Update()
	{
		this.HandleUIUpdate();
		if (!SceneMotor.Instance)
		{
			return;
		}
		if (!this.pauseManager.inMainMenu && !this.pauseManager.inVictoryMenu && !SceneMotor.Instance.testMap && this.xp <= 10000f)
		{
			this.xp += Time.deltaTime * 1.4f;
		}
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.N) && Application.isEditor)
		{
			this.xp = 30000f;
		}
		if (this.lastDLCState != SteamLobby.ownDlc0 && SteamLobby.ownDlc0)
		{
			this.lastDLCState = SteamLobby.ownDlc0;
			this.RunAllPopups();
		}
	}

	// Token: 0x06000D5C RID: 3420 RVA: 0x0005A9A0 File Offset: 0x00058BA0
	[ContextMenu("ActivatePopups")]
	public void RunAllPopups()
	{
		List<ProgressInstance> list = new List<ProgressInstance>();
		for (int i = 0; i < this.instances.Length; i++)
		{
			if ((float)this.instances[i].xpToUnlock <= this.xp)
			{
				list.Add(this.instances[i]);
			}
		}
		base.StartCoroutine(this.Popups(list));
		this.skipAll = false;
		foreach (XpContentInstance xpContentInstance in this.xpContentInstances)
		{
			xpContentInstance.UpdateUI();
		}
		MapsManager.Instance.UpdateUnlockedMaps();
		CosmeticsManager.Instance.UpdateUnlockable();
		Settings.Instance.mapsUnlocked = (float)MapsManager.Instance.unlockedMaps.Length;
	}

	// Token: 0x06000D5D RID: 3421 RVA: 0x0005AA70 File Offset: 0x00058C70
	private IEnumerator Popups(List<ProgressInstance> instancePopups)
	{
		int num;
		for (int i = 0; i < instancePopups.Count; i = num + 1)
		{
			if (!instancePopups[i].unlocked && (!instancePopups[i].dlcExlusive || SteamLobby.ownDlc0))
			{
				instancePopups[i].unlocked = true;
				this.unlocked[instancePopups[i].index] = true;
				if (instancePopups[i].cosmetic == null)
				{
					for (int j = 0; j < instancePopups[i].maps.Length; j = num + 1)
					{
						yield return base.StartCoroutine(this.GetPopup(instancePopups[i], instancePopups[i].index, j));
						num = j;
					}
				}
				else
				{
					yield return base.StartCoroutine(this.GetPopup(instancePopups[i], instancePopups[i].index, 0));
				}
			}
			else
			{
				yield return null;
			}
			num = i;
		}
		using (List<XpContentInstance>.Enumerator enumerator = this.xpContentInstances.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				XpContentInstance xpContentInstance = enumerator.Current;
				xpContentInstance.UpdateUI();
			}
			yield break;
		}
		yield break;
	}

	// Token: 0x06000D5E RID: 3422 RVA: 0x0005AA86 File Offset: 0x00058C86
	private IEnumerator GetPopup(ProgressInstance ins, int index, int mapIndex)
	{
		if (ins.cosmetic != null)
		{
			GameObject tempPopup = UnityEngine.Object.Instantiate<GameObject>(this.xpPopupPrefab, this.parentObject.position, Quaternion.identity, this.parentObject);
			XpPopupInstance popupScript = tempPopup.GetComponent<XpPopupInstance>();
			popupScript.index = index;
			yield return new WaitUntil(() => popupScript.clicked || this.skipAll);
			if (this.skipAll)
			{
				yield return new WaitForSeconds(0.01f);
			}
			UnityEngine.Object.Destroy(tempPopup);
			tempPopup = null;
		}
		else
		{
			GameObject tempPopup = UnityEngine.Object.Instantiate<GameObject>(this.xpPopupPrefab, this.parentObject.position, Quaternion.identity, this.parentObject);
			XpPopupInstance popupScript = tempPopup.GetComponent<XpPopupInstance>();
			popupScript.index = index;
			popupScript.mapIndex = mapIndex;
			yield return new WaitUntil(() => popupScript.clicked || this.skipAll);
			if (this.skipAll)
			{
				yield return new WaitForSeconds(0.01f);
			}
			UnityEngine.Object.Destroy(tempPopup);
			tempPopup = null;
		}
		SaveLoadSystem.Instance.Save();
		MapsManager.Instance.UpdateUnlockedMaps();
		CosmeticsManager.Instance.UpdateUnlockable();
		Settings.Instance.mapsUnlocked = (float)MapsManager.Instance.unlockedMaps.Length;
		yield break;
	}

	// Token: 0x06000D5F RID: 3423 RVA: 0x0005AAAC File Offset: 0x00058CAC
	private void UIBootup()
	{
		for (int i = 0; i < this.instances.Length; i++)
		{
			Vector3 position = Vector3.Lerp(this.firstPosition.position, this.lastPosition.position, (float)this.instances[i].xpToUnlock / (float)this.instances[this.instances.Length - 1].xpToUnlock);
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.verticalGroupPrefab, position, Quaternion.identity, this.contentArea);
			gameObject.GetComponent<XpContentLayout>().xpToUnlock = this.instances[i].xpToUnlock;
			if (this.instances[i].cosmetic != null)
			{
				UnityEngine.Object.Instantiate<GameObject>(this.xpContentPrefab, Vector3.zero, Quaternion.identity, gameObject.transform).GetComponent<XpContentInstance>().index = i;
			}
			else
			{
				for (int j = 0; j < this.instances[i].maps.Length; j++)
				{
					XpContentInstance component = UnityEngine.Object.Instantiate<GameObject>(this.xpContentPrefab, Vector3.zero, Quaternion.identity, gameObject.transform).GetComponent<XpContentInstance>();
					component.index = i;
					component.mapIndex = j;
				}
			}
		}
		foreach (XpContentInstance xpContentInstance in this.xpContentInstances)
		{
			xpContentInstance.UpdateUI();
		}
	}

	// Token: 0x06000D60 RID: 3424 RVA: 0x0005AC0C File Offset: 0x00058E0C
	private void HandleUIUpdate()
	{
		this.xpBarProgressImage.fillAmount = this.xp / (float)this.instances[this.instances.Length - 1].xpToUnlock;
		this.xpText.text = ((int)this.xp).ToString() + "/" + this.instances[this.instances.Length - 1].xpToUnlock.ToString();
	}

	// Token: 0x06000D61 RID: 3425 RVA: 0x0005AC84 File Offset: 0x00058E84
	public object SaveState()
	{
		return new ProgressManager.SaveData
		{
			xp = this.xp,
			unlocked = this.unlocked
		};
	}

	// Token: 0x06000D62 RID: 3426 RVA: 0x0005ACBC File Offset: 0x00058EBC
	public void LoadState(JContainer state)
	{
		ProgressManager.SaveData saveData = state.ToObject<ProgressManager.SaveData>();
		this.xp = saveData.xp;
		this.unlocked = saveData.unlocked;
		if (this.instances.Length != this.unlocked.Length)
		{
			Debug.LogError(string.Format("ProgressManager: Save data unlocked array length ({0}) does not match progress instances length ({1})", this.unlocked.Length, this.instances.Length));
			bool[] array = new bool[this.instances.Length];
			int num = Mathf.Min(this.instances.Length, this.unlocked.Length);
			for (int i = 0; i < num; i++)
			{
				array[i] = this.unlocked[i];
			}
			this.unlocked = array;
		}
		for (int j = 0; j < this.instances.Length; j++)
		{
			if (!this.instances[j].dlcExlusive || SteamLobby.ownDlc0)
			{
				this.instances[j].unlocked = this.unlocked[j];
			}
		}
	}

	// Token: 0x04000B69 RID: 2921
	private float xpTimer;

	// Token: 0x04000B6A RID: 2922
	public float xp;

	// Token: 0x04000B6B RID: 2923
	[SerializeField]
	private GameObject xpPopupPrefab;

	// Token: 0x04000B6C RID: 2924
	public ProgressInstance[] instances;

	// Token: 0x04000B6D RID: 2925
	public bool[] unlocked;

	// Token: 0x04000B6E RID: 2926
	private PauseManager pauseManager;

	// Token: 0x04000B6F RID: 2927
	[Space]
	[SerializeField]
	private Transform parentObject;

	// Token: 0x04000B70 RID: 2928
	[SerializeField]
	private Transform contentArea;

	// Token: 0x04000B71 RID: 2929
	[SerializeField]
	private Transform firstPosition;

	// Token: 0x04000B72 RID: 2930
	[SerializeField]
	private Transform lastPosition;

	// Token: 0x04000B73 RID: 2931
	[SerializeField]
	private Image xpBarProgressImage;

	// Token: 0x04000B74 RID: 2932
	[SerializeField]
	private GameObject xpContentPrefab;

	// Token: 0x04000B75 RID: 2933
	[SerializeField]
	private GameObject verticalGroupPrefab;

	// Token: 0x04000B76 RID: 2934
	[SerializeField]
	private TextMeshProUGUI xpText;

	// Token: 0x04000B77 RID: 2935
	[HideInInspector]
	public List<XpContentInstance> xpContentInstances = new List<XpContentInstance>();

	// Token: 0x04000B78 RID: 2936
	public static ProgressManager Instance;

	// Token: 0x04000B79 RID: 2937
	public bool skipAll;

	// Token: 0x04000B7A RID: 2938
	private bool lastDLCState;

	// Token: 0x02000112 RID: 274
	[Serializable]
	private struct SaveData
	{
		// Token: 0x04000B7B RID: 2939
		public float xp;

		// Token: 0x04000B7C RID: 2940
		public bool[] unlocked;
	}
}
