using System;
using UnityEngine;

// Token: 0x0200002E RID: 46
public class CustomAddForce : MonoBehaviour
{
	// Token: 0x06000152 RID: 338 RVA: 0x00008234 File Offset: 0x00006434
	private void Start()
	{
		this.character = base.GetComponent<CharacterController>();
		this.controller = base.GetComponent<FirstPersonController>();
	}

	// Token: 0x06000153 RID: 339 RVA: 0x00008250 File Offset: 0x00006450
	private void Update()
	{
		if (this.impact.magnitude > 0.2f)
		{
			this.controller.customForceFinal = this.impact;
		}
		else
		{
			this.controller.customForceFinal = Vector3.zero;
		}
		if (this.controller.isGrounded)
		{
			this.impact.y = 0f;
		}
		this.impact = Vector3.Lerp(this.impact, Vector3.zero, ((!this.controller.isGrounded) ? this.airdeceleration : this.deceleration) * Time.deltaTime);
	}

	// Token: 0x06000154 RID: 340 RVA: 0x000082E6 File Offset: 0x000064E6
	public void AddForce(Vector3 dir, float force)
	{
		dir.Normalize();
		this.impact += dir.normalized * force / this.mass;
	}

	// Token: 0x04000117 RID: 279
	[SerializeField]
	private float mass = 3f;

	// Token: 0x04000118 RID: 280
	private Vector3 impact = Vector3.zero;

	// Token: 0x04000119 RID: 281
	private CharacterController character;

	// Token: 0x0400011A RID: 282
	private FirstPersonController controller;

	// Token: 0x0400011B RID: 283
	[SerializeField]
	private float airdeceleration = 0.5f;

	// Token: 0x0400011C RID: 284
	[SerializeField]
	private float deceleration = 5f;
}
