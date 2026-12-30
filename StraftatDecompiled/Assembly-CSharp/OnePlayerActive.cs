using System;
using UnityEngine;

// Token: 0x02000158 RID: 344
public class OnePlayerActive : MonoBehaviour
{
	// Token: 0x06000FA8 RID: 4008 RVA: 0x0006678D File Offset: 0x0006498D
	private void Start()
	{
		this.manager = SteamLobby.Instance;
		this.initScale = base.transform.localScale;
	}

	// Token: 0x06000FA9 RID: 4009 RVA: 0x000667AB File Offset: 0x000649AB
	private void Update()
	{
		base.transform.localScale = ((this.manager.players.Count > 1) ? Vector3.zero : this.initScale);
	}

	// Token: 0x04000DFB RID: 3579
	private SteamLobby manager;

	// Token: 0x04000DFC RID: 3580
	private Vector3 initScale;
}
