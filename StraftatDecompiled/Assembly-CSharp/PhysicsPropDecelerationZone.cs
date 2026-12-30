using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000074 RID: 116
[RequireComponent(typeof(Collider))]
public class PhysicsPropDecelerationZone : StraftatTriggerZone
{
	// Token: 0x060004DD RID: 1245 RVA: 0x0002107F File Offset: 0x0001F27F
	protected override void Awake()
	{
		base.Awake();
		if (this.decelerationMultiplier == 0f)
		{
			Debug.LogWarning("Deceleration multiplier is zero, setting to 0.01 to avoid division by zero errors.");
			this.decelerationMultiplier = 0.01f;
		}
	}

	// Token: 0x060004DE RID: 1246 RVA: 0x000210AC File Offset: 0x0001F2AC
	public void FixedUpdate()
	{
		foreach (PhysicsProp physicsProp in this._physicsProps)
		{
			if (!this._lastUpdatePhysicsProps.Contains(physicsProp))
			{
				this.OnPhysicsPropExit(physicsProp);
			}
		}
		this._lastUpdatePhysicsProps.Clear();
	}

	// Token: 0x060004DF RID: 1247 RVA: 0x00021118 File Offset: 0x0001F318
	protected override void OnPhysicsPropStay(PhysicsProp physicsProp)
	{
		this._lastUpdatePhysicsProps.Add(physicsProp);
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x00021127 File Offset: 0x0001F327
	protected override void OnPhysicsPropEnter(PhysicsProp physicsProp)
	{
		if (!this._physicsProps.Add(physicsProp))
		{
			return;
		}
		physicsProp.airdeceleration *= this.decelerationMultiplier;
		physicsProp.deceleration *= this.decelerationMultiplier;
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x0002115E File Offset: 0x0001F35E
	protected override void OnPhysicsPropExit(PhysicsProp physicsProp)
	{
		this._physicsProps.Remove(physicsProp);
		physicsProp.airdeceleration /= this.decelerationMultiplier;
		physicsProp.deceleration /= this.decelerationMultiplier;
	}

	// Token: 0x040004EC RID: 1260
	[SerializeField]
	private float decelerationMultiplier = 1f;

	// Token: 0x040004ED RID: 1261
	private readonly HashSet<PhysicsProp> _physicsProps = new HashSet<PhysicsProp>();

	// Token: 0x040004EE RID: 1262
	private readonly HashSet<PhysicsProp> _lastUpdatePhysicsProps = new HashSet<PhysicsProp>();
}
