using System;
using FishNet;
using TMPro;
using UnityEngine;

// Token: 0x02000072 RID: 114
public class OpenSlot : MonoBehaviour
{
	// Token: 0x060004A9 RID: 1193 RVA: 0x0001FD30 File Offset: 0x0001DF30
	private void Start()
	{
		this.steamLobby = SteamLobby.Instance;
	}

	// Token: 0x060004AA RID: 1194 RVA: 0x0001FD40 File Offset: 0x0001DF40
	private void Update()
	{
		if (InstanceFinder.NetworkManager == null)
		{
			return;
		}
		if (InstanceFinder.NetworkManager.IsServer && this.steamLobby.maxPlayers < 4)
		{
			base.transform.localScale = Vector3.one;
			return;
		}
		base.transform.localScale = Vector3.zero;
	}

	// Token: 0x060004AB RID: 1195 RVA: 0x0001FD96 File Offset: 0x0001DF96
	public void AddSlot(TMP_Dropdown dropdown)
	{
		dropdown.value++;
	}

	// Token: 0x040004CC RID: 1228
	private SteamLobby steamLobby;
}
