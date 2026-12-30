using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x02000177 RID: 375
public class WeaponRow : MonoBehaviour
{
	// Token: 0x06001072 RID: 4210 RVA: 0x0006986A File Offset: 0x00067A6A
	private void Awake()
	{
		this.slider.minValue = 0f;
		this.slider.maxValue = 100f;
	}

	// Token: 0x06001073 RID: 4211 RVA: 0x0006988C File Offset: 0x00067A8C
	private void Start()
	{
		this.inputField.text = "100";
		this.slider.value = 100f;
		this.inputField.onValueChanged.AddListener(new UnityAction<string>(this.OnInputFieldChanged));
		this.slider.onValueChanged.AddListener(new UnityAction<float>(this.OnSliderChanged));
		this.toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleChanged));
	}

	// Token: 0x06001074 RID: 4212 RVA: 0x0006990D File Offset: 0x00067B0D
	public void Init(string weaponName, string displayName)
	{
		this.WeaponName = weaponName;
		this.DisplayName = displayName;
	}

	// Token: 0x06001075 RID: 4213 RVA: 0x00069920 File Offset: 0x00067B20
	private void OnInputFieldChanged(string value)
	{
		int num;
		if (int.TryParse(value, out num))
		{
			num = Mathf.Clamp(num, 0, 100);
			this.inputField.text = num.ToString();
			this.slider.value = (float)num;
		}
		else if (value == "")
		{
			this.slider.value = 0f;
		}
		else
		{
			this.inputField.text = this.slider.value.ToString("0");
		}
		WeaponData value2 = SpawnerManager.weaponInfo[this.WeaponName];
		value2.SpawnChance = (uint)num;
		SpawnerManager.weaponInfo[this.WeaponName] = value2;
		if (!this.suppressEvents)
		{
			WeaponRandomizationMenu.UpdateAllSpawnProbabilities();
		}
	}

	// Token: 0x06001076 RID: 4214 RVA: 0x000699DC File Offset: 0x00067BDC
	private void OnSliderChanged(float value)
	{
		this.inputField.text = ((int)value).ToString();
	}

	// Token: 0x06001077 RID: 4215 RVA: 0x00069A00 File Offset: 0x00067C00
	private void OnToggleChanged(bool value)
	{
		this.inputField.interactable = value;
		this.slider.interactable = value;
		WeaponData value2 = SpawnerManager.weaponInfo[this.WeaponName];
		value2.IsSpawnable = value;
		SpawnerManager.weaponInfo[this.WeaponName] = value2;
		if (!this.suppressEvents)
		{
			WeaponRandomizationMenu.UpdateAllSpawnProbabilities();
		}
	}

	// Token: 0x06001078 RID: 4216 RVA: 0x00069A5C File Offset: 0x00067C5C
	public float GetSpawnProbabilityPercentage()
	{
		uint cachedTotalSpawnableWeight = WeaponRandomizationMenu.CachedTotalSpawnableWeight;
		if (cachedTotalSpawnableWeight == 0U)
		{
			return 0f;
		}
		WeaponData weaponData;
		if (!SpawnerManager.weaponInfo.TryGetValue(this.WeaponName, out weaponData) || !weaponData.IsSpawnable)
		{
			return 0f;
		}
		return weaponData.SpawnChance / cachedTotalSpawnableWeight * 100f;
	}

	// Token: 0x06001079 RID: 4217 RVA: 0x00069AAC File Offset: 0x00067CAC
	public void UpdateRowDisplay()
	{
		this.suppressEvents = true;
		float spawnProbabilityPercentage = this.GetSpawnProbabilityPercentage();
		this.weightedSpawnChance.text = spawnProbabilityPercentage.ToString("F1") + "%";
		this.inputField.text = SpawnerManager.weaponInfo[this.WeaponName].SpawnChance.ToString();
		this.toggle.isOn = SpawnerManager.weaponInfo[this.WeaponName].IsSpawnable;
		this.suppressEvents = false;
	}

	// Token: 0x04000E81 RID: 3713
	public string WeaponName;

	// Token: 0x04000E82 RID: 3714
	public string DisplayName;

	// Token: 0x04000E83 RID: 3715
	public TMP_InputField inputField;

	// Token: 0x04000E84 RID: 3716
	public Slider slider;

	// Token: 0x04000E85 RID: 3717
	public Toggle toggle;

	// Token: 0x04000E86 RID: 3718
	public TMP_Text weightedSpawnChance;

	// Token: 0x04000E87 RID: 3719
	public bool suppressEvents;
}
