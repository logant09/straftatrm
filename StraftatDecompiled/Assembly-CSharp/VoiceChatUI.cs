using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020001A0 RID: 416
public class VoiceChatUI : MonoBehaviour
{
	// Token: 0x06001121 RID: 4385 RVA: 0x0006DE78 File Offset: 0x0006C078
	private void Awake()
	{
		if (VoiceChatUI.Instance != null)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		VoiceChatUI.Instance = this;
		this.DisableVoiceChatUI = (PlayerPrefs.GetInt("DisableVoiceChatUI", 0) == 1);
		this.disableVoiceChatUIToggle.isOn = this.DisableVoiceChatUI;
		this.disableVoiceChatUIToggle.onValueChanged.AddListener(new UnityAction<bool>(this.SetDisableVoiceChatUI));
	}

	// Token: 0x06001122 RID: 4386 RVA: 0x0006DEE0 File Offset: 0x0006C0E0
	public void CreateVoiceChatUIObject(ClientInstance clientInstance)
	{
		if (this.DisableVoiceChatUI)
		{
			return;
		}
		VoiceChatUIObject voiceChatUIObject = UnityEngine.Object.Instantiate<VoiceChatUIObject>(this.voiceChatUIObject, base.transform);
		voiceChatUIObject.playerNameText.text = clientInstance.PlayerName;
		voiceChatUIObject.playerClientInstance = clientInstance;
		voiceChatUIObject.gameObject.SetActive(true);
		this._voiceChatUIObjects.Add(voiceChatUIObject);
	}

	// Token: 0x06001123 RID: 4387 RVA: 0x0006DF38 File Offset: 0x0006C138
	public void SetDisableVoiceChatUI(bool disable)
	{
		this.DisableVoiceChatUI = disable;
		if (disable)
		{
			foreach (VoiceChatUIObject voiceChatUIObject in this._voiceChatUIObjects)
			{
				UnityEngine.Object.Destroy(voiceChatUIObject.gameObject);
			}
			this._voiceChatUIObjects.Clear();
		}
		PlayerPrefs.SetInt("DisableVoiceChatUI", disable ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x04000F67 RID: 3943
	public static VoiceChatUI Instance;

	// Token: 0x04000F68 RID: 3944
	public Toggle disableVoiceChatUIToggle;

	// Token: 0x04000F69 RID: 3945
	public VoiceChatUIObject voiceChatUIObject;

	// Token: 0x04000F6A RID: 3946
	private readonly List<VoiceChatUIObject> _voiceChatUIObjects = new List<VoiceChatUIObject>();

	// Token: 0x04000F6B RID: 3947
	public bool DisableVoiceChatUI;
}
