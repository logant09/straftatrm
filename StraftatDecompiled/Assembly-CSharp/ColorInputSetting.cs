using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

// Token: 0x02000022 RID: 34
public class ColorInputSetting : MonoBehaviour
{
	// Token: 0x06000122 RID: 290 RVA: 0x000071C4 File Offset: 0x000053C4
	public void Start()
	{
		this.redText.SetTextWithoutNotify(((int)(this.color.r * 255f)).ToString());
		this.greenText.SetTextWithoutNotify(((int)(this.color.g * 255f)).ToString());
		this.blueText.SetTextWithoutNotify(((int)(this.color.b * 255f)).ToString());
		this.alphaText.SetTextWithoutNotify(((int)(this.color.a * 255f)).ToString());
		this.previewImage.color = this.color;
	}

	// Token: 0x06000123 RID: 291 RVA: 0x00007278 File Offset: 0x00005478
	public void Red(string redInput)
	{
		int num = int.Parse(redInput);
		if (num < 0 || num > 255)
		{
			num = Mathf.Clamp(num, 0, 255);
			this.redText.text = num.ToString();
		}
		this.color.r = (float)num / 255f;
		this.OnColorChanged();
	}

	// Token: 0x06000124 RID: 292 RVA: 0x000072D0 File Offset: 0x000054D0
	public void Green(string greenInput)
	{
		int num = int.Parse(greenInput);
		if (num < 0 || num > 255)
		{
			num = Mathf.Clamp(num, 0, 255);
			this.greenText.text = num.ToString();
		}
		this.color.g = (float)num / 255f;
		this.OnColorChanged();
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00007328 File Offset: 0x00005528
	public void Blue(string blueInput)
	{
		int num = int.Parse(blueInput);
		if (num < 0 || num > 255)
		{
			num = Mathf.Clamp(num, 0, 255);
			this.blueText.text = num.ToString();
		}
		this.color.b = (float)num / 255f;
		this.OnColorChanged();
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00007380 File Offset: 0x00005580
	public void Alpha(string alphaInput)
	{
		int num = int.Parse(alphaInput);
		if (num < 0 || num > 255)
		{
			num = Mathf.Clamp(num, 0, 255);
			this.alphaText.text = num.ToString();
		}
		this.color.a = (float)num / 255f;
		this.OnColorChanged();
	}

	// Token: 0x06000127 RID: 295 RVA: 0x000073D8 File Offset: 0x000055D8
	public void OnColorChanged()
	{
		this.previewImage.color = this.color;
		this.onColorChanged.Invoke(this.color);
	}

	// Token: 0x040000D7 RID: 215
	[FormerlySerializedAs("outlineColor")]
	[HideInInspector]
	public Color color = Color.black;

	// Token: 0x040000D8 RID: 216
	public UnityEvent<Color> onColorChanged;

	// Token: 0x040000D9 RID: 217
	[SerializeField]
	private TMP_InputField redText;

	// Token: 0x040000DA RID: 218
	[SerializeField]
	private TMP_InputField greenText;

	// Token: 0x040000DB RID: 219
	[SerializeField]
	private TMP_InputField blueText;

	// Token: 0x040000DC RID: 220
	[SerializeField]
	private TMP_InputField alphaText;

	// Token: 0x040000DD RID: 221
	[SerializeField]
	private Image previewImage;
}
