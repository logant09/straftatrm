using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000064 RID: 100
[RequireComponent(typeof(Collider))]
public class GravityZone : StraftatTriggerZone
{
	// Token: 0x0600044C RID: 1100 RVA: 0x0001DFC5 File Offset: 0x0001C1C5
	protected override void Awake()
	{
		base.Awake();
		if (this.gravityMultiplier == 0f)
		{
			Debug.LogWarning("Gravity multiplier is zero, setting to 0.01 to avoid division by zero errors.");
			this.gravityMultiplier = 0.01f;
		}
	}

	// Token: 0x0600044D RID: 1101 RVA: 0x0001DFEF File Offset: 0x0001C1EF
	protected override void OnPlayerEnter(FirstPersonController player)
	{
		player.gravityMultiplier *= this.gravityMultiplier;
	}

	// Token: 0x0600044E RID: 1102 RVA: 0x0001E004 File Offset: 0x0001C204
	protected override void OnPlayerExit(FirstPersonController player)
	{
		player.gravityMultiplier /= this.gravityMultiplier;
	}

	// Token: 0x0600044F RID: 1103 RVA: 0x0001E01C File Offset: 0x0001C21C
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

	// Token: 0x06000450 RID: 1104 RVA: 0x0001E088 File Offset: 0x0001C288
	protected override void OnPhysicsPropStay(PhysicsProp physicsProp)
	{
		this._lastUpdatePhysicsProps.Add(physicsProp);
	}

	// Token: 0x06000451 RID: 1105 RVA: 0x0001E097 File Offset: 0x0001C297
	protected override void OnPhysicsPropEnter(PhysicsProp physicsProp)
	{
		if (!this._physicsProps.Add(physicsProp))
		{
			return;
		}
		physicsProp.gravity *= this.gravityMultiplier;
	}

	// Token: 0x06000452 RID: 1106 RVA: 0x0001E0BB File Offset: 0x0001C2BB
	protected override void OnPhysicsPropExit(PhysicsProp physicsProp)
	{
		this._physicsProps.Remove(physicsProp);
		physicsProp.gravity /= this.gravityMultiplier;
	}

	// Token: 0x04000473 RID: 1139
	[SerializeField]
	private float gravityMultiplier = 1f;

	// Token: 0x04000474 RID: 1140
	private readonly HashSet<PhysicsProp> _physicsProps = new HashSet<PhysicsProp>();

	// Token: 0x04000475 RID: 1141
	private readonly HashSet<PhysicsProp> _lastUpdatePhysicsProps = new HashSet<PhysicsProp>();
}
