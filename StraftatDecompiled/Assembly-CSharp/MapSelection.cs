using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020000F6 RID: 246
public class MapSelection : MonoBehaviour
{
	// Token: 0x06000C7B RID: 3195 RVA: 0x000564F2 File Offset: 0x000546F2
	private void Awake()
	{
		MapSelection.Instance = this;
	}

	// Token: 0x06000C7C RID: 3196 RVA: 0x000564FA File Offset: 0x000546FA
	private void Start()
	{
		if (this.sceneInstances.Length != MapsManager.Instance.unlockedMaps.Length)
		{
			this.PopulateMaps();
		}
	}

	// Token: 0x06000C7D RID: 3197 RVA: 0x000564FA File Offset: 0x000546FA
	private void LateUpdate()
	{
		if (this.sceneInstances.Length != MapsManager.Instance.unlockedMaps.Length)
		{
			this.PopulateMaps();
		}
	}

	// Token: 0x06000C7E RID: 3198 RVA: 0x00056518 File Offset: 0x00054718
	public void PopulateMaps()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			UnityEngine.Object.Destroy(base.transform.GetChild(i).gameObject);
		}
		this.sceneNames = new string[MapsManager.Instance.unlockedMaps.Length];
		for (int j = 0; j < MapsManager.Instance.unlockedMaps.Length; j++)
		{
			int num = MapsManager.Instance.unlockedMaps[j];
			this.sceneNames[j] = MapsManager.Instance.allMaps[num].mapName;
		}
		Array.Sort<string>(this.sceneNames);
		this.sceneInstances = new SelectSceneInstance[this.sceneNames.Length];
		for (int k = 0; k < this.sceneNames.Length; k++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.sceneInstance, base.transform.position, Quaternion.identity, base.transform);
			this.sceneInstances[k] = gameObject.GetComponent<SelectSceneInstance>();
			this.sceneInstances[k].sceneName = this.sceneNames[k];
			this.sceneInstances[k].UpdateUI();
			this.sceneInstances[k].mapSelectionScript = this;
		}
	}

	// Token: 0x06000C7F RID: 3199 RVA: 0x00056638 File Offset: 0x00054838
	public void InitiateMaps()
	{
		this.SelectAll();
		MapsManager.Instance.LoadActivePlaylist();
	}

	// Token: 0x06000C80 RID: 3200 RVA: 0x0005664C File Offset: 0x0005484C
	public void LoadScenes(string[] tempscenes)
	{
		this.loadPlaylistPanel.SetActive(false);
		SelectSceneInstance[] array = this.sceneInstances;
		for (int i = 0; i < array.Length; i++)
		{
			SelectSceneInstance selectSceneInstance = array[i];
			bool state = tempscenes.Any((string sceneName) => selectSceneInstance.sceneName == sceneName);
			selectSceneInstance.SetState(state);
		}
		this.UpdateScenes();
	}

	// Token: 0x06000C81 RID: 3201 RVA: 0x000566B0 File Offset: 0x000548B0
	public void UpdateScenes()
	{
		this.sceneMotor = SceneMotor.Instance;
		this.sceneMotor.PlayListMaps.Clear();
		for (int i = 0; i < this.sceneInstances.Length; i++)
		{
			if (this.sceneInstances[i].selected)
			{
				this.sceneMotor.PlayListMaps.Add(this.sceneInstances[i].sceneName);
			}
		}
		List<string> list = new List<string>(this.sceneMotor.PlayListMaps);
		this.sceneMotor.Shuffle(list);
		this.sceneMotor.PlayListMapsQueue.Clear();
		foreach (string item in list)
		{
			this.sceneMotor.PlayListMapsQueue.Enqueue(item);
		}
	}

	// Token: 0x06000C82 RID: 3202 RVA: 0x00056790 File Offset: 0x00054990
	public void SelectAll()
	{
		SelectSceneInstance[] array = this.sceneInstances;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetState(true);
		}
		this.UpdateScenes();
	}

	// Token: 0x06000C83 RID: 3203 RVA: 0x000567C4 File Offset: 0x000549C4
	public void DeselectAll()
	{
		SelectSceneInstance[] array = this.sceneInstances;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetState(false);
		}
		this.UpdateScenes();
	}

	// Token: 0x06000C84 RID: 3204 RVA: 0x000567F8 File Offset: 0x000549F8
	public void AddPlaylistFromSelection()
	{
		List<SelectSceneInstance> list = new List<SelectSceneInstance>();
		foreach (SelectSceneInstance selectSceneInstance in this.sceneInstances)
		{
			if (selectSceneInstance.selected)
			{
				list.Add(selectSceneInstance);
			}
		}
		string[] array2 = new string[list.Count];
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j] = list[j].sceneName;
		}
		MatchLogs.Instance.WriteLocalLog(string.Format("Created Playlist n°{0} from selection", MapsManager.Instance.Playlists.Count));
		MapsManager.Instance.AddPlaylist(array2, string.Format("Playlist n°{0}", MapsManager.Instance.Playlists.Count));
	}

	// Token: 0x04000A68 RID: 2664
	public static MapSelection Instance;

	// Token: 0x04000A69 RID: 2665
	public SceneMotor sceneMotor;

	// Token: 0x04000A6A RID: 2666
	private SelectSceneInstance[] sceneInstances = Array.Empty<SelectSceneInstance>();

	// Token: 0x04000A6B RID: 2667
	[SerializeField]
	private string[] sceneNames;

	// Token: 0x04000A6C RID: 2668
	[SerializeField]
	private GameObject sceneInstance;

	// Token: 0x04000A6D RID: 2669
	[Space]
	[SerializeField]
	private GameObject loadPlaylistPanel;

	// Token: 0x04000A6E RID: 2670
	private bool haveInitiated;
}
