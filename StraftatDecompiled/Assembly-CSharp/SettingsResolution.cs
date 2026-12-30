using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Token: 0x02000136 RID: 310
public class SettingsResolution : MonoBehaviour
{
	// Token: 0x06000E87 RID: 3719 RVA: 0x0006199C File Offset: 0x0005FB9C
	private void Start()
	{
		this.sortedResolutions = new List<Resolution>(Screen.resolutions);
		this.sortedResolutions.Sort(delegate(Resolution a, Resolution b)
		{
			if (a.width != b.width)
			{
				return b.width.CompareTo(a.width);
			}
			if (a.height != b.height)
			{
				return b.height.CompareTo(a.height);
			}
			return b.refreshRate.CompareTo(a.refreshRate);
		});
		this.resolutionDropdown.ClearOptions();
		List<string> list = new List<string>();
		foreach (Resolution resolution in this.sortedResolutions)
		{
			string aspectRatio = this.GetAspectRatio(resolution.width, resolution.height);
			string item = string.Format("{0}x{1} ({2}) {3:0.##} Hz", new object[]
			{
				resolution.width,
				resolution.height,
				aspectRatio,
				resolution.refreshRate
			});
			list.Add(item);
		}
		this.resolutionDropdown.AddOptions(list);
		this.resolutionDropdown.RefreshShownValue();
		this.resolutionDropdown.SetValueWithoutNotify(PlayerPrefs.GetInt("resolution", 0));
	}

	// Token: 0x06000E88 RID: 3720 RVA: 0x00061AC0 File Offset: 0x0005FCC0
	public void SetResolution(int resolutionIndex)
	{
		if (this.sortedResolutions.Count == 0 || resolutionIndex < 0 || resolutionIndex >= this.sortedResolutions.Count)
		{
			Debug.LogWarning("Invalid resolution index: " + resolutionIndex.ToString());
			return;
		}
		Resolution resolution = this.sortedResolutions[resolutionIndex];
		if (Settings.Instance.isFullscreen)
		{
			Screen.SetResolution(resolution.width, resolution.height, Settings.Instance.exclusiveFullscreen ? FullScreenMode.ExclusiveFullScreen : FullScreenMode.FullScreenWindow, resolution.refreshRate);
		}
		else
		{
			Screen.SetResolution(resolution.width, resolution.height, FullScreenMode.Windowed);
		}
		Settings.Instance.ChangeResolution(resolutionIndex);
	}

	// Token: 0x06000E89 RID: 3721 RVA: 0x00061B67 File Offset: 0x0005FD67
	public void SetResolutionReal(TMP_Dropdown dropdown)
	{
		this.SetResolution(dropdown.value);
	}

	// Token: 0x06000E8A RID: 3722 RVA: 0x00061B78 File Offset: 0x0005FD78
	private string GetAspectRatio(int width, int height)
	{
		int num = this.GCD(width, height);
		return string.Format("{0}:{1}", width / num, height / num);
	}

	// Token: 0x06000E8B RID: 3723 RVA: 0x00061BA8 File Offset: 0x0005FDA8
	private int GCD(int a, int b)
	{
		while (b != 0)
		{
			int num = b;
			b = a % b;
			a = num;
		}
		return a;
	}

	// Token: 0x04000CCE RID: 3278
	[SerializeField]
	private TMP_Dropdown resolutionDropdown;

	// Token: 0x04000CCF RID: 3279
	private List<Resolution> sortedResolutions;

	// Token: 0x04000CD0 RID: 3280
	private int highestRefreshRate;
}
