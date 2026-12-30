using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000061 RID: 97
public class FpsCounter : MonoBehaviour
{
	// Token: 0x0600043F RID: 1087 RVA: 0x0001DE45 File Offset: 0x0001C045
	private IEnumerator Start()
	{
		GUI.depth = 2;
		for (;;)
		{
			this.count = 1f / Time.unscaledDeltaTime;
			yield return new WaitForSeconds(0.1f);
		}
		yield break;
	}

	// Token: 0x06000440 RID: 1088 RVA: 0x0001DE54 File Offset: 0x0001C054
	private void OnGUI()
	{
		if (!this.display)
		{
			return;
		}
		GUI.Label(new Rect(5f, 40f, 100f, 25f), "FPS: " + Mathf.Round(this.count).ToString());
	}

	// Token: 0x0400046C RID: 1132
	private float count;

	// Token: 0x0400046D RID: 1133
	public bool display;
}
