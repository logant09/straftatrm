using System;
using UnityEngine;

// Token: 0x020000A1 RID: 161
public class DamageZone : MonoBehaviour
{
	// Token: 0x0600075E RID: 1886 RVA: 0x00030233 File Offset: 0x0002E433
	private void OnEnable()
	{
		PauseManager.OnBeforeSpawn += this.StartNewRound;
	}

	// Token: 0x0600075F RID: 1887 RVA: 0x00030246 File Offset: 0x0002E446
	private void OnDisable()
	{
		PauseManager.OnBeforeSpawn -= this.StartNewRound;
	}

	// Token: 0x06000760 RID: 1888 RVA: 0x00030259 File Offset: 0x0002E459
	private void StartNewRound()
	{
		UnityEngine.Object.Destroy(this.toDestroy);
	}

	// Token: 0x0400067A RID: 1658
	public GameObject toDestroy;

	// Token: 0x0400067B RID: 1659
	public float damageAmount = 3.5f;

	// Token: 0x0400067C RID: 1660
	public float damageInterval = 3.5f;
}
