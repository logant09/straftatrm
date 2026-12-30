using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000060 RID: 96
[RequireComponent(typeof(Collider))]
public class ForceZone : StraftatTriggerZone
{
	// Token: 0x06000439 RID: 1081 RVA: 0x0001DD06 File Offset: 0x0001BF06
	protected override void OnPlayerEnter(FirstPersonController player)
	{
		this._players.Add(player);
	}

	// Token: 0x0600043A RID: 1082 RVA: 0x0001DD15 File Offset: 0x0001BF15
	protected override void OnPlayerExit(FirstPersonController player)
	{
		this._players.Remove(player);
	}

	// Token: 0x0600043B RID: 1083 RVA: 0x0001DD24 File Offset: 0x0001BF24
	protected override void OnPhysicsPropEnter(PhysicsProp physicsProp)
	{
		this._physicsProps.Add(physicsProp);
	}

	// Token: 0x0600043C RID: 1084 RVA: 0x0001DD33 File Offset: 0x0001BF33
	protected override void OnPhysicsPropExit(PhysicsProp physicsProp)
	{
		this._physicsProps.Remove(physicsProp);
	}

	// Token: 0x0600043D RID: 1085 RVA: 0x0001DD44 File Offset: 0x0001BF44
	public void Update()
	{
		float d = Mathf.Clamp(Time.deltaTime, 0f, 0.2f);
		Vector3 b = this.force * d;
		foreach (FirstPersonController firstPersonController in this._players)
		{
			firstPersonController.moveDirection += b;
		}
		foreach (PhysicsProp physicsProp in this._physicsProps)
		{
			if (physicsProp.IsOwner)
			{
				physicsProp.moveDirection += b;
			}
		}
	}

	// Token: 0x04000469 RID: 1129
	[Header("Applied continuously to the player while in the zone")]
	public Vector3 force = Vector3.zero;

	// Token: 0x0400046A RID: 1130
	private readonly HashSet<FirstPersonController> _players = new HashSet<FirstPersonController>();

	// Token: 0x0400046B RID: 1131
	private readonly HashSet<PhysicsProp> _physicsProps = new HashSet<PhysicsProp>();
}
