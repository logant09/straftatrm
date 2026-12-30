using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200014B RID: 331
public class ChangeTextValue : MonoBehaviour
{
	// Token: 0x06000F60 RID: 3936 RVA: 0x0006548B File Offset: 0x0006368B
	private void Awake()
	{
		this.textMesh = base.transform.GetComponentInChildren<TextMeshProUGUI>();
		this._slider = base.transform.GetComponentInChildren<Slider>();
	}

	// Token: 0x06000F61 RID: 3937 RVA: 0x000654B0 File Offset: 0x000636B0
	private void Start()
	{
		if (Mathf.Round(this._slider.value * this.factor2) * this.factor % 2f == 0f || Mathf.Round(this._slider.value * this.factor2) * this.factor % 2f == 1f)
		{
			this.textMesh.text = (Mathf.Round(this._slider.value * this.factor2) * this.factor).ToString() + ".0";
			return;
		}
		this.textMesh.text = (Mathf.Round(this._slider.value * this.factor2) * this.factor).ToString(this.correct);
	}

	// Token: 0x06000F62 RID: 3938 RVA: 0x00065588 File Offset: 0x00063788
	public void ChangeIntValue(Slider value)
	{
		if (Mathf.Round(value.value * this.factor2) * this.factor % 2f == 0f || Mathf.Round(value.value * this.factor2) * this.factor % 2f == 1f)
		{
			this.textMesh.text = (Mathf.Round(value.value * this.factor2) * this.factor).ToString() + ".0";
			return;
		}
		this.textMesh.text = (Mathf.Round(value.value * this.factor2) * this.factor).ToString(this.correct);
	}

	// Token: 0x04000D91 RID: 3473
	private TextMeshProUGUI textMesh;

	// Token: 0x04000D92 RID: 3474
	private Slider _slider;

	// Token: 0x04000D93 RID: 3475
	[SerializeField]
	private float factor = 0.01f;

	// Token: 0x04000D94 RID: 3476
	[SerializeField]
	private float factor2 = 100f;

	// Token: 0x04000D95 RID: 3477
	[SerializeField]
	private string correct = "F2";
}
