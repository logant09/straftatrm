using System;
using System.Collections;
using DG.Tweening;
using FishNet;
using FishNet.Component.Utility;
using TMPro;
using UnityEngine;

// Token: 0x02000150 RID: 336
public class HUD : MonoBehaviour
{
	// Token: 0x06000F7A RID: 3962 RVA: 0x00065D9B File Offset: 0x00063F9B
	private IEnumerator Start()
	{
		if (!this.fpsDisplay)
		{
			yield break;
		}
		for (;;)
		{
			this.count = 1f / Time.unscaledDeltaTime;
			yield return new WaitForSeconds(0.1f);
		}
		yield break;
	}

	// Token: 0x06000F7B RID: 3963 RVA: 0x00065DAA File Offset: 0x00063FAA
	private void Awake()
	{
		this.pauseManager = PauseManager.Instance;
		this.text = base.GetComponent<TMP_Text>();
		this.PingDisplay = InstanceFinder.NetworkManager.GetComponent<PingDisplay>();
	}

	// Token: 0x06000F7C RID: 3964 RVA: 0x00065DD4 File Offset: 0x00063FD4
	private void Update()
	{
		if (this.ammoRight)
		{
			if (this.text.text != this.pauseManager.rightGunAmmo.text)
			{
				base.transform.DOKill(false);
				base.transform.parent.localScale = Vector3.one;
				base.transform.parent.DOPunchScale(new Vector3(1.15f, 1.15f, 1.15f), 0.1f, 10, 1f);
			}
			else
			{
				base.transform.parent.DOScale(Vector3.one, 0.3f);
			}
			this.text.text = this.pauseManager.rightGunAmmo.text;
		}
		if (this.ammoLeft)
		{
			if (this.text.text != this.pauseManager.leftGunAmmo.text)
			{
				base.transform.DOKill(false);
				base.transform.parent.localScale = Vector3.one;
				base.transform.parent.DOPunchScale(new Vector3(1.15f, 1.15f, 1.15f), 0.1f, 10, 1f);
			}
			else
			{
				base.transform.parent.DOScale(Vector3.one, 0.3f);
			}
			this.text.text = this.pauseManager.leftGunAmmo.text;
		}
		if (this.ammoReloadRight)
		{
			this.text.text = this.pauseManager.rightGunAmmoReload.text;
		}
		if (this.ammoReloadLeft)
		{
			this.text.text = this.pauseManager.leftGunAmmoReload.text;
		}
		if (this.pingDisplay)
		{
			this.text.text = this.PingDisplay.ping.ToString();
		}
		if (this.fpsDisplay)
		{
			this.text.text = Mathf.Round(this.count).ToString();
		}
	}

	// Token: 0x04000DCA RID: 3530
	private PauseManager pauseManager;

	// Token: 0x04000DCB RID: 3531
	private TMP_Text text;

	// Token: 0x04000DCC RID: 3532
	[SerializeField]
	private bool ammoRight;

	// Token: 0x04000DCD RID: 3533
	[SerializeField]
	private bool ammoReloadRight;

	// Token: 0x04000DCE RID: 3534
	[SerializeField]
	private bool ammoLeft;

	// Token: 0x04000DCF RID: 3535
	[SerializeField]
	private bool ammoReloadLeft;

	// Token: 0x04000DD0 RID: 3536
	[SerializeField]
	private bool pingDisplay;

	// Token: 0x04000DD1 RID: 3537
	[SerializeField]
	private bool fpsDisplay;

	// Token: 0x04000DD2 RID: 3538
	private PingDisplay PingDisplay;

	// Token: 0x04000DD3 RID: 3539
	private float count;

	// Token: 0x04000DD4 RID: 3540
	public bool display;
}
