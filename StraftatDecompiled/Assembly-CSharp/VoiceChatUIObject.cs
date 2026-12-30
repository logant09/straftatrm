using System;
using TMPro;
using UnityEngine;

// Token: 0x020001A1 RID: 417
public class VoiceChatUIObject : MonoBehaviour
{
	// Token: 0x06001125 RID: 4389 RVA: 0x0006DFCC File Offset: 0x0006C1CC
	public void Update()
	{
		if (!this.playerClientInstance)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		this.canvasGroup.alpha = (this.playerClientInstance.SyncAccessor_IsTalking ? 1f : 0f);
		if (this.playerNameText.text != this.playerClientInstance.PlayerName)
		{
			this.playerNameText.text = this.playerClientInstance.PlayerName;
		}
	}

	// Token: 0x04000F6C RID: 3948
	[HideInInspector]
	public ClientInstance playerClientInstance;

	// Token: 0x04000F6D RID: 3949
	public TMP_Text playerNameText;

	// Token: 0x04000F6E RID: 3950
	public CanvasGroup canvasGroup;
}
