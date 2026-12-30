using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000156 RID: 342
public class ModelButtonTween : MonoBehaviour
{
	// Token: 0x06000F9B RID: 3995 RVA: 0x000664DD File Offset: 0x000646DD
	private void Start()
	{
		this.initialPosition = base.transform.localPosition;
		if (this.direction == Vector3.zero)
		{
			this.direction = Vector3.forward;
		}
	}

	// Token: 0x06000F9C RID: 3996 RVA: 0x0006650D File Offset: 0x0006470D
	public void Hover()
	{
		base.transform.DOLocalMove(this.initialPosition - this.direction * this.hoverAmount, this.tweenDuration, false);
	}

	// Token: 0x06000F9D RID: 3997 RVA: 0x0006653E File Offset: 0x0006473E
	public void Leave()
	{
		base.transform.DOLocalMove(this.initialPosition, this.tweenDuration, false);
	}

	// Token: 0x06000F9E RID: 3998 RVA: 0x00066559 File Offset: 0x00064759
	public void Press()
	{
		base.transform.DOLocalMove(this.initialPosition - this.direction * this.pressAmount, this.tweenDuration, false);
	}

	// Token: 0x06000F9F RID: 3999 RVA: 0x0006650D File Offset: 0x0006470D
	public void Release()
	{
		base.transform.DOLocalMove(this.initialPosition - this.direction * this.hoverAmount, this.tweenDuration, false);
	}

	// Token: 0x06000FA0 RID: 4000 RVA: 0x0006658A File Offset: 0x0006478A
	private void OnDisable()
	{
		if (this.initialPosition != Vector3.zero)
		{
			base.transform.localPosition = this.initialPosition;
		}
	}

	// Token: 0x04000DEF RID: 3567
	[SerializeField]
	private float hoverAmount = 0.15f;

	// Token: 0x04000DF0 RID: 3568
	[SerializeField]
	private float pressAmount = 0.3f;

	// Token: 0x04000DF1 RID: 3569
	[SerializeField]
	private float tweenDuration = 0.04f;

	// Token: 0x04000DF2 RID: 3570
	[SerializeField]
	private Ease ease = Ease.Linear;

	// Token: 0x04000DF3 RID: 3571
	[SerializeField]
	private Vector3 direction;

	// Token: 0x04000DF4 RID: 3572
	private Vector3 initialPosition;
}
