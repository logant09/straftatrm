using System;
using FishNet;
using UnityEngine;

// Token: 0x02000159 RID: 345
public class OnlyForHost : MonoBehaviour
{
	// Token: 0x06000FAB RID: 4011 RVA: 0x000667D8 File Offset: 0x000649D8
	private void Update()
	{
		if (InstanceFinder.NetworkManager == null)
		{
			return;
		}
		if (!InstanceFinder.NetworkManager.IsServer)
		{
			base.transform.localScale = Vector3.zero;
			return;
		}
		base.transform.localScale = Vector3.one;
	}
}
