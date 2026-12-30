using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityStandardAssets.Effects
{
	// Token: 0x020001D0 RID: 464
	public class ExplosionPhysicsForce : MonoBehaviour
	{
		// Token: 0x0600122E RID: 4654 RVA: 0x00073241 File Offset: 0x00071441
		private IEnumerator Start()
		{
			yield return null;
			float multiplier = base.GetComponent<ParticleSystemMultiplier>().multiplier;
			float num = 10f * multiplier;
			Collider[] array = Physics.OverlapSphere(base.transform.position, num);
			List<Rigidbody> list = new List<Rigidbody>();
			foreach (Collider collider in array)
			{
				if (collider.attachedRigidbody != null && !list.Contains(collider.attachedRigidbody))
				{
					list.Add(collider.attachedRigidbody);
				}
			}
			using (List<Rigidbody>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Rigidbody rigidbody = enumerator.Current;
					rigidbody.AddExplosionForce(this.explosionForce * multiplier, base.transform.position, num, 1f * multiplier, ForceMode.Impulse);
				}
				yield break;
			}
			yield break;
		}

		// Token: 0x04001074 RID: 4212
		public float explosionForce = 4f;
	}
}
