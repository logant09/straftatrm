using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x02000174 RID: 372
public class WeaponRandomizationMenu : MonoBehaviour
{
	// Token: 0x0600105E RID: 4190 RVA: 0x000692D2 File Offset: 0x000674D2
	private void Awake()
	{
		SpawnerManager.PopulateAllWeapons();
		this.menuCanvas.enabled = false;
	}

	// Token: 0x0600105F RID: 4191 RVA: 0x000692E5 File Offset: 0x000674E5
	private void Start()
	{
		this.PopulateMenu();
		this.weaponNameInputField.onValueChanged.AddListener(new UnityAction<string>(this.FilterListByWeaponName));
	}

	// Token: 0x06001060 RID: 4192 RVA: 0x00069309 File Offset: 0x00067509
	private void Update()
	{
		SpawnerManager.Instance;
	}

	// Token: 0x06001061 RID: 4193 RVA: 0x00069318 File Offset: 0x00067518
	private static void UpdateCachedTotalWeight()
	{
		WeaponRandomizationMenu.CachedTotalSpawnableWeight = (uint)(from data in SpawnerManager.weaponInfo.Values
		where data.IsSpawnable
		select data).Sum((WeaponData data) => (long)((ulong)data.SpawnChance));
	}

	// Token: 0x06001062 RID: 4194 RVA: 0x0006937D File Offset: 0x0006757D
	public void ToggleMenu()
	{
		this.menuCanvas.enabled = !this.menuCanvas.enabled;
	}

	// Token: 0x06001063 RID: 4195 RVA: 0x00069398 File Offset: 0x00067598
	private void PopulateMenu()
	{
		foreach (GameObject gameObject in SpawnerManager.AllWeapons)
		{
			ItemBehaviour component = gameObject.GetComponent<ItemBehaviour>();
			GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(this.weaponRowPrefab, this.weaponList.transform);
			WeaponRow component2 = gameObject2.GetComponent<WeaponRow>();
			string text = component.weaponName.ToUpper(new CultureInfo("en-US", false));
			component2.Init(gameObject.name, text);
			this.RegisterRow(component2);
			TextMeshProUGUI component3 = gameObject2.transform.Find("NameLabel").GetComponent<TextMeshProUGUI>();
			Toggle component4 = gameObject2.transform.Find("EnableToggle").GetComponent<Toggle>();
			Slider component5 = gameObject2.transform.Find("SpawnChanceSlider").GetComponent<Slider>();
			gameObject2.transform.Find("PercentInput").GetComponent<TMP_InputField>();
			component3.text = text;
			component4.isOn = true;
			component5.value = 100f;
			WeaponData value = new WeaponData(gameObject.name, (uint)component5.value, component4.isOn);
			SpawnerManager.weaponInfo.Add(gameObject.name, value);
		}
		WeaponRandomizationMenu.UpdateAllSpawnProbabilities();
	}

	// Token: 0x06001064 RID: 4196 RVA: 0x000694C1 File Offset: 0x000676C1
	private void RegisterRow(WeaponRow row)
	{
		if (!WeaponRandomizationMenu.weaponRows.Contains(row))
		{
			WeaponRandomizationMenu.weaponRows.Add(row);
		}
	}

	// Token: 0x06001065 RID: 4197 RVA: 0x000694DC File Offset: 0x000676DC
	public static void UpdateAllSpawnProbabilities()
	{
		WeaponRandomizationMenu.UpdateCachedTotalWeight();
		foreach (WeaponRow weaponRow in WeaponRandomizationMenu.weaponRows)
		{
			weaponRow.UpdateRowDisplay();
		}
		SpawnerManager.UpdateSpawnableWeapons();
	}

	// Token: 0x06001066 RID: 4198 RVA: 0x00069538 File Offset: 0x00067738
	public void ToggleAllWeapons()
	{
		foreach (WeaponRow weaponRow in WeaponRandomizationMenu.weaponRows)
		{
			if (weaponRow != null)
			{
				weaponRow.suppressEvents = true;
				weaponRow.toggle.isOn = WeaponRandomizationMenu.toggleState;
				weaponRow.suppressEvents = false;
			}
		}
		WeaponRandomizationMenu.toggleState = !WeaponRandomizationMenu.toggleState;
		WeaponRandomizationMenu.UpdateAllSpawnProbabilities();
	}

	// Token: 0x06001067 RID: 4199 RVA: 0x000695BC File Offset: 0x000677BC
	public void SetAllSlidersToMinOrMax()
	{
		foreach (WeaponRow weaponRow in WeaponRandomizationMenu.weaponRows)
		{
			if (weaponRow != null)
			{
				weaponRow.suppressEvents = true;
				weaponRow.slider.value = (float)(WeaponRandomizationMenu.sliderMaxToggle ? 100 : 0);
				weaponRow.suppressEvents = false;
			}
		}
		WeaponRandomizationMenu.sliderMaxToggle = !WeaponRandomizationMenu.sliderMaxToggle;
		WeaponRandomizationMenu.UpdateAllSpawnProbabilities();
	}

	// Token: 0x06001068 RID: 4200 RVA: 0x00069648 File Offset: 0x00067848
	public static void RandomizeSettings()
	{
		foreach (KeyValuePair<string, WeaponData> keyValuePair in SpawnerManager.weaponInfo.ToList<KeyValuePair<string, WeaponData>>())
		{
			SpawnerManager.weaponInfo[keyValuePair.Key] = new WeaponData
			{
				WeaponName = keyValuePair.Key,
				SpawnChance = (uint)UnityEngine.Random.Range(0, 101),
				IsSpawnable = (UnityEngine.Random.Range(0, 2) == 0)
			};
		}
		WeaponRandomizationMenu.UpdateAllSpawnProbabilities();
	}

	// Token: 0x06001069 RID: 4201 RVA: 0x000696E8 File Offset: 0x000678E8
	public void FilterListByWeaponName(string weaponName)
	{
		if (this.weaponNameInputField == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(weaponName))
		{
			foreach (WeaponRow weaponRow in WeaponRandomizationMenu.weaponRows)
			{
				if (weaponRow != null && !weaponRow.isActiveAndEnabled)
				{
					weaponRow.gameObject.SetActive(true);
				}
			}
			WeaponRandomizationMenu.UpdateAllSpawnProbabilities();
			return;
		}
		HashSet<WeaponRow> hashSet = new HashSet<WeaponRow>(from i in WeaponRandomizationMenu.weaponRows
		where i != null && i.DisplayName.Contains(weaponName, StringComparison.CurrentCultureIgnoreCase)
		select i);
		foreach (WeaponRow weaponRow2 in WeaponRandomizationMenu.weaponRows)
		{
			if (!(weaponRow2 == null))
			{
				bool flag = hashSet.Contains(weaponRow2);
				if (weaponRow2.gameObject.activeSelf != flag)
				{
					weaponRow2.gameObject.SetActive(flag);
				}
			}
		}
		WeaponRandomizationMenu.UpdateAllSpawnProbabilities();
	}

	// Token: 0x04000E73 RID: 3699
	public static uint CachedTotalSpawnableWeight = 0U;

	// Token: 0x04000E74 RID: 3700
	[SerializeField]
	private VerticalLayoutGroup weaponList;

	// Token: 0x04000E75 RID: 3701
	[SerializeField]
	private GameObject weaponRowPrefab;

	// Token: 0x04000E76 RID: 3702
	[SerializeField]
	private GameObject menuButton;

	// Token: 0x04000E77 RID: 3703
	[SerializeField]
	private Canvas menuCanvas;

	// Token: 0x04000E78 RID: 3704
	[SerializeField]
	private TMP_Text presetName;

	// Token: 0x04000E79 RID: 3705
	[SerializeField]
	private TMP_InputField weaponNameInputField;

	// Token: 0x04000E7A RID: 3706
	private static bool toggleState = false;

	// Token: 0x04000E7B RID: 3707
	private static bool sliderMaxToggle = true;

	// Token: 0x04000E7C RID: 3708
	private static List<WeaponRow> weaponRows = new List<WeaponRow>();
}
