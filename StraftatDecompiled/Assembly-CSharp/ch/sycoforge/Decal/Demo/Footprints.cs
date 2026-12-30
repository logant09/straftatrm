using System;
using UnityEngine;

namespace ch.sycoforge.Decal.Demo
{
	// Token: 0x020001BE RID: 446
	public class Footprints : MonoBehaviour
	{
		// Token: 0x060011A7 RID: 4519 RVA: 0x00070E36 File Offset: 0x0006F036
		public void Start()
		{
			if (this.DecalPrefab == null)
			{
				Debug.LogError("The DynamicDemo script has no decal prefab attached.");
			}
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x00070E50 File Offset: 0x0006F050
		public void Update()
		{
			if (this.DecalPrefab == null)
			{
				return;
			}
			if (this.distance >= this.DistanceThreshold)
			{
				Vector3 position = ((this.index == 0) ? Vector3.right : Vector3.left) * this.FootDistance * 0.5f;
				Vector3 a = base.transform.TransformPoint(position);
				RaycastHit raycastHit;
				if (Physics.Raycast(new Ray(a + Vector3.up * 0.1f, Vector3.down), out raycastHit, 200f))
				{
					EasyDecal easyDecal = EasyDecal.ProjectAt(this.DecalPrefab.gameObject, raycastHit.collider.gameObject, raycastHit.point, raycastHit.normal, true);
					easyDecal.AtlasRegionIndex = this.index;
					easyDecal.transform.rotation = Quaternion.Euler(Vector3.up * base.transform.rotation.eulerAngles.y);
				}
				int num = this.index + 1;
				this.index = num;
				this.index = num % 2;
				this.distance = 0f;
			}
			this.distance += Vector3.Distance(this.lastPosition, base.transform.position);
			this.lastPosition = base.transform.position;
		}

		// Token: 0x04001008 RID: 4104
		public EasyDecal DecalPrefab;

		// Token: 0x04001009 RID: 4105
		public float DistanceThreshold = 0.8f;

		// Token: 0x0400100A RID: 4106
		public float FootDistance = 0.5f;

		// Token: 0x0400100B RID: 4107
		private float distance;

		// Token: 0x0400100C RID: 4108
		private int index;

		// Token: 0x0400100D RID: 4109
		private Vector3 lastPosition;
	}
}
