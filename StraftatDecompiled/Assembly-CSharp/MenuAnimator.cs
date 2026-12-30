using System;
using UnityEngine;

// Token: 0x020000CF RID: 207
public class MenuAnimator : MonoBehaviour
{
	// Token: 0x06000B2A RID: 2858 RVA: 0x000023BA File Offset: 0x000005BA
	private void Start()
	{
	}

	// Token: 0x06000B2B RID: 2859 RVA: 0x0004FBAC File Offset: 0x0004DDAC
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			this.anim.SetBool("Crouch", false);
			this.anim.SetBool("Slide", false);
			this.anim.SetFloat("MovementSpeed", 0f);
			this.anim.SetFloat("crouchMove", 0f);
		}
		if (Input.GetKeyDown(KeyCode.Alpha2))
		{
			this.anim.SetBool("Crouch", true);
			this.anim.SetBool("Slide", false);
			this.anim.SetFloat("MovementSpeed", 0f);
			this.anim.SetFloat("crouchMove", 0f);
		}
		if (Input.GetKeyDown(KeyCode.Alpha3))
		{
			this.anim.SetBool("Crouch", false);
			this.anim.SetBool("Slide", true);
			this.anim.SetFloat("MovementSpeed", 0f);
			this.anim.SetFloat("crouchMove", 0f);
		}
		if (Input.GetKeyDown(KeyCode.Alpha4))
		{
			this.anim.SetBool("Crouch", false);
			this.anim.SetBool("Slide", false);
			this.anim.SetFloat("MovementSpeed", 0.5f);
			this.anim.SetFloat("crouchMove", 0f);
		}
		if (Input.GetKeyDown(KeyCode.Alpha5))
		{
			this.anim.SetBool("Crouch", false);
			this.anim.SetBool("Slide", false);
			this.anim.SetFloat("MovementSpeed", 1f);
			this.anim.SetFloat("crouchMove", 0f);
		}
		if (Input.GetKeyDown(KeyCode.Alpha6))
		{
			this.anim.SetBool("Crouch", true);
			this.anim.SetBool("Slide", false);
			this.anim.SetFloat("MovementSpeed", 0f);
			this.anim.SetFloat("crouchMove", 1f);
		}
	}

	// Token: 0x04000998 RID: 2456
	[SerializeField]
	private Animator anim;
}
