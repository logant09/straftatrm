using System;
using System.Collections;
using System.Globalization;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using FishNet;
using FishNet.Component.Animating;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Object.Synchronizing;
using FishNet.Serializing;
using FishNet.Transporting;
using HeathenEngineering.PhysKit;
using HeathenEngineering.SteamworksIntegration;
using LambdaTheDev.NetworkAudioSync;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000030 RID: 48
public class FirstPersonController : NetworkBehaviour
{
	// Token: 0x17000038 RID: 56
	// (get) Token: 0x06000161 RID: 353 RVA: 0x000093F7 File Offset: 0x000075F7
	private float GetCurrentOffset
	{
		get
		{
			if (this.isCrouching)
			{
				return this.baseStepSpeed * this.crouchStepMultiplier;
			}
			if (!this.isSprinting)
			{
				return this.baseStepSpeed;
			}
			return this.baseStepSpeed * this.sprintStepMultiplier;
		}
	}

	// Token: 0x17000039 RID: 57
	// (get) Token: 0x06000162 RID: 354 RVA: 0x0000942B File Offset: 0x0000762B
	private float GetCurrentVolume
	{
		get
		{
			if (this.isCrouching)
			{
				return 0f;
			}
			if (!this.isSprinting)
			{
				return this.walkStepVolume;
			}
			return 1f;
		}
	}

	// Token: 0x06000163 RID: 355 RVA: 0x00009450 File Offset: 0x00007650
	private void OnControllerColliderHit(ControllerColliderHit collision)
	{
		this.isTouchingAnything = true;
		if (this.characterController.isGrounded && (double)collision.moveDirection.y < -0.3)
		{
			this.hitPointNormal = collision.normal;
			RaycastHit raycastHit;
			bool flag = Physics.Raycast(base.transform.position, -Vector3.up, out raycastHit, 0.5f, this.landLayer);
			if (Vector3.Angle(collision.normal, Vector3.up) > 65f && (!flag || Vector3.Angle(raycastHit.normal, Vector3.up) > 65f))
			{
				this.IsSliding = true;
			}
			else
			{
				this.IsSliding = false;
			}
		}
		else
		{
			this.IsSliding = false;
		}
		if (!this.characterController.isGrounded && this.wallJumpsCount < this.maxWallJumps && !this.onLadder && (collision.transform.gameObject.layer == 0 || collision.transform.gameObject.layer == 14) && !this.downRay && Vector3.Angle(collision.normal, Vector3.up) > 88f && Vector3.Angle(collision.normal, Vector3.up) < 100f)
		{
			if (!this.CanWallJump)
			{
				this.ChangeSlideClipServer(1);
				if (!this.slideAudio.isPlaying)
				{
					this.SlideAudioPlay();
				}
				this.slideAudio.volume = 1f * this.audio.volume;
			}
			if (this.rightHeadCast)
			{
				this.wallSlideLean = 10f;
			}
			else if (this.leftHeadCast)
			{
				this.wallSlideLean = -10f;
			}
			this.wallPointNormal = collision.normal;
			this.currentwalltag = collision.transform.tag;
			this.CanWallJump = true;
		}
		else
		{
			this.CanWallJump = false;
		}
		if ((double)collision.moveDirection.y < -0.3 && collision.transform.tag == "ShatterableGlass" && this.fallDistance > 1f)
		{
			this.BreakGlassServer(collision.point, collision.normal, collision.transform.gameObject);
		}
		if (!this.characterController.isGrounded && collision.moveDirection.y > 0.2f && !this.hitDiagonalCeiling && this.moveDirection.y > 0f)
		{
			if (Vector3.Angle(collision.normal, Vector3.up) > 91f || Vector3.Angle(collision.normal, Vector3.up) < 170f)
			{
				this.hitDiagonalCeiling = true;
				this.audio.PlayOneShot(this.ceilingHitClip);
				if (Vector3.Angle(collision.normal, Vector3.up) > 130f)
				{
					this.AddVerticalForce(new Vector3(0f, -1f, 0f), this.isSprinting ? -2f : -1f);
				}
				this.BForce(new Vector3(collision.normal.x, 0f, collision.normal.z), 5.5f, false, true, this.jumpSlopeDecel * 2f, true);
				this.playerCamera.transform.DOPunchRotation(-this.fallShakeForce, this.fallShakeDuration, this.fallShakeVibrato, this.fallShakeElasticity);
				return;
			}
		}
		else if (this.moveDirection.y > 0f && this.allJumped)
		{
			if (Vector3.Angle(collision.normal, Vector3.up) < 170f || Vector3.Angle(collision.normal, Vector3.up) > 182f)
			{
				return;
			}
			this.allJumped = false;
			this.AddVerticalForce(new Vector3(0f, -1f, 0f), this.isSprinting ? -8f : -5f);
			this.audio.PlayOneShot(this.ceilingHitClip);
			this.playerCamera.transform.DOPunchRotation(new Vector3(-this.fallShakeForce.x, 0f, -this.fallShakeForce.z), this.fallShakeDuration, this.fallShakeVibrato, this.fallShakeElasticity);
			this.moveDirection.y = (this.isSprinting ? -8f : -5f);
		}
	}

	// Token: 0x06000164 RID: 356 RVA: 0x000098CC File Offset: 0x00007ACC
	private bool OnSlopeAir()
	{
		RaycastHit raycastHit;
		return this.safeGrounded && (Physics.Raycast(base.transform.position, Vector3.down, out raycastHit, this.slopeForceRayLength) && raycastHit.normal != Vector3.up && Vector3.Angle(raycastHit.normal, Vector3.up) > 10f && Vector3.Angle(raycastHit.normal, Vector3.up) < 65f);
	}

	// Token: 0x06000165 RID: 357 RVA: 0x00009948 File Offset: 0x00007B48
	private bool OnSlopeForSlide()
	{
		RaycastHit raycastHit;
		return Physics.Raycast(base.transform.position, Vector3.down, out raycastHit, this.slopeForceRayLength) && raycastHit.normal != Vector3.up && Vector3.Angle(raycastHit.normal, Vector3.up) > 10f && Vector3.Angle(raycastHit.normal, Vector3.up) < 65f;
	}

	// Token: 0x06000166 RID: 358 RVA: 0x000099BC File Offset: 0x00007BBC
	private bool OnSlopeIce()
	{
		RaycastHit raycastHit;
		return this.safeGrounded && (Physics.Raycast(base.transform.position, Vector3.down, out raycastHit, this.slopeForceRayLength * 10f) && raycastHit.normal != Vector3.up && Vector3.Angle(raycastHit.normal, Vector3.up) > 10f && Vector3.Angle(raycastHit.normal, Vector3.up) < 65f);
	}

	// Token: 0x06000167 RID: 359 RVA: 0x00009A40 File Offset: 0x00007C40
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000168 RID: 360 RVA: 0x00009A60 File Offset: 0x00007C60
	public override void OnStartClient()
	{
		base.OnStartClient();
		if (!base.IsOwner)
		{
			return;
		}
		this.playerControls.Player.MouseX.performed += this.OnMouseX;
		this.playerControls.Player.MouseY.performed += this.OnMouseY;
	}

	// Token: 0x06000169 RID: 361 RVA: 0x00009AC4 File Offset: 0x00007CC4
	public override void OnStopClient()
	{
		this.playerControls.Player.MouseX.performed -= this.OnMouseX;
		this.playerControls.Player.MouseY.performed -= this.OnMouseY;
		base.OnStopClient();
	}

	// Token: 0x0600016A RID: 362 RVA: 0x00009B1F File Offset: 0x00007D1F
	private void OnMouseX(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
	{
		this.mouseInput.x = ctx.ReadValue<float>();
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00009B33 File Offset: 0x00007D33
	private void OnMouseY(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
	{
		this.mouseInput.y = ctx.ReadValue<float>();
	}

	// Token: 0x0600016C RID: 364 RVA: 0x00009B48 File Offset: 0x00007D48
	private void OnEnable()
	{
		this.move = this.playerControls.Player.Move;
		this.move.Enable();
		this.zoom = this.playerControls.Player.Zoom;
		this.zoom.Enable();
		this.zoom.started += this.SetZoom;
		this.zoom.canceled += this.SetZoom;
		this.zoom.performed += this.SetZoomToggle;
		this.lookY = this.playerControls.Player.MouseY;
		this.lookY.Enable();
		this.lookX = this.playerControls.Player.MouseX;
		this.lookX.Enable();
		this.jump = this.playerControls.Player.Jump;
		this.jump.Enable();
		this.jump.performed += this.Jump;
		this.run = this.playerControls.Player.Run;
		this.run.Enable();
		this.leanLeft = this.playerControls.Player.LeanLeft;
		this.leanLeft.Enable();
		this.leanRight = this.playerControls.Player.LeanRight;
		this.leanRight.Enable();
		this.record = this.playerControls.Player.VoiceChat;
		this.record.Enable();
		this.moveUp = this.playerControls.Player.MoveUp;
		this.moveUp.Enable();
		this.crouch = this.playerControls.Player.Crouch;
		this.crouch.Enable();
		this.crouch.performed += this.Slide;
		this.crouch.started += this.SetCrouch;
		this.crouch.canceled += this.SetCrouch;
		this.crouch.canceled += this.SlideEnd;
		this.fire1 = this.playerControls.Player.FireHold;
		this.fire1.Enable();
		this.fire2 = this.playerControls.Player.RightClick;
		this.fire2.Enable();
		this.reload = this.playerControls.Player.Reload;
		this.reload.Enable();
		PauseManager.OnRoundStarted += this.roundStartEvent;
		PauseManager.OnBeforeSpawn += this.OnBeforeSpawn;
	}

	// Token: 0x0600016D RID: 365 RVA: 0x00009E28 File Offset: 0x00008028
	private void OnDisable()
	{
		this.move.Disable();
		this.moveUp.Disable();
		this.jump.Disable();
		this.jump.performed -= this.Jump;
		this.run.Disable();
		this.zoom.Disable();
		this.zoom.started -= this.SetZoom;
		this.zoom.canceled -= this.SetZoom;
		this.zoom.performed -= this.SetZoomToggle;
		this.lookY.Disable();
		this.lookX.Disable();
		this.crouch.Disable();
		this.crouch.performed -= this.Slide;
		this.crouch.started -= this.SetCrouch;
		this.crouch.canceled -= this.SetCrouch;
		this.crouch.canceled -= this.SlideEnd;
		this.leanLeft.Disable();
		this.leanRight.Disable();
		this.record.Disable();
		this.fire1.Disable();
		this.reload.Disable();
		this.fire2.Disable();
		PauseManager.OnRoundStarted -= this.roundStartEvent;
		PauseManager.OnBeforeSpawn -= this.OnBeforeSpawn;
		this.speedometer.text = "";
		this.vstreamRecorder.IsRecording = false;
	}

	// Token: 0x0600016E RID: 366 RVA: 0x00009FC5 File Offset: 0x000081C5
	private void OnBeforeSpawn()
	{
		this.sync___set_value_canMove(false, true);
		this.setupScript.wasMoving = false;
	}

	// Token: 0x0600016F RID: 367 RVA: 0x00009FDB File Offset: 0x000081DB
	[ServerRpc(RunLocally = true)]
	public void CmdChangeRootMotion(bool istrue)
	{
		this.RpcWriter___Server_CmdChangeRootMotion_1140765316(istrue);
		this.RpcLogic___CmdChangeRootMotion_1140765316(istrue);
	}

	// Token: 0x06000170 RID: 368 RVA: 0x00009FF1 File Offset: 0x000081F1
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void ChangeRootMotion(bool istrue)
	{
		this.RpcWriter___Observers_ChangeRootMotion_1140765316(istrue);
		this.RpcLogic___ChangeRootMotion_1140765316(istrue);
	}

	// Token: 0x06000171 RID: 369 RVA: 0x0000A008 File Offset: 0x00008208
	private void Start()
	{
		this.settings = Settings.Instance;
		this.distToRunFov = this.runFOV - this.defaultFOV;
		this.distToSlideFov = this.slideFOV - this.defaultFOV;
		this.distToRunSlideFov = this.runSlideFOV - this.defaultFOV;
		this.defaultFOV = this.settings.normalFovValue;
	}

	// Token: 0x06000172 RID: 370 RVA: 0x0000A06C File Offset: 0x0000826C
	private void Update()
	{
		this.isTouchingAnything = false;
		this.HandleTimers();
		this.VoiceChat();
		this.defaultFOV = this.settings.normalFovValue;
		this.runFOV = this.defaultFOV + this.distToRunFov;
		this.slideFOV = this.defaultFOV + this.distToSlideFov;
		this.runSlideFOV = this.defaultFOV + this.distToRunSlideFov;
		if (base.transform.position.y < -300f && !this.safeDeathFalling)
		{
			this.safeDeathFalling = true;
			Settings.Instance.IncreaseSuicidesAmount();
			base.GetComponent<PlayerHealth>().fellVoid = true;
			this.DespawnObject(base.gameObject);
		}
		if (Input.GetKeyDown(KeyCode.P) && Input.GetKey(KeyCode.LeftControl) && Application.isEditor)
		{
			Debug.Break();
		}
		if (Input.GetKeyDown(KeyCode.L) && Input.GetKey(KeyCode.LeftControl) && (Application.isEditor || SceneMotor.Instance.testMap))
		{
			this.flymode = !this.flymode;
		}
		if (this.characterController.skinWidth != ((this.isCrouching && !this.isSliding) ? 0.07f : 0.2f))
		{
			this.setupScript.ChangeSkinWidth((this.isCrouching && !this.isSliding) ? 0.07f : 0.2f);
		}
		this.characterController.skinWidth = ((this.isCrouching && !this.isSliding) ? 0.07f : 0.2f);
		this.colorGrading.saturation.value = Mathf.Lerp(this.colorGrading.saturation.value, 0f, this.saturationSpeed * Time.deltaTime);
		this.colorGrading.gamma.value = new Vector4(1f, 1f, 1f, this.settings.brightness - 1f);
		this.dirForward = Vector3.Lerp(this.dirForward, base.transform.TransformDirection(Vector3.forward), 13f * Time.deltaTime);
		this.dirRight = Vector3.Lerp(this.dirRight, base.transform.TransformDirection(Vector3.right), 13f * Time.deltaTime);
		if (this.pauseManager.nonSteamworksTransport)
		{
			this.sync___set_value_canMove(true, true);
		}
		if (MapsManager.Instance != null && (this.pauseManager.inVictoryMenu || MapsManager.Instance.inExplorationMap))
		{
			this.sync___set_value_canMove(true, true);
		}
		if (SceneMotor.Instance != null && SceneMotor.Instance.testMap)
		{
			this.sync___set_value_canMove(true, true);
		}
		if (this.SyncAccessor_canMove)
		{
			this.startOfRound = false;
		}
		if (!(this.pauseManager != null) || (!this.pauseManager.pause && (!this.pauseManager.steamPlaying || !this.pauseManager.chatting)))
		{
			if (!this.pauseManager.otherPauseBools && (this.startOfRound || this.SyncAccessor_canMove))
			{
				this.HandleMouseLook();
			}
			this.HandleCameraController();
			if (this.SyncAccessor_canMove)
			{
				if (this.playerCamera == null)
				{
					return;
				}
				this.CalculateMovementInput();
				this.HandlePhysicsCasting();
				this.CheckForVault();
				this.HandleLadders();
				if (!this.flymode)
				{
					this.HandleCameraLean();
				}
				if (this.canCrouch)
				{
					this.HandleCrouch();
				}
				if (this.canUseHeadMovement)
				{
					this.HandleHeadMovement();
				}
				if (this.useFootsteps)
				{
					this.HandleFootsteps();
				}
			}
		}
		else
		{
			this.currentInput = Vector2.zero;
		}
		this.HandleBForce();
		if (!this.flymode)
		{
			this.HandleMovementInput();
		}
		this.HandleAddingForce();
		if ((!this.pauseManager.steamPlaying || !this.pauseManager.chatting) && this.SyncAccessor_canMove)
		{
			this.HandleAnimation();
		}
		if (!this.pauseManager.steamPlaying || !this.pauseManager.chatting)
		{
			this.HandleTaunt();
		}
		if (!this.flymode)
		{
			this.ApplyFinalMovements();
		}
		if (this.SyncAccessor_canMove)
		{
			if (this.flymode)
			{
				bool flag = Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.E);
				bool flag2 = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.Q);
				int num = (flag ? 1 : 0) + (flag2 ? -1 : 0);
				Vector3 vector = this.move.ReadValue<Vector2>().y * base.transform.forward + this.move.ReadValue<Vector2>().x * base.transform.right + base.transform.up * (float)num;
				vector *= Time.deltaTime * 10f * (float)(this.isSprinting ? 2 : 1);
				this.characterController.Move(vector);
			}
			if (!this.characterController.isGrounded && this.moveDirection.y < 0f)
			{
				this.fallDistance -= this.moveDirection.y * Time.deltaTime;
			}
			if (this.moveDirection.y > 0f)
			{
				this.fallDistance = 0f;
			}
			if (this.characterController.isGrounded)
			{
				this.moveDirection.y = -1f;
				this.coyoteTimer = 0.15f;
				this.hitDiagonalCeiling = false;
			}
			if ((Physics.Raycast(base.transform.position, Vector3.down, 0.5f) && this.landTimer > 0f && !this.allJumped && this.moveDirection.y < 0f) || this.characterController.isGrounded)
			{
				this.safeGrounded = true;
			}
			else
			{
				this.safeGrounded = false;
			}
			if (!this.playerPickupScript.SyncAccessor_hasObjectInLeftHand)
			{
				this.isAiming = this.isZooming;
			}
			else
			{
				this.isAiming = false;
			}
			if (this.sprintToggle)
			{
				if (this.run.ReadValue<float>() > 0.1f && this.funcSprintTrigger)
				{
					this.funcSprint = !this.funcSprint;
					this.funcSprintTrigger = false;
				}
				if (this.run.ReadValue<float>() < 0.1f)
				{
					this.funcSprintTrigger = true;
				}
			}
			else
			{
				this.funcSprint = (this.reverseSprintBind ? (this.run.ReadValue<float>() < 0.1f) : (this.run.ReadValue<float>() > 0.1f));
			}
			this.isSprinting = (!this.isLeaning && !this.isAiming && this.move.ReadValue<Vector2>() != Vector2.zero && !this.isCrouching && this.funcSprint);
			this.isSlideSprinting = (!this.isLeaning && !this.isAiming && this.move.ReadValue<Vector2>() != Vector2.zero && this.funcSprint);
			this.isWalking = (this.move.ReadValue<Vector2>() != Vector2.zero);
			this.isGrounded = this.characterController.isGrounded;
			if (this.leanToggle)
			{
				if (this.leanLeft.ReadValue<float>() > 0.1f && this.funcLeanLeftTrigger)
				{
					this.isLeaningLeft = !this.isLeaningLeft;
					this.isLeaningRight = false;
					this.funcLeanLeftTrigger = false;
				}
				else if (this.leanRight.ReadValue<float>() > 0.1f && this.funcLeanRightTrigger)
				{
					this.isLeaningLeft = false;
					this.isLeaningRight = !this.isLeaningRight;
					this.funcLeanRightTrigger = false;
				}
				if (this.leanLeft.ReadValue<float>() < 0.1f)
				{
					this.funcLeanLeftTrigger = true;
				}
				if (this.leanRight.ReadValue<float>() < 0.1f)
				{
					this.funcLeanRightTrigger = true;
				}
			}
			else
			{
				this.isLeaningLeft = (this.leanLeft.ReadValue<float>() > 0.1f);
				this.isLeaningRight = (this.leanRight.ReadValue<float>() > 0.1f);
				if (this.isLeaningLeft && this.isLeaningRight)
				{
					this.isLeaningLeft = false;
					this.isLeaningRight = false;
				}
			}
			this.isLeaning = (this.isLeaningLeft || this.isLeaningRight);
			if (this.isGrounded)
			{
				this.wallJumpsCount = 0;
				this.jumped = false;
				this.allJumped = false;
				this.slopeSlideJumped = false;
				this.settings.timeSpentOnGround += Time.deltaTime;
			}
			else
			{
				this.settings.timeSpentInAir += Time.deltaTime;
			}
		}
		if (Settings.Instance.showSpeedometer)
		{
			this.speedometer.text = "Speed : " + this.playerSpeed.ToString("F2", CultureInfo.InvariantCulture);
		}
	}

	// Token: 0x06000173 RID: 371 RVA: 0x0000A92C File Offset: 0x00008B2C
	private void HandleTaunt()
	{
		this.tauntTimer -= Time.deltaTime;
		if (this.tauntTimer > 0f)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			this.AboubiPlayServer(0);
			Settings.Instance.IncreaseTauntsAmount();
		}
		if (Input.GetKeyDown(KeyCode.Alpha2))
		{
			this.AboubiPlayServer(1);
			Settings.Instance.IncreaseTauntsAmount();
		}
		if (Input.GetKeyDown(KeyCode.Alpha3))
		{
			this.AboubiPlayServer(2);
			Settings.Instance.IncreaseTauntsAmount();
		}
		if (Input.GetKeyDown(KeyCode.Alpha4))
		{
			this.AboubiPlayServer(3);
			Settings.Instance.IncreaseTauntsAmount();
		}
		if (Input.GetKeyDown(KeyCode.Alpha5))
		{
			this.AboubiPlayServer(4);
			Settings.Instance.IncreaseTauntsAmount();
		}
		if (Input.GetKeyDown(KeyCode.Alpha6))
		{
			this.AboubiPlayServer(5);
			Settings.Instance.IncreaseTauntsAmount();
		}
		if (Input.GetKeyDown(KeyCode.Alpha7))
		{
			this.AboubiPlayServer(6);
			Settings.Instance.IncreaseTauntsAmount();
		}
		if (Input.GetKeyDown(KeyCode.Alpha8))
		{
			this.AboubiPlayServer(7);
			Settings.Instance.IncreaseTauntsAmount();
		}
		if (Input.GetKeyDown(KeyCode.Alpha9))
		{
			this.AboubiPlayServer(8);
			Settings.Instance.IncreaseTauntsAmount();
		}
		if (Input.GetKeyDown(KeyCode.Alpha0))
		{
			this.AboubiPlayServer(9);
			Settings.Instance.IncreaseTauntsAmount();
		}
		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			this.tauntTimer = 0.4f;
		}
		if (Input.GetKeyDown(KeyCode.Alpha2))
		{
			this.tauntTimer = 0.3f;
		}
		if (Input.GetKeyDown(KeyCode.Alpha3))
		{
			this.tauntTimer = 0.3f;
		}
		if (Input.GetKeyDown(KeyCode.Alpha4))
		{
			this.tauntTimer = 0.5f;
		}
		if (Input.GetKeyDown(KeyCode.Alpha5))
		{
			this.tauntTimer = 0.7f;
		}
		if (Input.GetKeyDown(KeyCode.Alpha6))
		{
			this.tauntTimer = 0.4f;
		}
		if (Input.GetKeyDown(KeyCode.Alpha7))
		{
			this.tauntTimer = 0.7f;
		}
		if (Input.GetKeyDown(KeyCode.Alpha8))
		{
			this.tauntTimer = 0.9f;
		}
		if (Input.GetKeyDown(KeyCode.Alpha9))
		{
			this.tauntTimer = 1f;
		}
		if (Input.GetKeyDown(KeyCode.Alpha0))
		{
			this.tauntTimer = 0.3f;
		}
	}

	// Token: 0x06000174 RID: 372 RVA: 0x0000AB26 File Offset: 0x00008D26
	[ServerRpc(RunLocally = true)]
	private void AboubiPlayServer(int clip)
	{
		this.RpcWriter___Server_AboubiPlayServer_3316948804(clip);
		this.RpcLogic___AboubiPlayServer_3316948804(clip);
	}

	// Token: 0x06000175 RID: 373 RVA: 0x0000AB3C File Offset: 0x00008D3C
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void AboubiPlayObservers(int clip)
	{
		this.RpcWriter___Observers_AboubiPlayObservers_3316948804(clip);
		this.RpcLogic___AboubiPlayObservers_3316948804(clip);
	}

	// Token: 0x06000176 RID: 374 RVA: 0x0000AB54 File Offset: 0x00008D54
	private void HandleAnimation()
	{
		if (!base.IsOwner)
		{
			return;
		}
		this.animator.SetBool("Crouch", this.isCrouching);
		this.animator.SetBool("Grounded", this.slideDownRay && this.moveDirection.y <= 0f);
		this.animator.SetBool("Slide", this.isSliding || this.slopeSlideScript.isCrouchSlopeSliding || this.slideTimer > 0.1f);
		this.animator.SetFloat("crouchMove", this.move.ReadValue<Vector2>().magnitude);
		this.animator.SetFloat("MovementSpeed", this.isSprinting ? 1f : (this.isWalking ? 0.5f : 0f));
		float value;
		if (this.isSliding)
		{
			value = -(this.rotationX / 90f - 1f) - 2f;
		}
		else if (this.isSprinting)
		{
			value = -(this.rotationX / 90f) + 0.3f;
		}
		else
		{
			value = -(this.rotationX / 90f);
		}
		this.animator.SetFloat("Vertical", value);
		this.animator.SetBool("LeanRight", this.isLeaningRight && !this.isSliding && this.isGrounded && Mathf.Abs(this.leanCamera.transform.localEulerAngles.z) < 339f);
		this.animator.SetBool("LeanLeft", this.isLeaningLeft && !this.isSliding && this.isGrounded && Mathf.Abs(this.leanCamera.transform.localEulerAngles.z) > 19f);
		if (this.torso.activeSelf && !this.isSliding && !this.slopeSlideScript.isCrouchSlopeSliding)
		{
			this.torso.SetActive(false);
		}
		if (this.legLeft.activeSelf && !this.isSliding && !this.slopeSlideScript.isCrouchSlopeSliding)
		{
			this.legLeft.SetActive(false);
		}
		if (this.legRight.activeSelf && !this.isSliding && !this.slopeSlideScript.isCrouchSlopeSliding)
		{
			this.legRight.SetActive(false);
		}
	}

	// Token: 0x06000177 RID: 375 RVA: 0x0000ADBE File Offset: 0x00008FBE
	private IEnumerator ActiveTorso()
	{
		yield return new WaitForSeconds(0f);
		this.torso.SetActive(true);
		this.legLeft.SetActive(true);
		this.legRight.SetActive(true);
		yield break;
	}

	// Token: 0x06000178 RID: 376 RVA: 0x0000ADD0 File Offset: 0x00008FD0
	private void CalculateMovementInput()
	{
		this.playerSpeed = Mathf.Round(this.characterController.velocity.magnitude * 100f) * 0.01f;
		if (this.move.ReadValue<Vector2>().x > 0f && this.baircontrol)
		{
			this.horizontalInput = Mathf.Lerp(this.horizontalInput, 1f, this.globalAcceleration * ((!this.characterController.isGrounded) ? this.airControl : 1f) * Time.deltaTime);
		}
		else if (this.move.ReadValue<Vector2>().x < 0f && this.baircontrol)
		{
			this.horizontalInput = Mathf.Lerp(this.horizontalInput, -1f, this.globalAcceleration * ((!this.characterController.isGrounded) ? this.airControl : 1f) * Time.deltaTime);
		}
		else
		{
			this.horizontalInput = Mathf.Lerp(this.horizontalInput, 0f, this.globalDeceleration * ((!this.characterController.isGrounded) ? this.airControl : 1f) * Time.deltaTime);
		}
		if (this.move.ReadValue<Vector2>().y > 0f && this.baircontrol)
		{
			this.verticalInput = Mathf.Lerp(this.verticalInput, 1f, this.globalAcceleration * ((!this.characterController.isGrounded) ? this.airControl : 1f) * Time.deltaTime);
		}
		else if (this.move.ReadValue<Vector2>().y < 0f && this.baircontrol)
		{
			this.verticalInput = Mathf.Lerp(this.verticalInput, -1f, this.globalAcceleration * ((!this.characterController.isGrounded) ? this.airControl : 1f) * Time.deltaTime);
		}
		else
		{
			this.verticalInput = Mathf.Lerp(this.verticalInput, 0f, this.globalDeceleration * ((!this.characterController.isGrounded) ? this.airControl : 1f) * Time.deltaTime);
		}
		if (!this.slopeSlideScript.isCrouchSlopeSliding || !this.slopeScript.uphill)
		{
			if (!this.characterController.isGrounded && this.funcSprint && this.move.ReadValue<Vector2>().magnitude != 0f && !this.isLeaning)
			{
				this.speedFactor = Mathf.Round(Mathf.Lerp(this.speedFactor, this.sprintAirSpeed, this.sprintAirAcceleration * Time.deltaTime) * 100f) * 0.01f;
			}
			else if (!this.characterController.isGrounded && this.move.ReadValue<Vector2>().magnitude != 0f && !this.isLeaning)
			{
				this.speedFactor = Mathf.Round(Mathf.Lerp(this.speedFactor, this.airSpeed, this.airAcceleration * Time.deltaTime) * 100f) * 0.01f;
			}
			else if (this.isCrouching && this.move.ReadValue<Vector2>().magnitude != 0f && this.characterController.isGrounded && !this.isLeaning)
			{
				this.speedFactor = Mathf.Round(Mathf.Lerp(this.speedFactor, this.crouchSpeed, this.crouchAcceleration * Time.deltaTime) * 100f) * 0.01f;
			}
			else if (this.isSprinting && this.move.ReadValue<Vector2>().magnitude != 0f && !this.isLeaning)
			{
				this.speedFactor = Mathf.Round(Mathf.Lerp(this.speedFactor, this.sprintSpeed, this.sprintAcceleration * Time.deltaTime) * 100f) * 0.01f;
			}
			else if (this.move.ReadValue<Vector2>().magnitude != 0f && !this.isLeaning)
			{
				this.speedFactor = Mathf.Round(Mathf.Lerp(this.speedFactor, this.walkSpeed, this.walkAcceleration * Time.deltaTime) * 100f) * 0.01f;
			}
			else
			{
				this.speedFactor = Mathf.Round(Mathf.Lerp(this.speedFactor, 1f, this.globalDeceleration * Time.deltaTime) * 100f) * 0.01f;
			}
		}
		else
		{
			this.speedFactor = Mathf.Round(Mathf.Lerp(this.speedFactor, 1f, this.globalDeceleration * Time.deltaTime) * 100f) * 0.01f;
		}
		this.setSpeedTimer -= Time.deltaTime;
		if (this.setSpeedTimer > 0f)
		{
			this.speedFactor = this.tempSetSpeed;
		}
		this.currentInput = new Vector2(Mathf.Round(this.verticalInput * 100f) * 0.01f, Mathf.Round(this.horizontalInput * 100f) * 0.01f) * this.speedFactor;
		this.currentInputRaw = ((!this.characterController.isGrounded && this.isSprinting) ? this.sprintAirSpeed : ((!this.characterController.isGrounded) ? this.airSpeed : (this.isCrouching ? this.crouchSpeed : (this.isSprinting ? this.sprintSpeed : this.walkSpeed)))) * this.move.ReadValue<Vector2>();
		this.audio.pitch = Mathf.Lerp(0.5f, 1f, this.movementFactor);
	}

	// Token: 0x06000179 RID: 377 RVA: 0x0000B38A File Offset: 0x0000958A
	public void SetSpeed(float speed, float time)
	{
		this.tempSetSpeed = speed;
		this.setSpeedTimer = time;
	}

	// Token: 0x0600017A RID: 378 RVA: 0x0000B39C File Offset: 0x0000959C
	private void HandleMovementInput()
	{
		if (this.SyncAccessor_canMove)
		{
			this.currentInput = Vector2.ClampMagnitude(this.currentInput, (!this.characterController.isGrounded && this.isSprinting) ? this.sprintAirSpeed : ((!this.characterController.isGrounded) ? this.airSpeed : (this.isCrouching ? this.crouchSpeed : (this.isSprinting ? this.sprintSpeed : this.walkSpeed)))) * this.movementFactor;
		}
		else
		{
			this.currentInput = Vector2.zero;
		}
		float y = this.moveDirection.y;
		this.moveDirection = this.dirForward * this.currentInput.x + this.dirRight * this.currentInput.y;
		this.moveDirection.y = y;
	}

	// Token: 0x0600017B RID: 379 RVA: 0x0000B484 File Offset: 0x00009684
	private void HandleMouseLook()
	{
		this.rotationX -= this.mouseInput.y * 0.1f * (this.isScopeAiming ? this.lookSpeedAim : (this.isAiming ? this.lookSpeedAimNoScope : this.lookSpeedY)) * (float)(this.invertY ? -1 : 1) * (float)(this.pauseManager.gamepad ? 14 : 1);
		this.rotationX = Mathf.Clamp(this.rotationX, -this.upperLookLimit, this.lowerLookLimit);
		this.playerCameraHolder.transform.localRotation = Quaternion.Euler(this.rotationX, 0f, this.rotationZ);
		base.transform.rotation *= Quaternion.Euler(0f, this.mouseInput.x * 0.1f * (float)(this.invertX ? -1 : 1) * (this.isScopeAiming ? this.lookSpeedAim : (this.isAiming ? this.lookSpeedAimNoScope : this.lookSpeedX)) * (float)(this.pauseManager.gamepad ? 14 : 1), 0f);
	}

	// Token: 0x0600017C RID: 380 RVA: 0x0000B5BC File Offset: 0x000097BC
	private void HandleCameraLean()
	{
		if (this.isLeaningRight && !this.isSliding && this.isGrounded)
		{
			this.CameraLean(Quaternion.Euler(0f, 0f, -this.leanLimit));
			return;
		}
		if (this.isLeaningLeft && !this.isSliding && this.isGrounded)
		{
			this.CameraLean(Quaternion.Euler(0f, 0f, this.leanLimit));
			return;
		}
		this.CameraLean(Quaternion.Euler(0f, 0f, 0f));
	}

	// Token: 0x0600017D RID: 381 RVA: 0x0000B64C File Offset: 0x0000984C
	private void CameraLean(Quaternion rot)
	{
		RaycastHit raycastHit;
		bool flag = Physics.Raycast(base.transform.position + Vector3.up * 2f, -base.transform.right, out raycastHit, 1.8f, this.landLayer);
		RaycastHit raycastHit2;
		bool flag2 = Physics.Raycast(base.transform.position + Vector3.up * 2f, base.transform.right, out raycastHit2, 1.8f, this.landLayer);
		if (this.isLeaningRight)
		{
			if (flag2)
			{
				this.leanCamera.transform.localRotation = Quaternion.Slerp(this.leanCamera.transform.localRotation, Quaternion.Slerp(Quaternion.Euler(0f, 0f, 0f), rot, Vector3.Distance(base.transform.position + Vector3.up * 2f, raycastHit2.point) / 1.8f), ((Vector3.Distance(this.playerCamera.transform.position, raycastHit2.point) < 0.8f) ? 200f : this.leanSpeed) * Time.deltaTime);
				return;
			}
			this.leanCamera.transform.localRotation = Quaternion.Slerp(this.leanCamera.transform.localRotation, rot, this.leanSpeed * Time.deltaTime);
			return;
		}
		else
		{
			if (!this.isLeaningLeft)
			{
				this.leanCamera.transform.localRotation = Quaternion.Slerp(this.leanCamera.transform.localRotation, Quaternion.Euler(0f, 0f, 0f), this.leanSpeed * Time.deltaTime);
				return;
			}
			if (flag)
			{
				this.leanCamera.transform.localRotation = Quaternion.Slerp(this.leanCamera.transform.localRotation, Quaternion.Slerp(Quaternion.Euler(0f, 0f, 0f), rot, Vector3.Distance(base.transform.position + Vector3.up * 2f, raycastHit.point) / 1.8f), ((Vector3.Distance(this.playerCamera.transform.position, raycastHit.point) < 0.8f) ? 200f : this.leanSpeed) * Time.deltaTime);
				return;
			}
			this.leanCamera.transform.localRotation = Quaternion.Slerp(this.leanCamera.transform.localRotation, rot, this.leanSpeed * Time.deltaTime);
			return;
		}
	}

	// Token: 0x0600017E RID: 382 RVA: 0x0000B900 File Offset: 0x00009B00
	public void Jump(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
	{
		if (!this.canJump || !this.SyncAccessor_canMove || this.slopeSlideScript.onSuperIce)
		{
			return;
		}
		if (this.CanWallJump)
		{
			this.wallJumpsCount++;
			this.SlideFadeOut();
			this.WallJumpClip(this.currentwalltag);
			this.PlaySoundServer(22);
			this.BForce(this.wallPointNormal, ((this.move.ReadValue<Vector2>() != Vector2.zero) ? this.jumpSlopeForce : 7f) * 0.7f, false, true, this.jumpSlopeDecel, true);
			this.moveDirection.y = this.jumpForce * 0.8f * this.wallJumpFactor;
			this.playerCamera.transform.DOPunchRotation(-this.fallShakeForce * 1.5f, this.fallShakeDuration, this.fallShakeVibrato, this.fallShakeElasticity);
			this.CanWallJump = false;
		}
		if (!(this.pauseManager != null) || this.pauseManager.pause || (this.pauseManager.chatting && this.pauseManager.steamPlaying))
		{
			return;
		}
		if (this.characterController.isGrounded)
		{
			this.jumpSlope = true;
			this.moveDirection.y = 0f;
		}
		if (this.slopeSlideScript.isCrouchSlopeSliding)
		{
			this.slopeSlideScript.slopeSlideMove = new Vector3(this.slopeSlideScript.slopeSlideMove.x, 0f, this.slopeSlideScript.slopeSlideMove.z);
		}
		this.jumpSlope = true;
		RaycastHit raycastHit;
		if (Physics.Raycast(base.transform.position, Vector3.down, out raycastHit, 1.3f) && this.moveDirection.y < 0f && !this.characterController.isGrounded)
		{
			this.prejump = true;
		}
		if (this.characterController.isGrounded && !this.prejump)
		{
			this.allJumped = true;
			this.slopeSlideJumped = true;
			this.coyoteTimer = 0f;
			this.moveDirection.y = this.jumpForce * this.jumpFactor;
			this.slideCancelTimer = 2f;
			this.networkAnimator.SetTrigger("Jump");
			VerletSpring[] array = this.physCables;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].AddForce(0, -base.transform.forward * 5f);
			}
			if (this.IsSliding)
			{
				this.BForce(this.hitPointNormal, (this.move.ReadValue<Vector2>() != Vector2.zero) ? this.jumpSlopeForce : 7f, false, true, this.jumpSlopeDecel, true);
				this.playerCamera.transform.DOPunchRotation(-this.fallShakeForce, this.fallShakeDuration, this.fallShakeVibrato, this.fallShakeElasticity);
			}
			this.PlaySoundServer(10);
			return;
		}
		if (this.coyoteTimer > 0f && !this.characterController.isGrounded && this.moveDirection.y < 0f)
		{
			this.allJumped = true;
			this.slopeSlideJumped = true;
			this.prejump = false;
			this.coyoteTimer = 0f;
			this.moveDirection.y = this.jumpForce * this.jumpFactor;
			this.slideCancelTimer = 2f;
			this.networkAnimator.SetTrigger("Jump");
			if (this.IsSliding)
			{
				this.BForce(this.hitPointNormal, (this.move.ReadValue<Vector2>() != Vector2.zero) ? this.jumpSlopeForce : 7f, false, true, this.jumpSlopeDecel, true);
				this.playerCamera.transform.DOPunchRotation(-this.fallShakeForce, this.fallShakeDuration, this.fallShakeVibrato, this.fallShakeElasticity);
			}
			this.PlaySoundServer(10);
			return;
		}
		if (this.aftervaultjumpTimer > 0f)
		{
			this.allJumped = true;
			this.jumped = true;
			this.slopeSlideJumped = true;
			this.vaultActivate = true;
			this.prejump = false;
			this.aftervaultjumpTimer = 0f;
			this.moveDirection.y = 0f;
			this.moveDirection.y = this.jumpForce * this.jumpFactor;
			this.slideCancelTimer = 2f;
			this.networkAnimator.SetTrigger("Jump");
			if (this.IsSliding)
			{
				this.BForce(this.hitPointNormal, (this.move.ReadValue<Vector2>() != Vector2.zero) ? this.jumpSlopeForce : 7f, false, true, this.jumpSlopeDecel, true);
				this.playerCamera.transform.DOPunchRotation(-this.fallShakeForce, this.fallShakeDuration, this.fallShakeVibrato, this.fallShakeElasticity);
			}
			this.PlaySoundServer(10);
		}
	}

	// Token: 0x0600017F RID: 383 RVA: 0x0000BDFC File Offset: 0x00009FFC
	public void SetZoom(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
	{
		if ((!(this.pauseManager != null) || (!this.pauseManager.pause && (!this.pauseManager.steamPlaying || !this.pauseManager.chatting))) && !this.aimToggle)
		{
			this.isZooming = ctx.started;
		}
	}

	// Token: 0x06000180 RID: 384 RVA: 0x0000BE60 File Offset: 0x0000A060
	public void SetZoomToggle(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
	{
		if ((!(this.pauseManager != null) || (!this.pauseManager.pause && (!this.pauseManager.steamPlaying || !this.pauseManager.chatting))) && this.aimToggle)
		{
			this.isZooming = !this.isZooming;
		}
	}

	// Token: 0x06000181 RID: 385 RVA: 0x0000BEC5 File Offset: 0x0000A0C5
	public void SetCrouch(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
	{
		if (this.crouchToggle)
		{
			return;
		}
		this.isCrouching = ctx.started;
		this.crouchPress = ctx.started;
	}

	// Token: 0x06000182 RID: 386 RVA: 0x0000BEEC File Offset: 0x0000A0EC
	private void HandleCrouch()
	{
		if (Physics.Raycast(base.transform.position, Vector3.up, 2f, this.landLayer))
		{
			this.crouchExit = true;
			this.isCrouching = true;
		}
		else if (this.crouchExit && !this.crouchPress)
		{
			this.isCrouching = false;
			this.crouchExit = false;
		}
		float num = (this.isSliding || this.slopeSlideScript.isCrouchSlopeSliding) ? this.slideHeight : (this.isCrouching ? this.crouchHeight : this.standHeight);
		if (this.characterController.height != num)
		{
			this.AdjustHeight(num);
		}
		this.HandleSlide();
	}

	// Token: 0x06000183 RID: 387 RVA: 0x0000BFA0 File Offset: 0x0000A1A0
	private void HandleHeadMovement()
	{
		if (this.camController)
		{
			this.leanCamera.transform.localPosition = this.characterController.center + new Vector3(0f, this.characterController.height / 2f - 2.5f, 0f);
		}
	}

	// Token: 0x06000184 RID: 388 RVA: 0x0000BFFC File Offset: 0x0000A1FC
	private void ApplyFinalMovements()
	{
		if (this.pauseManager.startRound || this.startOfRound)
		{
			this.highFallVfxComponent.startColor = new Color(255f, 255f, 255f, 0f);
		}
		if (this.pauseManager.startRound || this.startOfRound)
		{
			return;
		}
		if (this.playerSpeed < 15f)
		{
			this.activateFallAudio = true;
		}
		if (this.playerSpeed > 15f && this.activateFallAudio)
		{
			this.activateFallAudio = false;
			this.fallAudio.Play();
		}
		if (this.playerSpeed > 15f && this.fallDistance > 4f)
		{
			this.fallAudio.volume = Mathf.Lerp(this.fallAudio.volume, 1f, this.fallAudioLerpSpeed * Time.deltaTime);
		}
		else
		{
			this.fallAudio.volume = Mathf.Lerp(this.fallAudio.volume, 0f, this.fallAudioLerpOutSpeed * Time.deltaTime);
		}
		this.highFallVfxComponent.startColor = new Color(255f, 255f, 255f, (this.rotationX > 20f && this.fallAudio.volume > 0.05f) ? Mathf.Lerp(this.highFallVfxComponent.startColor.a, 255f, 50f * Time.deltaTime) : ((this.rotationX < 20f && this.fallAudio.volume > 0.05f) ? Mathf.Lerp(this.highFallVfxComponent.startColor.a, 0f, 50f * Time.deltaTime) : Mathf.Lerp(this.highFallVfxComponent.startColor.a, 0f, 50f * Time.deltaTime)));
		this.lensDistortion.intensity.value = ((this.rotationX > 20f && this.fallAudio.volume > 0.05f) ? Mathf.Lerp(this.lensDistortion.intensity.value, this.lensDistortionWhenFalling, this.lensDistortionLerpSpeed * Time.deltaTime) : ((this.rotationX < 20f && this.fallAudio.volume > 0.05f) ? Mathf.Lerp(this.lensDistortion.intensity.value, 0f, this.lensDistortionLerpOutSpeed * Time.deltaTime) : Mathf.Lerp(this.lensDistortion.intensity.value, 0f, this.lensDistortionLerpOutSpeed * Time.deltaTime)));
		if (this.fallAudio.volume < 0.03f && this.playerSpeed < 15f)
		{
			this.fallAudio.Stop();
		}
		if (this.prejump && this.characterController.isGrounded && this.moveDirection.y < 0f)
		{
			this.allJumped = true;
			this.slopeSlideJumped = true;
			this.moveDirection.y = this.jumpForce * this.jumpFactor;
			this.networkAnimator.SetTrigger("Jump");
			if (this.IsSliding)
			{
				this.BForce(this.hitPointNormal, (this.move.ReadValue<Vector2>() != Vector2.zero) ? this.jumpSlopeForce : 7f, false, true, this.jumpSlopeDecel, true);
				this.playerCamera.transform.DOPunchRotation(-this.fallShakeForce, this.fallShakeDuration, this.fallShakeVibrato, this.fallShakeElasticity);
			}
			this.PlaySoundServer(10);
			this.slideCancelTimer = 2f;
			this.prejump = false;
			this.prejumpLand = true;
		}
		if (this.slideEnd && this.characterController.isGrounded)
		{
			this.slideEnd = false;
			this.deceleration = 2.5f;
		}
		if (this.moveDirection.y < -3f && !this.characterController.isGrounded)
		{
			this.landBool = true;
		}
		if (this.landBool && this.characterController.isGrounded && !this.IsSliding)
		{
			this.landBool = false;
			if (!this.prejumpLand)
			{
				this.PlaySoundServer(11);
				if (!this.isCrouching && this.landBobPivot.localPosition.y > -0.4f)
				{
					this.landBobPivot.DOLocalMove(this.landBobPivot.localPosition - Vector3.up * this.landBobAmount, this.landBobDuration, false).SetEase(this.landBobEase);
				}
			}
			VerletSpring[] array = this.physCables;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].AddForce(0, Vector3.up * 4.5f);
			}
			Vector3 eulerAngles = this.playerCamera.transform.eulerAngles;
			if (this.fallDistance > this.fallShakeHeight && !this.vault)
			{
				if (this.fallDistance > this.highFallShakeHeight)
				{
					this.playerCamera.transform.DOLocalRotate(this.playerCamera.transform.localEulerAngles - this.highFallShakeForce, this.highFallShakeDuration, RotateMode.Fast);
					this.cameraScript.rotateBack = true;
					this.cameraScript.baseSpeed = this.highFallShakeRecoverSpeed;
					this.PlaySoundServer(21);
					base.StartCoroutine(this.HighCameraShake());
				}
				else
				{
					this.playerCamera.transform.DOPunchRotation(-this.fallShakeForce, this.fallShakeDuration, this.fallShakeVibrato, this.fallShakeElasticity);
				}
			}
			this.footstepTimer = this.GetCurrentOffset;
			this.prejumpLand = false;
			this.fallDistance = 0f;
		}
		if (this.landBobPivot.localPosition.y < -0.02f)
		{
			this.landBobPivot.localPosition = Vector3.Lerp(this.landBobPivot.localPosition, Vector3.zero, this.landRecoverSpeed * Time.deltaTime * (float)(this.isCrouching ? 7 : ((!this.isGrounded) ? 5 : 1)));
		}
		if (this.characterController.isGrounded)
		{
			this.landTimer = 0.3f;
		}
		if (this.groundSphereCast && Vector3.Angle(Vector3.up, this.groundNormal) > 65f && !this.jumpSlope && this.isGrounded)
		{
			this.bforcefinal = Vector3.zero;
			this.forceAdded = Vector3.zero;
		}
		if (this.OnSlopeIce() && this.slopeSlideScript.onIce && !this.jumpSlope)
		{
			this.moveDirection.y = this.moveDirection.y - (this.isCrouching ? (this.crouchGravity * this.slopeForce * 2f) : ((this.moveDirection.y > 0f) ? this.jumpGravity : (this.gravity * this.slopeForce))) * this.gravityMultiplier * Time.deltaTime;
		}
		else if (this.OnSlopeAir() && this.currentInput.magnitude != 0f && !this.jumpSlope)
		{
			this.moveDirection.y = this.moveDirection.y - (this.isCrouching ? (this.crouchGravity * this.slopeForce * 2f) : ((this.moveDirection.y > 0f) ? this.jumpGravity : (this.gravity * this.slopeForce))) * this.gravityMultiplier * Time.deltaTime;
		}
		else if (!this.characterController.isGrounded && this.moveDirection.y > -40f)
		{
			this.moveDirection.y = this.moveDirection.y - (this.isCrouching ? this.crouchGravity : ((this.moveDirection.y > 0f) ? this.jumpGravity : this.gravity)) * this.gravityMultiplier * Time.deltaTime;
		}
		if (!this.pauseManager.startRound)
		{
			this.characterController.Move((this.moveDirection + this.forceAdded + this.bforcefinal + this.moveAdded + this.slopeSlideScript.slopeSlideMove + this.slopeSlideScript.steepSlopeSlideMove + this.objectCollisionMoveDirection + this.customForceFinal) * Time.deltaTime);
		}
		this.jumpSlope = false;
	}

	// Token: 0x06000185 RID: 389 RVA: 0x0000C86F File Offset: 0x0000AA6F
	private IEnumerator HighCameraShake()
	{
		yield return new WaitForSeconds(this.highFallShakeRecoverTime);
		this.cameraScript.rotateBack = true;
		yield break;
	}

	// Token: 0x06000186 RID: 390 RVA: 0x0000C880 File Offset: 0x0000AA80
	private void HandleCameraController()
	{
		float num = this.isAiming ? this.zoomFOV : (((this.isSliding && this.isSprinting) || this.slopeSlideScript.isCrouchSlopeSliding) ? this.runSlideFOV : (this.isSliding ? this.slideFOV : ((this.isWalking && this.funcSprint) ? this.runFOV : this.defaultFOV)));
		num = Mathf.Round(num * 100f) * 0.01f;
		if (this.playerCamera.fieldOfView != num)
		{
			this.ChangeFOV(num, this.sprintSlide ? this.runSlideEase : (this.walkSlide ? this.slideEase : (this.isSprinting ? this.runEase : this.zoomEase)), this.sprintSlide ? this.runSlideEaseSpeed : (this.walkSlide ? this.slideEaseSpeed : (this.isSprinting ? this.runEaseSpeed : this.zoomSpeed)));
		}
		float temptiltAmount = ((this.isSliding || this.slopeSlideScript.isCrouchSlopeSliding) ? (-this.slideTiltAmount) : ((this.isSprinting && this.move.ReadValue<Vector2>().x > 0f) ? (-this.tiltAmount) : ((this.isSprinting && this.move.ReadValue<Vector2>().x < 0f) ? this.tiltAmount : 0f))) + this.wallSlideLean;
		if (this.camController)
		{
			this.SideTilt(temptiltAmount);
		}
	}

	// Token: 0x06000187 RID: 391 RVA: 0x0000CA10 File Offset: 0x0000AC10
	private void AdjustHeight(float height)
	{
		float y = height / 2f;
		this.characterController.height = Mathf.Lerp(this.characterController.height, height, this.crouchingSpeed * Time.deltaTime);
		this.characterController.center = Vector3.Lerp(this.characterController.center, new Vector3(0f, y, 0f), this.crouchingSpeed * Time.deltaTime);
	}

	// Token: 0x06000188 RID: 392 RVA: 0x0000CA84 File Offset: 0x0000AC84
	private void ChangeFOV(float fov, Ease easeType, float speed)
	{
		this.playerCamera.DOFieldOfView(fov, speed).SetEase(easeType);
	}

	// Token: 0x06000189 RID: 393 RVA: 0x0000CA9C File Offset: 0x0000AC9C
	private void SideTilt(float temptiltAmount)
	{
		float b = Mathf.Clamp(-this.mouseInput.x * 0.1f * this.rotationAmount, -this.maxRotationAmount, this.maxRotationAmount);
		this.rotationZ = Mathf.Lerp(this.rotationZ, temptiltAmount, this.tiltSpeed * Time.deltaTime) + Mathf.Lerp(base.transform.localRotation.z, b, Time.deltaTime * this.smoothRotation * 2.3f);
	}

	// Token: 0x0600018A RID: 394 RVA: 0x0000CB1C File Offset: 0x0000AD1C
	public void Slide(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
	{
		if (this.crouchToggle)
		{
			this.isCrouching = !this.isCrouching;
			if (!this.isCrouching)
			{
				this.EndSlide();
			}
		}
		if (this.move.ReadValue<Vector2>().y < 0f)
		{
			return;
		}
		this.deceleration = 1f;
		if (this.move.ReadValue<Vector2>() != Vector2.zero && this.slideResetTimer < 0f)
		{
			if (this.funcSprint)
			{
				this.slideTimer = 0.8f;
			}
			this.slideResetTimer = this.slideResetTime;
		}
	}

	// Token: 0x0600018B RID: 395 RVA: 0x0000CBB4 File Offset: 0x0000ADB4
	public void SlideEnd(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
	{
		if (this.crouchToggle)
		{
			return;
		}
		this.isSliding = false;
		if (this.forceFactor > 1f)
		{
			this.slideEnd = true;
		}
		this.isCrouching = false;
		this.crouchPress = false;
		this.slideTimer = 0f;
		this.sprintSlide = false;
		this.walkSlide = false;
		if (this.characterController.isGrounded)
		{
			this.slideCancelTimer = 2f;
		}
		if (base.IsOwner && !this.slopeSlideScript.isCrouchSlopeSliding)
		{
			this.legRight.SetActive(false);
			this.legLeft.SetActive(false);
			this.torso.SetActive(false);
		}
	}

	// Token: 0x0600018C RID: 396 RVA: 0x0000CC60 File Offset: 0x0000AE60
	private void EndSlide()
	{
		this.isSliding = false;
		if (this.forceFactor > 1f)
		{
			this.slideEnd = true;
		}
		this.isCrouching = false;
		this.crouchPress = false;
		this.slideTimer = 0f;
		this.sprintSlide = false;
		this.walkSlide = false;
		if (this.characterController.isGrounded)
		{
			this.slideCancelTimer = 2f;
		}
		if (base.IsOwner && !this.slopeSlideScript.isCrouchSlopeSliding)
		{
			this.legRight.SetActive(false);
			this.legLeft.SetActive(false);
			this.torso.SetActive(false);
		}
	}

	// Token: 0x0600018D RID: 397 RVA: 0x0000CD00 File Offset: 0x0000AF00
	[ServerRpc(RunLocally = true)]
	private void ChangeSlideClipServer(int index)
	{
		this.RpcWriter___Server_ChangeSlideClipServer_3316948804(index);
		this.RpcLogic___ChangeSlideClipServer_3316948804(index);
	}

	// Token: 0x0600018E RID: 398 RVA: 0x0000CD16 File Offset: 0x0000AF16
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void ChangeSlideClipObservers(int index)
	{
		this.RpcWriter___Observers_ChangeSlideClipObservers_3316948804(index);
		this.RpcLogic___ChangeSlideClipObservers_3316948804(index);
	}

	// Token: 0x0600018F RID: 399 RVA: 0x0000CD2C File Offset: 0x0000AF2C
	private void HandleSlide()
	{
		if (!this.CanWallJump)
		{
			this.SlideFadeOut();
		}
		if (this.slopeSlideScript.isCrouchSlopeSliding)
		{
			this.legRight.SetActive(true);
			this.legLeft.SetActive(true);
		}
		if (this.slopeSlideScript.slopeSlideTrigger && this.slopeSlideScript.isCrouchSlopeSliding)
		{
			this.slopeSlideScript.slopeSlideTrigger = false;
			base.StartCoroutine(this.ActiveTorso());
		}
		if (!this.isCrouching && this.move.ReadValue<Vector2>() == Vector2.zero)
		{
			return;
		}
		if (this.slideTimer > 0f && this.slideDownRay && this.moveDirection.y < 0f && this.isCrouching && this.isSlideSprinting)
		{
			this.ChangeSlideClipServer(0);
			this.isSliding = true;
			this.slideTimer = 0f;
			this.slideCancelTimer = -1f;
			this.slideAudio.volume = 1f * this.audio.volume;
			if (!this.slopeSlideScript.sprintSlideTrigger)
			{
				this.SlideAudioPlay();
			}
			base.StartCoroutine(this.ActiveTorso());
			if (this.isSprinting)
			{
				this.sprintSlide = true;
				this.walkSlide = false;
			}
			else
			{
				this.sprintSlide = false;
				this.walkSlide = true;
			}
			this.AddHorizontalForce((this.isSprinting ? this.sprintSlideImpulsion : this.walkSlideImpulsion) * base.transform.forward, this.isSprinting ? this.sprintSlideDuration : this.walkSlideDuration);
		}
		if (this.forceFactor < 0.1f && this.isSliding && this.pauseManager.gamepad)
		{
			this.EndSlide();
		}
		if (this.forceFactor == 0f || !this.slideDownRay)
		{
			this.isSliding = false;
			this.sprintSlide = false;
			this.walkSlide = false;
			this.slideCancelTimer = 2f;
			if (base.IsOwner && !this.slopeSlideScript.isCrouchSlopeSliding)
			{
				this.legRight.SetActive(false);
				this.legLeft.SetActive(false);
				this.torso.SetActive(false);
			}
		}
		this.slideTime -= Time.deltaTime;
		if (this.isSliding && this.slideTime < 0f)
		{
			this.slideTime = 0.2f;
			this.SpawnVFX(base.transform.position + base.transform.forward + base.transform.right, Quaternion.identity);
			this.SpawnVFX(base.transform.position + base.transform.forward - base.transform.right, Quaternion.identity);
		}
	}

	// Token: 0x06000190 RID: 400 RVA: 0x0000D004 File Offset: 0x0000B204
	private void HandleFootsteps()
	{
		if (!this.characterController.isGrounded || this.isSliding)
		{
			return;
		}
		if (this.currentInputRaw == Vector2.zero || this.playerSpeed < 1f)
		{
			return;
		}
		if (this.isLeaning || this.isCrouching)
		{
			return;
		}
		this.footstepTimer -= Time.deltaTime * this.movementFactor;
		if (this.footstepTimer <= 0f)
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(base.transform.position, Vector3.down, out raycastHit, 3f))
			{
				string tag = raycastHit.collider.tag;
				uint num = <PrivateImplementationDetails>.ComputeStringHash(tag);
				if (num <= 1825421690U)
				{
					if (num <= 1378315797U)
					{
						if (num <= 464173256U)
						{
							if (num != 456440475U)
							{
								if (num == 464173256U)
								{
									if (tag == "Footsteps/Concrete/Dalles")
									{
										this.PlaySoundServer(2);
										goto IL_3B0;
									}
								}
							}
							else if (tag == "Footsteps/Sand")
							{
								this.PlaySoundServer(6);
								goto IL_3B0;
							}
						}
						else if (num != 977466297U)
						{
							if (num == 1378315797U)
							{
								if (tag == "Footsteps/Moquette")
								{
									this.PlaySoundServer(15);
									goto IL_3B0;
								}
							}
						}
						else if (tag == "Footsteps/Concrete/Solide")
						{
							this.PlaySoundServer(3);
							goto IL_3B0;
						}
					}
					else if (num <= 1610969363U)
					{
						if (num != 1429664136U)
						{
							if (num == 1610969363U)
							{
								if (tag == "Footsteps/Concrete/PleinAir")
								{
									this.PlaySoundServer(20);
									goto IL_3B0;
								}
							}
						}
						else if (tag == "Footsteps/Water")
						{
							this.PlaySoundServer(9);
							goto IL_3B0;
						}
					}
					else if (num != 1624496828U)
					{
						if (num == 1825421690U)
						{
							if (tag == "Footsteps/Wood/Creux")
							{
								this.PlaySoundServer(4);
								goto IL_3B0;
							}
						}
					}
					else if (tag == "Footsteps/Concrete/Default")
					{
						this.PlaySoundServer(1);
						goto IL_3B0;
					}
				}
				else if (num <= 2833365437U)
				{
					if (num <= 2251139421U)
					{
						if (num != 2180110808U)
						{
							if (num == 2251139421U)
							{
								if (tag == "Footsteps/Metal/Pipe")
								{
									this.PlaySoundServer(13);
									goto IL_3B0;
								}
							}
						}
						else if (tag == "Footsteps/Dirt")
						{
							this.PlaySoundServer(5);
							goto IL_3B0;
						}
					}
					else if (num != 2400559108U)
					{
						if (num == 2833365437U)
						{
							if (tag == "Footsteps/Metal/Pipe2")
							{
								this.PlaySoundServer(12);
								goto IL_3B0;
							}
						}
					}
					else if (tag == "Footsteps/Matelas")
					{
						this.PlaySoundServer(14);
						goto IL_3B0;
					}
				}
				else if (num <= 3455850406U)
				{
					if (num != 3075599786U)
					{
						if (num == 3455850406U)
						{
							if (tag == "Footsteps/Graviers")
							{
								this.PlaySoundServer(8);
								goto IL_3B0;
							}
						}
					}
					else if (tag == "Footsteps/Wood/Sec")
					{
						this.PlaySoundServer(16);
						goto IL_3B0;
					}
				}
				else if (num != 3492154005U)
				{
					if (num == 3807801418U)
					{
						if (tag == "Footsteps/Metal/Grille")
						{
							this.PlaySoundServer(19);
							goto IL_3B0;
						}
					}
				}
				else if (tag == "Footsteps/Grass")
				{
					this.PlaySoundServer(7);
					goto IL_3B0;
				}
				this.PlaySoundServer(1);
			}
			IL_3B0:
			this.footstepTimer = this.GetCurrentOffset;
		}
	}

	// Token: 0x06000191 RID: 401 RVA: 0x0000D3D0 File Offset: 0x0000B5D0
	private void HandlePhysicsCasting()
	{
		this.shortfrontRay = Physics.Raycast(base.transform.position - Vector3.up * this.characterController.skinWidth, base.transform.forward, 0.6f);
		this.rightHeadCast = Physics.Raycast(base.transform.position, base.transform.right, 2f, this.landLayer);
		this.leftHeadCast = Physics.Raycast(base.transform.position, -base.transform.right, 2f, this.landLayer);
		if (!this.CanWallJump)
		{
			this.wallSlideLean = 0f;
		}
		RaycastHit raycastHit;
		bool flag = Physics.Raycast(base.transform.position, -Vector3.up, out raycastHit, 8f, this.landLayer);
		this.groundNormal = raycastHit.normal;
		if (flag)
		{
			this.groundTag = raycastHit.transform.gameObject.name;
		}
		RaycastHit raycastHit2;
		if (Physics.Raycast(base.transform.position, base.transform.forward, out raycastHit2, 1.5f))
		{
			if (Vector3.Angle(raycastHit2.normal, Vector3.up) > 88f)
			{
				this.vaulRayDown = true;
			}
			else
			{
				this.vaulRayDown = false;
			}
		}
		else
		{
			this.vaulRayDown = false;
		}
		this.groundSphereCast = Physics.CheckSphere(base.transform.position, 0.28f, this.landLayer);
		RaycastHit raycastHit3;
		if (Physics.Raycast(base.transform.position, base.transform.forward, out raycastHit3, 1.5f))
		{
			if (Vector3.Angle(raycastHit3.normal, Vector3.up) > 65f && this.IsSliding)
			{
				this.steepSlideForward = true;
			}
			else
			{
				this.steepSlideForward = false;
			}
		}
		else
		{
			this.steepSlideForward = false;
		}
		RaycastHit raycastHit4;
		if (Physics.Raycast(base.transform.position, -base.transform.forward, out raycastHit4, 1.5f))
		{
			if (Vector3.Angle(raycastHit4.normal, Vector3.up) > 65f && this.IsSliding)
			{
				this.steepSlideBackward = true;
			}
			else
			{
				this.steepSlideBackward = false;
			}
		}
		else
		{
			this.steepSlideBackward = false;
		}
		this.ladderColliders = Physics.OverlapSphere(base.transform.position + new Vector3(0f, this.ladderDetectionLength, 0f), this.ladderDetectionLength, this.ladderLayer);
		this.ladderRay = (this.ladderColliders.Length != 0);
		RaycastHit raycastHit5;
		if (Physics.Raycast(base.transform.position + Vector3.up, base.transform.forward, out raycastHit5, 1.5f))
		{
			if (Vector3.Angle(raycastHit5.normal, Vector3.up) > 88f)
			{
				this.vaulRayUp = true;
			}
			else
			{
				this.vaulRayUp = false;
			}
		}
		else
		{
			this.vaulRayUp = false;
		}
		this.vaultRayUpShort = Physics.Raycast(base.transform.position + Vector3.up / 2f, base.transform.forward, 1.3f);
		this.downRay = Physics.Raycast(base.transform.position, -base.transform.up, 0.3f);
		this.animDownRay = Physics.Raycast(base.transform.position, -base.transform.up, 0.6f);
		this.slideDownRay = Physics.Raycast(base.transform.position, -base.transform.up, 0.8f);
		this.upSphere = Physics.Raycast(base.transform.position + new Vector3(0f, this.characterController.height, 0f), base.transform.up, 0.25f, this.landLayer);
	}

	// Token: 0x06000192 RID: 402 RVA: 0x0000D7E0 File Offset: 0x0000B9E0
	private void HandleLadders()
	{
		this.HandleLadderSounds();
		if (this.ladderRay && !this.isCrouching)
		{
			if (this.move.ReadValue<Vector2>().magnitude > 0f || this.moveUp.ReadValue<float>() > 0.1f)
			{
				this.onLadder = true;
				this.moveDirection.y = this.ladderSpeed;
			}
			else
			{
				this.onLadder = false;
			}
		}
		else
		{
			this.onLadder = false;
		}
		if (this.isCrouching)
		{
			this.onLadder = false;
		}
		if (this.onLadder && Physics.Raycast(base.transform.position, base.transform.forward, 1f, this.ladderLayer) && this.move.ReadValue<Vector2>().y < 0f)
		{
			this.BForce(-base.transform.forward, 7f, false, true, 3f, true);
		}
		if (this.onLadder && Physics.Raycast(base.transform.position, -base.transform.forward, 1f, this.ladderLayer) && this.move.ReadValue<Vector2>().y < 0f)
		{
			this.BForce(base.transform.forward, 7f, false, true, 3f, true);
		}
	}

	// Token: 0x06000193 RID: 403 RVA: 0x0000D948 File Offset: 0x0000BB48
	private void HandleLadderSounds()
	{
		if (!this.onLadder)
		{
			return;
		}
		if (this.ladderColliders.Length == 0)
		{
			return;
		}
		this.ladderStepTimer -= Time.deltaTime;
		if (this.ladderStepTimer <= 0f)
		{
			string tag = this.ladderColliders[0].tag;
			if (!(tag == "Ladder/Metal"))
			{
				if (!(tag == "Ladder/Chain"))
				{
					this.PlaySoundServer(17);
				}
				else
				{
					this.PlaySoundServer(18);
				}
			}
			else
			{
				this.PlaySoundServer(17);
			}
			this.ladderStepTimer = this.ladderStep;
		}
	}

	// Token: 0x06000194 RID: 404 RVA: 0x0000D9DC File Offset: 0x0000BBDC
	public void AddForce(Vector3 tempforce, float tempforceFactor)
	{
		this.deceleration = 1f;
		this.moveDirection = new Vector3(0f, 0f, 0f);
		this.forceFactor = tempforceFactor;
		this.force = tempforce;
		this.moveDirection.y = this.force.y * this.forceFactor;
		this.tempforceSpeed = this.forceSpeed;
		this.initforceFactor = tempforceFactor;
	}

	// Token: 0x06000195 RID: 405 RVA: 0x0000DA4C File Offset: 0x0000BC4C
	public void AddAccumulatedForce(Vector3 tempforce, float tempforceFactor)
	{
		this.deceleration = 1f;
		this.forceFactor = tempforceFactor;
		this.force = tempforce;
		this.moveDirection.y = this.force.y * this.forceFactor;
		this.tempforceSpeed = this.forceSpeed;
		this.initforceFactor = tempforceFactor;
	}

	// Token: 0x06000196 RID: 406 RVA: 0x0000DAA4 File Offset: 0x0000BCA4
	public void AddHorizontalForce(Vector3 tempforce, float tempforceFactor)
	{
		this.deceleration = 1f;
		this.moveDirection = new Vector3(0f, this.moveDirection.y, 0f);
		this.forceFactor = tempforceFactor;
		this.force = tempforce;
		this.tempforceSpeed = this.forceSpeed;
		this.initforceFactor = tempforceFactor;
	}

	// Token: 0x06000197 RID: 407 RVA: 0x0000DB00 File Offset: 0x0000BD00
	public void AddVerticalForce(Vector3 tempforce, float tempforceFactor)
	{
		this.deceleration = 1f;
		this.moveDirection = new Vector3(this.moveDirection.x, -1f, this.moveDirection.z);
		this.forceFactor = tempforceFactor;
		this.force = tempforce;
		this.moveDirection.y = this.force.y * this.forceFactor;
		this.tempforceSpeed = this.forceSpeed;
		this.initforceFactor = tempforceFactor;
	}

	// Token: 0x06000198 RID: 408 RVA: 0x0000DB7C File Offset: 0x0000BD7C
	private void HandleAddingForce()
	{
		if (this.initforceFactor > 20f && this.tempforceSpeed < 10f)
		{
			this.tempforceSpeed = 10f;
		}
		else if (this.tempforceSpeed < 2f)
		{
			this.tempforceSpeed = 2f;
		}
		if (!this.characterController.isGrounded)
		{
			if (this.forceFactor < 0f)
			{
				this.forceFactor = 0f;
			}
			if (this.forceFactor > 0f)
			{
				this.tempforceSpeed -= Time.deltaTime * this.initforceFactor / 2f;
			}
		}
		else
		{
			this.tempforceSpeed = this.forceSpeed;
		}
		this.forceFactor -= Time.deltaTime * (this.tempforceSpeed * this.deceleration);
		if (this.forceFactor > 0f)
		{
			this.addingForce = true;
			this.forceAdded = this.force * this.forceFactor;
		}
		else
		{
			this.addingForce = false;
			this.forceAdded = new Vector3(0f, 0f, 0f);
			this.forceFactor = 0f;
			this.force = new Vector3(0f, 0f, 0f);
		}
		if (this.forceFactor <= 1f)
		{
			this.deceleration = 1f;
		}
	}

	// Token: 0x06000199 RID: 409 RVA: 0x0000DCD2 File Offset: 0x0000BED2
	public void CustomAddForce(Vector3 dir, float force)
	{
		this.customForceScript.AddForce(dir, force);
	}

	// Token: 0x0600019A RID: 410 RVA: 0x0000DCE4 File Offset: 0x0000BEE4
	public void BForce(Vector3 dir, float factor, bool vertical, bool stopOnGround, float decel, bool aircontrol)
	{
		this.bgroundStop = false;
		this.bstop = false;
		this.btimer = 0f;
		this.bdirection = dir;
		this.bfactor = factor;
		this.bdecel = decel;
		this.bgroundStop = stopOnGround;
		this.baircontrol = aircontrol;
		if (vertical)
		{
			this.moveDirection.y = dir.y * factor;
		}
	}

	// Token: 0x0600019B RID: 411 RVA: 0x0000DD48 File Offset: 0x0000BF48
	private void HandleBForce()
	{
		if (this.bfactor > 0f)
		{
			this.bforcefinal = new Vector3(this.bdirection.x, 0f, this.bdirection.z) * this.bfactor;
			this.bfactor -= Time.deltaTime * this.bdecel;
		}
		if (this.bfactor < 0f)
		{
			this.bforcefinal = Vector3.zero;
		}
		if (this.bfactor <= 0.3f)
		{
			this.baircontrol = true;
		}
		if (this.bstop)
		{
			this.bstop = false;
			this.bdirection = Vector3.zero;
			this.bfactor = 0f;
			this.bforcefinal = Vector3.zero;
		}
		if (this.bgroundStop && this.characterController.isGrounded && this.btimer > 0.5f)
		{
			this.baircontrol = true;
			this.bdirection = Vector3.zero;
			this.bfactor = 0f;
			this.bforcefinal = Vector3.zero;
			this.bgroundStop = false;
		}
		this.btimer += Time.deltaTime;
	}

	// Token: 0x0600019C RID: 412 RVA: 0x0000DE6C File Offset: 0x0000C06C
	private void HandleTimers()
	{
		this.aftervaultjumpTimer -= Time.deltaTime;
		this.slideTimer -= Time.deltaTime;
		this.slideResetTimer -= Time.deltaTime;
		this.slideCancelTimer -= Time.deltaTime;
		this.coyoteTimer -= Time.deltaTime;
		this.landTimer -= Time.deltaTime;
		this.dmgZoneTimer -= Time.deltaTime;
		this.settings.timeSpentInGame += Time.deltaTime;
	}

	// Token: 0x0600019D RID: 413 RVA: 0x0000DF10 File Offset: 0x0000C110
	private void CheckForVault()
	{
		this.aftervaultjumpTimer -= Time.deltaTime;
		if (this.isGrounded)
		{
			this.vaultActivate = true;
		}
		if (this.safeGrounded || this.isCrouching)
		{
			return;
		}
		RaycastHit raycastHit;
		bool flag = Physics.Raycast(base.transform.position, base.transform.forward, out raycastHit, 1.4f, this.landLayer) && !this.isGrounded;
		bool flag2 = Physics.Raycast(base.transform.position + Vector3.up * 1.2f, base.transform.forward, 1.5f, this.landLayer);
		bool flag3 = Physics.Raycast(base.transform.position + Vector3.up * 1.8f, base.transform.forward, 2f, this.landLayer);
		bool flag4 = Physics.Raycast(base.transform.position, -Vector3.up, 1f, this.landLayer);
		if (flag && !flag2 && !flag3 && Vector3.Angle(raycastHit.normal, Vector3.up) > this.vaultMinimumAngle && Vector3.Angle(raycastHit.normal, Vector3.up) < 130f && this.vaultActivate && this.move.ReadValue<Vector2>().y > 0f && (this.moveDirection.y <= 0f || !flag4))
		{
			this.jumped = false;
			this.slopeSlideJumped = false;
			this.vaultActivate = false;
			this.aftervaultjumpTimer = 0.5f;
			this.playerCamera.transform.DOPunchRotation(new Vector3(6f, 0f, 3f), 0.45f, 0, 3f);
			this.vault = true;
			this.moveDirection.y = 9f;
			this.BForce(base.transform.forward, 1.5f, false, true, 3f, true);
			this.VaultClip(raycastHit.transform.tag);
			base.StartCoroutine(this.DeactivateVault());
		}
	}

	// Token: 0x0600019E RID: 414 RVA: 0x0000E164 File Offset: 0x0000C364
	private IEnumerator DeactivateVault()
	{
		yield return new WaitForSeconds(0.15f);
		this.cameraScript.rotateBack = true;
		if (this.downRay && !this.jumped)
		{
			this.moveDirection.y = -5f;
		}
		else if (!this.jumped)
		{
			this.moveDirection.y = 0f;
		}
		base.StartCoroutine(this.RotateBackAfterVault());
		yield break;
	}

	// Token: 0x0600019F RID: 415 RVA: 0x0000E173 File Offset: 0x0000C373
	private IEnumerator RotateBackAfterVault()
	{
		yield return new WaitForSeconds(0.3f);
		this.cameraScript.rotateBack = true;
		this.vault = false;
		yield break;
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x000023BA File Offset: 0x000005BA
	private void OnGUI()
	{
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x0000E182 File Offset: 0x0000C382
	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x0000E190 File Offset: 0x0000C390
	private void SlideFadeOut()
	{
		if (this.slideCancelTimer > 0f)
		{
			this.slideAudio.volume = Mathf.Lerp(this.slideAudio.volume, 0f, 5f * Time.deltaTime);
		}
		if (this.slideAudio.volume < 0.03f)
		{
			this.SlideAudioStop();
		}
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x0000E1ED File Offset: 0x0000C3ED
	[ServerRpc]
	private void SlideAudioPlay()
	{
		this.RpcWriter___Server_SlideAudioPlay_2166136261();
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x0000E1F5 File Offset: 0x0000C3F5
	[ServerRpc]
	private void SlideAudioStop()
	{
		this.RpcWriter___Server_SlideAudioStop_2166136261();
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x0000E1FD File Offset: 0x0000C3FD
	[ServerRpc(RunLocally = true)]
	private void PlaySoundServer(int clip)
	{
		this.RpcWriter___Server_PlaySoundServer_3316948804(clip);
		this.RpcLogic___PlaySoundServer_3316948804(clip);
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x0000E214 File Offset: 0x0000C414
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void PlaySoundObservers(int clip)
	{
		this.RpcWriter___Observers_PlaySoundObservers_3316948804(clip);
		this.RpcLogic___PlaySoundObservers_3316948804(clip);
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x0000E235 File Offset: 0x0000C435
	private void JumpClip()
	{
		this.JumpClipObservers();
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x0000E240 File Offset: 0x0000C440
	private void JumpClipObservers()
	{
		RaycastHit raycastHit;
		if (Physics.Raycast(base.transform.position, Vector3.down, out raycastHit, 3f))
		{
			string tag = raycastHit.collider.tag;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(tag);
			if (num <= 1825421690U)
			{
				if (num <= 1378315797U)
				{
					if (num <= 464173256U)
					{
						if (num != 456440475U)
						{
							if (num == 464173256U)
							{
								if (tag == "Footsteps/Concrete/Dalles")
								{
									this.audio.PlayOneShot(this.dallesClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.dallesClips.Length))]);
									return;
								}
							}
						}
						else if (tag == "Footsteps/Sand")
						{
							this.audio.PlayOneShot(this.sandClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.sandClips.Length))]);
							return;
						}
					}
					else if (num != 977466297U)
					{
						if (num == 1378315797U)
						{
							if (tag == "Footsteps/Moquette")
							{
								this.audio.PlayOneShot(this.moquetteClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.moquetteClips.Length))]);
								return;
							}
						}
					}
					else if (tag == "Footsteps/Concrete/Solide")
					{
						this.audio.PlayOneShot(this.betonSolideClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.betonSolideClips.Length))]);
						return;
					}
				}
				else if (num <= 1610969363U)
				{
					if (num != 1429664136U)
					{
						if (num == 1610969363U)
						{
							if (tag == "Footsteps/Concrete/PleinAir")
							{
								this.audio.PlayOneShot(this.betonPleinairClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.betonPleinairClips.Length))]);
								return;
							}
						}
					}
					else if (tag == "Footsteps/Water")
					{
						this.audio.PlayOneShot(this.waterClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.waterClips.Length))]);
						return;
					}
				}
				else if (num != 1624496828U)
				{
					if (num == 1825421690U)
					{
						if (tag == "Footsteps/Wood/Creux")
						{
							this.audio.PlayOneShot(this.woodClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.woodClips.Length))]);
							return;
						}
					}
				}
				else if (tag == "Footsteps/Concrete/Default")
				{
					this.audio.PlayOneShot(this.concreteClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.concreteClips.Length))]);
					return;
				}
			}
			else if (num <= 2833365437U)
			{
				if (num <= 2251139421U)
				{
					if (num != 2180110808U)
					{
						if (num == 2251139421U)
						{
							if (tag == "Footsteps/Metal/Pipe")
							{
								this.audio.PlayOneShot(this.pipeClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.pipeClips.Length))]);
								return;
							}
						}
					}
					else if (tag == "Footsteps/Dirt")
					{
						this.audio.PlayOneShot(this.dirtClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.dirtClips.Length))]);
						return;
					}
				}
				else if (num != 2400559108U)
				{
					if (num == 2833365437U)
					{
						if (tag == "Footsteps/Metal/Pipe2")
						{
							this.audio.PlayOneShot(this.metalClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.metalClips.Length))]);
							return;
						}
					}
				}
				else if (tag == "Footsteps/Matelas")
				{
					this.audio.PlayOneShot(this.matelasClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.matelasClips.Length))]);
					return;
				}
			}
			else if (num <= 3455850406U)
			{
				if (num != 3075599786U)
				{
					if (num == 3455850406U)
					{
						if (tag == "Footsteps/Graviers")
						{
							this.audio.PlayOneShot(this.graviersClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.graviersClips.Length))]);
							return;
						}
					}
				}
				else if (tag == "Footsteps/Wood/Sec")
				{
					this.audio.PlayOneShot(this.woodSecClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.woodSecClips.Length))]);
					return;
				}
			}
			else if (num != 3492154005U)
			{
				if (num == 3807801418U)
				{
					if (tag == "Footsteps/Metal/Grille")
					{
						this.audio.PlayOneShot(this.grilleClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.grilleClips.Length))]);
						return;
					}
				}
			}
			else if (tag == "Footsteps/Grass")
			{
				this.audio.PlayOneShot(this.grassClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.grassClips.Length))]);
				return;
			}
			this.audio.PlayOneShot(this.concreteClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.concreteClips.Length))]);
			return;
		}
		this.audio.PlayOneShot(this.jumpClip);
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x0000E78D File Offset: 0x0000C98D
	[ServerRpc(RunLocally = true)]
	private void WallJumpClip(string walltag)
	{
		this.RpcWriter___Server_WallJumpClip_3615296227(walltag);
		this.RpcLogic___WallJumpClip_3615296227(walltag);
	}

	// Token: 0x060001AA RID: 426 RVA: 0x0000E7A4 File Offset: 0x0000C9A4
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void JumpClipObservers(string walltag)
	{
		this.RpcWriter___Observers_JumpClipObservers_3615296227(walltag);
		this.RpcLogic___JumpClipObservers_3615296227(walltag);
	}

	// Token: 0x060001AB RID: 427 RVA: 0x0000E7C5 File Offset: 0x0000C9C5
	[ServerRpc(RunLocally = true)]
	private void VaultClip(string surface)
	{
		this.RpcWriter___Server_VaultClip_3615296227(surface);
		this.RpcLogic___VaultClip_3615296227(surface);
	}

	// Token: 0x060001AC RID: 428 RVA: 0x0000E7DC File Offset: 0x0000C9DC
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void VaultClipObservers(string surface)
	{
		this.RpcWriter___Observers_VaultClipObservers_3615296227(surface);
		this.RpcLogic___VaultClipObservers_3615296227(surface);
	}

	// Token: 0x060001AD RID: 429 RVA: 0x0000E7FD File Offset: 0x0000C9FD
	[ServerRpc(RunLocally = true)]
	private void SpawnVFX(Vector3 position, Quaternion rotation)
	{
		this.RpcWriter___Server_SpawnVFX_3848837105(position, rotation);
		this.RpcLogic___SpawnVFX_3848837105(position, rotation);
	}

	// Token: 0x060001AE RID: 430 RVA: 0x0000E81B File Offset: 0x0000CA1B
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void SpawnVFXObservers(Vector3 position, Quaternion rotation)
	{
		this.RpcWriter___Observers_SpawnVFXObservers_3848837105(position, rotation);
		this.RpcLogic___SpawnVFXObservers_3848837105(position, rotation);
	}

	// Token: 0x060001AF RID: 431 RVA: 0x0000E839 File Offset: 0x0000CA39
	private void roundStartEvent()
	{
		this.roundHasStarted = true;
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x0000E844 File Offset: 0x0000CA44
	private void OnTriggerEnter(Collider col)
	{
		if (!this.roundHasStarted)
		{
			return;
		}
		if (col.CompareTag("Teleport"))
		{
			Teleporter component = col.GetComponent<Teleporter>();
			Transform teleportPoint = component.teleportPoint;
			this.Teleport(teleportPoint.position, component.anglesDifference, true, teleportPoint, component.propulsionPower, component.propulsionDecel, component.dontTranslateRotation);
		}
		if (col.CompareTag("Killz"))
		{
			Settings.Instance.IncreaseSuicidesAmount();
			base.GetComponent<PlayerHealth>().fellVoid = true;
			this.DespawnObject(base.gameObject);
		}
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x0000E8CC File Offset: 0x0000CACC
	private void OnTriggerStay(Collider col)
	{
		if (col.CompareTag("MovingObject") && !this.onMovingPlatform && this.isGrounded)
		{
			this.networkObject.SetParent(col.transform.GetComponentInParent<NetworkBehaviour>());
			this.objectCollisionMoveDirection = base.transform.forward * 0.01f;
			this.onMovingPlatform = true;
			this.CmdChangeRootMotion(false);
		}
		if (col.CompareTag("DamageZone") && this.isTouchingAnything)
		{
			DamageZone componentInParent = col.GetComponentInParent<DamageZone>();
			if (componentInParent != null && this.dmgZoneTimer < 0f)
			{
				if (base.GetComponent<PlayerHealth>().SyncAccessor_health - componentInParent.damageAmount <= 0f)
				{
					Settings.Instance.IncreaseSuicidesAmount();
					base.GetComponent<PlayerHealth>().suicide = true;
					this.DespawnObject(base.gameObject);
				}
				base.GetComponent<PlayerHealth>().RemoveHealth(componentInParent.damageAmount);
				this.dmgZoneTimer = componentInParent.damageInterval;
			}
		}
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x0000E9C0 File Offset: 0x0000CBC0
	private void OnTriggerExit(Collider col)
	{
		if (col.CompareTag("MovingObject") && this.onMovingPlatform)
		{
			this.networkObject.UnsetParent();
			if (col.transform.GetComponentInParent<MovingPlatformParent>().doesEject)
			{
				this.CustomAddForce(col.transform.GetComponentInParent<MovingPlatformParent>().movingVector, this.movingPlatformEjectForce);
			}
			this.objectCollisionMoveDirection = Vector3.zero;
			this.onMovingPlatform = false;
			this.CmdChangeRootMotion(true);
		}
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x0000EA34 File Offset: 0x0000CC34
	public void SetNetworkParent(bool set, Transform t)
	{
		if (!set)
		{
			this.networkObject.UnsetParent();
			return;
		}
		this.networkObject.SetParent(t.GetComponent<NetworkBehaviour>());
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x0000EA56 File Offset: 0x0000CC56
	[ServerRpc]
	public void DespawnObject(GameObject obj)
	{
		this.RpcWriter___Server_DespawnObject_1934289915(obj);
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x0000EA64 File Offset: 0x0000CC64
	[ObserversRpc]
	private void ExplodeOnDeath()
	{
		this.RpcWriter___Observers_ExplodeOnDeath_2166136261();
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0000EA78 File Offset: 0x0000CC78
	public void Teleport(Vector3 position, float angle, bool boost, Transform cac, float power, float decel, bool dontTranslateRotation)
	{
		base.transform.position = position;
		if (!dontTranslateRotation)
		{
			base.transform.eulerAngles -= new Vector3(0f, angle - 180f, 0f);
		}
		if (boost)
		{
			this.BForce(cac.forward, power, true, false, decel, true);
		}
		if (!dontTranslateRotation)
		{
			this.dirForward = base.transform.TransformDirection(Vector3.forward);
			this.dirRight = base.transform.TransformDirection(Vector3.right);
		}
		this.PlaySoundServer(23);
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x0000EB10 File Offset: 0x0000CD10
	public void KillShockWave()
	{
		Settings.Instance.IncreaseKillsAmount();
		this.lensDistortion.intensity.value = this.killShockWaveStrength;
		this.colorGrading.saturation.value = -100f;
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x0000EB47 File Offset: 0x0000CD47
	[ServerRpc(RunLocally = true)]
	public void BreakGlassServer(Vector3 hitPoint, Vector3 direction, GameObject obj)
	{
		this.RpcWriter___Server_BreakGlassServer_4203392553(hitPoint, direction, obj);
		this.RpcLogic___BreakGlassServer_4203392553(hitPoint, direction, obj);
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x0000EB6D File Offset: 0x0000CD6D
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void BreakGlassObservers(Vector3 hitPoint, Vector3 direction, GameObject obj)
	{
		this.RpcWriter___Observers_BreakGlassObservers_4203392553(hitPoint, direction, obj);
		this.RpcLogic___BreakGlassObservers_4203392553(hitPoint, direction, obj);
	}

	// Token: 0x060001BA RID: 442 RVA: 0x0000EB94 File Offset: 0x0000CD94
	public void Shuffle(AudioClip[] texts)
	{
		AudioClip audioClip = texts[0];
		int num = UnityEngine.Random.Range(1, texts.Length);
		texts[0] = texts[num];
		texts[num] = audioClip;
	}

	// Token: 0x060001BB RID: 443 RVA: 0x0000EBB9 File Offset: 0x0000CDB9
	[ServerRpc]
	public void PlayVoiceChat(byte[] data)
	{
		this.RpcWriter___Server_PlayVoiceChat_3345084894(data);
	}

	// Token: 0x060001BC RID: 444 RVA: 0x0000EBC5 File Offset: 0x0000CDC5
	[ObserversRpc]
	public void PlayVoiceChatObservers(byte[] data)
	{
		this.RpcWriter___Observers_PlayVoiceChatObservers_3345084894(data);
	}

	// Token: 0x060001BD RID: 445 RVA: 0x0000EBD4 File Offset: 0x0000CDD4
	private void VoiceChat()
	{
		if (this.pauseManager.chatting)
		{
			return;
		}
		if (!Settings.Instance.enableVoiceChat)
		{
			this.vstreamRecorder.IsRecording = false;
			this.pauseManager.isRecording = false;
			return;
		}
		switch (Settings.Instance.voiceChatMode)
		{
		case VoiceChatMode.OpenMic:
			this.vstreamRecorder.IsRecording = true;
			this.pauseManager.isRecording = true;
			break;
		case VoiceChatMode.PushToTalk:
			if (this.record.ReadValue<float>() > 0.1f)
			{
				this.vstreamRecorder.IsRecording = true;
				this.pauseManager.isRecording = true;
			}
			else
			{
				this.vstreamRecorder.IsRecording = false;
				this.pauseManager.isRecording = false;
			}
			break;
		case VoiceChatMode.ToggleMute:
			if (!this.record.WasPressedThisFrame())
			{
				return;
			}
			this.vstreamRecorder.IsRecording = !this.vstreamRecorder.IsRecording;
			this.pauseManager.isRecording = this.vstreamRecorder.IsRecording;
			break;
		}
		if (base.IsOwner && ClientInstance.Instance.SyncAccessor_IsTalking != this.vstreamRecorder.IsRecording)
		{
			ClientInstance.Instance.SetTalking(this.vstreamRecorder.IsRecording);
		}
	}

	// Token: 0x060001BF RID: 447 RVA: 0x0000F184 File Offset: 0x0000D384
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_FirstPersonController_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_FirstPersonController_Assembly-CSharp.dll = true;
		this.syncVar___canMove = new SyncVar<bool>(this, 0U, WritePermission.ClientUnsynchronized, ReadPermission.Observers, -1f, Channel.Reliable, this.canMove);
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_CmdChangeRootMotion_1140765316));
		base.RegisterObserversRpc(1U, new ClientRpcDelegate(this.RpcReader___Observers_ChangeRootMotion_1140765316));
		base.RegisterServerRpc(2U, new ServerRpcDelegate(this.RpcReader___Server_AboubiPlayServer_3316948804));
		base.RegisterObserversRpc(3U, new ClientRpcDelegate(this.RpcReader___Observers_AboubiPlayObservers_3316948804));
		base.RegisterServerRpc(4U, new ServerRpcDelegate(this.RpcReader___Server_ChangeSlideClipServer_3316948804));
		base.RegisterObserversRpc(5U, new ClientRpcDelegate(this.RpcReader___Observers_ChangeSlideClipObservers_3316948804));
		base.RegisterServerRpc(6U, new ServerRpcDelegate(this.RpcReader___Server_SlideAudioPlay_2166136261));
		base.RegisterServerRpc(7U, new ServerRpcDelegate(this.RpcReader___Server_SlideAudioStop_2166136261));
		base.RegisterServerRpc(8U, new ServerRpcDelegate(this.RpcReader___Server_PlaySoundServer_3316948804));
		base.RegisterObserversRpc(9U, new ClientRpcDelegate(this.RpcReader___Observers_PlaySoundObservers_3316948804));
		base.RegisterServerRpc(10U, new ServerRpcDelegate(this.RpcReader___Server_WallJumpClip_3615296227));
		base.RegisterObserversRpc(11U, new ClientRpcDelegate(this.RpcReader___Observers_JumpClipObservers_3615296227));
		base.RegisterServerRpc(12U, new ServerRpcDelegate(this.RpcReader___Server_VaultClip_3615296227));
		base.RegisterObserversRpc(13U, new ClientRpcDelegate(this.RpcReader___Observers_VaultClipObservers_3615296227));
		base.RegisterServerRpc(14U, new ServerRpcDelegate(this.RpcReader___Server_SpawnVFX_3848837105));
		base.RegisterObserversRpc(15U, new ClientRpcDelegate(this.RpcReader___Observers_SpawnVFXObservers_3848837105));
		base.RegisterServerRpc(16U, new ServerRpcDelegate(this.RpcReader___Server_DespawnObject_1934289915));
		base.RegisterObserversRpc(17U, new ClientRpcDelegate(this.RpcReader___Observers_ExplodeOnDeath_2166136261));
		base.RegisterServerRpc(18U, new ServerRpcDelegate(this.RpcReader___Server_BreakGlassServer_4203392553));
		base.RegisterObserversRpc(19U, new ClientRpcDelegate(this.RpcReader___Observers_BreakGlassObservers_4203392553));
		base.RegisterServerRpc(20U, new ServerRpcDelegate(this.RpcReader___Server_PlayVoiceChat_3345084894));
		base.RegisterObserversRpc(21U, new ClientRpcDelegate(this.RpcReader___Observers_PlayVoiceChatObservers_3345084894));
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___FirstPersonController));
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x0000F3D9 File Offset: 0x0000D5D9
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_FirstPersonController_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_FirstPersonController_Assembly-CSharp.dll = true;
		this.syncVar___canMove.SetRegistered();
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x0000F3F7 File Offset: 0x0000D5F7
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x0000F408 File Offset: 0x0000D608
	private void RpcWriter___Server_CmdChangeRootMotion_1140765316(bool istrue)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteBoolean(istrue);
		base.SendServerRpc(0U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x0000F509 File Offset: 0x0000D709
	public void RpcLogic___CmdChangeRootMotion_1140765316(bool istrue)
	{
		this.ChangeRootMotion(istrue);
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x0000F514 File Offset: 0x0000D714
	private void RpcReader___Server_CmdChangeRootMotion_1140765316(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		bool istrue = PooledReader0.ReadBoolean();
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___CmdChangeRootMotion_1140765316(istrue);
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x0000F564 File Offset: 0x0000D764
	private void RpcWriter___Observers_ChangeRootMotion_1140765316(bool istrue)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteBoolean(istrue);
		base.SendObserversRpc(1U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x0000F61A File Offset: 0x0000D81A
	private void RpcLogic___ChangeRootMotion_1140765316(bool istrue)
	{
		this.animator.applyRootMotion = istrue;
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x0000F628 File Offset: 0x0000D828
	private void RpcReader___Observers_ChangeRootMotion_1140765316(PooledReader PooledReader0, Channel channel)
	{
		bool istrue = PooledReader0.ReadBoolean();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___ChangeRootMotion_1140765316(istrue);
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x0000F664 File Offset: 0x0000D864
	private void RpcWriter___Server_AboubiPlayServer_3316948804(int clip)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteInt32(clip, AutoPackType.Packed);
		base.SendServerRpc(2U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x0000F76A File Offset: 0x0000D96A
	private void RpcLogic___AboubiPlayServer_3316948804(int clip)
	{
		this.AboubiPlayObservers(clip);
	}

	// Token: 0x060001CA RID: 458 RVA: 0x0000F774 File Offset: 0x0000D974
	private void RpcReader___Server_AboubiPlayServer_3316948804(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int clip = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___AboubiPlayServer_3316948804(clip);
	}

	// Token: 0x060001CB RID: 459 RVA: 0x0000F7C8 File Offset: 0x0000D9C8
	private void RpcWriter___Observers_AboubiPlayObservers_3316948804(int clip)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteInt32(clip, AutoPackType.Packed);
		base.SendObserversRpc(3U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060001CC RID: 460 RVA: 0x0000F883 File Offset: 0x0000DA83
	private void RpcLogic___AboubiPlayObservers_3316948804(int clip)
	{
		if (Time.unscaledTime < this.nextTauntObserverPlayTime)
		{
			return;
		}
		this.nextTauntObserverPlayTime = Time.unscaledTime + 0.2f;
		this.audio.PlayOneShot(this.tauntClip[clip]);
	}

	// Token: 0x060001CD RID: 461 RVA: 0x0000F8B8 File Offset: 0x0000DAB8
	private void RpcReader___Observers_AboubiPlayObservers_3316948804(PooledReader PooledReader0, Channel channel)
	{
		int clip = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___AboubiPlayObservers_3316948804(clip);
	}

	// Token: 0x060001CE RID: 462 RVA: 0x0000F8F8 File Offset: 0x0000DAF8
	private void RpcWriter___Server_ChangeSlideClipServer_3316948804(int index)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteInt32(index, AutoPackType.Packed);
		base.SendServerRpc(4U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060001CF RID: 463 RVA: 0x0000F9FE File Offset: 0x0000DBFE
	private void RpcLogic___ChangeSlideClipServer_3316948804(int index)
	{
		this.ChangeSlideClipObservers(index);
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x0000FA08 File Offset: 0x0000DC08
	private void RpcReader___Server_ChangeSlideClipServer_3316948804(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int index = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___ChangeSlideClipServer_3316948804(index);
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x0000FA5C File Offset: 0x0000DC5C
	private void RpcWriter___Observers_ChangeSlideClipObservers_3316948804(int index)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteInt32(index, AutoPackType.Packed);
		base.SendObserversRpc(5U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x0000FB17 File Offset: 0x0000DD17
	private void RpcLogic___ChangeSlideClipObservers_3316948804(int index)
	{
		if (index == 0)
		{
			this.slideAudio.clip = this.groundSlideClip;
		}
		if (index == 1)
		{
			this.slideAudio.clip = this.wallSlideClip;
		}
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x0000FB44 File Offset: 0x0000DD44
	private void RpcReader___Observers_ChangeSlideClipObservers_3316948804(PooledReader PooledReader0, Channel channel)
	{
		int index = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___ChangeSlideClipObservers_3316948804(index);
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x0000FB84 File Offset: 0x0000DD84
	private void RpcWriter___Server_SlideAudioPlay_2166136261()
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		base.SendServerRpc(6U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x0000FC78 File Offset: 0x0000DE78
	private void RpcLogic___SlideAudioPlay_2166136261()
	{
		this.networkSlideAudio.Play(0);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x0000FC88 File Offset: 0x0000DE88
	private void RpcReader___Server_SlideAudioPlay_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___SlideAudioPlay_2166136261();
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x0000FCBC File Offset: 0x0000DEBC
	private void RpcWriter___Server_SlideAudioStop_2166136261()
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		base.SendServerRpc(7U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x0000FDB0 File Offset: 0x0000DFB0
	private void RpcLogic___SlideAudioStop_2166136261()
	{
		this.networkSlideAudio.Stop();
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x0000FDC0 File Offset: 0x0000DFC0
	private void RpcReader___Server_SlideAudioStop_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___SlideAudioStop_2166136261();
	}

	// Token: 0x060001DA RID: 474 RVA: 0x0000FDF4 File Offset: 0x0000DFF4
	private void RpcWriter___Server_PlaySoundServer_3316948804(int clip)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteInt32(clip, AutoPackType.Packed);
		base.SendServerRpc(8U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060001DB RID: 475 RVA: 0x0000FEFA File Offset: 0x0000E0FA
	private void RpcLogic___PlaySoundServer_3316948804(int clip)
	{
		this.PlaySoundObservers(clip);
	}

	// Token: 0x060001DC RID: 476 RVA: 0x0000FF04 File Offset: 0x0000E104
	private void RpcReader___Server_PlaySoundServer_3316948804(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int clip = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___PlaySoundServer_3316948804(clip);
	}

	// Token: 0x060001DD RID: 477 RVA: 0x0000FF58 File Offset: 0x0000E158
	private void RpcWriter___Observers_PlaySoundObservers_3316948804(int clip)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteInt32(clip, AutoPackType.Packed);
		base.SendObserversRpc(9U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060001DE RID: 478 RVA: 0x00010014 File Offset: 0x0000E214
	private void RpcLogic___PlaySoundObservers_3316948804(int clip)
	{
		if (clip == 0)
		{
			this.audio.PlayOneShot(this.jumpClip);
		}
		if (clip == 1)
		{
			this.audio.PlayOneShot(this.concreteClips[0]);
			this.Shuffle(this.concreteClips);
		}
		if (clip == 2)
		{
			this.audio.PlayOneShot(this.dallesClips[0]);
			this.Shuffle(this.dallesClips);
		}
		if (clip == 3)
		{
			this.audio.PlayOneShot(this.betonSolideClips[0]);
			this.Shuffle(this.betonSolideClips);
		}
		if (clip == 4)
		{
			this.audio.PlayOneShot(this.woodClips[0]);
			this.Shuffle(this.woodClips);
		}
		if (clip == 5)
		{
			this.audio.PlayOneShot(this.dirtClips[0]);
			this.Shuffle(this.dirtClips);
		}
		if (clip == 6)
		{
			this.audio.PlayOneShot(this.sandClips[0]);
			this.Shuffle(this.sandClips);
		}
		if (clip == 7)
		{
			this.audio.PlayOneShot(this.grassClips[0]);
			this.Shuffle(this.grassClips);
		}
		if (clip == 8)
		{
			this.audio.PlayOneShot(this.graviersClips[0]);
			this.Shuffle(this.graviersClips);
		}
		if (clip == 9)
		{
			this.audio.PlayOneShot(this.waterClips[0]);
			this.Shuffle(this.waterClips);
		}
		if (clip == 12)
		{
			this.audio.PlayOneShot(this.metalClips[0]);
			this.Shuffle(this.metalClips);
		}
		if (clip == 13)
		{
			this.audio.PlayOneShot(this.pipeClips[0]);
			this.Shuffle(this.pipeClips);
		}
		if (clip == 14)
		{
			this.audio.PlayOneShot(this.matelasClips[0]);
			this.Shuffle(this.matelasClips);
		}
		if (clip == 15)
		{
			this.audio.PlayOneShot(this.moquetteClips[0]);
			this.Shuffle(this.moquetteClips);
		}
		if (clip == 16)
		{
			this.audio.PlayOneShot(this.woodSecClips[0]);
			this.Shuffle(this.woodSecClips);
		}
		if (clip == 19)
		{
			this.audio.PlayOneShot(this.grilleClips[0]);
			this.Shuffle(this.grilleClips);
		}
		if (clip == 20)
		{
			this.audio.PlayOneShot(this.betonPleinairClips[0]);
			this.Shuffle(this.betonPleinairClips);
		}
		if (clip == 17)
		{
			this.audio.PlayOneShot(this.ladderClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.ladderClips.Length))]);
		}
		if (clip == 18)
		{
			this.audio.PlayOneShot(this.chainClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.chainClips.Length))]);
		}
		if (clip == 21)
		{
			this.audio.PlayOneShot(this.highFallAudioClip);
		}
		if (clip == 10)
		{
			this.JumpClip();
		}
		if (clip == 11)
		{
			this.JumpClip();
		}
		if (clip == 22)
		{
			this.audio.PlayOneShot(this.wallOutClip);
		}
		if (clip == 23)
		{
			this.audio.PlayOneShot(this.teleportClip);
		}
	}

	// Token: 0x060001DF RID: 479 RVA: 0x0001031C File Offset: 0x0000E51C
	private void RpcReader___Observers_PlaySoundObservers_3316948804(PooledReader PooledReader0, Channel channel)
	{
		int clip = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___PlaySoundObservers_3316948804(clip);
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x0001035C File Offset: 0x0000E55C
	private void RpcWriter___Server_WallJumpClip_3615296227(string walltag)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteString(walltag);
		base.SendServerRpc(10U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x0001045D File Offset: 0x0000E65D
	private void RpcLogic___WallJumpClip_3615296227(string walltag)
	{
		this.JumpClipObservers(walltag);
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x00010468 File Offset: 0x0000E668
	private void RpcReader___Server_WallJumpClip_3615296227(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		string walltag = PooledReader0.ReadString();
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___WallJumpClip_3615296227(walltag);
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x000104B8 File Offset: 0x0000E6B8
	private void RpcWriter___Observers_JumpClipObservers_3615296227(string walltag)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteString(walltag);
		base.SendObserversRpc(11U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x00010570 File Offset: 0x0000E770
	private void RpcLogic___JumpClipObservers_3615296227(string walltag)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(walltag);
		if (num <= 1825421690U)
		{
			if (num <= 1378315797U)
			{
				if (num <= 464173256U)
				{
					if (num != 456440475U)
					{
						if (num == 464173256U)
						{
							if (walltag == "Footsteps/Concrete/Dalles")
							{
								this.audio.PlayOneShot(this.dallesClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.dallesClips.Length))]);
								return;
							}
						}
					}
					else if (walltag == "Footsteps/Sand")
					{
						this.audio.PlayOneShot(this.sandClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.sandClips.Length))]);
						return;
					}
				}
				else if (num != 977466297U)
				{
					if (num == 1378315797U)
					{
						if (walltag == "Footsteps/Moquette")
						{
							this.audio.PlayOneShot(this.moquetteClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.moquetteClips.Length))]);
							return;
						}
					}
				}
				else if (walltag == "Footsteps/Concrete/Solide")
				{
					this.audio.PlayOneShot(this.betonSolideClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.betonSolideClips.Length))]);
					return;
				}
			}
			else if (num <= 1610969363U)
			{
				if (num != 1429664136U)
				{
					if (num == 1610969363U)
					{
						if (walltag == "Footsteps/Concrete/PleinAir")
						{
							this.audio.PlayOneShot(this.betonPleinairClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.betonPleinairClips.Length))]);
							return;
						}
					}
				}
				else if (walltag == "Footsteps/Water")
				{
					this.audio.PlayOneShot(this.waterClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.waterClips.Length))]);
					return;
				}
			}
			else if (num != 1624496828U)
			{
				if (num == 1825421690U)
				{
					if (walltag == "Footsteps/Wood/Creux")
					{
						this.audio.PlayOneShot(this.woodClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.woodClips.Length))]);
						return;
					}
				}
			}
			else if (walltag == "Footsteps/Concrete/Default")
			{
				this.audio.PlayOneShot(this.concreteClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.concreteClips.Length))]);
				return;
			}
		}
		else if (num <= 2833365437U)
		{
			if (num <= 2251139421U)
			{
				if (num != 2180110808U)
				{
					if (num == 2251139421U)
					{
						if (walltag == "Footsteps/Metal/Pipe")
						{
							this.audio.PlayOneShot(this.pipeClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.pipeClips.Length))]);
							return;
						}
					}
				}
				else if (walltag == "Footsteps/Dirt")
				{
					this.audio.PlayOneShot(this.dirtClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.dirtClips.Length))]);
					return;
				}
			}
			else if (num != 2400559108U)
			{
				if (num == 2833365437U)
				{
					if (walltag == "Footsteps/Metal/Pipe2")
					{
						this.audio.PlayOneShot(this.metalClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.metalClips.Length))]);
						return;
					}
				}
			}
			else if (walltag == "Footsteps/Matelas")
			{
				this.audio.PlayOneShot(this.matelasClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.matelasClips.Length))]);
				return;
			}
		}
		else if (num <= 3455850406U)
		{
			if (num != 3075599786U)
			{
				if (num == 3455850406U)
				{
					if (walltag == "Footsteps/Graviers")
					{
						this.audio.PlayOneShot(this.graviersClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.graviersClips.Length))]);
						return;
					}
				}
			}
			else if (walltag == "Footsteps/Wood/Sec")
			{
				this.audio.PlayOneShot(this.woodSecClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.woodSecClips.Length))]);
				return;
			}
		}
		else if (num != 3492154005U)
		{
			if (num == 3807801418U)
			{
				if (walltag == "Footsteps/Metal/Grille")
				{
					this.audio.PlayOneShot(this.grilleClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.grilleClips.Length))]);
					return;
				}
			}
		}
		else if (walltag == "Footsteps/Grass")
		{
			this.audio.PlayOneShot(this.grassClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.grassClips.Length))]);
			return;
		}
		this.audio.PlayOneShot(this.concreteClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.concreteClips.Length))]);
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x00010A80 File Offset: 0x0000EC80
	private void RpcReader___Observers_JumpClipObservers_3615296227(PooledReader PooledReader0, Channel channel)
	{
		string walltag = PooledReader0.ReadString();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___JumpClipObservers_3615296227(walltag);
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x00010ABC File Offset: 0x0000ECBC
	private void RpcWriter___Server_VaultClip_3615296227(string surface)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteString(surface);
		base.SendServerRpc(12U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x00010BBD File Offset: 0x0000EDBD
	private void RpcLogic___VaultClip_3615296227(string surface)
	{
		this.VaultClipObservers(surface);
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x00010BC8 File Offset: 0x0000EDC8
	private void RpcReader___Server_VaultClip_3615296227(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		string surface = PooledReader0.ReadString();
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___VaultClip_3615296227(surface);
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x00010C18 File Offset: 0x0000EE18
	private void RpcWriter___Observers_VaultClipObservers_3615296227(string surface)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteString(surface);
		base.SendObserversRpc(13U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060001EA RID: 490 RVA: 0x00010CD0 File Offset: 0x0000EED0
	private void RpcLogic___VaultClipObservers_3615296227(string surface)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(surface);
		if (num <= 1825421690U)
		{
			if (num <= 1378315797U)
			{
				if (num <= 464173256U)
				{
					if (num != 456440475U)
					{
						if (num == 464173256U)
						{
							if (surface == "Footsteps/Concrete/Dalles")
							{
								this.audio.PlayOneShot(this.dallesClips[UnityEngine.Random.Range(0, this.dallesClips.Length - 1)]);
								return;
							}
						}
					}
					else if (surface == "Footsteps/Sand")
					{
						this.audio.PlayOneShot(this.sandClips[UnityEngine.Random.Range(0, this.sandClips.Length - 1)]);
						return;
					}
				}
				else if (num != 977466297U)
				{
					if (num == 1378315797U)
					{
						if (surface == "Footsteps/Moquette")
						{
							this.audio.PlayOneShot(this.moquetteClips[UnityEngine.Random.Range(0, this.moquetteClips.Length - 1)]);
							return;
						}
					}
				}
				else if (surface == "Footsteps/Concrete/Solide")
				{
					this.audio.PlayOneShot(this.betonSolideClips[UnityEngine.Random.Range(0, this.betonSolideClips.Length - 1)]);
					return;
				}
			}
			else if (num <= 1610969363U)
			{
				if (num != 1429664136U)
				{
					if (num == 1610969363U)
					{
						if (surface == "Footsteps/Concrete/PleinAir")
						{
							this.audio.PlayOneShot(this.betonPleinairClips[UnityEngine.Random.Range(0, this.betonPleinairClips.Length - 1)]);
							return;
						}
					}
				}
				else if (surface == "Footsteps/Water")
				{
					this.audio.PlayOneShot(this.waterClips[UnityEngine.Random.Range(0, this.waterClips.Length - 1)]);
					return;
				}
			}
			else if (num != 1624496828U)
			{
				if (num == 1825421690U)
				{
					if (surface == "Footsteps/Wood/Creux")
					{
						this.audio.PlayOneShot(this.woodClips[UnityEngine.Random.Range(0, this.woodClips.Length - 1)]);
						return;
					}
				}
			}
			else if (surface == "Footsteps/Concrete/Default")
			{
				this.audio.PlayOneShot(this.concreteClips[UnityEngine.Random.Range(0, this.concreteClips.Length - 1)]);
				return;
			}
		}
		else if (num <= 2833365437U)
		{
			if (num <= 2251139421U)
			{
				if (num != 2180110808U)
				{
					if (num == 2251139421U)
					{
						if (surface == "Footsteps/Metal/Pipe")
						{
							this.audio.PlayOneShot(this.pipeClips[UnityEngine.Random.Range(0, this.pipeClips.Length - 1)]);
							return;
						}
					}
				}
				else if (surface == "Footsteps/Dirt")
				{
					this.audio.PlayOneShot(this.dirtClips[UnityEngine.Random.Range(0, this.dirtClips.Length - 1)]);
					return;
				}
			}
			else if (num != 2400559108U)
			{
				if (num == 2833365437U)
				{
					if (surface == "Footsteps/Metal/Pipe2")
					{
						this.audio.PlayOneShot(this.metalClips[UnityEngine.Random.Range(0, this.metalClips.Length - 1)]);
						return;
					}
				}
			}
			else if (surface == "Footsteps/Matelas")
			{
				this.audio.PlayOneShot(this.matelasClips[UnityEngine.Random.Range(0, this.matelasClips.Length - 1)]);
				return;
			}
		}
		else if (num <= 3455850406U)
		{
			if (num != 3075599786U)
			{
				if (num == 3455850406U)
				{
					if (surface == "Footsteps/Graviers")
					{
						this.audio.PlayOneShot(this.graviersClips[UnityEngine.Random.Range(0, this.graviersClips.Length - 1)]);
						return;
					}
				}
			}
			else if (surface == "Footsteps/Wood/Sec")
			{
				this.audio.PlayOneShot(this.woodSecClips[UnityEngine.Random.Range(0, this.woodSecClips.Length - 1)]);
				return;
			}
		}
		else if (num != 3492154005U)
		{
			if (num == 3807801418U)
			{
				if (surface == "Footsteps/Metal/Grille")
				{
					this.audio.PlayOneShot(this.grilleClips[UnityEngine.Random.Range(0, this.grilleClips.Length - 1)]);
					return;
				}
			}
		}
		else if (surface == "Footsteps/Grass")
		{
			this.audio.PlayOneShot(this.grassClips[UnityEngine.Random.Range(0, this.grassClips.Length - 1)]);
			return;
		}
		this.audio.PlayOneShot(this.concreteClips[UnityEngine.Random.Range(0, this.concreteClips.Length - 1)]);
	}

	// Token: 0x060001EB RID: 491 RVA: 0x0001119C File Offset: 0x0000F39C
	private void RpcReader___Observers_VaultClipObservers_3615296227(PooledReader PooledReader0, Channel channel)
	{
		string surface = PooledReader0.ReadString();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___VaultClipObservers_3615296227(surface);
	}

	// Token: 0x060001EC RID: 492 RVA: 0x000111D8 File Offset: 0x0000F3D8
	private void RpcWriter___Server_SpawnVFX_3848837105(Vector3 position, Quaternion rotation)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteVector3(position);
		writer.WriteQuaternion(rotation, AutoPackType.Packed);
		base.SendServerRpc(14U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060001ED RID: 493 RVA: 0x000112EB File Offset: 0x0000F4EB
	private void RpcLogic___SpawnVFX_3848837105(Vector3 position, Quaternion rotation)
	{
		this.SpawnVFXObservers(position, rotation);
	}

	// Token: 0x060001EE RID: 494 RVA: 0x000112F8 File Offset: 0x0000F4F8
	private void RpcReader___Server_SpawnVFX_3848837105(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		Vector3 position = PooledReader0.ReadVector3();
		Quaternion rotation = PooledReader0.ReadQuaternion(AutoPackType.Packed);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___SpawnVFX_3848837105(position, rotation);
	}

	// Token: 0x060001EF RID: 495 RVA: 0x00011360 File Offset: 0x0000F560
	private void RpcWriter___Observers_SpawnVFXObservers_3848837105(Vector3 position, Quaternion rotation)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteVector3(position);
		writer.WriteQuaternion(rotation, AutoPackType.Packed);
		base.SendObserversRpc(15U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x00011428 File Offset: 0x0000F628
	private void RpcLogic___SpawnVFXObservers_3848837105(Vector3 position, Quaternion rotation)
	{
		UnityEngine.Object.Instantiate<GameObject>(this.slideDust, position, rotation);
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x00011438 File Offset: 0x0000F638
	private void RpcReader___Observers_SpawnVFXObservers_3848837105(PooledReader PooledReader0, Channel channel)
	{
		Vector3 position = PooledReader0.ReadVector3();
		Quaternion rotation = PooledReader0.ReadQuaternion(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___SpawnVFXObservers_3848837105(position, rotation);
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x0001148C File Offset: 0x0000F68C
	private void RpcWriter___Server_DespawnObject_1934289915(GameObject obj)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteGameObject(obj);
		base.SendServerRpc(16U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x0001158D File Offset: 0x0000F78D
	public void RpcLogic___DespawnObject_1934289915(GameObject obj)
	{
		base.transform.DOKill(false);
		base.GetComponent<PlayerHealth>().sync___set_value_health(-8f, true);
		base.GetComponent<PlayerHealth>().sync___set_value_isKilled(true, true);
		this.ExplodeOnDeath();
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x000115C0 File Offset: 0x0000F7C0
	private void RpcReader___Server_DespawnObject_1934289915(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___DespawnObject_1934289915(obj);
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x00011604 File Offset: 0x0000F804
	private void RpcWriter___Observers_ExplodeOnDeath_2166136261()
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		base.SendObserversRpc(17U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x000116B0 File Offset: 0x0000F8B0
	private void RpcLogic___ExplodeOnDeath_2166136261()
	{
		base.GetComponent<PlayerHealth>().Explode(false, false, "", -base.transform.forward, 30f, base.transform.position + Vector3.up * 2f + Vector3.right, false);
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x00011710 File Offset: 0x0000F910
	private void RpcReader___Observers_ExplodeOnDeath_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___ExplodeOnDeath_2166136261();
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x00011730 File Offset: 0x0000F930
	private void RpcWriter___Server_BreakGlassServer_4203392553(Vector3 hitPoint, Vector3 direction, GameObject obj)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteVector3(hitPoint);
		writer.WriteVector3(direction);
		writer.WriteGameObject(obj);
		base.SendServerRpc(18U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0001184B File Offset: 0x0000FA4B
	public void RpcLogic___BreakGlassServer_4203392553(Vector3 hitPoint, Vector3 direction, GameObject obj)
	{
		this.BreakGlassObservers(hitPoint, direction, obj);
	}

	// Token: 0x060001FA RID: 506 RVA: 0x00011858 File Offset: 0x0000FA58
	private void RpcReader___Server_BreakGlassServer_4203392553(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		Vector3 hitPoint = PooledReader0.ReadVector3();
		Vector3 direction = PooledReader0.ReadVector3();
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___BreakGlassServer_4203392553(hitPoint, direction, obj);
	}

	// Token: 0x060001FB RID: 507 RVA: 0x000118CC File Offset: 0x0000FACC
	private void RpcWriter___Observers_BreakGlassObservers_4203392553(Vector3 hitPoint, Vector3 direction, GameObject obj)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteVector3(hitPoint);
		writer.WriteVector3(direction);
		writer.WriteGameObject(obj);
		base.SendObserversRpc(19U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060001FC RID: 508 RVA: 0x0001199C File Offset: 0x0000FB9C
	private void RpcLogic___BreakGlassObservers_4203392553(Vector3 hitPoint, Vector3 direction, GameObject obj)
	{
		if (obj.GetComponent<ShatterableGlass>() != null)
		{
			obj.GetComponent<ShatterableGlass>().Shatter3D(hitPoint, direction);
		}
	}

	// Token: 0x060001FD RID: 509 RVA: 0x000119BC File Offset: 0x0000FBBC
	private void RpcReader___Observers_BreakGlassObservers_4203392553(PooledReader PooledReader0, Channel channel)
	{
		Vector3 hitPoint = PooledReader0.ReadVector3();
		Vector3 direction = PooledReader0.ReadVector3();
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___BreakGlassObservers_4203392553(hitPoint, direction, obj);
	}

	// Token: 0x060001FE RID: 510 RVA: 0x00011A1C File Offset: 0x0000FC1C
	private void RpcWriter___Server_PlayVoiceChat_3345084894(byte[] data)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteBytesAndSize(data);
		base.SendServerRpc(20U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060001FF RID: 511 RVA: 0x00011B1D File Offset: 0x0000FD1D
	public void RpcLogic___PlayVoiceChat_3345084894(byte[] data)
	{
		this.PlayVoiceChatObservers(data);
	}

	// Token: 0x06000200 RID: 512 RVA: 0x00011B28 File Offset: 0x0000FD28
	private void RpcReader___Server_PlayVoiceChat_3345084894(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		byte[] data = PooledReader0.ReadBytesAndSizeAllocated();
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___PlayVoiceChat_3345084894(data);
	}

	// Token: 0x06000201 RID: 513 RVA: 0x00011B6C File Offset: 0x0000FD6C
	private void RpcWriter___Observers_PlayVoiceChatObservers_3345084894(byte[] data)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteBytesAndSize(data);
		base.SendObserversRpc(21U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000202 RID: 514 RVA: 0x00011C22 File Offset: 0x0000FE22
	public void RpcLogic___PlayVoiceChatObservers_3345084894(byte[] data)
	{
		if (!base.IsOwner)
		{
			this.vstream.PlayVoiceData(data);
		}
	}

	// Token: 0x06000203 RID: 515 RVA: 0x00011C38 File Offset: 0x0000FE38
	private void RpcReader___Observers_PlayVoiceChatObservers_3345084894(PooledReader PooledReader0, Channel channel)
	{
		byte[] data = PooledReader0.ReadBytesAndSizeAllocated();
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___PlayVoiceChatObservers_3345084894(data);
	}

	// Token: 0x1700003A RID: 58
	// (get) Token: 0x06000204 RID: 516 RVA: 0x00011C69 File Offset: 0x0000FE69
	// (set) Token: 0x06000205 RID: 517 RVA: 0x00011C71 File Offset: 0x0000FE71
	public bool SyncAccessor_canMove
	{
		get
		{
			return this.canMove;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.canMove = value;
			}
			this.syncVar___canMove.SetValue(value, value);
		}
	}

	// Token: 0x06000206 RID: 518 RVA: 0x00011CA8 File Offset: 0x0000FEA8
	public virtual bool ReadSyncVar___FirstPersonController(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 != 0U)
		{
			return false;
		}
		if (PooledReader0 == null)
		{
			this.sync___set_value_canMove(this.syncVar___canMove.GetValue(true), true);
			return true;
		}
		bool value = PooledReader0.ReadBoolean();
		this.sync___set_value_canMove(value, Boolean2);
		return true;
	}

	// Token: 0x06000207 RID: 519 RVA: 0x00011CFC File Offset: 0x0000FEFC
	public virtual void Awake___UserLogic()
	{
		FirstPersonController.instance = this;
		this.playerVolume = base.GetComponent<SetPlayerVolume>();
		this.physCables = base.GetComponentsInChildren<VerletSpring>();
		this.playerControls = InputManager.inputActions;
		this.networkObject = base.GetComponent<NetworkObject>();
		this.startOfRound = true;
		this.playerPickupScript = base.GetComponent<PlayerPickup>();
		this.slopeSlideScript = base.GetComponent<SlopeSlide>();
		this.slopeScript = base.GetComponent<Slope>();
		this.cameraScript = this.playerCamera.GetComponent<CameraShakeConstrains>();
		this.customForceScript = base.GetComponent<CustomAddForce>();
		this.setupScript = base.GetComponent<PlayerSetup>();
		this.characterController = base.GetComponent<CharacterController>();
		this.playerCameraHolder.transform.localPosition = new Vector3(0f, this.playerCameraHolder.transform.localPosition.y + this.offset.y, 0f);
		this.defaultYPos = this.playerCameraHolder.transform.localPosition.y + this.offset.y;
		this.defaultFOV = this.playerCamera.fieldOfView;
		if (GameObject.FindGameObjectWithTag("PauseManager").GetComponent<PauseManager>() != null)
		{
			this.pauseManager = GameObject.FindGameObjectWithTag("PauseManager").GetComponent<PauseManager>();
		}
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		this.highFallVfxComponent = this.highFallVfx.GetComponent<ParticleSystem>();
		this.volume = this.playerCamera.transform.GetComponent<PostProcessVolume>();
		LensDistortion lensDistortion;
		if (this.volume.profile.TryGetSettings<LensDistortion>(out lensDistortion))
		{
			this.lensDistortion = lensDistortion;
		}
		ColorGrading colorGrading;
		if (this.volume.profile.TryGetSettings<ColorGrading>(out colorGrading))
		{
			this.colorGrading = colorGrading;
		}
		if (GameObject.Find("Speedometer") != null)
		{
			this.speedometer = GameObject.Find("Speedometer").GetComponent<TextMeshProUGUI>();
		}
	}

	// Token: 0x0400014F RID: 335
	[SyncVar(WritePermissions = WritePermission.ClientUnsynchronized)]
	public bool canMove;

	// Token: 0x04000150 RID: 336
	public bool isSprinting;

	// Token: 0x04000151 RID: 337
	public bool isWalking;

	// Token: 0x04000152 RID: 338
	public bool isCrouching;

	// Token: 0x04000153 RID: 339
	public bool isGrounded;

	// Token: 0x04000154 RID: 340
	public bool safeGrounded;

	// Token: 0x04000155 RID: 341
	public bool isSliding;

	// Token: 0x04000156 RID: 342
	public bool isLeaning;

	// Token: 0x04000157 RID: 343
	public bool isTouchingAnything;

	// Token: 0x04000158 RID: 344
	public PlayerControls playerControls;

	// Token: 0x04000159 RID: 345
	[HideInInspector]
	public UnityEngine.InputSystem.InputAction move;

	// Token: 0x0400015A RID: 346
	[HideInInspector]
	public UnityEngine.InputSystem.InputAction jump;

	// Token: 0x0400015B RID: 347
	[HideInInspector]
	public UnityEngine.InputSystem.InputAction run;

	// Token: 0x0400015C RID: 348
	[HideInInspector]
	public UnityEngine.InputSystem.InputAction lookY;

	// Token: 0x0400015D RID: 349
	[HideInInspector]
	public UnityEngine.InputSystem.InputAction lookX;

	// Token: 0x0400015E RID: 350
	[HideInInspector]
	public UnityEngine.InputSystem.InputAction zoom;

	// Token: 0x0400015F RID: 351
	[HideInInspector]
	public UnityEngine.InputSystem.InputAction crouch;

	// Token: 0x04000160 RID: 352
	[HideInInspector]
	public UnityEngine.InputSystem.InputAction moveUp;

	// Token: 0x04000161 RID: 353
	[HideInInspector]
	public UnityEngine.InputSystem.InputAction leanLeft;

	// Token: 0x04000162 RID: 354
	[HideInInspector]
	public UnityEngine.InputSystem.InputAction leanRight;

	// Token: 0x04000163 RID: 355
	[HideInInspector]
	public UnityEngine.InputSystem.InputAction record;

	// Token: 0x04000164 RID: 356
	[HideInInspector]
	public UnityEngine.InputSystem.InputAction fire1;

	// Token: 0x04000165 RID: 357
	[HideInInspector]
	public UnityEngine.InputSystem.InputAction fire2;

	// Token: 0x04000166 RID: 358
	[HideInInspector]
	public UnityEngine.InputSystem.InputAction reload;

	// Token: 0x04000167 RID: 359
	[Header("Functional Options")]
	[SerializeField]
	private bool canSprint = true;

	// Token: 0x04000168 RID: 360
	[SerializeField]
	private bool canJump = true;

	// Token: 0x04000169 RID: 361
	[SerializeField]
	private bool canCrouch = true;

	// Token: 0x0400016A RID: 362
	[SerializeField]
	private bool canUseHeadMovement = true;

	// Token: 0x0400016B RID: 363
	[SerializeField]
	private bool WillSlideOnSlopes = true;

	// Token: 0x0400016C RID: 364
	[SerializeField]
	private bool useFootsteps = true;

	// Token: 0x0400016D RID: 365
	[Header("Movement Parameters")]
	[SerializeField]
	private float walkSpeed = 7f;

	// Token: 0x0400016E RID: 366
	[SerializeField]
	private float sprintSpeed = 12f;

	// Token: 0x0400016F RID: 367
	[SerializeField]
	private float crouchSpeed = 5f;

	// Token: 0x04000170 RID: 368
	[SerializeField]
	private float slopeSpeed = 8f;

	// Token: 0x04000171 RID: 369
	[SerializeField]
	private float airControl = 1f;

	// Token: 0x04000172 RID: 370
	[SerializeField]
	private float airSpeed = 10f;

	// Token: 0x04000173 RID: 371
	[SerializeField]
	private float sprintAirSpeed = 14f;

	// Token: 0x04000174 RID: 372
	[SerializeField]
	private float globalAcceleration = 15f;

	// Token: 0x04000175 RID: 373
	[SerializeField]
	private float globalDeceleration = 15f;

	// Token: 0x04000176 RID: 374
	[SerializeField]
	private float walkAcceleration = 15f;

	// Token: 0x04000177 RID: 375
	[SerializeField]
	private float sprintAcceleration = 15f;

	// Token: 0x04000178 RID: 376
	[SerializeField]
	private float crouchAcceleration = 15f;

	// Token: 0x04000179 RID: 377
	[SerializeField]
	private float airAcceleration = 15f;

	// Token: 0x0400017A RID: 378
	[SerializeField]
	private float sprintAirAcceleration = 15f;

	// Token: 0x0400017B RID: 379
	public float movementFactor = 1f;

	// Token: 0x0400017C RID: 380
	public float jumpFactor = 1f;

	// Token: 0x0400017D RID: 381
	public float wallJumpFactor = 1f;

	// Token: 0x0400017E RID: 382
	public int maxWallJumps = 1;

	// Token: 0x0400017F RID: 383
	public Vector3 moveDirection;

	// Token: 0x04000180 RID: 384
	private Vector3 objectCollisionMoveDirection;

	// Token: 0x04000181 RID: 385
	public Vector3 moveAdded;

	// Token: 0x04000182 RID: 386
	public Vector3 groundNormal;

	// Token: 0x04000183 RID: 387
	public float playerSpeed;

	// Token: 0x04000184 RID: 388
	public float speedFactor = 1f;

	// Token: 0x04000185 RID: 389
	public Vector2 currentInput;

	// Token: 0x04000186 RID: 390
	public Vector2 currentInputRaw;

	// Token: 0x04000187 RID: 391
	private float verticalInput;

	// Token: 0x04000188 RID: 392
	private float horizontalInput;

	// Token: 0x04000189 RID: 393
	private float verticalInputRaw;

	// Token: 0x0400018A RID: 394
	private float horizontalInputRaw;

	// Token: 0x0400018B RID: 395
	[Header("Look Parameters")]
	[SerializeField]
	[Range(0.1f, 5f)]
	public float lookSpeedX = 2f;

	// Token: 0x0400018C RID: 396
	[SerializeField]
	[Range(0.1f, 5f)]
	public float lookSpeedY = 2f;

	// Token: 0x0400018D RID: 397
	[SerializeField]
	[Range(0.1f, 5f)]
	public float lookSpeedAim = 0.8f;

	// Token: 0x0400018E RID: 398
	[SerializeField]
	[Range(0.1f, 5f)]
	public float lookSpeedAimNoScope = 2f;

	// Token: 0x0400018F RID: 399
	public bool isScopeAiming;

	// Token: 0x04000190 RID: 400
	[SerializeField]
	[Range(0f, 90f)]
	private float upperLookLimit = 90f;

	// Token: 0x04000191 RID: 401
	[SerializeField]
	[Range(0f, 90f)]
	private float lowerLookLimit = 90f;

	// Token: 0x04000192 RID: 402
	[SerializeField]
	private Vector3 offset = new Vector3(0f, -0.25f, 0f);

	// Token: 0x04000193 RID: 403
	public float rotationX;

	// Token: 0x04000194 RID: 404
	private float rotationZ;

	// Token: 0x04000195 RID: 405
	private Vector2 mouseInput;

	// Token: 0x04000196 RID: 406
	[Space]
	public float killShockWaveStrength = 10f;

	// Token: 0x04000197 RID: 407
	[SerializeField]
	private float saturationSpeed = 20f;

	// Token: 0x04000198 RID: 408
	[Header("Lean Parameters")]
	[SerializeField]
	private Transform leanCamera;

	// Token: 0x04000199 RID: 409
	[SerializeField]
	private float leanSpeed = 8f;

	// Token: 0x0400019A RID: 410
	[SerializeField]
	private float leanLimit = 30f;

	// Token: 0x0400019B RID: 411
	[SerializeField]
	private float constrainSphereRadius = 0.5f;

	// Token: 0x0400019C RID: 412
	private float currentRot;

	// Token: 0x0400019D RID: 413
	[Header("Jumping Parameters")]
	public float jumpForce = 8f;

	// Token: 0x0400019E RID: 414
	[SerializeField]
	private float jumpSlopeForce = 8f;

	// Token: 0x0400019F RID: 415
	[SerializeField]
	private float jumpSlopeDecel = 3f;

	// Token: 0x040001A0 RID: 416
	[SerializeField]
	private float gravity = 30f;

	// Token: 0x040001A1 RID: 417
	[SerializeField]
	private float crouchGravity = 40f;

	// Token: 0x040001A2 RID: 418
	[SerializeField]
	private float jumpGravity = 20f;

	// Token: 0x040001A3 RID: 419
	[HideInInspector]
	public float gravityMultiplier = 1f;

	// Token: 0x040001A4 RID: 420
	[SerializeField]
	private float ladderDetectionLength = 0.5f;

	// Token: 0x040001A5 RID: 421
	[SerializeField]
	private float ladderSpeed = 2f;

	// Token: 0x040001A6 RID: 422
	[SerializeField]
	private float vaultMinimumAngle = 80f;

	// Token: 0x040001A7 RID: 423
	[SerializeField]
	private LayerMask ladderLayer;

	// Token: 0x040001A8 RID: 424
	public LayerMask landLayer;

	// Token: 0x040001A9 RID: 425
	[SerializeField]
	private AudioClip jumpClip;

	// Token: 0x040001AA RID: 426
	[SerializeField]
	private AudioClip wallOutClip;

	// Token: 0x040001AB RID: 427
	[SerializeField]
	private AudioClip teleportClip;

	// Token: 0x040001AC RID: 428
	[SerializeField]
	private AudioClip landClip;

	// Token: 0x040001AD RID: 429
	[SerializeField]
	private AudioClip ceilingHitClip;

	// Token: 0x040001AE RID: 430
	[SerializeField]
	private AudioClip groundSlideClip;

	// Token: 0x040001AF RID: 431
	[SerializeField]
	private AudioClip wallSlideClip;

	// Token: 0x040001B0 RID: 432
	[SerializeField]
	private GameObject jumpDust;

	// Token: 0x040001B1 RID: 433
	[SerializeField]
	private GameObject landDust;

	// Token: 0x040001B2 RID: 434
	private bool prejump;

	// Token: 0x040001B3 RID: 435
	[Header("Crouch Parameters")]
	[SerializeField]
	private float crouchHeight = 1f;

	// Token: 0x040001B4 RID: 436
	[SerializeField]
	private float slideHeight = 0.8f;

	// Token: 0x040001B5 RID: 437
	[SerializeField]
	private float standHeight = 2f;

	// Token: 0x040001B6 RID: 438
	[SerializeField]
	private float crouchingSpeed = 0.3f;

	// Token: 0x040001B7 RID: 439
	[SerializeField]
	private Ease crouchingEase = Ease.Linear;

	// Token: 0x040001B8 RID: 440
	[Header("Slide Parameters")]
	[SerializeField]
	private float walkSlideImpulsion = 2f;

	// Token: 0x040001B9 RID: 441
	[SerializeField]
	private float walkSlideDuration = 20f;

	// Token: 0x040001BA RID: 442
	[SerializeField]
	private float sprintSlideImpulsion = 2f;

	// Token: 0x040001BB RID: 443
	[SerializeField]
	private float sprintSlideDuration = 30f;

	// Token: 0x040001BC RID: 444
	[SerializeField]
	private float slideResetTime = 1.5f;

	// Token: 0x040001BD RID: 445
	[SerializeField]
	private GameObject slideDust;

	// Token: 0x040001BE RID: 446
	[SerializeField]
	private GameObject legRight;

	// Token: 0x040001BF RID: 447
	[SerializeField]
	private GameObject legLeft;

	// Token: 0x040001C0 RID: 448
	[SerializeField]
	private GameObject torso;

	// Token: 0x040001C1 RID: 449
	private bool walkSlide;

	// Token: 0x040001C2 RID: 450
	private bool sprintSlide;

	// Token: 0x040001C3 RID: 451
	[Header("Head Movement")]
	[SerializeField]
	private Transform landBobPivot;

	// Token: 0x040001C4 RID: 452
	[SerializeField]
	private float landRecoverSpeed;

	// Token: 0x040001C5 RID: 453
	[SerializeField]
	private float landBobAmount;

	// Token: 0x040001C6 RID: 454
	[SerializeField]
	private float landBobDuration;

	// Token: 0x040001C7 RID: 455
	[SerializeField]
	private Ease landBobEase;

	// Token: 0x040001C8 RID: 456
	[Header("Headbob Parameters")]
	[SerializeField]
	private float walkBobSpeed = 14f;

	// Token: 0x040001C9 RID: 457
	[SerializeField]
	private float walkBobAmount = 0.05f;

	// Token: 0x040001CA RID: 458
	[SerializeField]
	private float sprintBobSpeed = 18f;

	// Token: 0x040001CB RID: 459
	[SerializeField]
	private float sprintBobAmount = 0.11f;

	// Token: 0x040001CC RID: 460
	[SerializeField]
	private float crouchBobSpeed = 8f;

	// Token: 0x040001CD RID: 461
	[SerializeField]
	private float crouchBobAmount = 0.025f;

	// Token: 0x040001CE RID: 462
	[SerializeField]
	private float fallBobSpeed = 8f;

	// Token: 0x040001CF RID: 463
	[SerializeField]
	private float fallBobUpSpeed = 2f;

	// Token: 0x040001D0 RID: 464
	[SerializeField]
	private float fallBobAmount = 0.025f;

	// Token: 0x040001D1 RID: 465
	[SerializeField]
	private float fallShakeHeight = 2f;

	// Token: 0x040001D2 RID: 466
	[SerializeField]
	private Vector3 fallShakeForce = new Vector3(-1f, 0.4f, -1f);

	// Token: 0x040001D3 RID: 467
	[SerializeField]
	private float fallShakeDuration = 0.2f;

	// Token: 0x040001D4 RID: 468
	[SerializeField]
	private int fallShakeVibrato = 2;

	// Token: 0x040001D5 RID: 469
	[SerializeField]
	private float fallShakeElasticity = 1f;

	// Token: 0x040001D6 RID: 470
	[SerializeField]
	private Vector3 highFallShakeForce = new Vector3(0f, 0f, -21f);

	// Token: 0x040001D7 RID: 471
	[SerializeField]
	private float highFallShakeDuration = 0.15f;

	// Token: 0x040001D8 RID: 472
	[SerializeField]
	private float highFallShakeRecoverTime = 1f;

	// Token: 0x040001D9 RID: 473
	[SerializeField]
	private float highFallShakeRecoverSpeed = 3f;

	// Token: 0x040001DA RID: 474
	[SerializeField]
	private float highFallShakeHeight = 7f;

	// Token: 0x040001DB RID: 475
	[SerializeField]
	private AudioClip highFallAudioClip;

	// Token: 0x040001DC RID: 476
	[SerializeField]
	private GameObject highFallVfx;

	// Token: 0x040001DD RID: 477
	[SerializeField]
	private float fallAudioLerpSpeed;

	// Token: 0x040001DE RID: 478
	[SerializeField]
	private float fallAudioLerpOutSpeed;

	// Token: 0x040001DF RID: 479
	[SerializeField]
	private float lensDistortionWhenFalling;

	// Token: 0x040001E0 RID: 480
	[SerializeField]
	private float lensDistortionLerpSpeed;

	// Token: 0x040001E1 RID: 481
	[SerializeField]
	private float lensDistortionLerpOutSpeed;

	// Token: 0x040001E2 RID: 482
	private ParticleSystem highFallVfxComponent;

	// Token: 0x040001E3 RID: 483
	private float defaultYPos;

	// Token: 0x040001E4 RID: 484
	[Header("Camera Controller")]
	[SerializeField]
	private float zoomSpeed = 0.3f;

	// Token: 0x040001E5 RID: 485
	[SerializeField]
	public float zoomFOV = 30f;

	// Token: 0x040001E6 RID: 486
	[SerializeField]
	private Ease zoomEase = Ease.Linear;

	// Token: 0x040001E7 RID: 487
	[SerializeField]
	private float runEaseSpeed = 0.3f;

	// Token: 0x040001E8 RID: 488
	[SerializeField]
	private float runFOV = 90f;

	// Token: 0x040001E9 RID: 489
	[SerializeField]
	private Ease slideEase = Ease.Linear;

	// Token: 0x040001EA RID: 490
	[SerializeField]
	private float slideEaseSpeed = 0.3f;

	// Token: 0x040001EB RID: 491
	[SerializeField]
	private float slideFOV = 80f;

	// Token: 0x040001EC RID: 492
	[SerializeField]
	private Ease runSlideEase = Ease.Linear;

	// Token: 0x040001ED RID: 493
	[SerializeField]
	private float runSlideEaseSpeed = 0.3f;

	// Token: 0x040001EE RID: 494
	[SerializeField]
	private float runSlideFOV = 94f;

	// Token: 0x040001EF RID: 495
	[SerializeField]
	private Ease runEase = Ease.Linear;

	// Token: 0x040001F0 RID: 496
	[SerializeField]
	private float tiltAmount = 7f;

	// Token: 0x040001F1 RID: 497
	[SerializeField]
	private float tiltSpeed = 7f;

	// Token: 0x040001F2 RID: 498
	[SerializeField]
	private float slideTiltAmount = 15f;

	// Token: 0x040001F3 RID: 499
	public bool camController = true;

	// Token: 0x040001F4 RID: 500
	public bool isZooming;

	// Token: 0x040001F5 RID: 501
	public bool isAiming;

	// Token: 0x040001F6 RID: 502
	[HideInInspector]
	public float defaultFOV;

	// Token: 0x040001F7 RID: 503
	public bool smoothCam;

	// Token: 0x040001F8 RID: 504
	[Header("Camera mouse incidence")]
	[SerializeField]
	private float rotationAmount = 4f;

	// Token: 0x040001F9 RID: 505
	[SerializeField]
	private float maxRotationAmount = 5f;

	// Token: 0x040001FA RID: 506
	[SerializeField]
	private float smoothRotation = 12f;

	// Token: 0x040001FB RID: 507
	[Header("Footsteps Parameters")]
	[SerializeField]
	private float baseStepSpeed = 0.5f;

	// Token: 0x040001FC RID: 508
	[SerializeField]
	private float crouchStepMultiplier = 1.5f;

	// Token: 0x040001FD RID: 509
	[SerializeField]
	private float sprintStepMultiplier = 0.6f;

	// Token: 0x040001FE RID: 510
	[SerializeField]
	private float ladderStep = 0.75f;

	// Token: 0x040001FF RID: 511
	[SerializeField]
	private float walkStepVolume = 0.75f;

	// Token: 0x04000200 RID: 512
	[SerializeField]
	private AudioClip[] concreteClips;

	// Token: 0x04000201 RID: 513
	[SerializeField]
	private AudioClip[] dallesClips;

	// Token: 0x04000202 RID: 514
	[SerializeField]
	private AudioClip[] betonSolideClips;

	// Token: 0x04000203 RID: 515
	[SerializeField]
	private AudioClip[] betonPleinairClips;

	// Token: 0x04000204 RID: 516
	[SerializeField]
	private AudioClip[] woodClips;

	// Token: 0x04000205 RID: 517
	[SerializeField]
	private AudioClip[] woodSecClips;

	// Token: 0x04000206 RID: 518
	[SerializeField]
	private AudioClip[] dirtClips;

	// Token: 0x04000207 RID: 519
	[SerializeField]
	private AudioClip[] sandClips;

	// Token: 0x04000208 RID: 520
	[SerializeField]
	private AudioClip[] grassClips;

	// Token: 0x04000209 RID: 521
	[SerializeField]
	private AudioClip[] graviersClips;

	// Token: 0x0400020A RID: 522
	[SerializeField]
	private AudioClip[] waterClips;

	// Token: 0x0400020B RID: 523
	[SerializeField]
	private AudioClip[] metalClips;

	// Token: 0x0400020C RID: 524
	[SerializeField]
	private AudioClip[] grilleClips;

	// Token: 0x0400020D RID: 525
	[SerializeField]
	private AudioClip[] pipeClips;

	// Token: 0x0400020E RID: 526
	[SerializeField]
	private AudioClip[] matelasClips;

	// Token: 0x0400020F RID: 527
	[SerializeField]
	private AudioClip[] moquetteClips;

	// Token: 0x04000210 RID: 528
	private float footstepTimer;

	// Token: 0x04000211 RID: 529
	private float ladderStepTimer;

	// Token: 0x04000212 RID: 530
	[Space]
	[SerializeField]
	private AudioClip[] chainClips;

	// Token: 0x04000213 RID: 531
	[SerializeField]
	private AudioClip[] ladderClips;

	// Token: 0x04000214 RID: 532
	[Space]
	[SerializeField]
	private AudioClip[] tauntClip;

	// Token: 0x04000215 RID: 533
	private Vector3 hitPointNormal;

	// Token: 0x04000216 RID: 534
	private Vector3 wallPointNormal;

	// Token: 0x04000217 RID: 535
	public bool IsSliding;

	// Token: 0x04000218 RID: 536
	public bool CanWallJump;

	// Token: 0x04000219 RID: 537
	private string currentwalltag;

	// Token: 0x0400021A RID: 538
	public int wallJumpsCount;

	// Token: 0x0400021B RID: 539
	private bool hitDiagonalCeiling;

	// Token: 0x0400021C RID: 540
	[HideInInspector]
	public float wallSlideLean;

	// Token: 0x0400021D RID: 541
	[SerializeField]
	public Camera playerCamera;

	// Token: 0x0400021E RID: 542
	[SerializeField]
	public GameObject playerCameraHolder;

	// Token: 0x0400021F RID: 543
	[SerializeField]
	private Animator animator;

	// Token: 0x04000220 RID: 544
	[SerializeField]
	private NetworkAnimator networkAnimator;

	// Token: 0x04000221 RID: 545
	public CharacterController characterController;

	// Token: 0x04000222 RID: 546
	private NetworkObject networkObject;

	// Token: 0x04000223 RID: 547
	public SlopeSlide slopeSlideScript;

	// Token: 0x04000224 RID: 548
	public CustomAddForce customForceScript;

	// Token: 0x04000225 RID: 549
	[HideInInspector]
	public PauseManager pauseManager;

	// Token: 0x04000226 RID: 550
	public PlayerPickup playerPickupScript;

	// Token: 0x04000227 RID: 551
	[HideInInspector]
	public PlayerSetup setupScript;

	// Token: 0x04000228 RID: 552
	public CameraShakeConstrains cameraScript;

	// Token: 0x04000229 RID: 553
	private Slope slopeScript;

	// Token: 0x0400022A RID: 554
	[HideInInspector]
	public PostProcessVolume volume;

	// Token: 0x0400022B RID: 555
	[HideInInspector]
	public LensDistortion lensDistortion;

	// Token: 0x0400022C RID: 556
	[HideInInspector]
	public ColorGrading colorGrading;

	// Token: 0x0400022D RID: 557
	[SerializeField]
	private AudioSource slideAudio;

	// Token: 0x0400022E RID: 558
	[SerializeField]
	private NetworkAudioSource networkSlideAudio;

	// Token: 0x0400022F RID: 559
	[SerializeField]
	private AudioSource audio;

	// Token: 0x04000230 RID: 560
	[SerializeField]
	private AudioSource fallAudio;

	// Token: 0x04000231 RID: 561
	[Header("Functionnal Variables")]
	public bool landBool;

	// Token: 0x04000232 RID: 562
	private float landTimer;

	// Token: 0x04000233 RID: 563
	private bool slideEnd;

	// Token: 0x04000234 RID: 564
	private bool jumpSlope;

	// Token: 0x04000235 RID: 565
	private bool onLadder;

	// Token: 0x04000236 RID: 566
	private float aftervaultjumpTimer;

	// Token: 0x04000237 RID: 567
	public float headbobTimer;

	// Token: 0x04000238 RID: 568
	private float slideTimer;

	// Token: 0x04000239 RID: 569
	private float setSpeedTimer;

	// Token: 0x0400023A RID: 570
	private float slideResetTimer;

	// Token: 0x0400023B RID: 571
	private float slideCancelTimer;

	// Token: 0x0400023C RID: 572
	private float slideTime;

	// Token: 0x0400023D RID: 573
	private float coyoteTimer;

	// Token: 0x0400023E RID: 574
	private float fallShakeOldPos;

	// Token: 0x0400023F RID: 575
	private float fallDistance;

	// Token: 0x04000240 RID: 576
	private bool crouchPress;

	// Token: 0x04000241 RID: 577
	[HideInInspector]
	public bool jumped;

	// Token: 0x04000242 RID: 578
	private bool allJumped;

	// Token: 0x04000243 RID: 579
	public bool onMovingPlatform;

	// Token: 0x04000244 RID: 580
	public bool groundSphereCast;

	// Token: 0x04000245 RID: 581
	private float tauntTimer;

	// Token: 0x04000246 RID: 582
	private const float TauntObserverRateLimit = 0.2f;

	// Token: 0x04000247 RID: 583
	private float nextTauntObserverPlayTime;

	// Token: 0x04000248 RID: 584
	[HideInInspector]
	public bool slopeSlideJumped;

	// Token: 0x04000249 RID: 585
	[Header("Raycasts")]
	public bool shortfrontRay;

	// Token: 0x0400024A RID: 586
	public bool vaulRayDown;

	// Token: 0x0400024B RID: 587
	public bool vaulRayUp;

	// Token: 0x0400024C RID: 588
	public bool vaultRayUpShort;

	// Token: 0x0400024D RID: 589
	private bool steepSlideForward;

	// Token: 0x0400024E RID: 590
	private bool steepSlideBackward;

	// Token: 0x0400024F RID: 591
	public bool downRay;

	// Token: 0x04000250 RID: 592
	private bool animDownRay;

	// Token: 0x04000251 RID: 593
	private bool slideDownRay;

	// Token: 0x04000252 RID: 594
	private bool upSphere;

	// Token: 0x04000253 RID: 595
	private bool ladderRay;

	// Token: 0x04000254 RID: 596
	[Header("Slope Parameters")]
	[SerializeField]
	private float slopeForce;

	// Token: 0x04000255 RID: 597
	[SerializeField]
	private float slopeForceRayLength;

	// Token: 0x04000256 RID: 598
	private bool flymode;

	// Token: 0x04000257 RID: 599
	public static FirstPersonController instance;

	// Token: 0x04000258 RID: 600
	private VerletSpring[] physCables;

	// Token: 0x04000259 RID: 601
	private SetPlayerVolume playerVolume;

	// Token: 0x0400025A RID: 602
	private TextMeshProUGUI speedometer;

	// Token: 0x0400025B RID: 603
	public bool sprintToggle;

	// Token: 0x0400025C RID: 604
	public bool aimToggle;

	// Token: 0x0400025D RID: 605
	public bool leanToggle;

	// Token: 0x0400025E RID: 606
	public bool crouchToggle;

	// Token: 0x0400025F RID: 607
	public bool reverseSprintBind;

	// Token: 0x04000260 RID: 608
	public bool invertX;

	// Token: 0x04000261 RID: 609
	public bool invertY;

	// Token: 0x04000262 RID: 610
	private bool funcSprint;

	// Token: 0x04000263 RID: 611
	private bool funcSprintTrigger;

	// Token: 0x04000264 RID: 612
	private bool isLeaningLeft;

	// Token: 0x04000265 RID: 613
	private bool isLeaningRight;

	// Token: 0x04000266 RID: 614
	private bool funcLeanRightTrigger;

	// Token: 0x04000267 RID: 615
	private bool funcLeanLeftTrigger;

	// Token: 0x04000268 RID: 616
	private bool funcAim;

	// Token: 0x04000269 RID: 617
	private bool funcInvertX;

	// Token: 0x0400026A RID: 618
	private bool funcInvertY;

	// Token: 0x0400026B RID: 619
	private float distToRunFov;

	// Token: 0x0400026C RID: 620
	private float distToSlideFov;

	// Token: 0x0400026D RID: 621
	private float distToRunSlideFov;

	// Token: 0x0400026E RID: 622
	private bool safeDeathFalling;

	// Token: 0x0400026F RID: 623
	private float dmgZoneTimer;

	// Token: 0x04000270 RID: 624
	private float tempSetSpeed;

	// Token: 0x04000271 RID: 625
	private Vector3 dirForward;

	// Token: 0x04000272 RID: 626
	private Vector3 dirRight;

	// Token: 0x04000273 RID: 627
	[SerializeField]
	private Transform legsPivot;

	// Token: 0x04000274 RID: 628
	private float legsRotation;

	// Token: 0x04000275 RID: 629
	private bool camWall;

	// Token: 0x04000276 RID: 630
	private bool camWallExit;

	// Token: 0x04000277 RID: 631
	private Quaternion wallExitRot;

	// Token: 0x04000278 RID: 632
	private bool crouchExit;

	// Token: 0x04000279 RID: 633
	private bool prejumpLand;

	// Token: 0x0400027A RID: 634
	private bool activateFallAudio;

	// Token: 0x0400027B RID: 635
	public bool startOfRound;

	// Token: 0x0400027C RID: 636
	private bool isSlideSprinting;

	// Token: 0x0400027D RID: 637
	private Collider[] ladderColliders;

	// Token: 0x0400027E RID: 638
	private string groundTag;

	// Token: 0x0400027F RID: 639
	private bool rightHeadCast;

	// Token: 0x04000280 RID: 640
	private bool leftHeadCast;

	// Token: 0x04000281 RID: 641
	public bool addingForce;

	// Token: 0x04000282 RID: 642
	public Vector3 forceAdded;

	// Token: 0x04000283 RID: 643
	public Vector3 force;

	// Token: 0x04000284 RID: 644
	public float forceFactor;

	// Token: 0x04000285 RID: 645
	public float initforceFactor;

	// Token: 0x04000286 RID: 646
	public float forceSpeed = 30f;

	// Token: 0x04000287 RID: 647
	public float tempforceSpeed;

	// Token: 0x04000288 RID: 648
	[Range(0f, 100f)]
	public float deceleration = 1f;

	// Token: 0x04000289 RID: 649
	public Vector3 customForceFinal;

	// Token: 0x0400028A RID: 650
	private Vector3 bforcefinal;

	// Token: 0x0400028B RID: 651
	private Vector3 bdirection;

	// Token: 0x0400028C RID: 652
	private float bfactor;

	// Token: 0x0400028D RID: 653
	private float bdecel;

	// Token: 0x0400028E RID: 654
	private bool bstop;

	// Token: 0x0400028F RID: 655
	private bool bgroundStop;

	// Token: 0x04000290 RID: 656
	private bool baircontrol = true;

	// Token: 0x04000291 RID: 657
	private float btimer;

	// Token: 0x04000292 RID: 658
	private Settings settings;

	// Token: 0x04000293 RID: 659
	public bool vault;

	// Token: 0x04000294 RID: 660
	private bool vaultActivate;

	// Token: 0x04000295 RID: 661
	private bool roundHasStarted;

	// Token: 0x04000296 RID: 662
	private bool entered;

	// Token: 0x04000297 RID: 663
	[SerializeField]
	private float movingPlatformEjectForce = 2f;

	// Token: 0x04000298 RID: 664
	[SerializeField]
	private VoiceStream vstream;

	// Token: 0x04000299 RID: 665
	[SerializeField]
	private VoiceRecorder vstreamRecorder;

	// Token: 0x0400029A RID: 666
	public MatchPoitnsHUD matchPoitnsHUD;

	// Token: 0x0400029B RID: 667
	public SyncVar<bool> syncVar___canMove;

	// Token: 0x0400029C RID: 668
	private bool dll;

	// Token: 0x0400029D RID: 669
	private bool dll;
}
