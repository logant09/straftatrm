using System;
using UnityEngine;

// Token: 0x020001AD RID: 429
public class Wobble : MonoBehaviour
{
	// Token: 0x06001157 RID: 4439 RVA: 0x0006EFFA File Offset: 0x0006D1FA
	private void Start()
	{
		this.rend = base.GetComponent<Renderer>();
	}

	// Token: 0x06001158 RID: 4440 RVA: 0x0006F008 File Offset: 0x0006D208
	private void Update()
	{
		this.time += Time.deltaTime;
		this.wobbleAmountToAddX = Mathf.Lerp(this.wobbleAmountToAddX, 0f, Time.deltaTime * this.Recovery);
		this.wobbleAmountToAddZ = Mathf.Lerp(this.wobbleAmountToAddZ, 0f, Time.deltaTime * this.Recovery);
		this.pulse = 6.2831855f * this.WobbleSpeed;
		this.wobbleAmountX = this.wobbleAmountToAddX * Mathf.Sin(this.pulse * this.time);
		this.wobbleAmountZ = this.wobbleAmountToAddZ * Mathf.Sin(this.pulse * this.time);
		this.rend.material.SetFloat("_WobbleX", this.wobbleAmountX);
		this.rend.material.SetFloat("_WobbleZ", this.wobbleAmountZ);
		this.velocity = (this.lastPos - base.transform.position) / Time.deltaTime;
		this.angularVelocity = base.transform.rotation.eulerAngles - this.lastRot;
		this.wobbleAmountToAddX += Mathf.Clamp((this.velocity.x + this.angularVelocity.z * 0.2f) * this.MaxWobble, -this.MaxWobble, this.MaxWobble);
		this.wobbleAmountToAddZ += Mathf.Clamp((this.velocity.z + this.angularVelocity.x * 0.2f) * this.MaxWobble, -this.MaxWobble, this.MaxWobble);
		this.lastPos = base.transform.position;
		this.lastRot = base.transform.rotation.eulerAngles;
	}

	// Token: 0x04000F96 RID: 3990
	private Renderer rend;

	// Token: 0x04000F97 RID: 3991
	private Vector3 lastPos;

	// Token: 0x04000F98 RID: 3992
	private Vector3 velocity;

	// Token: 0x04000F99 RID: 3993
	private Vector3 lastRot;

	// Token: 0x04000F9A RID: 3994
	private Vector3 angularVelocity;

	// Token: 0x04000F9B RID: 3995
	public float MaxWobble = 0.03f;

	// Token: 0x04000F9C RID: 3996
	public float WobbleSpeed = 1f;

	// Token: 0x04000F9D RID: 3997
	public float Recovery = 1f;

	// Token: 0x04000F9E RID: 3998
	private float wobbleAmountX;

	// Token: 0x04000F9F RID: 3999
	private float wobbleAmountZ;

	// Token: 0x04000FA0 RID: 4000
	private float wobbleAmountToAddX;

	// Token: 0x04000FA1 RID: 4001
	private float wobbleAmountToAddZ;

	// Token: 0x04000FA2 RID: 4002
	private float pulse;

	// Token: 0x04000FA3 RID: 4003
	private float time = 0.5f;
}
