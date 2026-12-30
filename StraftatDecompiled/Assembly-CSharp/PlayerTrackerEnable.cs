using System;
using FishNet;
using FishNet.Object;
using UnityEngine;

// Token: 0x0200010C RID: 268
public class PlayerTrackerEnable : MonoBehaviour
{
	// Token: 0x06000D44 RID: 3396 RVA: 0x0005A503 File Offset: 0x00058703
	private void Update()
	{
		if (InstanceFinder.ServerManager.Started)
		{
			this.playerTracker.enabled = true;
			base.enabled = false;
			base.GetComponent<NetworkObject>().enabled = true;
			return;
		}
		this.playerTracker.enabled = false;
	}

	// Token: 0x04000B51 RID: 2897
	[SerializeField]
	private Behaviour playerTracker;
}
