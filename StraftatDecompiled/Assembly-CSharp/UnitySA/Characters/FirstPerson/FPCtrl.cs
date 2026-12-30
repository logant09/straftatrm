using System;
using UnityEngine;
using UnitySA.Utility;

namespace UnitySA.Characters.FirstPerson
{
	// Token: 0x020001B3 RID: 435
	[RequireComponent(typeof(CharacterController))]
	[RequireComponent(typeof(AudioSource))]
	public class FPCtrl : MonoBehaviour
	{
		// Token: 0x06001170 RID: 4464 RVA: 0x0006FC08 File Offset: 0x0006DE08
		private void Start()
		{
			this.m_CharacterController = base.GetComponent<CharacterController>();
			this.m_Camera = Camera.main;
			this.m_OriginalCameraPosition = this.m_Camera.transform.localPosition;
			this.m_FovKick.Setup(this.m_Camera);
			this.m_HeadBob.Setup(this.m_Camera, this.m_StepInterval);
			this.m_StepCycle = 0f;
			this.m_NextStep = this.m_StepCycle / 2f;
			this.m_Jumping = false;
			this.m_MouseLook.Init(base.transform, this.m_Camera.transform);
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x0006FCAC File Offset: 0x0006DEAC
		private void Update()
		{
			this.RotateView();
			if (!this.m_Jump)
			{
				this.m_Jump = Input.GetButtonDown("Jump");
			}
			if (!this.m_PreviouslyGrounded && this.m_CharacterController.isGrounded)
			{
				base.StartCoroutine(this.m_JumpBob.DoBobCycle());
				this.m_MoveDir.y = 0f;
				this.m_Jumping = false;
			}
			if (!this.m_CharacterController.isGrounded && !this.m_Jumping && this.m_PreviouslyGrounded)
			{
				this.m_MoveDir.y = 0f;
			}
			this.m_PreviouslyGrounded = this.m_CharacterController.isGrounded;
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x0006FD54 File Offset: 0x0006DF54
		private void FixedUpdate()
		{
			float num;
			this.GetInput(out num);
			Vector3 vector = base.transform.forward * this.m_Input.y + base.transform.right * this.m_Input.x;
			RaycastHit raycastHit;
			Physics.SphereCast(base.transform.position, this.m_CharacterController.radius, Vector3.down, out raycastHit, this.m_CharacterController.height / 2f, -1, QueryTriggerInteraction.Ignore);
			vector = Vector3.ProjectOnPlane(vector, raycastHit.normal).normalized;
			this.m_MoveDir.x = vector.x * num;
			this.m_MoveDir.z = vector.z * num;
			if (this.m_CharacterController.isGrounded)
			{
				this.m_MoveDir.y = -this.m_StickToGroundForce;
				if (this.m_Jump)
				{
					this.m_MoveDir.y = this.m_JumpSpeed;
					this.m_Jump = false;
					this.m_Jumping = true;
				}
			}
			else
			{
				this.m_MoveDir += Physics.gravity * this.m_GravityMultiplier * Time.fixedDeltaTime;
			}
			this.m_CollisionFlags = this.m_CharacterController.Move(this.m_MoveDir * Time.fixedDeltaTime);
			this.ProgressStepCycle(num);
			this.UpdateCameraPosition(num);
			this.m_MouseLook.UpdateCursorLock();
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x0006FEC4 File Offset: 0x0006E0C4
		private void ProgressStepCycle(float speed)
		{
			if (this.m_CharacterController.velocity.sqrMagnitude > 0f && (this.m_Input.x != 0f || this.m_Input.y != 0f))
			{
				this.m_StepCycle += (this.m_CharacterController.velocity.magnitude + speed * (this.m_IsWalking ? 1f : this.m_RunstepLenghten)) * Time.fixedDeltaTime;
			}
			if (this.m_StepCycle <= this.m_NextStep)
			{
				return;
			}
			this.m_NextStep = this.m_StepCycle + this.m_StepInterval;
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x0006FF70 File Offset: 0x0006E170
		private void UpdateCameraPosition(float speed)
		{
			if (!this.m_UseHeadBob)
			{
				return;
			}
			Vector3 localPosition;
			if (this.m_CharacterController.velocity.magnitude > 0f && this.m_CharacterController.isGrounded)
			{
				this.m_Camera.transform.localPosition = this.m_HeadBob.DoHeadBob(this.m_CharacterController.velocity.magnitude + speed * (this.m_IsWalking ? 1f : this.m_RunstepLenghten));
				localPosition = this.m_Camera.transform.localPosition;
				localPosition.y = this.m_Camera.transform.localPosition.y - this.m_JumpBob.Offset();
			}
			else
			{
				localPosition = this.m_Camera.transform.localPosition;
				localPosition.y = this.m_OriginalCameraPosition.y - this.m_JumpBob.Offset();
			}
			this.m_Camera.transform.localPosition = localPosition;
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x00070074 File Offset: 0x0006E274
		private void GetInput(out float speed)
		{
			float axis = Input.GetAxis("Horizontal");
			float axis2 = Input.GetAxis("Vertical");
			bool isWalking = this.m_IsWalking;
			this.m_IsWalking = !Input.GetKey(KeyCode.LeftShift);
			speed = (this.m_IsWalking ? this.m_WalkSpeed : this.m_RunSpeed);
			this.m_Input = new Vector2(axis, axis2);
			if (this.m_Input.sqrMagnitude > 1f)
			{
				this.m_Input.Normalize();
			}
			if (this.m_IsWalking != isWalking && this.m_UseFovKick && this.m_CharacterController.velocity.sqrMagnitude > 0f)
			{
				base.StopAllCoroutines();
				base.StartCoroutine((!this.m_IsWalking) ? this.m_FovKick.FOVKickUp() : this.m_FovKick.FOVKickDown());
			}
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x0007014B File Offset: 0x0006E34B
		private void RotateView()
		{
			this.m_MouseLook.LookRotation(base.transform, this.m_Camera.transform);
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x0007016C File Offset: 0x0006E36C
		private void OnControllerColliderHit(ControllerColliderHit hit)
		{
			Rigidbody attachedRigidbody = hit.collider.attachedRigidbody;
			if (this.m_CollisionFlags == CollisionFlags.Below)
			{
				return;
			}
			if (attachedRigidbody == null || attachedRigidbody.isKinematic)
			{
				return;
			}
			attachedRigidbody.AddForceAtPosition(this.m_CharacterController.velocity * 0.1f, hit.point, ForceMode.Impulse);
		}

		// Token: 0x04000FC0 RID: 4032
		[SerializeField]
		private bool m_IsWalking;

		// Token: 0x04000FC1 RID: 4033
		[SerializeField]
		private float m_WalkSpeed;

		// Token: 0x04000FC2 RID: 4034
		[SerializeField]
		private float m_RunSpeed;

		// Token: 0x04000FC3 RID: 4035
		[SerializeField]
		[Range(0f, 1f)]
		private float m_RunstepLenghten;

		// Token: 0x04000FC4 RID: 4036
		[SerializeField]
		private float m_JumpSpeed;

		// Token: 0x04000FC5 RID: 4037
		[SerializeField]
		private float m_StickToGroundForce;

		// Token: 0x04000FC6 RID: 4038
		[SerializeField]
		private float m_GravityMultiplier;

		// Token: 0x04000FC7 RID: 4039
		[SerializeField]
		private MLook m_MouseLook;

		// Token: 0x04000FC8 RID: 4040
		[SerializeField]
		private bool m_UseFovKick;

		// Token: 0x04000FC9 RID: 4041
		[SerializeField]
		private FOVZoom m_FovKick = new FOVZoom();

		// Token: 0x04000FCA RID: 4042
		[SerializeField]
		private bool m_UseHeadBob;

		// Token: 0x04000FCB RID: 4043
		[SerializeField]
		private CurveCtrlBob m_HeadBob = new CurveCtrlBob();

		// Token: 0x04000FCC RID: 4044
		[SerializeField]
		private LerpCtrlBob m_JumpBob = new LerpCtrlBob();

		// Token: 0x04000FCD RID: 4045
		[SerializeField]
		private float m_StepInterval;

		// Token: 0x04000FCE RID: 4046
		private Camera m_Camera;

		// Token: 0x04000FCF RID: 4047
		private bool m_Jump;

		// Token: 0x04000FD0 RID: 4048
		private float m_YRotation;

		// Token: 0x04000FD1 RID: 4049
		private Vector2 m_Input;

		// Token: 0x04000FD2 RID: 4050
		private Vector3 m_MoveDir = Vector3.zero;

		// Token: 0x04000FD3 RID: 4051
		private CharacterController m_CharacterController;

		// Token: 0x04000FD4 RID: 4052
		private CollisionFlags m_CollisionFlags;

		// Token: 0x04000FD5 RID: 4053
		private bool m_PreviouslyGrounded;

		// Token: 0x04000FD6 RID: 4054
		private Vector3 m_OriginalCameraPosition;

		// Token: 0x04000FD7 RID: 4055
		private float m_StepCycle;

		// Token: 0x04000FD8 RID: 4056
		private float m_NextStep;

		// Token: 0x04000FD9 RID: 4057
		private bool m_Jumping;
	}
}
