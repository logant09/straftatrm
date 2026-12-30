using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityStandardAssets.Effects
{
	// Token: 0x020001D7 RID: 471
	public class WaterHoseParticles : MonoBehaviour
	{
		// Token: 0x06001243 RID: 4675 RVA: 0x000736FE File Offset: 0x000718FE
		private void Start()
		{
			this.m_ParticleSystem = base.GetComponent<ParticleSystem>();
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x0007370C File Offset: 0x0007190C
		private void OnParticleCollision(GameObject other)
		{
			int collisionEvents = this.m_ParticleSystem.GetCollisionEvents(other, this.m_CollisionEvents);
			for (int i = 0; i < collisionEvents; i++)
			{
				if (Time.time > WaterHoseParticles.lastSoundTime + 0.2f)
				{
					WaterHoseParticles.lastSoundTime = Time.time;
				}
				Rigidbody component = this.m_CollisionEvents[i].colliderComponent.GetComponent<Rigidbody>();
				if (component != null)
				{
					Vector3 velocity = this.m_CollisionEvents[i].velocity;
					component.AddForce(velocity * this.force, ForceMode.Impulse);
				}
				other.BroadcastMessage("Extinguish", SendMessageOptions.DontRequireReceiver);
			}
		}

		// Token: 0x04001085 RID: 4229
		public static float lastSoundTime;

		// Token: 0x04001086 RID: 4230
		public float force = 1f;

		// Token: 0x04001087 RID: 4231
		private List<ParticleCollisionEvent> m_CollisionEvents = new List<ParticleCollisionEvent>();

		// Token: 0x04001088 RID: 4232
		private ParticleSystem m_ParticleSystem;
	}
}
