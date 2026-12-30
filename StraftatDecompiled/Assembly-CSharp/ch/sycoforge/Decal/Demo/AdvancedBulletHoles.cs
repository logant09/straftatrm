using System;
using UnityEngine;

namespace ch.sycoforge.Decal.Demo
{
	// Token: 0x020001BB RID: 443
	public class AdvancedBulletHoles : MonoBehaviour
	{
		// Token: 0x0600119E RID: 4510 RVA: 0x000709FC File Offset: 0x0006EBFC
		private void Start()
		{
			if (this.DecalPrefab == null)
			{
				Debug.LogError("The AdvancedBulletHoles script has no decal prefab attached.");
			}
			EasyDecal.HideMesh = false;
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x00070A1C File Offset: 0x0006EC1C
		private void Update()
		{
			if (Input.GetMouseButtonUp(0))
			{
				Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
				RaycastHit raycastHit;
				if (Physics.Raycast(ray, out raycastHit, 200f))
				{
					GameObject gameObject = raycastHit.collider.gameObject;
					Vector3 point = raycastHit.point;
					RaycastHit[] array = Physics.SphereCastAll(ray, this.CastRadius, Vector3.Distance(Camera.main.transform.position, point) + 2f);
					Vector3 vector = raycastHit.normal;
					if (array.Length != 0)
					{
						foreach (RaycastHit raycastHit2 in array)
						{
							Debug.DrawLine(ray.origin, raycastHit2.point, Color.red);
							vector += raycastHit2.normal;
						}
					}
					vector /= (float)(array.Length + 1);
					EasyDecal.ProjectAt(this.DecalPrefab.gameObject, gameObject, point, vector, true);
					if (this.ImpactParticles != null)
					{
						Quaternion rotation = Quaternion.FromToRotation(Vector3.up, vector);
						UnityEngine.Object.Instantiate<GameObject>(this.ImpactParticles, point, rotation);
					}
				}
			}
		}

		// Token: 0x04001003 RID: 4099
		public EasyDecal DecalPrefab;

		// Token: 0x04001004 RID: 4100
		public GameObject ImpactParticles;

		// Token: 0x04001005 RID: 4101
		public float CastRadius = 0.25f;
	}
}
