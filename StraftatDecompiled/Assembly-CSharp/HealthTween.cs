using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

// Token: 0x02000066 RID: 102
public class HealthTween : MonoBehaviour
{
	// Token: 0x06000456 RID: 1110 RVA: 0x0001E163 File Offset: 0x0001C363
	private void Start()
	{
		this.timer = this.timeBetweenHeartBeat;
		this.timeBetweenHeartBeatFunc = this.timeBetweenHeartBeat;
	}

	// Token: 0x06000457 RID: 1111 RVA: 0x0001E180 File Offset: 0x0001C380
	private void Update()
	{
		this.timer -= Time.deltaTime;
		this.text.text = Mathf.Ceil(this.health / 4f * 100f).ToString();
		if (this.timer < 0f)
		{
			this.timer = this.timeBetweenHeartBeatFunc;
			this.heart.DOPunchScale(new Vector3(this.heartScale, this.heartScale, this.heartScale), this.heartSpeed, 10, 1f).OnComplete(delegate
			{
				this.heart.DOPunchScale(new Vector3(this.littleHeartScale, this.littleHeartScale, this.littleHeartScale), this.heartSpeed, 10, 1f);
			});
		}
		this.timeBetweenHeartBeatFunc = Mathf.Lerp(this.timeBetweenHeartBeat, 0.43f, 1f - this.health / 4f);
	}

	// Token: 0x06000458 RID: 1112 RVA: 0x0001E24C File Offset: 0x0001C44C
	public void ChangeState()
	{
		base.transform.DOKill(false);
		base.transform.localScale = Vector3.one;
		base.transform.DOPunchScale(this.sizeTween, this.duration, 10, 1f);
		Color color = Color.Lerp(this.firstColor, this.lastColor, 1f - this.health / 4f);
		this.text.color = color;
		this.text.fontSharedMaterial.SetColor(ShaderUtilities.ID_GlowColor, color);
		this.text.outlineColor = color;
	}

	// Token: 0x04000477 RID: 1143
	public float health;

	// Token: 0x04000478 RID: 1144
	[SerializeField]
	private Color firstColor;

	// Token: 0x04000479 RID: 1145
	[SerializeField]
	private Color lastColor;

	// Token: 0x0400047A RID: 1146
	[Space]
	[SerializeField]
	private Vector3 sizeTween = new Vector3(1.2f, 1.2f, 1.2f);

	// Token: 0x0400047B RID: 1147
	[SerializeField]
	private float duration = 0.3f;

	// Token: 0x0400047C RID: 1148
	[SerializeField]
	private int vibrato;

	// Token: 0x0400047D RID: 1149
	[SerializeField]
	private TMP_Text text;

	// Token: 0x0400047E RID: 1150
	[SerializeField]
	private Transform heart;

	// Token: 0x0400047F RID: 1151
	[SerializeField]
	private float timeBetweenHeartBeat = 1f;

	// Token: 0x04000480 RID: 1152
	[SerializeField]
	private float heartScale = 1.09f;

	// Token: 0x04000481 RID: 1153
	[SerializeField]
	private float littleHeartScale = 1.04f;

	// Token: 0x04000482 RID: 1154
	[SerializeField]
	private float heartSpeed = 0.08f;

	// Token: 0x04000483 RID: 1155
	private float timeBetweenHeartBeatFunc;

	// Token: 0x04000484 RID: 1156
	private float timer;
}
