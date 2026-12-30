using System;
using System.Collections.Generic;
using FishNet.Object;
using UnityEngine;

// Token: 0x0200010B RID: 267
public class PlayerTracker : MonoBehaviour
{
	// Token: 0x06000D42 RID: 3394 RVA: 0x0005A4C4 File Offset: 0x000586C4
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.J))
		{
			for (int i = 0; i < this.players.Count; i++)
			{
			}
		}
	}

	// Token: 0x04000B50 RID: 2896
	public List<NetworkObject> players = new List<NetworkObject>();
}
