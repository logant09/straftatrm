using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x02000154 RID: 340
public class MenuHUDTween : MonoBehaviour
{
	// Token: 0x06000F8E RID: 3982 RVA: 0x000662D0 File Offset: 0x000644D0
	private void Start()
	{
		if (this.displayed)
		{
			base.transform.localScale = Vector3.one;
			base.transform.position = this.displayedPosition.position;
			return;
		}
		base.transform.localScale = Vector3.zero;
		base.transform.position = this.hiddenPosition.position;
	}

	// Token: 0x06000F8F RID: 3983 RVA: 0x00066332 File Offset: 0x00064532
	private void Update()
	{
		if (base.transform.position == this.hiddenPosition.position)
		{
			base.transform.localScale = Vector3.zero;
			return;
		}
		base.transform.localScale = Vector3.one;
	}

	// Token: 0x06000F90 RID: 3984 RVA: 0x00066374 File Offset: 0x00064574
	public void ChangeState()
	{
		base.transform.DOKill(false);
		if (this.displayed)
		{
			base.transform.DOMove(this.hiddenPosition.position, this.lerpTime, false).SetEase(this.easeType);
		}
		else
		{
			base.transform.DOMove(this.displayedPosition.position, this.lerpTime, false).SetEase(this.easeType);
		}
		this.displayed = !this.displayed;
	}

	// Token: 0x06000F91 RID: 3985 RVA: 0x000663F9 File Offset: 0x000645F9
	public void SetEnabled()
	{
		base.transform.DOKill(false);
		base.transform.DOMove(this.displayedPosition.position, this.lerpTime, false).SetEase(this.easeType);
		this.displayed = true;
	}

	// Token: 0x06000F92 RID: 3986 RVA: 0x00066438 File Offset: 0x00064638
	public void SetDisabled()
	{
		base.transform.DOKill(false);
		base.transform.DOMove(this.hiddenPosition.position, this.lerpTime, false).SetEase(this.easeType);
		this.displayed = false;
	}

	// Token: 0x04000DE9 RID: 3561
	public bool displayed;

	// Token: 0x04000DEA RID: 3562
	[Space]
	[SerializeField]
	private Transform hiddenPosition;

	// Token: 0x04000DEB RID: 3563
	[SerializeField]
	private Transform displayedPosition;

	// Token: 0x04000DEC RID: 3564
	[Space]
	[SerializeField]
	private Ease easeType;

	// Token: 0x04000DED RID: 3565
	[SerializeField]
	private float lerpTime;
}
