using System;
using FishNet;
using UnityEngine;

// Token: 0x02000070 RID: 112
public class MovingPlatformAnimation : MonoBehaviour
{
	// Token: 0x0600049E RID: 1182 RVA: 0x0001FC7A File Offset: 0x0001DE7A
	private void Start()
	{
		this.animation = base.GetComponent<Animation>();
	}

	// Token: 0x0600049F RID: 1183 RVA: 0x0001FC88 File Offset: 0x0001DE88
	private void Update()
	{
		if (InstanceFinder.NetworkManager.IsServer)
		{
			this.animation.enabled = true;
		}
	}

	// Token: 0x040004C6 RID: 1222
	private Animation animation;
}
