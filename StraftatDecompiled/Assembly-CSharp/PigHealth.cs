using System;
using UnityEngine;

// Token: 0x02000006 RID: 6
public class PigHealth : Pigeon
{
	// Token: 0x06000024 RID: 36 RVA: 0x000023BA File Offset: 0x000005BA
	private void Start()
	{
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00002E6B File Offset: 0x0000106B
	public new void Die()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000026 RID: 38 RVA: 0x000023BA File Offset: 0x000005BA
	private void Update()
	{
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00002F01 File Offset: 0x00001101
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_PigHealth_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_PigHealth_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
	}

	// Token: 0x06000029 RID: 41 RVA: 0x00002F1A File Offset: 0x0000111A
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_PigHealth_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_PigHealth_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00002F33 File Offset: 0x00001133
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00002F41 File Offset: 0x00001141
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		base.Awake();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600002C RID: 44 RVA: 0x000023BA File Offset: 0x000005BA
	public override void Awake___UserLogic()
	{
	}

	// Token: 0x0400003C RID: 60
	private bool dll;

	// Token: 0x0400003D RID: 61
	private bool dll;
}
