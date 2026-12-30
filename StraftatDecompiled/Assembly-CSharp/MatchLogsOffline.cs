using System;
using System.Collections.Generic;
using Goodgulf.Graphics;
using TMPro;
using UnityEngine;

// Token: 0x02000100 RID: 256
public class MatchLogsOffline : MonoBehaviour
{
	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x0005834B File Offset: 0x0005654B
	// (set) Token: 0x06000CD2 RID: 3282 RVA: 0x00058352 File Offset: 0x00056552
	public static MatchLogsOffline Instance { get; private set; }

	// Token: 0x06000CD3 RID: 3283 RVA: 0x0005835A File Offset: 0x0005655A
	private void Awake()
	{
		if (MatchLogsOffline.Instance != null && MatchLogsOffline.Instance != this)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		MatchLogsOffline.Instance = this;
		this.parentForChatLines = GameObject.Find("LogsPosition").transform;
	}

	// Token: 0x06000CD4 RID: 3284 RVA: 0x00058398 File Offset: 0x00056598
	public void WriteLog(string line)
	{
		Debug.Log("Match Log: " + line);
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
		component2.destroyWhenDone = true;
		component2.StartDuration();
		this.previousLine = line;
	}

	// Token: 0x06000CD5 RID: 3285 RVA: 0x000023BA File Offset: 0x000005BA
	private void OnDisable()
	{
	}

	// Token: 0x04000AB4 RID: 2740
	private GameObject ChatBox;

	// Token: 0x04000AB5 RID: 2741
	public GameObject chatLinePrefab;

	// Token: 0x04000AB6 RID: 2742
	public Transform parentForChatLines;

	// Token: 0x04000AB7 RID: 2743
	public float duration;

	// Token: 0x04000AB8 RID: 2744
	public float fadeDuration;

	// Token: 0x04000AB9 RID: 2745
	public ClientInstance localPlayer;

	// Token: 0x04000ABA RID: 2746
	private string previousLine;
}
