using System;
using UnityEngine;

namespace UnityStandardAssets.Water
{
	// Token: 0x020001DD RID: 477
	[RequireComponent(typeof(WaterBase))]
	[ExecuteInEditMode]
	public class SpecularLighting : MonoBehaviour
	{
		// Token: 0x0600125F RID: 4703 RVA: 0x0007411D File Offset: 0x0007231D
		public void Start()
		{
			this.m_WaterBase = (WaterBase)base.gameObject.GetComponent(typeof(WaterBase));
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x00074140 File Offset: 0x00072340
		public void Update()
		{
			if (!this.m_WaterBase)
			{
				this.m_WaterBase = (WaterBase)base.gameObject.GetComponent(typeof(WaterBase));
			}
			if (this.specularLight && this.m_WaterBase.sharedMaterial)
			{
				this.m_WaterBase.sharedMaterial.SetVector("_WorldLightDir", this.specularLight.transform.forward);
			}
		}

		// Token: 0x04001095 RID: 4245
		public Transform specularLight;

		// Token: 0x04001096 RID: 4246
		private WaterBase m_WaterBase;
	}
}
