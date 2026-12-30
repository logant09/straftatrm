using System;
using UnityEngine;

// Token: 0x0200007F RID: 127
public class RagdollSound : MonoBehaviour
{
	// Token: 0x06000548 RID: 1352 RVA: 0x0002301A File Offset: 0x0002121A
	private void Update()
	{
		this.timer -= Time.deltaTime;
	}

	// Token: 0x06000549 RID: 1353 RVA: 0x00023030 File Offset: 0x00021230
	private void OnTriggerEnter(Collider col)
	{
		if (col.transform.tag == "Killz" && this.thrownByLocalPlayer)
		{
			Settings.Instance.ragdollsThrownAway += 1f;
		}
		if (this.trigger)
		{
			return;
		}
		if (col.gameObject.layer != 0)
		{
			return;
		}
		if (this.timer < 0f)
		{
			this.timer = 1f;
			this.audio.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
			this.audio.PlayOneShot(this.groundHitClip);
			this.trigger = true;
		}
	}

	// Token: 0x04000533 RID: 1331
	private float timer;

	// Token: 0x04000534 RID: 1332
	private bool trigger;

	// Token: 0x04000535 RID: 1333
	[NonSerialized]
	public bool thrownByLocalPlayer;

	// Token: 0x04000536 RID: 1334
	[SerializeField]
	private AudioClip groundHitClip;

	// Token: 0x04000537 RID: 1335
	[SerializeField]
	private AudioSource audio;
}
