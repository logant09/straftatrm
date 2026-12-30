using System;
using UnityEngine;

// Token: 0x02000067 RID: 103
[RequireComponent(typeof(Collider))]
public class ImpulseZone : StraftatTriggerZone
{
	// Token: 0x0600045B RID: 1115 RVA: 0x0001E382 File Offset: 0x0001C582
	protected override void OnPlayerEnter(FirstPersonController player)
	{
		player.moveDirection += this.force;
	}

	// Token: 0x0600045C RID: 1116 RVA: 0x0001E39B File Offset: 0x0001C59B
	protected override void OnPhysicsPropEnter(PhysicsProp physicsProp)
	{
		if (!physicsProp.IsOwner)
		{
			return;
		}
		physicsProp.moveDirection += this.force;
	}

	// Token: 0x04000485 RID: 1157
	[Header("Applied once when a player enters the trigger")]
	public Vector3 force = Vector3.zero;
}
