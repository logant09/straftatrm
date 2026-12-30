using System;
using UnityEngine;

// Token: 0x0200008C RID: 140
[RequireComponent(typeof(Collider))]
public class WallJumpZone : StraftatTriggerZone
{
	// Token: 0x060005CC RID: 1484 RVA: 0x000250A5 File Offset: 0x000232A5
	protected override void OnPlayerEnter(FirstPersonController player)
	{
		if (this.resetAllWallJumps)
		{
			player.wallJumpsCount = 0;
			return;
		}
		player.wallJumpsCount -= this.wallJumpsToAdd;
	}

	// Token: 0x04000580 RID: 1408
	[SerializeField]
	private bool resetAllWallJumps = true;

	// Token: 0x04000581 RID: 1409
	[SerializeField]
	private int wallJumpsToAdd = 1;
}
