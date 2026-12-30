using System;
using UnityEngine;

// Token: 0x02000179 RID: 377
public class Player : MonoBehaviour
{
	// Token: 0x0600107D RID: 4221 RVA: 0x00069B80 File Offset: 0x00067D80
	private float Avg(float[] AvgValues, float New)
	{
		if (!this.Smooth)
		{
			return New;
		}
		float num = New;
		for (int i = 31; i > 0; i--)
		{
			AvgValues[i] = AvgValues[i - 1];
			num += AvgValues[i - 1];
		}
		AvgValues[0] = New;
		return num / 32f;
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x00069BC1 File Offset: 0x00067DC1
	private void Start()
	{
		this.CrosshairSize = Screen.height / 30;
		Cursor.lockState = CursorLockMode.Locked;
	}

	// Token: 0x0600107F RID: 4223 RVA: 0x00069BD8 File Offset: 0x00067DD8
	private void OnGUI()
	{
		GUI.DrawTexture(new Rect((float)(Screen.width / 2 - this.CrosshairSize), (float)(Screen.height / 2 - this.CrosshairSize), (float)(this.CrosshairSize * 2), (float)(this.CrosshairSize * 2)), this.Crosshair);
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x00069C28 File Offset: 0x00067E28
	private void Update()
	{
		CharacterController component = base.GetComponent<CharacterController>();
		if (component.isGrounded)
		{
			this.MoveDirection = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
			this.MoveDirection = base.transform.TransformDirection(this.MoveDirection);
			this.MoveDirection *= this.MoveSpeed;
			if (Input.GetButton("Jump"))
			{
				this.MoveDirection.y = this.JumpSpeed;
			}
		}
		this.MoveDirection.y = this.MoveDirection.y - this.FallSpeed * Time.deltaTime;
		component.Move(this.MoveDirection * Time.deltaTime);
		this.Yaw += this.Sensitivity * this.Avg(this.YawAvg, Input.GetAxis("Mouse X"));
		this.Pitch -= this.Sensitivity * this.Avg(this.PitchAvg, Input.GetAxis("Mouse Y"));
		Camera.main.transform.eulerAngles = new Vector3(this.Pitch, this.Yaw, 0f);
		base.transform.eulerAngles = new Vector3(0f, this.Yaw, 0f);
		bool key = Input.GetKey(KeyCode.E);
		if (key && !this.PrevUse)
		{
			UseArea[] useAreas = this.UseAreas;
			for (int i = 0; i < useAreas.Length; i++)
			{
				useAreas[i].Use();
			}
		}
		this.PrevUse = key;
		bool key2 = Input.GetKey(KeyCode.Q);
		if (key2 && !this.PrevSlowMotion)
		{
			Time.timeScale = 0.25f;
			Time.fixedDeltaTime /= 4f;
		}
		if (!key2 && this.PrevSlowMotion)
		{
			Time.timeScale = 1f;
			Time.fixedDeltaTime *= 4f;
		}
		this.PrevSlowMotion = key2;
	}

	// Token: 0x04000E89 RID: 3721
	public float MoveSpeed = 6f;

	// Token: 0x04000E8A RID: 3722
	public float JumpSpeed = 8f;

	// Token: 0x04000E8B RID: 3723
	public float FallSpeed = 20f;

	// Token: 0x04000E8C RID: 3724
	private Vector3 MoveDirection = Vector3.zero;

	// Token: 0x04000E8D RID: 3725
	public float Sensitivity = 2f;

	// Token: 0x04000E8E RID: 3726
	public bool Smooth;

	// Token: 0x04000E8F RID: 3727
	public Texture Crosshair;

	// Token: 0x04000E90 RID: 3728
	private int CrosshairSize;

	// Token: 0x04000E91 RID: 3729
	public UseArea[] UseAreas;

	// Token: 0x04000E92 RID: 3730
	private float Yaw;

	// Token: 0x04000E93 RID: 3731
	private float Pitch;

	// Token: 0x04000E94 RID: 3732
	private float[] YawAvg = new float[32];

	// Token: 0x04000E95 RID: 3733
	private float[] PitchAvg = new float[32];

	// Token: 0x04000E96 RID: 3734
	private bool PrevUse;

	// Token: 0x04000E97 RID: 3735
	private bool PrevSlowMotion;
}
