using System;
using FishNet.Object;
using TMPro;
using UnityEngine;

// Token: 0x0200008B RID: 139
public class VisualInfo : NetworkBehaviour
{
	// Token: 0x060005C5 RID: 1477 RVA: 0x00024FF4 File Offset: 0x000231F4
	private void Update()
	{
		if (this.cam == null || base.IsOwner)
		{
			this.container.SetActive(false);
			return;
		}
		this.container.SetActive(true);
		Vector3 vector = this.cam.WorldToScreenPoint(this.lookAt.position + this.offset);
		if (base.transform.position != vector)
		{
			base.transform.position = vector;
		}
	}

	// Token: 0x060005C7 RID: 1479 RVA: 0x00025071 File Offset: 0x00023271
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_VisualInfo_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_VisualInfo_Assembly-CSharp.dll = true;
	}

	// Token: 0x060005C8 RID: 1480 RVA: 0x00025084 File Offset: 0x00023284
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_VisualInfo_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_VisualInfo_Assembly-CSharp.dll = true;
	}

	// Token: 0x060005C9 RID: 1481 RVA: 0x00025097 File Offset: 0x00023297
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060005CA RID: 1482 RVA: 0x00025097 File Offset: 0x00023297
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060005CB RID: 1483 RVA: 0x000023BA File Offset: 0x000005BA
	public virtual void Awake___UserLogic()
	{
	}

	// Token: 0x04000579 RID: 1401
	public new TextMeshProUGUI name;

	// Token: 0x0400057A RID: 1402
	[Header("Tweaks")]
	public Transform lookAt;

	// Token: 0x0400057B RID: 1403
	public Vector3 offset;

	// Token: 0x0400057C RID: 1404
	[Header("Logic")]
	public Camera cam;

	// Token: 0x0400057D RID: 1405
	public GameObject container;

	// Token: 0x0400057E RID: 1406
	private bool dll;

	// Token: 0x0400057F RID: 1407
	private bool dll;
}
