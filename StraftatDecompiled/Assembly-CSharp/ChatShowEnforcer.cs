using System;
using HeathenEngineering.DEMO;
using UnityEngine;

// Token: 0x02000008 RID: 8
public class ChatShowEnforcer : MonoBehaviour
{
	// Token: 0x06000035 RID: 53 RVA: 0x000031C6 File Offset: 0x000013C6
	private void OnEnable()
	{
		this.lobbyChatUILogic.EnableForceShowMessages();
	}

	// Token: 0x06000036 RID: 54 RVA: 0x000031D3 File Offset: 0x000013D3
	private void OnDisable()
	{
		this.lobbyChatUILogic.DisableForceShowMessages();
	}

	// Token: 0x04000048 RID: 72
	[SerializeField]
	private LobbyChatUILogic lobbyChatUILogic;
}
