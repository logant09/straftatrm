using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

// Token: 0x020001A5 RID: 421
public class WeaponRemapper : MonoBehaviour, ISaveable
{
	// Token: 0x0600112C RID: 4396 RVA: 0x0006E198 File Offset: 0x0006C398
	public void Awake()
	{
		SpawnerManager.PopulateAllWeapons();
		List<TMP_Dropdown.OptionData> list = new List<TMP_Dropdown.OptionData>();
		list.Add(new TMP_Dropdown.OptionData("None"));
		GameObject[] allWeapons = SpawnerManager.AllWeapons;
		for (int i = 0; i < allWeapons.Length; i++)
		{
			string text = allWeapons[i].GetComponent<ItemBehaviour>().weaponName.ToUpper(new CultureInfo("en-US", false));
			list.Add(new TMP_Dropdown.OptionData(text));
		}
		this.weaponRemapperSelectorTemplate.oldWeaponDropDown.AddOptions(list);
		this.weaponRemapperSelectorTemplate.newWeaponDropDown.AddOptions(list);
	}

	// Token: 0x0600112D RID: 4397 RVA: 0x0006E220 File Offset: 0x0006C420
	public void Update()
	{
		if (WeaponRemapper.SelectedPreset != null)
		{
			this.selectedPresetText.text = "Selected Swap: \"" + WeaponRemapper.SelectedPreset.Name + "\"";
		}
		else
		{
			this.selectedPresetText.text = "Selected Swap: None";
		}
		if (this._selectedMap != null)
		{
			this.selectedMapText.text = "Selected Map: \"" + this._selectedMap.MapString + "\"";
			return;
		}
		this.selectedMapText.text = "Selected Map: None";
	}

	// Token: 0x0600112E RID: 4398 RVA: 0x0006E2A8 File Offset: 0x0006C4A8
	public void AddNewPreset()
	{
		this.AddPreset(new WeaponRemapPreset());
	}

	// Token: 0x0600112F RID: 4399 RVA: 0x0006E2B5 File Offset: 0x0006C4B5
	public void AddPreset(WeaponRemapPreset weaponRemapPreset)
	{
		this._weaponRemaps.Add(weaponRemapPreset);
		this.InitPreset(weaponRemapPreset);
	}

	// Token: 0x06001130 RID: 4400 RVA: 0x0006E2CC File Offset: 0x0006C4CC
	public void InitPreset(WeaponRemapPreset weaponRemapPreset)
	{
		WeaponRemapperPresetUI weaponRemapperPresetUI = UnityEngine.Object.Instantiate<WeaponRemapperPresetUI>(this.weaponRemapperPresetTemplate, this.presetParent);
		weaponRemapperPresetUI.inputField.text = weaponRemapPreset.Name;
		weaponRemapperPresetUI.deleteButton.onClick.AddListener(delegate()
		{
			this._weaponRemaps.Remove(weaponRemapPreset);
			UnityEngine.Object.Destroy(weaponRemapperPresetUI.gameObject);
			if (WeaponRemapper.SelectedPreset == weaponRemapPreset)
			{
				WeaponRemapper.DestroyChildren(this.selectorParent);
				WeaponRemapper.DestroyChildren(this.mapParent);
				WeaponRemapper.SelectedPreset = null;
				this._selectedMap = null;
			}
		});
		weaponRemapperPresetUI.inputField.onValueChanged.AddListener(delegate(string newName)
		{
			weaponRemapPreset.Name = newName;
		});
		weaponRemapperPresetUI.inputField.onSelect.AddListener(delegate(string _)
		{
			if (WeaponRemapper.SelectedPreset == weaponRemapPreset)
			{
				return;
			}
			WeaponRemapper.DestroyChildren(this.selectorParent);
			WeaponRemapper.DestroyChildren(this.mapParent);
			WeaponRemapper.SelectedPreset = weaponRemapPreset;
			this._selectedMap = null;
			foreach (WeaponRemapMap weaponRemapMap in weaponRemapPreset.Maps)
			{
				this.InitMap(weaponRemapMap);
			}
		});
		weaponRemapperPresetUI.gameObject.SetActive(true);
	}

	// Token: 0x06001131 RID: 4401 RVA: 0x0006E394 File Offset: 0x0006C594
	public void AddAllMapsFromSelectedPlaylist()
	{
		if (WeaponRemapper.SelectedPreset == null)
		{
			PauseManager.Instance.WriteOfflineLog("You need to select a preset first.");
			return;
		}
		if (MapsManager.Instance == null || MapsManager.Instance.Playlists == null || MapsManager.Instance.selectedPlaylistIndex < 0 || MapsManager.Instance.selectedPlaylistIndex >= MapsManager.Instance.Playlists.Count)
		{
			PauseManager.Instance.WriteOfflineLog("Please open a playlist first.");
			return;
		}
		string[] maps = MapsManager.Instance.Playlists[MapsManager.Instance.selectedPlaylistIndex].Maps;
		if (maps == null || maps.Length == 0)
		{
			PauseManager.Instance.WriteOfflineLog("Selected playlist has no maps.");
			return;
		}
		HashSet<string> hashSet = new HashSet<string>(from m in WeaponRemapper.SelectedPreset.Maps
		select m.MapString ?? string.Empty, StringComparer.OrdinalIgnoreCase);
		int num = 0;
		foreach (string text in maps)
		{
			if (!string.IsNullOrEmpty(text) && !hashSet.Contains(text))
			{
				WeaponRemapMap weaponRemapMap = new WeaponRemapMap
				{
					MapString = text
				};
				WeaponRemapper.SelectedPreset.Maps.Add(weaponRemapMap);
				this.InitMap(weaponRemapMap);
				hashSet.Add(text);
				num++;
			}
		}
		if (num == 0)
		{
			PauseManager.Instance.WriteOfflineLog("All maps from the playlist are already added.");
			return;
		}
		PauseManager.Instance.WriteOfflineLog(string.Format("Added {0} map(s) from playlist.", num));
	}

	// Token: 0x06001132 RID: 4402 RVA: 0x0006E50C File Offset: 0x0006C70C
	public void AddNewMap()
	{
		if (WeaponRemapper.SelectedPreset == null)
		{
			PauseManager.Instance.WriteOfflineLog("You need to select a preset first.");
			return;
		}
		WeaponRemapMap weaponRemapMap = new WeaponRemapMap();
		WeaponRemapper.SelectedPreset.Maps.Add(weaponRemapMap);
		this.InitMap(weaponRemapMap);
	}

	// Token: 0x06001133 RID: 4403 RVA: 0x0006E550 File Offset: 0x0006C750
	private void InitMap(WeaponRemapMap weaponRemapMap)
	{
		WeaponRemapperMapUI weaponRemapperMapUI = UnityEngine.Object.Instantiate<WeaponRemapperMapUI>(this.weaponRemapperMapTemplate, this.mapParent);
		weaponRemapperMapUI.inputField.text = weaponRemapMap.MapString;
		weaponRemapperMapUI.deleteButton.onClick.AddListener(delegate()
		{
			WeaponRemapper.SelectedPreset.Maps.Remove(weaponRemapMap);
			UnityEngine.Object.Destroy(weaponRemapperMapUI.gameObject);
			if (this._selectedMap == weaponRemapMap)
			{
				WeaponRemapper.DestroyChildren(this.selectorParent);
				this._selectedMap = null;
			}
		});
		weaponRemapperMapUI.upButton.onClick.AddListener(delegate()
		{
			this.MoveMap(weaponRemapMap, weaponRemapperMapUI.transform, -1);
		});
		weaponRemapperMapUI.downButton.onClick.AddListener(delegate()
		{
			this.MoveMap(weaponRemapMap, weaponRemapperMapUI.transform, 1);
		});
		weaponRemapperMapUI.inputField.onValueChanged.AddListener(delegate(string newMapString)
		{
			weaponRemapMap.MapString = newMapString;
		});
		weaponRemapperMapUI.inputField.onSelect.AddListener(delegate(string _)
		{
			if (this._selectedMap == weaponRemapMap)
			{
				return;
			}
			WeaponRemapper.DestroyChildren(this.selectorParent);
			this._selectedMap = weaponRemapMap;
			foreach (WeaponRemap weaponRemap in weaponRemapMap.WeaponRemaps)
			{
				this.InitOverride(weaponRemap);
			}
		});
		weaponRemapperMapUI.gameObject.SetActive(true);
	}

	// Token: 0x06001134 RID: 4404 RVA: 0x0006E65C File Offset: 0x0006C85C
	private void MoveMap(WeaponRemapMap weaponRemapMap, Transform mapTransform, int offset)
	{
		if (WeaponRemapper.SelectedPreset == null)
		{
			return;
		}
		int num = WeaponRemapper.SelectedPreset.Maps.IndexOf(weaponRemapMap);
		int num2 = num + offset;
		if (num < 0 || num2 < 0 || num2 >= WeaponRemapper.SelectedPreset.Maps.Count)
		{
			return;
		}
		mapTransform.SetSiblingIndex(num2);
		WeaponRemapper.SelectedPreset.Maps.RemoveAt(num);
		WeaponRemapper.SelectedPreset.Maps.Insert(num2, weaponRemapMap);
	}

	// Token: 0x06001135 RID: 4405 RVA: 0x0006E6CC File Offset: 0x0006C8CC
	public void AddNewOverride()
	{
		if (this._selectedMap == null)
		{
			PauseManager.Instance.WriteOfflineLog("You need to select a map first.");
			return;
		}
		WeaponRemap weaponRemap = new WeaponRemap
		{
			Precursor = "",
			Result = ""
		};
		this._selectedMap.WeaponRemaps.Add(weaponRemap);
		this.InitOverride(weaponRemap);
	}

	// Token: 0x06001136 RID: 4406 RVA: 0x0006E728 File Offset: 0x0006C928
	private void InitOverride(WeaponRemap weaponRemap)
	{
		int valueWithoutNotify = 0;
		int valueWithoutNotify2 = 0;
		int num;
		if (!string.IsNullOrEmpty(weaponRemap.Precursor) && SpawnerManager.NameToIndexDict.TryGetValue(weaponRemap.Precursor, out num))
		{
			valueWithoutNotify = num + 1;
		}
		int num2;
		if (!string.IsNullOrEmpty(weaponRemap.Result) && SpawnerManager.NameToIndexDict.TryGetValue(weaponRemap.Result, out num2))
		{
			valueWithoutNotify2 = num2 + 1;
		}
		WeaponRemapperSelector weaponRemapperSelector = UnityEngine.Object.Instantiate<WeaponRemapperSelector>(this.weaponRemapperSelectorTemplate, this.selectorParent);
		weaponRemapperSelector.oldWeaponDropDown.SetValueWithoutNotify(valueWithoutNotify);
		weaponRemapperSelector.newWeaponDropDown.SetValueWithoutNotify(valueWithoutNotify2);
		weaponRemapperSelector.oldWeaponDropDown.onValueChanged.AddListener(delegate(int selected)
		{
			weaponRemap.Precursor = ((selected == 0) ? "" : SpawnerManager.AllWeapons[selected - 1].name);
			this.Persist();
		});
		weaponRemapperSelector.newWeaponDropDown.onValueChanged.AddListener(delegate(int selected)
		{
			weaponRemap.Result = ((selected == 0) ? "" : SpawnerManager.AllWeapons[selected - 1].name);
			this.Persist();
		});
		weaponRemapperSelector.deleteButton.onClick.AddListener(delegate()
		{
			this._selectedMap.WeaponRemaps.Remove(weaponRemap);
			UnityEngine.Object.Destroy(weaponRemapperSelector.gameObject);
		});
		weaponRemapperSelector.gameObject.SetActive(true);
	}

	// Token: 0x06001137 RID: 4407 RVA: 0x0006E859 File Offset: 0x0006CA59
	public void TriggerSave()
	{
		this.Persist();
	}

	// Token: 0x06001138 RID: 4408 RVA: 0x0006E861 File Offset: 0x0006CA61
	private void Persist()
	{
		if (this._isLoading || SaveLoadSystem.Instance == null)
		{
			return;
		}
		SaveLoadSystem.Instance.Save();
	}

	// Token: 0x06001139 RID: 4409 RVA: 0x0006E883 File Offset: 0x0006CA83
	public object SaveState()
	{
		return this._weaponRemaps;
	}

	// Token: 0x0600113A RID: 4410 RVA: 0x0006E88C File Offset: 0x0006CA8C
	public void LoadState(JContainer state)
	{
		this._isLoading = true;
		try
		{
			WeaponRemapper.SelectedPreset = null;
			this._selectedMap = null;
			WeaponRemapper.DestroyChildrenImmediate(this.selectorParent);
			WeaponRemapper.DestroyChildrenImmediate(this.mapParent);
			WeaponRemapper.DestroyChildrenImmediate(this.presetParent);
			this._weaponRemaps.Clear();
			List<WeaponRemapPreset> list = state.ToObject<List<WeaponRemapPreset>>();
			if (list != null)
			{
				foreach (WeaponRemapPreset weaponRemapPreset in list)
				{
					if (weaponRemapPreset != null)
					{
						this._weaponRemaps.Add(weaponRemapPreset);
						this.InitPreset(weaponRemapPreset);
					}
				}
			}
		}
		finally
		{
			this._isLoading = false;
		}
	}

	// Token: 0x0600113B RID: 4411 RVA: 0x0006E94C File Offset: 0x0006CB4C
	public void DeselectPreset()
	{
		WeaponRemapper.DestroyChildren(this.selectorParent);
		WeaponRemapper.DestroyChildren(this.mapParent);
		WeaponRemapper.SelectedPreset = null;
		this._selectedMap = null;
	}

	// Token: 0x0600113C RID: 4412 RVA: 0x0006E974 File Offset: 0x0006CB74
	private static void DestroyChildren(RectTransform parent)
	{
		if (parent == null)
		{
			return;
		}
		for (int i = parent.childCount - 1; i >= 0; i--)
		{
			UnityEngine.Object.Destroy(parent.GetChild(i).gameObject);
		}
	}

	// Token: 0x0600113D RID: 4413 RVA: 0x0006E9B0 File Offset: 0x0006CBB0
	private static void DestroyChildrenImmediate(RectTransform parent)
	{
		if (parent == null)
		{
			return;
		}
		for (int i = parent.childCount - 1; i >= 0; i--)
		{
			UnityEngine.Object.DestroyImmediate(parent.GetChild(i).gameObject);
		}
	}

	// Token: 0x0600113E RID: 4414 RVA: 0x0006E9EC File Offset: 0x0006CBEC
	public void Export()
	{
		if (WeaponRemapper.SelectedPreset == null)
		{
			PauseManager.Instance.WriteOfflineLog("Nothing is selected.");
			return;
		}
		JObject value = JObject.FromObject(WeaponRemapper.SelectedPreset);
		string s = new JObject
		{
			{
				"Preset",
				value
			},
			{
				"type",
				"swap"
			}
		}.ToString(Formatting.None, Array.Empty<JsonConverter>());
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
		PauseManager.Instance.WriteOfflineLog("Exported " + WeaponRemapper.SelectedPreset.Name + " to clipboard");
	}

	// Token: 0x0600113F RID: 4415 RVA: 0x0006EAE4 File Offset: 0x0006CCE4
	public void Import()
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
			Debug.LogError("WeaponRemapper: Failed to decompress clipboard text: " + ex.Message);
			PauseManager.Instance.WriteOfflineLog("Failed to decompress swap preset from the clipboard.");
			return;
		}
		JObject jobject;
		try
		{
			jobject = JObject.Parse(json);
		}
		catch (Exception ex2)
		{
			Debug.LogError("WeaponRemapper: Failed to parse clipboard text as JSON: " + ex2.Message);
			PauseManager.Instance.WriteOfflineLog("Failed to parse swap preset from the clipboard.");
			return;
		}
		JToken jtoken;
		if (!jobject.TryGetValue("type", out jtoken))
		{
			Debug.LogError("WeaponRemapper: Clipboard JSON does not contain 'type' key.");
			PauseManager.Instance.WriteOfflineLog("Invalid swap preset format in clipboard.");
			return;
		}
		if (jtoken.ToString() != "swap")
		{
			Debug.LogError("WeaponRemapper: Clipboard JSON 'type' is not 'swap'.");
			PauseManager.Instance.WriteOfflineLog("This is not a swap preset!");
			return;
		}
		JToken jtoken2;
		if (!jobject.TryGetValue("Preset", out jtoken2))
		{
			Debug.LogError("WeaponRemapper: Clipboard JSON does not contain the 'SelectedPreset' key.");
			PauseManager.Instance.WriteOfflineLog("Invalid swap preset format in clipboard, could not find data.");
			return;
		}
		WeaponRemapPreset weaponRemapPreset = jtoken2.ToObject<WeaponRemapPreset>();
		this._weaponRemaps.Add(weaponRemapPreset);
		this.InitPreset(weaponRemapPreset);
	}

	// Token: 0x06001140 RID: 4416 RVA: 0x0006ECA4 File Offset: 0x0006CEA4
	public void OnEnable()
	{
		this.helpScreen.SetActive(false);
	}

	// Token: 0x06001141 RID: 4417 RVA: 0x0006ECB2 File Offset: 0x0006CEB2
	public void ToggleHelpScreen()
	{
		this.helpScreen.SetActive(!this.helpScreen.activeSelf);
	}

	// Token: 0x04000F75 RID: 3957
	[SerializeField]
	private WeaponRemapperPresetUI weaponRemapperPresetTemplate;

	// Token: 0x04000F76 RID: 3958
	[SerializeField]
	private RectTransform presetParent;

	// Token: 0x04000F77 RID: 3959
	[SerializeField]
	private WeaponRemapperMapUI weaponRemapperMapTemplate;

	// Token: 0x04000F78 RID: 3960
	[SerializeField]
	private RectTransform mapParent;

	// Token: 0x04000F79 RID: 3961
	[SerializeField]
	private WeaponRemapperSelector weaponRemapperSelectorTemplate;

	// Token: 0x04000F7A RID: 3962
	[SerializeField]
	private RectTransform selectorParent;

	// Token: 0x04000F7B RID: 3963
	[SerializeField]
	private TMP_Text selectedPresetText;

	// Token: 0x04000F7C RID: 3964
	[SerializeField]
	private TMP_Text selectedMapText;

	// Token: 0x04000F7D RID: 3965
	[HideInInspector]
	private List<WeaponRemapPreset> _weaponRemaps = new List<WeaponRemapPreset>();

	// Token: 0x04000F7E RID: 3966
	public static WeaponRemapPreset SelectedPreset;

	// Token: 0x04000F7F RID: 3967
	private WeaponRemapMap _selectedMap;

	// Token: 0x04000F80 RID: 3968
	private bool _isLoading;

	// Token: 0x04000F81 RID: 3969
	public GameObject helpScreen;
}
