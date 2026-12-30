using System;
using UnityEngine;

namespace UnityStandardAssets.Water
{
	// Token: 0x020001D9 RID: 473
	[ExecuteInEditMode]
	[RequireComponent(typeof(WaterBase))]
	public class Displace : MonoBehaviour
	{
		// Token: 0x06001248 RID: 4680 RVA: 0x00073882 File Offset: 0x00071A82
		public void Awake()
		{
			if (base.enabled)
			{
				this.OnEnable();
				return;
			}
			this.OnDisable();
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x00073899 File Offset: 0x00071A99
		public void OnEnable()
		{
			Shader.EnableKeyword("WATER_VERTEX_DISPLACEMENT_ON");
			Shader.DisableKeyword("WATER_VERTEX_DISPLACEMENT_OFF");
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x000738AF File Offset: 0x00071AAF
		public void OnDisable()
		{
			Shader.EnableKeyword("WATER_VERTEX_DISPLACEMENT_OFF");
			Shader.DisableKeyword("WATER_VERTEX_DISPLACEMENT_ON");
		}
	}
}
