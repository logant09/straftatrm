using System;
using UnityEngine;

// Token: 0x0200007E RID: 126
public class RagdollDress : MonoBehaviour
{
	// Token: 0x06000544 RID: 1348 RVA: 0x00022FDA File Offset: 0x000211DA
	private void OnEnable()
	{
		PauseManager.OnRoundStarted += this.StartNewRound;
	}

	// Token: 0x06000545 RID: 1349 RVA: 0x00022FED File Offset: 0x000211ED
	private void OnDisable()
	{
		PauseManager.OnRoundStarted -= this.StartNewRound;
	}

	// Token: 0x06000546 RID: 1350 RVA: 0x00023000 File Offset: 0x00021200
	private void StartNewRound()
	{
		if (ClientInstance.playerInstances.Count > 2)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04000532 RID: 1330
	public GameObject[] meshesToChange;
}
