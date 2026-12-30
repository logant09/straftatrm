using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000171 RID: 369
public class WeaponPresetManager : MonoBehaviour
{
	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x06001050 RID: 4176 RVA: 0x00068EF9 File Offset: 0x000670F9
	// (set) Token: 0x06001051 RID: 4177 RVA: 0x00068F00 File Offset: 0x00067100
	public static WeaponPresetManager Instance { get; private set; }

	// Token: 0x06001052 RID: 4178 RVA: 0x00068F08 File Offset: 0x00067108
	private void Awake()
	{
		if (WeaponPresetManager.Instance != null)
		{
			return;
		}
		WeaponPresetManager.Instance = this;
	}

	// Token: 0x06001053 RID: 4179 RVA: 0x00068F1E File Offset: 0x0006711E
	private void Start()
	{
		this.PopulatePresetList();
	}

	// Token: 0x06001054 RID: 4180 RVA: 0x00068F28 File Offset: 0x00067128
	public void PopulatePresetList()
	{
		foreach (object obj in this.buttonContainer)
		{
			UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		using (Dictionary<string, WeaponPreset>.KeyCollection.Enumerator enumerator2 = this.weaponPresetUtil.Presets.Keys.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				string presetName = enumerator2.Current;
				Button button = UnityEngine.Object.Instantiate<Button>(this.buttonPrefab, this.buttonContainer);
				button.GetComponentInChildren<TMP_Text>().text = presetName;
				button.onClick.AddListener(delegate()
				{
					this.weaponPresetUtil.LoadPreset(presetName);
				});
				button.transform.Find("DeleteButton").GetComponent<Button>().onClick.AddListener(delegate()
				{
					if (this.weaponPresetUtil.Presets.Remove(presetName))
					{
						this.PopulatePresetList();
					}
				});
			}
		}
	}

	// Token: 0x04000E6A RID: 3690
	[SerializeField]
	private Transform buttonContainer;

	// Token: 0x04000E6B RID: 3691
	[SerializeField]
	private Button buttonPrefab;

	// Token: 0x04000E6C RID: 3692
	[SerializeField]
	public TMP_InputField presetNameField;

	// Token: 0x04000E6D RID: 3693
	[SerializeField]
	public WeaponPresetUtility weaponPresetUtil;
}
