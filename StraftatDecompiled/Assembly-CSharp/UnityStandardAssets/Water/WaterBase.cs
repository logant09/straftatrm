using System;
using UnityEngine;

namespace UnityStandardAssets.Water
{
	// Token: 0x020001E1 RID: 481
	[ExecuteInEditMode]
	public class WaterBase : MonoBehaviour
	{
		// Token: 0x0600126C RID: 4716 RVA: 0x00074DC4 File Offset: 0x00072FC4
		public void UpdateShader()
		{
			if (this.waterQuality > WaterQuality.Medium)
			{
				this.sharedMaterial.shader.maximumLOD = 501;
			}
			else if (this.waterQuality > WaterQuality.Low)
			{
				this.sharedMaterial.shader.maximumLOD = 301;
			}
			else
			{
				this.sharedMaterial.shader.maximumLOD = 201;
			}
			if (!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Depth))
			{
				this.edgeBlend = false;
			}
			if (this.edgeBlend)
			{
				Shader.EnableKeyword("WATER_EDGEBLEND_ON");
				Shader.DisableKeyword("WATER_EDGEBLEND_OFF");
				if (Camera.main)
				{
					Camera.main.depthTextureMode |= DepthTextureMode.Depth;
					return;
				}
			}
			else
			{
				Shader.EnableKeyword("WATER_EDGEBLEND_OFF");
				Shader.DisableKeyword("WATER_EDGEBLEND_ON");
			}
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x00074E84 File Offset: 0x00073084
		public void WaterTileBeingRendered(Transform tr, Camera currentCam)
		{
			if (currentCam && this.edgeBlend)
			{
				currentCam.depthTextureMode |= DepthTextureMode.Depth;
			}
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x00074EA4 File Offset: 0x000730A4
		public void Update()
		{
			if (this.sharedMaterial)
			{
				this.UpdateShader();
			}
		}

		// Token: 0x040010AD RID: 4269
		public Material sharedMaterial;

		// Token: 0x040010AE RID: 4270
		public WaterQuality waterQuality = WaterQuality.High;

		// Token: 0x040010AF RID: 4271
		public bool edgeBlend = true;
	}
}
