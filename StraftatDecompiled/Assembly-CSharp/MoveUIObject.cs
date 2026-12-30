using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x02000157 RID: 343
public class MoveUIObject : MonoBehaviour
{
	// Token: 0x06000FA2 RID: 4002 RVA: 0x000665E0 File Offset: 0x000647E0
	private void Awake()
	{
		this.activePosition = base.transform.localPosition;
		base.transform.localPosition = this.activePosition + this.offset;
		this.state = false;
		this.initiated = true;
		base.transform.localPosition = this.activePosition + this.offset;
	}

	// Token: 0x06000FA3 RID: 4003 RVA: 0x00066644 File Offset: 0x00064844
	private void OnEnable()
	{
		base.transform.localPosition = this.activePosition + this.offset;
		this.state = false;
	}

	// Token: 0x06000FA4 RID: 4004 RVA: 0x000023BA File Offset: 0x000005BA
	private void Update()
	{
	}

	// Token: 0x06000FA5 RID: 4005 RVA: 0x0006666C File Offset: 0x0006486C
	[ContextMenu("ChangeState")]
	public void ChangeState()
	{
		this.state = !this.state;
		if (this.state)
		{
			base.transform.DOLocalMove(this.activePosition, this.duration, false).SetEase(this.ease);
			return;
		}
		base.transform.DOLocalMove(this.activePosition + this.offset, this.duration, false).SetEase(this.ease);
	}

	// Token: 0x06000FA6 RID: 4006 RVA: 0x000666E4 File Offset: 0x000648E4
	public void ChooseState(bool state)
	{
		if (this.state == state)
		{
			return;
		}
		this.state = state;
		if (state)
		{
			base.transform.DOLocalMove(this.activePosition, this.duration, false).SetEase(this.ease);
			return;
		}
		base.transform.DOLocalMove(this.activePosition + this.offset, this.duration, false).SetEase(this.ease);
	}

	// Token: 0x04000DF5 RID: 3573
	private Vector3 activePosition;

	// Token: 0x04000DF6 RID: 3574
	[SerializeField]
	private Vector3 offset = new Vector3(3f, 0f, 0f);

	// Token: 0x04000DF7 RID: 3575
	[SerializeField]
	private float duration = 0.8f;

	// Token: 0x04000DF8 RID: 3576
	[SerializeField]
	private Ease ease = Ease.Linear;

	// Token: 0x04000DF9 RID: 3577
	private bool state;

	// Token: 0x04000DFA RID: 3578
	private bool initiated;
}
