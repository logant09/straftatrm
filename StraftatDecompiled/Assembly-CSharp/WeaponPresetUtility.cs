using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

// Token: 0x02000173 RID: 371
public class WeaponPresetUtility : MonoBehaviour, ISaveable
{
	// Token: 0x06001059 RID: 4185 RVA: 0x00069084 File Offset: 0x00067284
	[ContextMenu("Save Preset")]
	public void SaveCurrentPreset()
	{
		string text = this.defaultPresetName;
		if (!string.IsNullOrEmpty(WeaponPresetManager.Instance.presetNameField.text))
		{
			text = WeaponPresetManager.Instance.presetNameField.text;
		}
		WeaponPreset weaponPreset = new WeaponPreset();
		foreach (WeaponData item in SpawnerManager.weaponInfo.Values)
		{
			weaponPreset.weapons.Add(item);
		}
		this.Presets[text] = weaponPreset;
		WeaponPresetManager.Instance.PopulatePresetList();
		SaveLoadSystem.Instance.Save();
	}

	// Token: 0x0600105A RID: 4186 RVA: 0x00069134 File Offset: 0x00067334
	[ContextMenu("Load Preset")]
	public void LoadPreset(string presetName)
	{
		WeaponPreset weaponPreset;
		if (!this.Presets.TryGetValue(presetName, out weaponPreset))
		{
			Debug.LogError("Preset '" + presetName + "' not found.");
			return;
		}
		foreach (WeaponData weaponData in weaponPreset.weapons)
		{
			SpawnerManager.weaponInfo[weaponData.WeaponName] = weaponData;
		}
		SpawnerManager.UpdateSpawnableWeapons();
		WeaponRandomizationMenu.UpdateAllSpawnProbabilities();
	}

	// Token: 0x0600105B RID: 4187 RVA: 0x000691C4 File Offset: 0x000673C4
	public object SaveState()
	{
		JObject jobject = new JObject();
		foreach (KeyValuePair<string, WeaponPreset> keyValuePair in this.Presets)
		{
			jobject[keyValuePair.Key] = JObject.FromObject(keyValuePair.Value);
		}
		return jobject;
	}

	// Token: 0x0600105C RID: 4188 RVA: 0x00069230 File Offset: 0x00067430
	public void LoadState(JContainer state)
	{
		JObject jobject = (JObject)state;
		this.Presets.Clear();
		foreach (KeyValuePair<string, JToken> keyValuePair in jobject)
		{
			string key = keyValuePair.Key;
			WeaponPreset value = keyValuePair.Value.ToObject<WeaponPreset>();
			this.Presets[key] = value;
		}
		WeaponPresetManager instance = WeaponPresetManager.Instance;
		if (instance == null)
		{
			return;
		}
		instance.PopulatePresetList();
	}

	// Token: 0x04000E71 RID: 3697
	public string defaultPresetName = "DefaultPreset";

	// Token: 0x04000E72 RID: 3698
	public readonly Dictionary<string, WeaponPreset> Presets = new Dictionary<string, WeaponPreset>();
}
