using System;
using UnityEngine;

// Token: 0x0200004A RID: 74
public class CustomPostProcessing : MonoBehaviour
{
	// Token: 0x0600037D RID: 893 RVA: 0x0001B527 File Offset: 0x00019727
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.usePostProcessing && this.PostProcessingMaterial != null)
		{
			Graphics.Blit(source, destination, this.PostProcessingMaterial);
		}
	}

	// Token: 0x040003DC RID: 988
	public Material PostProcessingMaterial;

	// Token: 0x040003DD RID: 989
	public bool usePostProcessing;
}
