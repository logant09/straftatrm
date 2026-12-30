using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200000D RID: 13
[DefaultExecutionOrder(100000)]
public class CrosshairThing : MonoBehaviour
{
	// Token: 0x0600004E RID: 78 RVA: 0x0000364C File Offset: 0x0000184C
	public void TintColor(Color color)
	{
		this._currentColor = color;
		this.crosshair.image.color = this._currentColor;
		string value = ColorUtility.ToHtmlStringRGBA(color);
		PlayerPrefs.SetString("CrosshairTintColor", value);
		PlayerPrefs.Save();
	}

	// Token: 0x0600004F RID: 79 RVA: 0x00003690 File Offset: 0x00001890
	public void SizeSlider(string sizeText)
	{
		float num;
		if (!float.TryParse(sizeText, out num))
		{
			this.sizeSlider.SetTextWithoutNotify(this._currentSize.ToString("0.000"));
			return;
		}
		num = Mathf.Clamp(num, float.Epsilon, 100f);
		this.sizeSlider.SetTextWithoutNotify(num.ToString("0.000"));
		this._currentSize = num;
		this.crosshair.image.rectTransform.localScale = Vector3.one * this._currentSize;
		PlayerPrefs.SetFloat("CrosshairSize", num);
		PlayerPrefs.Save();
	}

	// Token: 0x06000050 RID: 80 RVA: 0x00003728 File Offset: 0x00001928
	private void NonImageThings()
	{
		if (PlayerPrefs.HasKey("CrosshairTintColor"))
		{
			string @string = PlayerPrefs.GetString("CrosshairTintColor");
			Color currentColor;
			if (ColorUtility.TryParseHtmlString("#" + @string, out currentColor))
			{
				this._currentColor = currentColor;
			}
		}
		if (PlayerPrefs.HasKey("CrosshairSize"))
		{
			float @float = PlayerPrefs.GetFloat("CrosshairSize");
			this._currentSize = Mathf.Clamp(@float, float.Epsilon, 100f);
		}
		if (PlayerPrefs.HasKey("CrosshairFilteringDisabled"))
		{
			this._filteringDisabled = (PlayerPrefs.GetInt("CrosshairFilteringDisabled") == 1);
		}
		this.crosshair.image.rectTransform.localScale = Vector3.one * this._currentSize;
		this.sizeSlider.SetTextWithoutNotify(this._currentSize.ToString("0.000"));
		this.crosshair.image.color = this._currentColor;
		this.tintColorSettings.color = this._currentColor;
		this.disableFilteringToggle.isOn = this._filteringDisabled;
	}

	// Token: 0x06000051 RID: 81 RVA: 0x0000382C File Offset: 0x00001A2C
	public void Awake()
	{
		this.crosshair.fixedCrosshair = this.crosshair.defaultFixedCrosshair;
		this.NonImageThings();
		if (PlayerPrefs.HasKey("CurrentCrosshairPath"))
		{
			string @string = PlayerPrefs.GetString("CurrentCrosshairPath");
			this._currentCrosshairPath = @string;
		}
		this.LoadCrosshairPaths();
		this.SetCrosshair();
	}

	// Token: 0x06000052 RID: 82 RVA: 0x0000387F File Offset: 0x00001A7F
	public void OpenFolder()
	{
		if (!Directory.Exists(CrosshairThing.CrosshairFolderPath))
		{
			Directory.CreateDirectory(CrosshairThing.CrosshairFolderPath);
		}
		Process.Start(CrosshairThing.CrosshairFolderPath);
	}

	// Token: 0x06000053 RID: 83 RVA: 0x000038A4 File Offset: 0x00001AA4
	public void LoadCrosshairPaths()
	{
		if (!Directory.Exists(CrosshairThing.CrosshairFolderPath))
		{
			Directory.CreateDirectory(CrosshairThing.CrosshairFolderPath);
		}
		string[] files = Directory.GetFiles(CrosshairThing.CrosshairFolderPath);
		this._crosshairPaths.Clear();
		this._crosshairPaths.Add("");
		string currentCrosshairPath = this._currentCrosshairPath;
		this._currentCrosshairPath = "";
		this._currentCrosshairIndex = 0;
		foreach (string text in files)
		{
			if (this._supportedExtensions.Contains(Path.GetExtension(text).ToLower()))
			{
				this._crosshairPaths.Add(text);
				if (currentCrosshairPath == text)
				{
					this._currentCrosshairIndex = this._crosshairPaths.Count - 1;
					this._currentCrosshairPath = text;
				}
			}
		}
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00003960 File Offset: 0x00001B60
	public void UpArrow()
	{
		this._currentCrosshairIndex++;
		if (this._currentCrosshairIndex >= this._crosshairPaths.Count)
		{
			this._currentCrosshairIndex = 0;
		}
		this.SetCrosshair();
	}

	// Token: 0x06000055 RID: 85 RVA: 0x00003990 File Offset: 0x00001B90
	public void DownArrow()
	{
		this._currentCrosshairIndex--;
		if (this._currentCrosshairIndex < 0)
		{
			this._currentCrosshairIndex = this._crosshairPaths.Count - 1;
		}
		this.SetCrosshair();
	}

	// Token: 0x06000056 RID: 86 RVA: 0x000039C4 File Offset: 0x00001BC4
	public void SetCrosshair()
	{
		string text = this._crosshairPaths[this._currentCrosshairIndex];
		if (string.IsNullOrEmpty(text))
		{
			this.LoadDefaultCrosshair();
			return;
		}
		Sprite sprite;
		if (!this.LoadNewCrosshair(text, out sprite))
		{
			PauseManager.Instance.WriteOfflineLog("Failed to load crosshair at path: " + text);
			this.LoadDefaultCrosshair();
			return;
		}
		this.crosshair.fixedCrosshair = sprite;
		this.crosshair.fixedCrosshairSize = sprite.rect.size;
		this.previewImage.sprite = sprite;
		this._currentCrosshairPath = text;
		PlayerPrefs.SetString("CurrentCrosshairPath", text);
		PlayerPrefs.Save();
	}

	// Token: 0x06000057 RID: 87 RVA: 0x00003A64 File Offset: 0x00001C64
	public bool LoadNewCrosshair(string path, out Sprite sprite)
	{
		if (!File.Exists(path))
		{
			sprite = null;
			return false;
		}
		byte[] data = File.ReadAllBytes(path);
		Texture2D texture2D = new Texture2D(1, 1);
		texture2D.filterMode = (this._filteringDisabled ? FilterMode.Point : FilterMode.Bilinear);
		if (!texture2D.LoadImage(data))
		{
			sprite = null;
			return false;
		}
		Rect rect = new Rect(0f, 0f, (float)texture2D.width, (float)texture2D.height);
		sprite = Sprite.Create(texture2D, rect, new Vector2(0.5f, 0.5f));
		return true;
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00003AE8 File Offset: 0x00001CE8
	public void LoadDefaultCrosshair()
	{
		this.crosshair.fixedCrosshair = this.crosshair.defaultFixedCrosshair;
		this.crosshair.fixedCrosshairSize = new Vector2(400f, 400f);
		this.previewImage.sprite = this.crosshair.defaultFixedCrosshair;
		this._currentCrosshairPath = "";
		this._currentCrosshairIndex = 0;
		PlayerPrefs.SetString("CurrentCrosshairPath", "");
		PlayerPrefs.Save();
	}

	// Token: 0x06000059 RID: 89 RVA: 0x00003B64 File Offset: 0x00001D64
	public void DisableFiltering(bool disable)
	{
		FilterMode filterMode = disable ? FilterMode.Point : FilterMode.Bilinear;
		this.crosshair.invisibleCrosshair.texture.filterMode = filterMode;
		this.crosshair.nogunCrosshair.texture.filterMode = filterMode;
		this.crosshair.standCrosshair.texture.filterMode = filterMode;
		this.crosshair.sprintCrosshair.texture.filterMode = filterMode;
		this.crosshair.defaultFixedCrosshair.texture.filterMode = filterMode;
		if (this.crosshair.fixedCrosshair)
		{
			this.crosshair.fixedCrosshair.texture.filterMode = filterMode;
		}
		this._filteringDisabled = disable;
		PlayerPrefs.SetInt("CrosshairFilteringDisabled", disable ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x04000055 RID: 85
	[SerializeField]
	private Crosshair crosshair;

	// Token: 0x04000056 RID: 86
	[SerializeField]
	private ColorInputSetting tintColorSettings;

	// Token: 0x04000057 RID: 87
	[SerializeField]
	private TMP_InputField sizeSlider;

	// Token: 0x04000058 RID: 88
	[SerializeField]
	private Toggle disableFilteringToggle;

	// Token: 0x04000059 RID: 89
	private Color _currentColor = Color.white;

	// Token: 0x0400005A RID: 90
	private float _currentSize = 1f;

	// Token: 0x0400005B RID: 91
	[SerializeField]
	private Image previewImage;

	// Token: 0x0400005C RID: 92
	public static readonly string CrosshairFolderPath = Application.streamingAssetsPath + "/Crosshairs";

	// Token: 0x0400005D RID: 93
	private string[] _supportedExtensions = new string[]
	{
		".png",
		".jpg",
		".jpeg"
	};

	// Token: 0x0400005E RID: 94
	private List<string> _crosshairPaths = new List<string>();

	// Token: 0x0400005F RID: 95
	private string _currentCrosshairPath = "";

	// Token: 0x04000060 RID: 96
	private int _currentCrosshairIndex;

	// Token: 0x04000061 RID: 97
	private bool _filteringDisabled;
}
