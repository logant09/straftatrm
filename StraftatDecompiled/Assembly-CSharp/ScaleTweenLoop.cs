using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x0200015C RID: 348
public class ScaleTweenLoop : MonoBehaviour
{
	// Token: 0x06000FB3 RID: 4019 RVA: 0x00066898 File Offset: 0x00064A98
	private void Start()
	{
		if (this.loopOnStart)
		{
			base.transform.DOScale(base.transform.localScale * this.size, this.time).SetEase(this.ease).SetLoops(-1, LoopType.Yoyo);
		}
	}

	// Token: 0x06000FB4 RID: 4020 RVA: 0x000668E8 File Offset: 0x00064AE8
	public void TempTween()
	{
		base.transform.DOScale(base.transform.localScale * this.size, this.time).SetEase(this.ease).SetLoops(this.loopsAmount, LoopType.Yoyo);
	}

	// Token: 0x04000DFF RID: 3583
	[SerializeField]
	private Ease ease;

	// Token: 0x04000E00 RID: 3584
	[SerializeField]
	private float time = 0.5f;

	// Token: 0x04000E01 RID: 3585
	[SerializeField]
	private float size = 1.5f;

	// Token: 0x04000E02 RID: 3586
	[SerializeField]
	private int loopsAmount = 2;

	// Token: 0x04000E03 RID: 3587
	[SerializeField]
	private bool loopOnStart;
}
