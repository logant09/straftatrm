using System;
using FishNet.Component.Transforming;
using FishNet.Object;
using UnityEngine;

// Token: 0x02000071 RID: 113
public class MovingPlatformParent : NetworkBehaviour
{
	// Token: 0x060004A1 RID: 1185 RVA: 0x0001FCA2 File Offset: 0x0001DEA2
	private void Start()
	{
		if (base.GetComponent<NetworkTransform>() != null)
		{
			base.GetComponent<NetworkTransform>().enabled = false;
		}
	}

	// Token: 0x060004A2 RID: 1186 RVA: 0x0001FCBE File Offset: 0x0001DEBE
	private void Update()
	{
		this.movingVector = base.transform.position - this.previousPosition;
		this.previousPosition = base.transform.position;
	}

	// Token: 0x060004A4 RID: 1188 RVA: 0x0001FCFC File Offset: 0x0001DEFC
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_MovingPlatformParent_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_MovingPlatformParent_Assembly-CSharp.dll = true;
	}

	// Token: 0x060004A5 RID: 1189 RVA: 0x0001FD0F File Offset: 0x0001DF0F
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_MovingPlatformParent_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_MovingPlatformParent_Assembly-CSharp.dll = true;
	}

	// Token: 0x060004A6 RID: 1190 RVA: 0x0001FD22 File Offset: 0x0001DF22
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060004A7 RID: 1191 RVA: 0x0001FD22 File Offset: 0x0001DF22
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060004A8 RID: 1192 RVA: 0x000023BA File Offset: 0x000005BA
	public virtual void Awake___UserLogic()
	{
	}

	// Token: 0x040004C7 RID: 1223
	public bool doesEject = true;

	// Token: 0x040004C8 RID: 1224
	public Vector3 movingVector;

	// Token: 0x040004C9 RID: 1225
	private Vector3 previousPosition;

	// Token: 0x040004CA RID: 1226
	private bool dll;

	// Token: 0x040004CB RID: 1227
	private bool dll;
}
