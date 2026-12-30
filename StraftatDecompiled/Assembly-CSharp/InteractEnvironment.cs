using System;
using FishNet.Object;
using UnityEngine;

// Token: 0x02000091 RID: 145
public abstract class InteractEnvironment : NetworkBehaviour
{
	// Token: 0x060005DE RID: 1502 RVA: 0x00025261 File Offset: 0x00023461
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060005DF RID: 1503
	public abstract void OnInteract(Transform player);

	// Token: 0x060005E0 RID: 1504
	public abstract void OnFocus();

	// Token: 0x060005E1 RID: 1505
	public abstract void OnLoseFocus();

	// Token: 0x060005E3 RID: 1507 RVA: 0x00025275 File Offset: 0x00023475
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_InteractEnvironment_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_InteractEnvironment_Assembly-CSharp.dll = true;
	}

	// Token: 0x060005E4 RID: 1508 RVA: 0x00025288 File Offset: 0x00023488
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_InteractEnvironment_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_InteractEnvironment_Assembly-CSharp.dll = true;
	}

	// Token: 0x060005E5 RID: 1509 RVA: 0x0002529B File Offset: 0x0002349B
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060005E6 RID: 1510 RVA: 0x000252A9 File Offset: 0x000234A9
	public virtual void Awake___UserLogic()
	{
		base.gameObject.layer = 19;
	}

	// Token: 0x04000587 RID: 1415
	public string popupText;

	// Token: 0x04000588 RID: 1416
	private bool dll;

	// Token: 0x04000589 RID: 1417
	private bool dll;
}
