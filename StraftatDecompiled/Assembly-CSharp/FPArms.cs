using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x0200002F RID: 47
public class FPArms : MonoBehaviour
{
	// Token: 0x06000156 RID: 342 RVA: 0x0000834C File Offset: 0x0000654C
	private void Awake()
	{
		this.playerControls = InputManager.inputActions;
		this.playerControls.Player.MouseX.performed += delegate(InputAction.CallbackContext ctx)
		{
			this.mouseInput.x = ctx.ReadValue<float>();
		};
		this.playerControls.Player.MouseY.performed += delegate(InputAction.CallbackContext ctx)
		{
			this.mouseInput.y = ctx.ReadValue<float>();
		};
		this.pauseManager = PauseManager.Instance;
	}

	// Token: 0x06000157 RID: 343 RVA: 0x000083B8 File Offset: 0x000065B8
	private void OnEnable()
	{
		this.move = this.playerControls.Player.Move;
		this.move.Enable();
		this.lookY = this.playerControls.Player.MouseY;
		this.lookY.Enable();
		this.lookX = this.playerControls.Player.MouseX;
		this.lookX.Enable();
		this.jump = this.playerControls.Player.Jump;
		this.jump.Enable();
		this.jump.performed += this.Jump;
	}

	// Token: 0x06000158 RID: 344 RVA: 0x0000846C File Offset: 0x0000666C
	private void OnDisable()
	{
		this.move.Disable();
		this.jump.Disable();
		this.lookY.Disable();
		this.lookX.Disable();
		this.jump.performed -= this.Jump;
	}

	// Token: 0x06000159 RID: 345 RVA: 0x000084BC File Offset: 0x000066BC
	private void Start()
	{
		this.restPos = base.transform.localPosition;
		this.restRot = base.transform.localRotation;
	}

	// Token: 0x0600015A RID: 346 RVA: 0x000084E0 File Offset: 0x000066E0
	private void Update()
	{
		this.landTimer -= Time.deltaTime;
		if (!this.player.isGrounded && this.jumped && !this.player.isAiming)
		{
			base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, this.restPos + this.jumpOffset, this.jumpBobSpeed * Time.deltaTime);
		}
		else if (!this.player.isGrounded && !Physics.Raycast(this.player.transform.position, Vector3.down, 0.5f) && !this.player.isAiming)
		{
			base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, this.restPos + this.fallOffset, this.fallBobSpeed * Time.deltaTime);
		}
		else if (!this.player.isWalking && !this.player.isSprinting && !this.player.isSliding && this.player.isGrounded && this.player.playerSpeed < 0.3f)
		{
			this.IdleScaleTempTimer += Time.deltaTime;
			float num = Mathf.Sin(this.idleSinSpeed * this.IdleScaleTempTimer) * this.idleScale;
			num = Mathf.Clamp(num, -this.maxIdleScale, this.maxIdleScale);
			this.targetIdlePos = new Vector3(this.restPos.x, this.restPos.y + num, this.restPos.z);
			base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, this.targetIdlePos, this.idleLerpSpeed * Time.deltaTime);
			base.transform.localRotation = Quaternion.Slerp(base.transform.localRotation, Quaternion.Euler(0f, 0f, 0f), this.resetRecoverSpeed * Time.deltaTime);
		}
		else
		{
			base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, this.restPos, this.resetRecoverSpeed * Time.deltaTime);
			base.transform.localRotation = Quaternion.Slerp(base.transform.localRotation, Quaternion.Euler(0f, 0f, 0f), this.resetRecoverSpeed * Time.deltaTime);
		}
		if (!this.player.isGrounded && this.jumped && !this.player.isAiming)
		{
			this.bobPosition.transform.localPosition = Vector3.Lerp(this.bobPosition.transform.localPosition, this.restPos, this.resetRecoverSpeed * Time.deltaTime);
		}
		else if (!this.player.isGrounded && !Physics.Raycast(this.player.transform.position, Vector3.down, 0.5f) && !this.player.isAiming)
		{
			this.bobPosition.transform.localPosition = Vector3.Lerp(this.bobPosition.transform.localPosition, this.restPos, this.resetRecoverSpeed * Time.deltaTime);
		}
		else if (this.move.ReadValue<Vector2>() != Vector2.zero && !this.player.isSliding && this.player.playerSpeed > 1f && this.player.isAiming && (!(this.pauseManager != null) || (!this.pauseManager.pause && (!this.pauseManager.steamPlaying || !this.pauseManager.chatting))))
		{
			this.tempBobScaleTimer += Time.deltaTime;
			this.IdleScaleTempTimer = 0f;
			float num2 = 2f / (3f - Mathf.Cos(2f * Time.time));
			this.bobPosition.transform.localPosition = Vector3.Lerp(this.bobPosition.transform.localPosition, new Vector3(this.restPos.x, this.bobPosition.transform.localPosition.y, this.restPos.z), this.resetRecoverSpeed * Time.deltaTime);
			this.bobPosition.transform.localPosition = new Vector3(this.bobPosition.transform.localPosition.x, this.bobPosition.transform.localPosition.y + ((this.player.isCrouching || this.player.isLeaning) ? this.crouchBobScale : (this.player.isSprinting ? this.sprintBobScale : this.bobScale)) * this.aimBobScale * (num2 * Mathf.Sin(2f * Time.time * (((this.player.isCrouching || this.player.isLeaning) ? this.crouchBobSpeed : (this.player.isSprinting ? this.sprintBobSpeed : this.bobSpeed)) * this.aimBobSpeed)) / 2f * Time.deltaTime), this.bobPosition.transform.localPosition.z);
		}
		else if (this.move.ReadValue<Vector2>() != Vector2.zero && !this.player.isSliding && this.player.playerSpeed > 1f && !this.player.isAiming && (!(this.pauseManager != null) || (!this.pauseManager.pause && (!this.pauseManager.steamPlaying || !this.pauseManager.chatting))))
		{
			if (this.heavy)
			{
				this.tempBobScaleTimer += Time.deltaTime;
				this.IdleScaleTempTimer = 0f;
				float num3 = 2f / (3f - Mathf.Cos(2f * this.tempBobScaleTimer));
				this.bobPosition.transform.localPosition = new Vector3(this.bobPosition.transform.localPosition.x + ((this.player.isCrouching || this.player.isLeaning) ? this.crouchBobScale : (this.player.isSprinting ? this.sprintBobScale : this.bobScale)) / 2f * (num3 * Mathf.Sin(this.tempBobScaleTimer * ((this.player.isCrouching || this.player.isLeaning) ? this.crouchBobSpeed : (this.player.isSprinting ? this.sprintBobSpeed : this.bobSpeed))) * Time.deltaTime), this.bobPosition.transform.localPosition.y + (((this.player.isCrouching || this.player.isLeaning) ? this.crouchBobScale : (this.player.isSprinting ? this.sprintBobScale : this.bobScale)) + 2f) * (num3 * Mathf.Sin(2f * this.tempBobScaleTimer * ((this.player.isCrouching || this.player.isLeaning) ? this.crouchBobSpeed : (this.player.isSprinting ? (this.sprintBobSpeed / 3f) : (this.bobSpeed / 3f)))) / 2f * Time.deltaTime), this.bobPosition.transform.localPosition.z);
			}
			else if (this.vertical)
			{
				this.tempBobScaleTimer += Time.deltaTime * ((this.player.isCrouching || this.player.isLeaning) ? this.crouchBobSpeed : (this.player.isSprinting ? this.sprintBobSpeed : this.bobSpeed)) / 6f;
				this.IdleScaleTempTimer = 0f;
				float num4 = 2f / (3f - Mathf.Cos(2f * this.tempBobScaleTimer));
				this.bobPosition.transform.localPosition = new Vector3(this.bobPosition.transform.localPosition.x, this.bobPosition.transform.localPosition.y + (((this.player.isCrouching || this.player.isLeaning) ? this.crouchBobScale : (this.player.isSprinting ? this.sprintBobScale : (this.bobScale / 10f))) + 1.7f) * (num4 * Mathf.Sin(4f * this.tempBobScaleTimer) / 2f * Time.deltaTime), this.bobPosition.transform.localPosition.z);
			}
			else
			{
				this.tempBobScaleTimer += Time.deltaTime;
				this.IdleScaleTempTimer = 0f;
				float num5 = 2f / (3f - Mathf.Cos(2f * Time.time));
				this.bobPosition.transform.localPosition = new Vector3(this.bobPosition.transform.localPosition.x + ((this.player.isCrouching || this.player.isLeaning) ? this.crouchBobScale : (this.player.isSprinting ? this.sprintBobScale : this.bobScale)) * (num5 * Mathf.Cos(Time.time * ((this.player.isCrouching || this.player.isLeaning) ? this.crouchBobSpeed : (this.player.isSprinting ? this.sprintBobSpeed : this.bobSpeed))) * Time.deltaTime), this.bobPosition.transform.localPosition.y + ((this.player.isCrouching || this.player.isLeaning) ? this.crouchBobScale : (this.player.isSprinting ? this.sprintBobScale : this.bobScale)) * (num5 * Mathf.Sin(2f * Time.time * ((this.player.isCrouching || this.player.isLeaning) ? this.crouchBobSpeed : (this.player.isSprinting ? this.sprintBobSpeed : this.bobSpeed))) / 2f * Time.deltaTime), this.bobPosition.transform.localPosition.z);
			}
		}
		else
		{
			this.bobPosition.transform.localPosition = Vector3.Lerp(this.bobPosition.transform.localPosition, this.restPos, this.resetRecoverSpeed * Time.deltaTime);
		}
		if ((this.landTimer < 0f || this.jumped) && this.player.isGrounded)
		{
			this.IdleScaleTempTimer = 0f;
			base.transform.DOLocalMove(this.restPos, this.jumped ? 0.2f : 0.3f, false).SetEase(Ease.OutBack);
		}
		if (this.player.isGrounded && this.jumped)
		{
			this.jumped = false;
		}
		if (this.player.isGrounded)
		{
			this.landTimer = 0.15f;
		}
		if (!(this.pauseManager != null) || (!this.pauseManager.pause && !this.pauseManager.chatting))
		{
			this.TiltSway((this.player.wallSlideLean > 1f || this.player.wallSlideLean < -1f) ? Quaternion.Euler(0f, 0f, this.player.wallSlideLean) : this.restRot, base.transform);
		}
	}

	// Token: 0x0600015B RID: 347 RVA: 0x00009139 File Offset: 0x00007339
	private void Jump(InputAction.CallbackContext ctx)
	{
		if (Physics.Raycast(this.player.transform.position, Vector3.down, 1.3f))
		{
			this.jumped = true;
		}
	}

	// Token: 0x0600015C RID: 348 RVA: 0x00009164 File Offset: 0x00007364
	private void WeaponSway(Vector3 initialPosition, Transform member)
	{
		this.InputX = -Input.GetAxis("Mouse X");
		this.InputY = -Input.GetAxis("Mouse Y");
		float x = Mathf.Clamp(this.InputX * this.amount, -this.maxAmount, this.maxAmount);
		float y = Mathf.Clamp(this.InputY * this.amount, -this.maxAmount, this.maxAmount);
		Vector3 b = new Vector3(x, y, 0f);
		member.position = Vector3.Lerp(member.localPosition, initialPosition + b, Time.deltaTime * this.smoothAmount);
	}

	// Token: 0x0600015D RID: 349 RVA: 0x00009208 File Offset: 0x00007408
	private void TiltSway(Quaternion initialRotation, Transform member)
	{
		float num = Mathf.Clamp(-Input.GetAxis("Mouse X") * this.rotationAmount, -this.maxRotationAmount, this.maxRotationAmount);
		float num2 = Mathf.Clamp(Input.GetAxis("Mouse Y") * this.rotationAmount, -this.maxRotationAmount, this.maxRotationAmount);
		Quaternion lhs = Quaternion.Euler(new Vector3(this.rotationX ? num2 : 0f, this.rotationY ? num : 0f, this.rotationZ ? num : 0f));
		member.localRotation = Quaternion.Slerp(member.localRotation, lhs * initialRotation, Time.deltaTime * this.smoothRotation);
	}

	// Token: 0x0400011D RID: 285
	[Header("Jump Animation")]
	[SerializeField]
	private Vector3 jumpOffset;

	// Token: 0x0400011E RID: 286
	[SerializeField]
	private Vector3 fallOffset;

	// Token: 0x0400011F RID: 287
	[SerializeField]
	private float jumpBobSpeed = 0.1f;

	// Token: 0x04000120 RID: 288
	[SerializeField]
	private float fallBobSpeed = 1f;

	// Token: 0x04000121 RID: 289
	[Header("Movement Animation")]
	[SerializeField]
	private Transform bobPosition;

	// Token: 0x04000122 RID: 290
	[SerializeField]
	private float bobScale = 0.3f;

	// Token: 0x04000123 RID: 291
	[SerializeField]
	private float bobSpeed = 4f;

	// Token: 0x04000124 RID: 292
	[SerializeField]
	private float crouchBobScale = 0.7f;

	// Token: 0x04000125 RID: 293
	[SerializeField]
	private float crouchBobSpeed = 10f;

	// Token: 0x04000126 RID: 294
	[SerializeField]
	private float sprintBobScale = 0.1f;

	// Token: 0x04000127 RID: 295
	[SerializeField]
	private float sprintBobSpeed = 2f;

	// Token: 0x04000128 RID: 296
	[SerializeField]
	private float aimBobScale = 0.4f;

	// Token: 0x04000129 RID: 297
	[SerializeField]
	private float aimBobSpeed = 0.5f;

	// Token: 0x0400012A RID: 298
	[SerializeField]
	private float resetRecoverSpeed = 3f;

	// Token: 0x0400012B RID: 299
	private Vector3 restPos;

	// Token: 0x0400012C RID: 300
	private Quaternion restRot;

	// Token: 0x0400012D RID: 301
	private Vector3 targetIdlePos;

	// Token: 0x0400012E RID: 302
	private float IdleScaleTempTimer;

	// Token: 0x0400012F RID: 303
	private float tempBobScaleTimer;

	// Token: 0x04000130 RID: 304
	[Header("Idle Animation")]
	[SerializeField]
	private float idleSinSpeed = 0.25f;

	// Token: 0x04000131 RID: 305
	[SerializeField]
	private float idleScale = 0.7f;

	// Token: 0x04000132 RID: 306
	[SerializeField]
	private float idleLerpSpeed = 10f;

	// Token: 0x04000133 RID: 307
	[SerializeField]
	private float maxIdleScale = 0.3f;

	// Token: 0x04000134 RID: 308
	[Header("Members")]
	[SerializeField]
	private Animator animator;

	// Token: 0x04000135 RID: 309
	public PlayerControls playerControls;

	// Token: 0x04000136 RID: 310
	private InputAction move;

	// Token: 0x04000137 RID: 311
	private InputAction jump;

	// Token: 0x04000138 RID: 312
	private InputAction run;

	// Token: 0x04000139 RID: 313
	private InputAction lookY;

	// Token: 0x0400013A RID: 314
	private InputAction lookX;

	// Token: 0x0400013B RID: 315
	private InputAction zoom;

	// Token: 0x0400013C RID: 316
	private InputAction crouch;

	// Token: 0x0400013D RID: 317
	private Vector2 mouseInput;

	// Token: 0x0400013E RID: 318
	private bool jumped;

	// Token: 0x0400013F RID: 319
	[HideInInspector]
	public bool heavy;

	// Token: 0x04000140 RID: 320
	[HideInInspector]
	public bool vertical;

	// Token: 0x04000141 RID: 321
	private float landTimer;

	// Token: 0x04000142 RID: 322
	[SerializeField]
	private FirstPersonController player;

	// Token: 0x04000143 RID: 323
	private PauseManager pauseManager;

	// Token: 0x04000144 RID: 324
	[Header("Position")]
	public float amount = 0.02f;

	// Token: 0x04000145 RID: 325
	public float maxAmount = 0.06f;

	// Token: 0x04000146 RID: 326
	public float smoothAmount = 6f;

	// Token: 0x04000147 RID: 327
	[Header("Rotation")]
	public float rotationAmount = 4f;

	// Token: 0x04000148 RID: 328
	public float maxRotationAmount = 5f;

	// Token: 0x04000149 RID: 329
	public float smoothRotation = 12f;

	// Token: 0x0400014A RID: 330
	[Space]
	public bool rotationX = true;

	// Token: 0x0400014B RID: 331
	public bool rotationY = true;

	// Token: 0x0400014C RID: 332
	public bool rotationZ = true;

	// Token: 0x0400014D RID: 333
	private float InputX;

	// Token: 0x0400014E RID: 334
	private float InputY;
}
