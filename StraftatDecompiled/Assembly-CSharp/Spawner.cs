using System;
using FishNet.Object;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000169 RID: 361
public abstract class Spawner : NetworkBehaviour
{
	// Token: 0x06000FDF RID: 4063 RVA: 0x000676C6 File Offset: 0x000658C6
	protected virtual void Start()
	{
		this.CountdownTimer = this.weaponRespawnTimeInSeconds;
	}

	// Token: 0x06000FE0 RID: 4064 RVA: 0x000676D4 File Offset: 0x000658D4
	protected virtual void Update()
	{
		if (!base.IsServer)
		{
			return;
		}
		if (this.WaitTillTaken && this.ItemBehaviour && !this.ItemBehaviour.isTaken)
		{
			this.CountdownTimer = this.weaponRespawnTimeInSeconds;
			return;
		}
		if (this.CountdownTimer > 0f)
		{
			this.CountdownTimer -= Time.deltaTime;
			return;
		}
		this.Spawn();
		this.CountdownTimer = this.weaponRespawnTimeInSeconds;
	}

	// Token: 0x06000FE1 RID: 4065
	public abstract void Spawn();

	// Token: 0x06000FE3 RID: 4067 RVA: 0x00067765 File Offset: 0x00065965
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_Spawner_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_Spawner_Assembly-CSharp.dll = true;
	}

	// Token: 0x06000FE4 RID: 4068 RVA: 0x00067778 File Offset: 0x00065978
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_Spawner_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_Spawner_Assembly-CSharp.dll = true;
	}

	// Token: 0x06000FE5 RID: 4069 RVA: 0x0006778B File Offset: 0x0006598B
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000FE6 RID: 4070 RVA: 0x00067799 File Offset: 0x00065999
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000FE7 RID: 4071 RVA: 0x000023BA File Offset: 0x000005BA
	public virtual void Awake___UserLogic()
	{
	}

	// Token: 0x04000E3E RID: 3646
	[FormerlySerializedAs("countdown")]
	[Range(0f, 60f)]
	[SerializeField]
	protected float weaponRespawnTimeInSeconds = 3f;

	// Token: 0x04000E3F RID: 3647
	protected float CountdownTimer;

	// Token: 0x04000E40 RID: 3648
	protected bool WaitTillTaken = true;

	// Token: 0x04000E41 RID: 3649
	protected ItemBehaviour ItemBehaviour;

	// Token: 0x04000E42 RID: 3650
	private bool dll;

	// Token: 0x04000E43 RID: 3651
	private bool dll;
}
