using System;
using UnityEngine;

// Token: 0x0200007B RID: 123
public class PopulateMenuSlots : MonoBehaviour
{
	// Token: 0x06000538 RID: 1336 RVA: 0x00022EA6 File Offset: 0x000210A6
	private void Start()
	{
		this.steamLobby = SteamLobby.Instance;
	}

	// Token: 0x06000539 RID: 1337 RVA: 0x00022EB3 File Offset: 0x000210B3
	private void Update()
	{
		if (this.id + 1 <= this.steamLobby.maxPlayers)
		{
			base.transform.localScale = Vector3.one;
			return;
		}
		base.transform.localScale = Vector3.zero;
	}

	// Token: 0x0400052A RID: 1322
	private SteamLobby steamLobby;

	// Token: 0x0400052B RID: 1323
	[SerializeField]
	private int id;
}
