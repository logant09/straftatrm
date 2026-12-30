using System;
using UnityEngine;

namespace UnityStandardAssets.Water
{
	// Token: 0x020001E2 RID: 482
	[ExecuteInEditMode]
	public class WaterTile : MonoBehaviour
	{
		// Token: 0x06001270 RID: 4720 RVA: 0x00074ECF File Offset: 0x000730CF
		public void Start()
		{
			this.AcquireComponents();
		}

		// Token: 0x06001271 RID: 4721 RVA: 0x00074ED8 File Offset: 0x000730D8
		private void AcquireComponents()
		{
			if (!this.reflection)
			{
				if (base.transform.parent)
				{
					this.reflection = base.transform.parent.GetComponent<PlanarReflection>();
				}
				else
				{
					this.reflection = base.transform.GetComponent<PlanarReflection>();
				}
			}
			if (!this.waterBase)
			{
				if (base.transform.parent)
				{
					this.waterBase = base.transform.parent.GetComponent<WaterBase>();
					return;
				}
				this.waterBase = base.transform.GetComponent<WaterBase>();
			}
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x00074F74 File Offset: 0x00073174
		public void OnWillRenderObject()
		{
			if (this.reflection)
			{
				this.reflection.WaterTileBeingRendered(base.transform, Camera.current);
			}
			if (this.waterBase)
			{
				this.waterBase.WaterTileBeingRendered(base.transform, Camera.current);
			}
		}

		// Token: 0x040010B0 RID: 4272
		public PlanarReflection reflection;

		// Token: 0x040010B1 RID: 4273
		public WaterBase waterBase;
	}
}
