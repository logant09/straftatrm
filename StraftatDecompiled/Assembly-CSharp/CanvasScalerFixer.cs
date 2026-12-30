using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000D2 RID: 210
public class CanvasScalerFixer : MonoBehaviour
{
	// Token: 0x06000B34 RID: 2868 RVA: 0x0004FF60 File Offset: 0x0004E160
	private void Update()
	{
		this.TrySetMatchWidthOrHeight(Screen.width, Screen.height);
	}

	// Token: 0x06000B35 RID: 2869 RVA: 0x0004FF74 File Offset: 0x0004E174
	private void TrySetMatchWidthOrHeight(int width, int height)
	{
		float num = ((float)width / (float)height <= 1.7777777f) ? 0f : 1f;
		if (this.canvasScaler.matchWidthOrHeight != num)
		{
			this.canvasScaler.matchWidthOrHeight = num;
		}
	}

	// Token: 0x0400099A RID: 2458
	[SerializeField]
	private CanvasScaler canvasScaler;
}
