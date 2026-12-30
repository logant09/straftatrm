using System;
using FishNet.Object;

// Token: 0x02000092 RID: 146
public abstract class Interactable : NetworkBehaviour
{
	// Token: 0x060005E7 RID: 1511 RVA: 0x000252B8 File Offset: 0x000234B8
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060005E8 RID: 1512
	public abstract void OnInteract();

	// Token: 0x060005E9 RID: 1513
	public abstract void OnFocus();

	// Token: 0x060005EA RID: 1514
	public abstract void OnLoseFocus();

	// Token: 0x060005EC RID: 1516 RVA: 0x000252CC File Offset: 0x000234CC
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_Interactable_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_Interactable_Assembly-CSharp.dll = true;
	}

	// Token: 0x060005ED RID: 1517 RVA: 0x000252DF File Offset: 0x000234DF
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_Interactable_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_Interactable_Assembly-CSharp.dll = true;
	}

	// Token: 0x060005EE RID: 1518 RVA: 0x000252F2 File Offset: 0x000234F2
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060005EF RID: 1519 RVA: 0x00025300 File Offset: 0x00023500
	public virtual void Awake___UserLogic()
	{
		base.gameObject.layer = 7;
		this.canTake = true;
	}

	// Token: 0x0400058A RID: 1418
	public bool canTake;

	// Token: 0x0400058B RID: 1419
	private bool dll;

	// Token: 0x0400058C RID: 1420
	private bool dll;
}
