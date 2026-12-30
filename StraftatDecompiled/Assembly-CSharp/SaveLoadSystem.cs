using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Steamworks;
using UnityEngine;

// Token: 0x02000121 RID: 289
public class SaveLoadSystem : MonoBehaviour
{
	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x0005D1C2 File Offset: 0x0005B3C2
	private static string SavePath
	{
		get
		{
			return Path.Combine(Application.persistentDataPath, string.Format("{0}Version3.sav", SteamUser.GetSteamID()));
		}
	}

	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x0005D1E2 File Offset: 0x0005B3E2
	private static string PreviousSavePath
	{
		get
		{
			return SaveLoadSystem.SavePath + ".prev";
		}
	}

	// Token: 0x06000DCA RID: 3530 RVA: 0x0005D1F3 File Offset: 0x0005B3F3
	private void Awake()
	{
		if (SaveLoadSystem.Instance == null)
		{
			SaveLoadSystem.Instance = this;
			if (!SteamManager.Initialized)
			{
				Debug.LogError("SaveLoadSystem: SteamManager not initialized, cannot save or load file.");
				SaveLoadSystem.DisableSavingDueToSteam = true;
			}
			return;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000DCB RID: 3531 RVA: 0x0005D22D File Offset: 0x0005B42D
	private void Start()
	{
		if (SaveLoadSystem.DisableSavingDueToSteam)
		{
			PauseManager.Instance.ShowInfoPopup("Steam is not initialized, please restart the game!");
		}
	}

	// Token: 0x06000DCC RID: 3532 RVA: 0x0005D248 File Offset: 0x0005B448
	[ContextMenu("Save")]
	public void Save()
	{
		if (SaveLoadSystem.DisableSavingDueToSteam)
		{
			Debug.LogError("SaveLoadSystem: SteamManager was not initialized on Awake, cannot save file.");
			return;
		}
		Dictionary<string, object> state = this.LoadFile();
		if (this.SaveState(state))
		{
			this.SaveFile(state);
		}
	}

	// Token: 0x06000DCD RID: 3533 RVA: 0x0005D280 File Offset: 0x0005B480
	[ContextMenu("Load")]
	public void Load()
	{
		Dictionary<string, object> state;
		if (SaveLoadSystem.DisableSavingDueToSteam)
		{
			Debug.LogError("SaveLoadSystem: SteamManager was not initialized on Awake, loading blank file.");
			state = new Dictionary<string, object>();
		}
		else
		{
			state = this.LoadFile();
		}
		this.LoadState(state);
		Debug.Log("SaveLoadSystem: Loaded save file successfully.");
	}

	// Token: 0x06000DCE RID: 3534 RVA: 0x0005D2C0 File Offset: 0x0005B4C0
	private void SaveFile(Dictionary<string, object> state)
	{
		string text = JsonConvert.SerializeObject(state);
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError("SaveLoadSystem: Save file is empty, not saving.");
			return;
		}
		string text2 = SaveLoadSystem.SavePath + ".tmp";
		try
		{
			File.WriteAllText(text2, text);
			if (File.Exists(SaveLoadSystem.SavePath))
			{
				File.Replace(text2, SaveLoadSystem.SavePath, SaveLoadSystem.PreviousSavePath);
			}
			else
			{
				File.Move(text2, SaveLoadSystem.SavePath);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Error saving file: " + ex.Message);
		}
		finally
		{
			if (File.Exists(text2))
			{
				File.Delete(text2);
			}
		}
	}

	// Token: 0x06000DCF RID: 3535 RVA: 0x0005D36C File Offset: 0x0005B56C
	private Dictionary<string, object> LoadFile()
	{
		if (File.Exists(SaveLoadSystem.SavePath))
		{
			try
			{
				Dictionary<string, object> dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(File.ReadAllText(SaveLoadSystem.SavePath));
				if (dictionary != null)
				{
					return dictionary;
				}
				throw new Exception("Save file is null!?");
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"Error loading save file at ",
					SaveLoadSystem.SavePath,
					": ",
					ex.Message,
					", trying previous save file..."
				}));
				goto IL_86;
			}
		}
		Debug.LogError("SaveLoadSystem: No save file found at " + SaveLoadSystem.SavePath + ", trying previous save file...");
		IL_86:
		if (File.Exists(SaveLoadSystem.PreviousSavePath))
		{
			try
			{
				Dictionary<string, object> dictionary2 = JsonConvert.DeserializeObject<Dictionary<string, object>>(File.ReadAllText(SaveLoadSystem.PreviousSavePath));
				if (dictionary2 != null)
				{
					return dictionary2;
				}
				throw new Exception("Save file is null!?");
			}
			catch (Exception ex2)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"Error loading previous save file at ",
					SaveLoadSystem.PreviousSavePath,
					": ",
					ex2.Message,
					", creating new save file..."
				}));
				return new Dictionary<string, object>();
			}
		}
		Debug.LogError("SaveLoadSystem: No temporary save file found at " + SaveLoadSystem.PreviousSavePath + ", creating new save file...");
		return new Dictionary<string, object>();
	}

	// Token: 0x06000DD0 RID: 3536 RVA: 0x0005D4B0 File Offset: 0x0005B6B0
	private bool SaveState(Dictionary<string, object> state)
	{
		float num = 0f;
		object obj;
		if (state.TryGetValue("7ec1c0a0-f12f-4b9f-a6b6-38f4c4e6519b", out obj))
		{
			JObject jobject = obj as JObject;
			if (jobject != null)
			{
				try
				{
					num = jobject["Settings"]["killsAmount"].ToObject<float>();
				}
				catch (Exception ex)
				{
					Debug.LogError("Error parsing settings state: " + ex.Message);
				}
			}
		}
		foreach (SaveableEntity saveableEntity in UnityEngine.Object.FindObjectsOfType<SaveableEntity>(true))
		{
			object obj2 = saveableEntity.SaveState();
			if (saveableEntity.Id == "7ec1c0a0-f12f-4b9f-a6b6-38f4c4e6519b")
			{
				Dictionary<string, object> dictionary = obj2 as Dictionary<string, object>;
				object obj3;
				if (dictionary != null && dictionary.TryGetValue("Settings", out obj3))
				{
					if (!(obj3 is Settings.SaveData))
					{
						Debug.LogError("SaveLoadSystem: Settings state is not a valid SaveData object? not saving...");
						return false;
					}
					Settings.SaveData saveData = (Settings.SaveData)obj3;
					if (num > saveData.killsAmount)
					{
						Debug.Log("SaveLoadSystem: Old kill count is greater than new kill count, not saving.");
						return false;
					}
				}
			}
			state[saveableEntity.Id] = obj2;
		}
		return true;
	}

	// Token: 0x06000DD1 RID: 3537 RVA: 0x0005D5C8 File Offset: 0x0005B7C8
	private void LoadState(Dictionary<string, object> state)
	{
		foreach (SaveableEntity saveableEntity in UnityEngine.Object.FindObjectsOfType<SaveableEntity>(true))
		{
			object obj;
			if (state.TryGetValue(saveableEntity.Id, out obj))
			{
				try
				{
					saveableEntity.LoadState((JContainer)obj);
				}
				catch (Exception ex)
				{
					Debug.LogError(string.Concat(new string[]
					{
						"Error loading part of save state for ",
						saveableEntity.Id,
						": ",
						ex.Message,
						" ",
						ex.StackTrace
					}));
				}
			}
		}
	}

	// Token: 0x06000DD2 RID: 3538 RVA: 0x0005D668 File Offset: 0x0005B868
	public void OnApplicationQuit()
	{
		this.Save();
	}

	// Token: 0x04000BE1 RID: 3041
	private static bool DisableSavingDueToSteam;

	// Token: 0x04000BE2 RID: 3042
	private const string SettingsSaveId = "7ec1c0a0-f12f-4b9f-a6b6-38f4c4e6519b";

	// Token: 0x04000BE3 RID: 3043
	public static SaveLoadSystem Instance;
}
