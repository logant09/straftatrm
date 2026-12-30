using System;
using UnityEngine;

// Token: 0x0200018A RID: 394
[RequireComponent(typeof(CharacterController))]
public class SimpleCharacterMotor : MonoBehaviour
{
	// Token: 0x060010B3 RID: 4275 RVA: 0x0006B6E4 File Offset: 0x000698E4
	private void Awake()
	{
		this.controller = base.GetComponent<CharacterController>();
		Cursor.lockState = this.cursorLockMode;
		Cursor.visible = this.cursorVisible;
		this.targetRotation = (this.targetPivotRotation = Quaternion.identity);
	}

	// Token: 0x060010B4 RID: 4276 RVA: 0x0006B727 File Offset: 0x00069927
	private void Update()
	{
		this.UpdateTranslation();
		this.UpdateLookRotation();
	}

	// Token: 0x060010B5 RID: 4277 RVA: 0x0006B738 File Offset: 0x00069938
	private void UpdateLookRotation()
	{
		float num = Input.GetAxis("Mouse Y");
		float axis = Input.GetAxis("Mouse X");
		num *= (float)(this.invertY ? -1 : 1);
		this.targetRotation = base.transform.localRotation * Quaternion.AngleAxis(axis * this.lookSpeed * Time.deltaTime, Vector3.up);
		this.targetPivotRotation = this.cameraPivot.localRotation * Quaternion.AngleAxis(num * this.lookSpeed * Time.deltaTime, Vector3.right);
		base.transform.localRotation = this.targetRotation;
		this.cameraPivot.localRotation = this.targetPivotRotation;
	}

	// Token: 0x060010B6 RID: 4278 RVA: 0x0006B7EC File Offset: 0x000699EC
	private void UpdateTranslation()
	{
		if (this.controller.isGrounded)
		{
			float axis = Input.GetAxis("Horizontal");
			float axis2 = Input.GetAxis("Vertical");
			bool key = Input.GetKey(KeyCode.LeftShift);
			Vector3 a = new Vector3(axis, 0f, axis2);
			this.speed = (key ? this.runSpeed : this.walkSpeed);
			this.movement = base.transform.TransformDirection(a * this.speed);
		}
		else
		{
			this.movement.y = this.movement.y - this.gravity * Time.deltaTime;
		}
		this.finalMovement = Vector3.Lerp(this.finalMovement, this.movement, Time.deltaTime * this.movementAcceleration);
		this.controller.Move(this.finalMovement * Time.deltaTime);
	}

	// Token: 0x04000ED9 RID: 3801
	public CursorLockMode cursorLockMode = CursorLockMode.Locked;

	// Token: 0x04000EDA RID: 3802
	public bool cursorVisible;

	// Token: 0x04000EDB RID: 3803
	[Header("Movement")]
	public float walkSpeed = 2f;

	// Token: 0x04000EDC RID: 3804
	public float runSpeed = 4f;

	// Token: 0x04000EDD RID: 3805
	public float gravity = 9.8f;

	// Token: 0x04000EDE RID: 3806
	[Space]
	[Header("Look")]
	public Transform cameraPivot;

	// Token: 0x04000EDF RID: 3807
	public float lookSpeed = 45f;

	// Token: 0x04000EE0 RID: 3808
	public bool invertY = true;

	// Token: 0x04000EE1 RID: 3809
	[Space]
	[Header("Smoothing")]
	public float movementAcceleration = 1f;

	// Token: 0x04000EE2 RID: 3810
	private CharacterController controller;

	// Token: 0x04000EE3 RID: 3811
	private Vector3 movement;

	// Token: 0x04000EE4 RID: 3812
	private Vector3 finalMovement;

	// Token: 0x04000EE5 RID: 3813
	private float speed;

	// Token: 0x04000EE6 RID: 3814
	private Quaternion targetRotation;

	// Token: 0x04000EE7 RID: 3815
	private Quaternion targetPivotRotation;
}
