using System;
using UnityEngine;

// Token: 0x02000145 RID: 325
public class NeedsDlc : MonoBehaviour
{
	// Token: 0x06000F4C RID: 3916 RVA: 0x0006525E File Offset: 0x0006345E
	private void Start()
	{
		if (this.dlc0 && !SteamLobby.ownDlc0)
		{
			base.transform.localScale = Vector3.zero;
		}
	}

	// Token: 0x04000D81 RID: 3457
	[SerializeField]
	private bool dlc0;

	// Token: 0x04000D82 RID: 3458
	[SerializeField]
	private bool dlc1;
}
