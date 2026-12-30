using System;
using System.Collections;
using FishNet.Object;
using UnityEngine;

// Token: 0x02000018 RID: 24
public class BulletTrailAutoDestroy : NetworkBehaviour
{
	// Token: 0x060000A1 RID: 161 RVA: 0x00005523 File Offset: 0x00003723
	private void Start()
	{
		base.StartCoroutine(this.DespawnTrail());
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00005532 File Offset: 0x00003732
	private IEnumerator DespawnTrail()
	{
		yield return new WaitForSeconds(0.4f);
		base.Despawn(base.gameObject, null);
		yield break;
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x00005541 File Offset: 0x00003741
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_BulletTrailAutoDestroy_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_BulletTrailAutoDestroy_Assembly-CSharp.dll = true;
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00005554 File Offset: 0x00003754
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_BulletTrailAutoDestroy_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_BulletTrailAutoDestroy_Assembly-CSharp.dll = true;
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00005567 File Offset: 0x00003767
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00005567 File Offset: 0x00003767
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x000023BA File Offset: 0x000005BA
	public virtual void Awake___UserLogic()
	{
	}

	// Token: 0x0400009E RID: 158
	private bool dll;

	// Token: 0x0400009F RID: 159
	private bool dll;
}
