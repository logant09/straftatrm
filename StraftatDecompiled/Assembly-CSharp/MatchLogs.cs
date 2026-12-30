using System;
using System.Collections.Generic;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using Goodgulf.Graphics;
using TMPro;
using UnityEngine;

// Token: 0x020000FF RID: 255
public class MatchLogs : NetworkBehaviour
{
	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x06000CBD RID: 3261 RVA: 0x00057E37 File Offset: 0x00056037
	// (set) Token: 0x06000CBE RID: 3262 RVA: 0x00057E3E File Offset: 0x0005603E
	public static MatchLogs Instance { get; private set; }

	// Token: 0x06000CBF RID: 3263 RVA: 0x00057E46 File Offset: 0x00056046
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000CC0 RID: 3264 RVA: 0x00057E5A File Offset: 0x0005605A
	public override void OnStartClient()
	{
		base.OnStartClient();
	}

	// Token: 0x06000CC1 RID: 3265 RVA: 0x00057E62 File Offset: 0x00056062
	public void WriteLog(string text)
	{
		this.RpcSendChatLine(text);
	}

	// Token: 0x06000CC2 RID: 3266 RVA: 0x00057E6B File Offset: 0x0005606B
	[ServerRpc(RequireOwnership = false)]
	private void RpcSendChatLine(string line)
	{
		this.RpcWriter___Server_RpcSendChatLine_3615296227(line);
	}

	// Token: 0x06000CC3 RID: 3267 RVA: 0x00057E78 File Offset: 0x00056078
	[ObserversRpc]
	private void RpcSendChatLineToAllObservers(string line)
	{
		this.RpcWriter___Observers_RpcSendChatLineToAllObservers_3615296227(line);
	}

	// Token: 0x06000CC4 RID: 3268 RVA: 0x00057E90 File Offset: 0x00056090
	public void WriteLocalLog(string line)
	{
		int childCount = this.parentForChatLines.childCount;
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = this.parentForChatLines.GetChild(i).gameObject;
			if (gameObject.GetComponentInChildren<TMP_Text>() != null)
			{
				list.Add(gameObject);
			}
		}
		for (int j = list.Count - 1; j >= 0; j--)
		{
			GameObject gameObject2 = list[j];
			if (gameObject2.GetComponent<MatchChatLine>().deleteMe)
			{
				list.RemoveAt(j);
				UnityEngine.Object.Destroy(gameObject2);
			}
			else
			{
				RectTransform component = gameObject2.GetComponent<RectTransform>();
				component.anchoredPosition = new Vector2(component.anchoredPosition.x, component.anchoredPosition.y + 35f);
			}
		}
		GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(this.chatLinePrefab, this.parentForChatLines);
		gameObject3.GetComponentInChildren<TMP_Text>().text = line;
		MatchChatLine component2 = gameObject3.GetComponent<MatchChatLine>();
		component2.duration = this.duration;
		component2.fadeDuration = this.fadeDuration;
		component2.StartDuration();
		this.previousLine = line;
	}

	// Token: 0x06000CC5 RID: 3269 RVA: 0x000023BA File Offset: 0x000005BA
	private void OnDisable()
	{
	}

	// Token: 0x06000CC7 RID: 3271 RVA: 0x00057F9C File Offset: 0x0005619C
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_MatchLogs_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_MatchLogs_Assembly-CSharp.dll = true;
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_RpcSendChatLine_3615296227));
		base.RegisterObserversRpc(1U, new ClientRpcDelegate(this.RpcReader___Observers_RpcSendChatLineToAllObservers_3615296227));
	}

	// Token: 0x06000CC8 RID: 3272 RVA: 0x00057FE8 File Offset: 0x000561E8
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_MatchLogs_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_MatchLogs_Assembly-CSharp.dll = true;
	}

	// Token: 0x06000CC9 RID: 3273 RVA: 0x00057FFB File Offset: 0x000561FB
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000CCA RID: 3274 RVA: 0x0005800C File Offset: 0x0005620C
	private void RpcWriter___Server_RpcSendChatLine_3615296227(string line)
	{
		if (!base.IsClient)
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
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteString(line);
		base.SendServerRpc(0U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000CCB RID: 3275 RVA: 0x000580B3 File Offset: 0x000562B3
	private void RpcLogic___RpcSendChatLine_3615296227(string line)
	{
		this.RpcSendChatLineToAllObservers(line);
	}

	// Token: 0x06000CCC RID: 3276 RVA: 0x000580BC File Offset: 0x000562BC
	private void RpcReader___Server_RpcSendChatLine_3615296227(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		string line = PooledReader0.ReadString();
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___RpcSendChatLine_3615296227(line);
	}

	// Token: 0x06000CCD RID: 3277 RVA: 0x000580F0 File Offset: 0x000562F0
	private void RpcWriter___Observers_RpcSendChatLineToAllObservers_3615296227(string line)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteString(line);
		base.SendObserversRpc(1U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000CCE RID: 3278 RVA: 0x000581A8 File Offset: 0x000563A8
	private void RpcLogic___RpcSendChatLineToAllObservers_3615296227(string line)
	{
		Debug.Log("Match Log: " + line);
		line = ClientInstance.ReplaceAllPlayerNameTags(line);
		line = FilterSystem.FilterString(line, false, 500);
		int childCount = this.parentForChatLines.childCount;
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = this.parentForChatLines.GetChild(i).gameObject;
			if (gameObject.GetComponentInChildren<TMP_Text>() != null)
			{
				list.Add(gameObject);
			}
		}
		for (int j = list.Count - 1; j >= 0; j--)
		{
			GameObject gameObject2 = list[j];
			if (gameObject2.GetComponent<MatchChatLine>().deleteMe)
			{
				list.RemoveAt(j);
				UnityEngine.Object.Destroy(gameObject2);
			}
			else
			{
				RectTransform component = gameObject2.GetComponent<RectTransform>();
				component.anchoredPosition = new Vector2(component.anchoredPosition.x, component.anchoredPosition.y + 35f);
			}
		}
		GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(this.chatLinePrefab, this.parentForChatLines);
		gameObject3.GetComponentInChildren<TMP_Text>().text = line;
		MatchChatLine component2 = gameObject3.GetComponent<MatchChatLine>();
		component2.duration = this.duration;
		component2.fadeDuration = this.fadeDuration;
		component2.StartDuration();
		this.previousLine = line;
	}

	// Token: 0x06000CCF RID: 3279 RVA: 0x000582DC File Offset: 0x000564DC
	private void RpcReader___Observers_RpcSendChatLineToAllObservers_3615296227(PooledReader PooledReader0, Channel channel)
	{
		string line = PooledReader0.ReadString();
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___RpcSendChatLineToAllObservers_3615296227(line);
	}

	// Token: 0x06000CD0 RID: 3280 RVA: 0x0005830D File Offset: 0x0005650D
	public virtual void Awake___UserLogic()
	{
		if (MatchLogs.Instance != null && MatchLogs.Instance != this)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		MatchLogs.Instance = this;
		this.parentForChatLines = GameObject.Find("LogsPosition").transform;
	}

	// Token: 0x04000AAA RID: 2730
	private GameObject ChatBox;

	// Token: 0x04000AAB RID: 2731
	public GameObject chatLinePrefab;

	// Token: 0x04000AAC RID: 2732
	public Transform parentForChatLines;

	// Token: 0x04000AAD RID: 2733
	public float duration;

	// Token: 0x04000AAE RID: 2734
	public float fadeDuration;

	// Token: 0x04000AAF RID: 2735
	public ClientInstance localPlayer;

	// Token: 0x04000AB0 RID: 2736
	private string previousLine;

	// Token: 0x04000AB1 RID: 2737
	private bool dll;

	// Token: 0x04000AB2 RID: 2738
	private bool dll;
}
