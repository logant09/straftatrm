using System;
using FishNet;
using UnityEngine;

// Token: 0x02000063 RID: 99
public class GameParameters : MonoBehaviour
{
	// Token: 0x06000448 RID: 1096 RVA: 0x0001DF20 File Offset: 0x0001C120
	private void Update()
	{
		if (!InstanceFinder.NetworkManager.IsServer)
		{
			this.display.transform.localScale = Vector3.zero;
			return;
		}
		if (this.mapSelectionWindow.localScale == Vector3.one)
		{
			this.display.transform.localScale = Vector3.zero;
			return;
		}
		this.display.transform.localScale = Vector3.one;
	}

	// Token: 0x06000449 RID: 1097 RVA: 0x0001DF91 File Offset: 0x0001C191
	public void ToggleOutlines(bool state)
	{
		if (GameManager.Instance.IsServer)
		{
			GameManager.Instance.sync___set_value_EnemyOutlinesEnabled(state, true);
		}
	}

	// Token: 0x0600044A RID: 1098 RVA: 0x0001DFAB File Offset: 0x0001C1AB
	public void ToggleFriendlyFire(bool state)
	{
		if (GameManager.Instance.IsServer)
		{
			GameManager.Instance.sync___set_value_FriendlyFireEnabled(state, true);
		}
	}

	// Token: 0x04000471 RID: 1137
	[SerializeField]
	private GameObject display;

	// Token: 0x04000472 RID: 1138
	[SerializeField]
	private Transform mapSelectionWindow;
}
