using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x02000035 RID: 53
public class HUDTween : MonoBehaviour
{
	// Token: 0x06000220 RID: 544 RVA: 0x000120FB File Offset: 0x000102FB
	private void Start()
	{
		this.clientScript = base.GetComponentInParent<PlayerValues>().SyncAccessor_playerClient;
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00012110 File Offset: 0x00010310
	private void Update()
	{
		if (this.clientScript.nonSteamworksTransport)
		{
			this.hudUp.DOLocalMove(Vector3.zero, this.tweenTime, false).SetEase(this.ease);
			this.hudDown.DOLocalMove(Vector3.zero, this.tweenTime, false).SetEase(this.ease);
		}
		if (Input.GetKeyDown(KeyCode.O) && Input.GetKey(KeyCode.LeftControl) && Application.isEditor)
		{
			this.hudUp.gameObject.SetActive(!this.hudUp.gameObject.activeSelf);
			this.hudDown.gameObject.SetActive(!this.hudDown.gameObject.activeSelf);
		}
		if (this.trigger)
		{
			return;
		}
		if (!this.trigger && PauseManager.Instance.onStartRoundScreen)
		{
			this.trigger = true;
			this.hudUp.DOLocalMove(Vector3.zero, this.tweenTime, false).SetEase(this.ease);
			this.hudDown.DOLocalMove(Vector3.zero, this.tweenTime, false).SetEase(this.ease);
		}
	}

	// Token: 0x06000222 RID: 546 RVA: 0x0001223C File Offset: 0x0001043C
	public void MoveUp()
	{
		this.hudUp.DOLocalMove(Vector3.zero, this.tweenTime, false).SetEase(this.ease);
		this.hudDown.DOLocalMove(Vector3.zero, this.tweenTime, false).SetEase(this.ease);
	}

	// Token: 0x040002AA RID: 682
	[SerializeField]
	private Transform hudUp;

	// Token: 0x040002AB RID: 683
	[SerializeField]
	private Transform hudDown;

	// Token: 0x040002AC RID: 684
	[SerializeField]
	private float tweenTime = 0.4f;

	// Token: 0x040002AD RID: 685
	[SerializeField]
	private Ease ease;

	// Token: 0x040002AE RID: 686
	private bool trigger;

	// Token: 0x040002AF RID: 687
	private ClientInstance clientScript;
}
