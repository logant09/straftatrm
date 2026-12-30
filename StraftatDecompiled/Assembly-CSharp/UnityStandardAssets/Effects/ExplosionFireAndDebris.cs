using System;
using System.Collections;
using UnityEngine;

namespace UnityStandardAssets.Effects
{
	// Token: 0x020001CE RID: 462
	public class ExplosionFireAndDebris : MonoBehaviour
	{
		// Token: 0x06001225 RID: 4645 RVA: 0x00073011 File Offset: 0x00071211
		private IEnumerator Start()
		{
			float multiplier = base.GetComponent<ParticleSystemMultiplier>().multiplier;
			int num = 0;
			while ((float)num < (float)this.numDebrisPieces * multiplier)
			{
				Transform original = this.debrisPrefabs[UnityEngine.Random.Range(0, this.debrisPrefabs.Length)];
				Vector3 position = base.transform.position + UnityEngine.Random.insideUnitSphere * 3f * multiplier;
				Quaternion rotation = UnityEngine.Random.rotation;
				UnityEngine.Object.Instantiate<Transform>(original, position, rotation);
				num++;
			}
			yield return null;
			float num2 = 10f * multiplier;
			foreach (Collider collider in Physics.OverlapSphere(base.transform.position, num2))
			{
				if (this.numFires > 0)
				{
					Ray ray = new Ray(base.transform.position, collider.transform.position - base.transform.position);
					RaycastHit raycastHit;
					if (collider.Raycast(ray, out raycastHit, num2))
					{
						this.AddFire(collider.transform, raycastHit.point, raycastHit.normal);
						this.numFires--;
					}
				}
			}
			float num3 = 0f;
			while (this.numFires > 0 && num3 < num2)
			{
				RaycastHit raycastHit2;
				if (Physics.Raycast(new Ray(base.transform.position + Vector3.up, UnityEngine.Random.onUnitSphere), out raycastHit2, num3))
				{
					this.AddFire(null, raycastHit2.point, raycastHit2.normal);
					this.numFires--;
				}
				num3 += num2 * 0.1f;
			}
			yield break;
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x00073020 File Offset: 0x00071220
		private void AddFire(Transform t, Vector3 pos, Vector3 normal)
		{
			pos += normal * 0.5f;
			UnityEngine.Object.Instantiate<Transform>(this.firePrefab, pos, Quaternion.identity).parent = t;
		}

		// Token: 0x0400106C RID: 4204
		public Transform[] debrisPrefabs;

		// Token: 0x0400106D RID: 4205
		public Transform firePrefab;

		// Token: 0x0400106E RID: 4206
		public int numDebrisPieces;

		// Token: 0x0400106F RID: 4207
		public int numFires;
	}
}
