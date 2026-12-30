using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200005C RID: 92
public class EjectedCaseScript : MonoBehaviour
{
	// Token: 0x06000424 RID: 1060 RVA: 0x0001D910 File Offset: 0x0001BB10
	private void Awake()
	{
		this.part = base.GetComponent<ParticleSystem>();
		this.collisionEvents = new List<ParticleCollisionEvent>();
		this.source = base.GetComponent<AudioSource>();
		this.source.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
	}

	// Token: 0x06000425 RID: 1061 RVA: 0x0001D950 File Offset: 0x0001BB50
	private void OnParticleCollision(GameObject other)
	{
		float num = (float)UnityEngine.Random.Range(-1, 2);
		if (!this.triggered && this.shouldPlaySound)
		{
			this.source.PlayOneShot((this.ejectCaseIndex == 1) ? this.shotgunCase : this.normalCase[(num > 0f) ? 0 : 1]);
		}
		this.triggered = true;
	}

	// Token: 0x04000453 RID: 1107
	[SerializeField]
	private AudioClip[] normalCase;

	// Token: 0x04000454 RID: 1108
	[SerializeField]
	private AudioClip shotgunCase;

	// Token: 0x04000455 RID: 1109
	public int ejectCaseIndex;

	// Token: 0x04000456 RID: 1110
	private AudioSource source;

	// Token: 0x04000457 RID: 1111
	public bool shouldPlaySound;

	// Token: 0x04000458 RID: 1112
	private bool triggered;

	// Token: 0x04000459 RID: 1113
	public ParticleSystem part;

	// Token: 0x0400045A RID: 1114
	public List<ParticleCollisionEvent> collisionEvents;
}
