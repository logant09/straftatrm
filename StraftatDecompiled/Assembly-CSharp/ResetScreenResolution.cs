using System;
using TMPro;
using UnityEngine;

// Token: 0x0200015B RID: 347
public class ResetScreenResolution : MonoBehaviour
{
	// Token: 0x06000FAF RID: 4015 RVA: 0x000023BA File Offset: 0x000005BA
	private void Start()
	{
	}

	// Token: 0x06000FB0 RID: 4016 RVA: 0x00066845 File Offset: 0x00064A45
	private void Update()
	{
		if (Settings.Instance.resolution != 0)
		{
			base.transform.localScale = Vector3.one;
			return;
		}
		base.transform.localScale = Vector3.zero;
	}

	// Token: 0x06000FB1 RID: 4017 RVA: 0x00066874 File Offset: 0x00064A74
	public void ResetResolution()
	{
		this.resolutionDropdown.SetValueWithoutNotify(0);
		this.resolutionDropdown.GetComponent<SettingsResolution>().SetResolutionReal(this.resolutionDropdown);
	}

	// Token: 0x04000DFE RID: 3582
	[SerializeField]
	private TMP_Dropdown resolutionDropdown;
}
