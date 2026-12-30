using System;
using UnityEngine;

namespace ch.sycoforge.Decal.Demo
{
	// Token: 0x020001BC RID: 444
	public class BasicBulletHoles : MonoBehaviour
	{
		// Token: 0x060011A1 RID: 4513 RVA: 0x00070B50 File Offset: 0x0006ED50
		public void Start()
		{
			if (this.DecalPrefab == null)
			{
				Debug.LogError("The DynamicDemo script has no decal prefab attached.");
			}
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x00070B6C File Offset: 0x0006ED6C
		public void Update()
		{
			if (Input.GetMouseButtonUp(0))
			{
				Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
				RaycastHit raycastHit;
				if (Physics.Raycast(ray, out raycastHit, 200f))
				{
					Debug.DrawLine(ray.origin, raycastHit.point, Color.red);
					EasyDecal easyDecal = EasyDecal.ProjectAt(this.DecalPrefab.gameObject, raycastHit.collider.gameObject, raycastHit.point, raycastHit.normal, true);
					this.t = !this.t;
					if (this.t)
					{
						easyDecal.CancelFade();
					}
				}
			}
		}

		// Token: 0x04001006 RID: 4102
		public EasyDecal DecalPrefab;

		// Token: 0x04001007 RID: 4103
		private bool t;
	}
}
