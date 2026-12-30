using System;
using UnityEngine;

namespace ch.sycoforge.Decal.Demo
{
	// Token: 0x020001C1 RID: 449
	public class ProxyRegister : MonoBehaviour
	{
		// Token: 0x060011B2 RID: 4530 RVA: 0x000713CC File Offset: 0x0006F5CC
		private void Start()
		{
			EasyDecal.SetStaticProxyCollection(this.ProxyCollection);
		}

		// Token: 0x0400101A RID: 4122
		public StaticProxyCollection ProxyCollection;
	}
}
