using System;
using FishNet;
using FishNet.Managing;
using FishNet.Object;
using TMPro;
using UnityEngine;

// Token: 0x020000FE RID: 254
public class MatchChat : NetworkBehaviour
{
	// Token: 0x06000CB5 RID: 3253 RVA: 0x00057C90 File Offset: 0x00055E90
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000CB6 RID: 3254 RVA: 0x00057CB0 File Offset: 0x00055EB0
	[Client]
	public void Update()
	{
		if (base.IsNetworked && !base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (this.ChatBox.activeSelf)
		{
			this.inputLine.ActivateInputField();
		}
		if (Input.GetKeyDown(KeyCode.Return))
		{
			this.ChatBox.SetActive(!this.ChatBox.activeSelf);
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			this.ChatBox.SetActive(false);
		}
	}

	// Token: 0x06000CB7 RID: 3255 RVA: 0x00057D71 File Offset: 0x00055F71
	private void OnDisable()
	{
		this.ChatBox.transform.localScale = Vector3.zero;
		this.ChatBox.SetActive(true);
		this.inputLine.text = "";
		this.inputLine.DeactivateInputField(true);
	}

	// Token: 0x06000CB9 RID: 3257 RVA: 0x00057DB0 File Offset: 0x00055FB0
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_MatchChat_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_MatchChat_Assembly-CSharp.dll = true;
	}

	// Token: 0x06000CBA RID: 3258 RVA: 0x00057DC3 File Offset: 0x00055FC3
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_MatchChat_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_MatchChat_Assembly-CSharp.dll = true;
	}

	// Token: 0x06000CBB RID: 3259 RVA: 0x00057DD6 File Offset: 0x00055FD6
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000CBC RID: 3260 RVA: 0x00057DE4 File Offset: 0x00055FE4
	public virtual void Awake___UserLogic()
	{
		this.inputLine = GameObject.Find("ChatInputField2").GetComponent<TMP_InputField>();
		this.ChatBox = GameObject.Find("ChatInputField2");
		this.ChatBox.transform.localScale = Vector3.one;
		this.ChatBox.SetActive(false);
	}

	// Token: 0x04000AA5 RID: 2725
	private GameObject ChatBox;

	// Token: 0x04000AA6 RID: 2726
	public TMP_InputField inputLine;

	// Token: 0x04000AA7 RID: 2727
	private bool dll;

	// Token: 0x04000AA8 RID: 2728
	private bool dll;
}
