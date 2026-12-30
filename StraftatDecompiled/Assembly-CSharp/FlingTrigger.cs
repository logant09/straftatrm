using System;
using UnityEngine;

// Token: 0x02000004 RID: 4
public class FlingTrigger : MonoBehaviour
{
	// Token: 0x06000011 RID: 17 RVA: 0x000027FC File Offset: 0x000009FC
	private void Update()
	{
		if (!this.active)
		{
			this.cooldownTimer += Time.deltaTime;
			if (this.cooldownTimer > this.cooldown)
			{
				this.active = true;
				this.cooldownTimer = 0f;
			}
		}
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00002838 File Offset: 0x00000A38
	private void OnTriggerEnter(Collider other)
	{
		if (!this.active)
		{
			return;
		}
		if (other.gameObject.tag == "Player")
		{
			this.c = other;
			this.pig.Fling();
			base.Invoke("Fling", 0.25f);
			this.active = false;
		}
	}

	// Token: 0x06000013 RID: 19 RVA: 0x0000288E File Offset: 0x00000A8E
	private void Fling()
	{
		if (this.c == null)
		{
			return;
		}
		this.c.gameObject.GetComponent<FirstPersonController>().AddVerticalForce(Vector3.up, 25f);
	}

	// Token: 0x04000018 RID: 24
	public float cooldown = 2f;

	// Token: 0x04000019 RID: 25
	private float cooldownTimer;

	// Token: 0x0400001A RID: 26
	private bool active = true;

	// Token: 0x0400001B RID: 27
	public Pig pig;

	// Token: 0x0400001C RID: 28
	private Collider c;
}
