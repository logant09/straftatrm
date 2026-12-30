using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

// Token: 0x020000FA RID: 250
public class MapsManager : MonoBehaviour, ISaveable
{
	// Token: 0x06000C8A RID: 3210 RVA: 0x000568F4 File Offset: 0x00054AF4
	private void Awake()
	{
		if (MapsManager.Instance == null)
		{
			MapsManager.Instance = this;
		}
		else if (MapsManager.Instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		if (MapsManager.Presets == null)
		{
			MapsManager.Presets = Resources.LoadAll<PlaylistPreset>("PlaylistPresets");
		}
	}

	// Token: 0x06000C8B RID: 3211 RVA: 0x00056944 File Offset: 0x00054B44
	private void Start()
	{
		this.ProgressManager = ProgressManager.Instance;
		this.InitMaps();
		SaveLoadSystem.Instance.Load();
		this.ChangePicture(null, "");
		if (this.Playlists.Count == 0)
		{
			this.AddPresetPlaylists();
		}
		this.UpdatePlaylists(false);
	}

	// Token: 0x06000C8C RID: 3212 RVA: 0x00056994 File Offset: 0x00054B94
	public void InitMaps()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (ProgressInstance progressInstance in this.ProgressManager.instances)
		{
			if (progressInstance.dlcExlusive)
			{
				list2.AddRange(progressInstance.maps);
			}
			if (!progressInstance.unlocked)
			{
				list.AddRange(progressInstance.maps);
			}
		}
		this.allMaps = new Map[SceneManager.sceneCountInBuildSettings - 6];
		for (int j = 0; j < this.allMaps.Length; j++)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(j + 6));
			bool flag = fileNameWithoutExtension.ToLower().EndsWith("_alt");
			Map map = new Map
			{
				index = j,
				mapName = fileNameWithoutExtension,
				isDlcExclusive = (list2.Contains(fileNameWithoutExtension) || flag),
				isAltMap = flag,
				isSelected = false,
				isUnlocked = !list.Contains(fileNameWithoutExtension),
				mapInstance = null
			};
			if (!SteamLobby.ownDlc0 && map.isDlcExclusive)
			{
				map.isUnlocked = false;
			}
			this.allMaps[j] = map;
			this.allMapsDict.Add(map.mapName, map);
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.mapInstance, this.standardMapParent.position, Quaternion.identity, this.standardMapParent);
			map.mapInstance = gameObject.GetComponent<MapInstance>();
			map.mapInstance.name = map.mapName;
			map.mapInstance.selected = map.isSelected;
			gameObject.SetActive(map.isUnlocked);
		}
		this.SortMapsFromMapInstanceName();
		List<int> list3 = new List<int>();
		foreach (Map map2 in this.allMaps)
		{
			if (map2.isUnlocked)
			{
				list3.Add(map2.index);
			}
		}
		this.unlockedMaps = list3.ToArray();
	}

	// Token: 0x06000C8D RID: 3213 RVA: 0x00056B8C File Offset: 0x00054D8C
	public void UpdateUnlockedMaps()
	{
		List<string> list = new List<string>();
		foreach (ProgressInstance progressInstance in this.ProgressManager.instances)
		{
			if (!SteamLobby.ownDlc0 && progressInstance.dlcExlusive)
			{
				list.AddRange(progressInstance.maps);
			}
			if (!progressInstance.unlocked)
			{
				list.AddRange(progressInstance.maps);
			}
		}
		List<int> list2 = new List<int>();
		for (int j = 0; j < this.allMaps.Length; j++)
		{
			Map map = this.allMaps[j];
			map.isUnlocked = !list.Contains(map.mapName);
			map.mapInstance.gameObject.SetActive(map.isUnlocked);
			if (map.isUnlocked)
			{
				list2.Add(map.index);
			}
		}
		this.unlockedMaps = list2.ToArray();
	}

	// Token: 0x06000C8E RID: 3214 RVA: 0x00056C6A File Offset: 0x00054E6A
	public void OpenFirstPlaylist()
	{
		if (this.playlistParent.childCount > 0 && this.selectedMapParent.childCount == 0)
		{
			this.playlistParent.GetComponentsInChildren<PlaylistInstance>()[0].OpenPlaylist();
		}
	}

	// Token: 0x06000C8F RID: 3215 RVA: 0x00056C99 File Offset: 0x00054E99
	public void AddPlaylist(string[] tempPlaylist, string n)
	{
		this.Playlists.Add(new Playlist(n, tempPlaylist, false));
		this.UpdatePlaylists(true);
	}

	// Token: 0x06000C90 RID: 3216 RVA: 0x00056CB8 File Offset: 0x00054EB8
	public void DupePlaylist(int i)
	{
		Playlist playlist = this.Playlists[i];
		Playlist item = new Playlist(playlist.Name + " - copy", playlist.Maps, false);
		this.Playlists.Add(item);
		this.UpdatePlaylists(true);
	}

	// Token: 0x06000C91 RID: 3217 RVA: 0x00056D02 File Offset: 0x00054F02
	public void ResetActivePlaylist()
	{
		this.activePlaylistIndex = -1;
		this.SetActivePlaylist(this.activePlaylistIndex);
	}

	// Token: 0x06000C92 RID: 3218 RVA: 0x00056D18 File Offset: 0x00054F18
	public void SetActivePlaylistFromSelectedItem()
	{
		if (this.selectedPlaylistIndex >= this.Playlists.Count || this.selectedPlaylistIndex < 0)
		{
			PauseManager.Instance.WriteOfflineLog("Please open a playlist");
			return;
		}
		this.activePlaylistIndex = this.selectedPlaylistIndex;
		this.SetActivePlaylist(this.activePlaylistIndex);
		SaveLoadSystem.Instance.Save();
	}

	// Token: 0x06000C93 RID: 3219 RVA: 0x00056D74 File Offset: 0x00054F74
	public void SetActivePlaylist(int index)
	{
		if (index >= this.Playlists.Count)
		{
			index = -1;
		}
		if (index < 0)
		{
			this.activePlaylistText.text = "all maps";
		}
		else
		{
			this.activePlaylistText.text = this.Playlists[index].Name;
		}
		if (SceneMotor.Instance)
		{
			this.LoadActivePlaylist();
		}
	}

	// Token: 0x06000C94 RID: 3220 RVA: 0x00056DD6 File Offset: 0x00054FD6
	public void LoadActivePlaylist()
	{
		if (this.activePlaylistIndex < 0 || this.activePlaylistIndex >= this.Playlists.Count)
		{
			return;
		}
		MapSelection.Instance.LoadScenes(this.Playlists[this.activePlaylistIndex].Maps);
	}

	// Token: 0x06000C95 RID: 3221 RVA: 0x00056E18 File Offset: 0x00055018
	public void AddPlaylistWithoutUpdate(string[] tempPlaylist, string n)
	{
		Playlist item = new Playlist(n, tempPlaylist, false);
		this.Playlists.Add(item);
	}

	// Token: 0x06000C96 RID: 3222 RVA: 0x00056E3A File Offset: 0x0005503A
	public void RemovePlaylist(int i)
	{
		this.Playlists.RemoveAt(i);
		this.UpdatePlaylists(false);
	}

	// Token: 0x06000C97 RID: 3223 RVA: 0x00056E50 File Offset: 0x00055050
	public void CreatePlaylist()
	{
		Playlist item = new Playlist("Playlist n°" + (this.Playlists.Count + 1).ToString(), Array.Empty<string>(), false);
		this.Playlists.Add(item);
		this.UpdatePlaylists(true);
	}

	// Token: 0x06000C98 RID: 3224 RVA: 0x00056E9C File Offset: 0x0005509C
	public void UpdateLoadLists()
	{
		int childCount = this.playListLoadButtonParent.childCount;
		for (int i = 0; i < childCount; i++)
		{
			UnityEngine.Object.Destroy(this.playListLoadButtonParent.GetChild(i).gameObject);
		}
		for (int j = 0; j < this.Playlists.Count; j++)
		{
			LoadListInstance component = UnityEngine.Object.Instantiate<GameObject>(this.loadPlayListInstance, this.playListLoadButtonParent.position, Quaternion.identity, this.playListLoadButtonParent).GetComponent<LoadListInstance>();
			component.maps = this.Playlists[j].Maps.ToList<string>();
			component.name = this.Playlists[j].Name;
			component.index = j;
		}
	}

	// Token: 0x06000C99 RID: 3225 RVA: 0x00056F4C File Offset: 0x0005514C
	public void UpdatePlaylists(bool hasCreatedNewPlaylist)
	{
		int childCount = this.playlistParent.childCount;
		for (int i = 0; i < childCount; i++)
		{
			UnityEngine.Object.Destroy(this.playlistParent.GetChild(i).gameObject);
		}
		for (int j = 0; j < this.Playlists.Count; j++)
		{
			PlaylistInstance component = UnityEngine.Object.Instantiate<GameObject>(this.playlistInstance, this.playlistParent.position, Quaternion.identity, this.playlistParent).GetComponent<PlaylistInstance>();
			component.name = this.Playlists[j].Name;
			component.index = j;
			if (hasCreatedNewPlaylist && j == this.Playlists.Count - 1)
			{
				this.scrollRect.verticalNormalizedPosition = 0f;
				this.scrollRect.verticalNormalizedPosition = 0f;
				component.GetComponent<PlaylistInstance>().button.Select();
				component.GetComponent<PlaylistInstance>().OpenPlaylist();
			}
		}
		SaveLoadSystem.Instance.Save();
	}

	// Token: 0x06000C9A RID: 3226 RVA: 0x00057040 File Offset: 0x00055240
	public void PopulateMapsFromPlayList(int playListIndex)
	{
		this.selectedMaps.Clear();
		foreach (Map map in this.allMaps)
		{
			map.isSelected = false;
			map.mapInstance.selected = false;
			map.mapInstance.UpdateUI();
		}
		foreach (string key in this.Playlists[playListIndex].Maps)
		{
			Map map2;
			if (this.allMapsDict.TryGetValue(key, out map2) && (SteamLobby.ownDlc0 || !map2.isDlcExclusive) && map2.isUnlocked)
			{
				map2.isSelected = true;
				map2.mapInstance.selected = true;
				map2.mapInstance.UpdateUI();
				this.selectedMaps.Add(map2.index);
			}
		}
		this.SortMapsFromMapInstanceName();
	}

	// Token: 0x06000C9B RID: 3227 RVA: 0x00057114 File Offset: 0x00055314
	public void ChangeMapsState(string mapName)
	{
		Map map = this.allMapsDict[mapName];
		map.isSelected = !map.isSelected;
		map.mapInstance.selected = map.isSelected;
		if (map.isSelected)
		{
			this.selectedMaps.Add(map.index);
		}
		else
		{
			this.selectedMaps.Remove(map.index);
		}
		this.SortMapsFromMapInstanceName();
		this.Playlists[this.selectedPlaylistIndex].Maps = (from i in this.selectedMaps
		select this.allMaps[i].mapName).ToArray<string>();
		SaveLoadSystem.Instance.Save();
	}

	// Token: 0x06000C9C RID: 3228 RVA: 0x000571C0 File Offset: 0x000553C0
	public void ChangePicture(Texture2D sprite, string txt)
	{
		if (sprite == null)
		{
			this.mapPreviewImage.enabled = false;
			this.mapText.text = "";
			return;
		}
		this.mapPreviewImage.enabled = true;
		this.mapPreviewImage.texture = sprite;
		this.mapText.text = txt;
	}

	// Token: 0x06000C9D RID: 3229 RVA: 0x00057218 File Offset: 0x00055418
	private void Update()
	{
		if (!PauseManager.Instance.inMainMenu)
		{
			this.MenuTrigger = true;
		}
		if (PauseManager.Instance.inMainMenu && this.MenuTrigger && !this.inExplorationMap)
		{
			this.inExplorationMap = false;
			this.MenuTrigger = false;
			this.ReturnToMenu();
		}
	}

	// Token: 0x06000C9E RID: 3230 RVA: 0x00057268 File Offset: 0x00055468
	private void ReturnToMenu()
	{
		this.UpdatePlaylists(false);
	}

	// Token: 0x06000C9F RID: 3231 RVA: 0x00057274 File Offset: 0x00055474
	public void SortMapsFromMapInstanceName()
	{
		List<MapInstance> list = new List<MapInstance>();
		List<MapInstance> list2 = new List<MapInstance>();
		List<MapInstance> list3 = new List<MapInstance>();
		List<MapInstance> list4 = new List<MapInstance>();
		List<Map> list5 = (from map in this.allMaps
		orderby map.mapName
		select map).ToList<Map>();
		string text = this.selectedMapsSearchText.text.ToLower();
		string text2 = this.unselectedMapsSearchInput.text.ToLower();
		foreach (Map map2 in list5)
		{
			if (map2.isSelected)
			{
				list4.Add(map2.mapInstance);
				if (map2.isUnlocked)
				{
					bool active = text == "" || map2.mapName.ToLower().Contains(text);
					map2.mapInstance.gameObject.SetActive(active);
				}
			}
			else
			{
				if (map2.isAltMap)
				{
					list2.Add(map2.mapInstance);
				}
				else if (map2.isDlcExclusive)
				{
					list3.Add(map2.mapInstance);
				}
				else
				{
					list.Add(map2.mapInstance);
				}
				if (map2.isUnlocked)
				{
					bool active2 = text2 == "" || map2.mapName.ToLower().Contains(text2);
					map2.mapInstance.gameObject.SetActive(active2);
				}
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			MapInstance mapInstance = list[i];
			mapInstance.transform.SetParent(this.standardMapParent);
			mapInstance.transform.SetSiblingIndex(i);
		}
		for (int j = 0; j < list2.Count; j++)
		{
			MapInstance mapInstance2 = list2[j];
			mapInstance2.transform.SetParent(this.altMapParent);
			mapInstance2.transform.SetSiblingIndex(j);
		}
		for (int k = 0; k < list3.Count; k++)
		{
			MapInstance mapInstance3 = list3[k];
			mapInstance3.transform.SetParent(this.dlcMapParent);
			mapInstance3.transform.SetSiblingIndex(k);
		}
		for (int l = 0; l < list4.Count; l++)
		{
			MapInstance mapInstance4 = list4[l];
			mapInstance4.transform.SetParent(this.selectedMapParent);
			mapInstance4.transform.SetSiblingIndex(l);
		}
	}

	// Token: 0x06000CA0 RID: 3232 RVA: 0x000574F4 File Offset: 0x000556F4
	public void ExportSelectedPlaylistToClipboard()
	{
		Playlist playlist = this.Playlists[this.selectedPlaylistIndex];
		string name = playlist.Name;
		string[] maps = playlist.Maps;
		JObject jobject = new JObject();
		jobject.Add("name", name);
		string propertyName = "maps";
		object[] content = maps;
		jobject.Add(propertyName, new JArray(content));
		jobject.Add("type", "playlist");
		string s = jobject.ToString(Formatting.None, Array.Empty<JsonConverter>());
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		string systemCopyBuffer;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionLevel.Optimal))
			{
				gzipStream.Write(bytes, 0, bytes.Length);
			}
			systemCopyBuffer = Convert.ToBase64String(memoryStream.ToArray());
		}
		GUIUtility.systemCopyBuffer = systemCopyBuffer;
		PauseManager.Instance.WriteOfflineLog("Exported " + name + " to clipboard");
	}

	// Token: 0x06000CA1 RID: 3233 RVA: 0x000575FC File Offset: 0x000557FC
	public void ImportPlaylistFromClipboard()
	{
		string systemCopyBuffer = GUIUtility.systemCopyBuffer;
		if (string.IsNullOrEmpty(systemCopyBuffer))
		{
			PauseManager.Instance.WriteOfflineLog("Clipboard is empty");
			return;
		}
		string json;
		try
		{
			using (MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(systemCopyBuffer)))
			{
				using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Decompress))
				{
					using (StreamReader streamReader = new StreamReader(gzipStream))
					{
						json = streamReader.ReadToEnd();
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("MapsManager: Failed to decompress clipboard text: " + ex.Message);
			PauseManager.Instance.WriteOfflineLog("Failed to decompress playlist from the clipboard.");
			return;
		}
		JObject jobject;
		try
		{
			jobject = JObject.Parse(json);
		}
		catch (Exception ex2)
		{
			Debug.LogError("MapsManager: Failed to parse clipboard text as JSON: " + ex2.Message);
			PauseManager.Instance.WriteOfflineLog("Failed to parse playlist from the clipboard.");
			return;
		}
		JToken jtoken;
		if (!jobject.TryGetValue("type", out jtoken))
		{
			Debug.LogError("MapsManager: Clipboard JSON does not contain 'type' key.");
			PauseManager.Instance.WriteOfflineLog("Invalid playlist format in clipboard.");
			return;
		}
		if (jtoken.ToString() != "playlist")
		{
			Debug.LogError("MapsManager: Clipboard JSON 'type' is not 'playlist'.");
			PauseManager.Instance.WriteOfflineLog("This is not a playlist!");
			return;
		}
		JToken jtoken2;
		JToken jtoken3;
		if (!jobject.TryGetValue("name", out jtoken2) || !jobject.TryGetValue("maps", out jtoken3))
		{
			Debug.LogError("MapsManager: Clipboard JSON does not contain 'name' or 'maps' keys.");
			PauseManager.Instance.WriteOfflineLog("Invalid playlist format in clipboard, missing a name or maps.");
			return;
		}
		string n = jtoken2.ToString();
		JArray jarray = jtoken3 as JArray;
		if (jarray == null || jarray.Count == 0)
		{
			Debug.LogError("MapsManager: 'maps' key is not an array or is empty.");
			PauseManager.Instance.WriteOfflineLog("Invalid playlist format in clipboard.");
			return;
		}
		string[] tempPlaylist = (from mapName in jarray
		select mapName.ToString()).ToArray<string>();
		this.AddPlaylist(tempPlaylist, n);
	}

	// Token: 0x06000CA2 RID: 3234 RVA: 0x0005781C File Offset: 0x00055A1C
	public object SaveState()
	{
		List<string[]> list = new List<string[]>();
		List<string> list2 = new List<string>();
		foreach (Playlist playlist in this.Playlists)
		{
			list.Add(playlist.Maps.ToArray<string>());
			list2.Add(playlist.Name);
		}
		return new MapsManager.SaveData
		{
			savedPlaylists = list,
			savedPlaylistNames = list2,
			savedActivePlaylistIndex = this.activePlaylistIndex
		};
	}

	// Token: 0x06000CA3 RID: 3235 RVA: 0x000578C0 File Offset: 0x00055AC0
	public void LoadState(JContainer state)
	{
		MapsManager.SaveData saveData = state.ToObject<MapsManager.SaveData>();
		List<string[]> list = saveData.savedPlaylists;
		List<string> list2 = saveData.savedPlaylistNames;
		this.activePlaylistIndex = saveData.savedActivePlaylistIndex;
		this.SetActivePlaylist(this.activePlaylistIndex);
		if (list.Count != list2.Count)
		{
			Debug.LogError(string.Format("MapsManager: Save data playlist array length ({0}) does not match playlist names length ({1})", list.Count, list2.Count));
			int num = Mathf.Min(list.Count, list2.Count);
			List<string[]> list3 = new List<string[]>(num);
			List<string> list4 = new List<string>(num);
			for (int i = 0; i < num; i++)
			{
				list3.Add(list[i]);
				list4.Add(list2[i]);
			}
			list = list3;
			list2 = list4;
		}
		this.Playlists.Clear();
		for (int j = 0; j < list.Count; j++)
		{
			string[] maps = list[j];
			string name = list2[j];
			this.Playlists.Add(new Playlist(name, maps, false));
		}
		this.AddPresetPlaylists();
	}

	// Token: 0x06000CA4 RID: 3236 RVA: 0x000579D4 File Offset: 0x00055BD4
	private void AddPresetPlaylists()
	{
		this.AddPresetPlaylist(new Playlist("Standard Maps", (from map in this.allMaps
		where !map.isDlcExclusive && !map.isAltMap
		select map.mapName).ToArray<string>(), true));
		if (SteamLobby.ownDlc0)
		{
			this.AddPresetPlaylist(new Playlist("DLC Maps", (from map in this.allMaps
			where map.isDlcExclusive && !map.isAltMap
			select map.mapName).ToArray<string>(), true));
			this.AddPresetPlaylist(new Playlist("Alt Maps", (from map in this.allMaps
			where map.isAltMap
			select map.mapName).ToArray<string>(), true));
		}
		this.AddPresetPlaylist(new Playlist("All Maps", (from map in this.allMaps
		select map.mapName).ToArray<string>(), true));
		foreach (PlaylistPreset playlistPreset in MapsManager.Presets)
		{
			if (!playlistPreset.IsDlcExclusive || SteamLobby.ownDlc0)
			{
				this.AddPresetPlaylist(new Playlist(playlistPreset.Name, playlistPreset.Maps, true));
			}
		}
	}

	// Token: 0x06000CA5 RID: 3237 RVA: 0x00057B98 File Offset: 0x00055D98
	private void AddPresetPlaylist(Playlist preset)
	{
		if (this.Playlists.Any((Playlist p) => p.Name == preset.Name))
		{
			return;
		}
		this.Playlists.Add(preset);
	}

	// Token: 0x04000A7A RID: 2682
	public static MapsManager Instance;

	// Token: 0x04000A7B RID: 2683
	public Map[] allMaps;

	// Token: 0x04000A7C RID: 2684
	public Dictionary<string, Map> allMapsDict = new Dictionary<string, Map>();

	// Token: 0x04000A7D RID: 2685
	public int[] unlockedMaps = Array.Empty<int>();

	// Token: 0x04000A7E RID: 2686
	public List<int> selectedMaps = new List<int>();

	// Token: 0x04000A7F RID: 2687
	[Space]
	public List<Playlist> Playlists = new List<Playlist>();

	// Token: 0x04000A80 RID: 2688
	[Space]
	[SerializeField]
	private GameObject playlistInstance;

	// Token: 0x04000A81 RID: 2689
	[FormerlySerializedAs("playlistsViewport")]
	[SerializeField]
	private Transform playlistParent;

	// Token: 0x04000A82 RID: 2690
	[Space]
	[SerializeField]
	private GameObject mapInstance;

	// Token: 0x04000A83 RID: 2691
	[FormerlySerializedAs("mapsViewport")]
	[SerializeField]
	private Transform standardMapParent;

	// Token: 0x04000A84 RID: 2692
	[FormerlySerializedAs("dlcMapsViewport")]
	[SerializeField]
	private Transform dlcMapParent;

	// Token: 0x04000A85 RID: 2693
	[FormerlySerializedAs("altMapsViewport")]
	[SerializeField]
	private Transform altMapParent;

	// Token: 0x04000A86 RID: 2694
	[FormerlySerializedAs("mapsAddedViewport")]
	[SerializeField]
	private Transform selectedMapParent;

	// Token: 0x04000A87 RID: 2695
	[Space]
	[FormerlySerializedAs("loadListInstance")]
	[SerializeField]
	private GameObject loadPlayListInstance;

	// Token: 0x04000A88 RID: 2696
	[FormerlySerializedAs("loadListsViewport")]
	[SerializeField]
	private Transform playListLoadButtonParent;

	// Token: 0x04000A89 RID: 2697
	[Space]
	[FormerlySerializedAs("mapScreen")]
	[SerializeField]
	private RawImage mapPreviewImage;

	// Token: 0x04000A8A RID: 2698
	[SerializeField]
	private TextMeshProUGUI mapText;

	// Token: 0x04000A8B RID: 2699
	[Space]
	[SerializeField]
	private ScrollRect scrollRect;

	// Token: 0x04000A8C RID: 2700
	public TextMeshProUGUI currentPlaylistText;

	// Token: 0x04000A8D RID: 2701
	[Space]
	[SerializeField]
	private MapSelection mapSelectionScript;

	// Token: 0x04000A8E RID: 2702
	private static PlaylistPreset[] Presets;

	// Token: 0x04000A8F RID: 2703
	private ProgressManager ProgressManager;

	// Token: 0x04000A90 RID: 2704
	public int selectedPlaylistIndex;

	// Token: 0x04000A91 RID: 2705
	public int activePlaylistIndex = -1;

	// Token: 0x04000A92 RID: 2706
	[SerializeField]
	private TextMeshProUGUI activePlaylistText;

	// Token: 0x04000A93 RID: 2707
	[FormerlySerializedAs("inTestMap")]
	[HideInInspector]
	public bool inExplorationMap;

	// Token: 0x04000A94 RID: 2708
	private bool MenuTrigger;

	// Token: 0x04000A95 RID: 2709
	[SerializeField]
	private TMP_InputField unselectedMapsSearchInput;

	// Token: 0x04000A96 RID: 2710
	[SerializeField]
	private TMP_InputField selectedMapsSearchText;

	// Token: 0x020000FB RID: 251
	[Serializable]
	private struct SaveData
	{
		// Token: 0x04000A97 RID: 2711
		public List<string[]> savedPlaylists;

		// Token: 0x04000A98 RID: 2712
		public List<string> savedPlaylistNames;

		// Token: 0x04000A99 RID: 2713
		public int savedActivePlaylistIndex;
	}
}
