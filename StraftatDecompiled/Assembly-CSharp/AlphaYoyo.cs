using System;
using TMPro;
using UnityEngine;

// Token: 0x02000148 RID: 328
public class AlphaYoyo : MonoBehaviour
{
	// Token: 0x06000F53 RID: 3923 RVA: 0x00065309 File Offset: 0x00063509
	private void Start()
	{
		this.text = base.GetComponent<TextMeshProUGUI>();
		this.initialColor = this.text.color;
	}

	// Token: 0x06000F54 RID: 3924 RVA: 0x00065328 File Offset: 0x00063528
	private void Update()
	{
		if (!this.enabled)
		{
			return;
		}
		this.timer += Time.deltaTime * this.speed;
		this.alpha = Mathf.Lerp(this.floorLimit, this.ceilLimit, Mathf.Abs(Mathf.Cos(this.timer)));
		this.text.color = new Color(this.text.color.r, this.text.color.g, this.text.color.b, this.alpha);
	}

	// Token: 0x06000F55 RID: 3925 RVA: 0x000653C4 File Offset: 0x000635C4
	public void InvertState()
	{
		this.enabled = !this.enabled;
		if (!this.enabled)
		{
			this.text.color = this.initialColor;
		}
	}

	// Token: 0x06000F56 RID: 3926 RVA: 0x000653EE File Offset: 0x000635EE
	public void SetState(bool state)
	{
		this.enabled = state;
		if (!this.enabled)
		{
			this.text.color = this.initialColor;
		}
	}

	// Token: 0x04000D87 RID: 3463
	[SerializeField]
	private float speed = 1f;

	// Token: 0x04000D88 RID: 3464
	[SerializeField]
	private float floorLimit = 0.5f;

	// Token: 0x04000D89 RID: 3465
	[SerializeField]
	private float ceilLimit = 1f;

	// Token: 0x04000D8A RID: 3466
	private TextMeshProUGUI text;

	// Token: 0x04000D8B RID: 3467
	private float alpha;

	// Token: 0x04000D8C RID: 3468
	private float timer;

	// Token: 0x04000D8D RID: 3469
	private new bool enabled = true;

	// Token: 0x04000D8E RID: 3470
	private Color initialColor;
}
