using System;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using LambdaTheDev.NetworkAudioSync;
using UnityEngine;

// Token: 0x02000046 RID: 70
public class SlopeSlide : NetworkBehaviour
{
	// Token: 0x06000358 RID: 856 RVA: 0x0001A6D3 File Offset: 0x000188D3
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000359 RID: 857 RVA: 0x0001A6E8 File Offset: 0x000188E8
	private void Update()
	{
		if (this.controller.isSprinting && (this.controller.isCrouching || this.controller.isSliding))
		{
			this.sprintSlideTrigger = true;
			this.sprintLateTrigger = true;
		}
		this.downRay = Physics.Raycast(base.transform.position, -Vector3.up, out this.slopeHit, 8f, this.controller.landLayer);
		this.isCrouchSlopeSliding = (this.controller.safeGrounded && this.downRay && this.controller.isCrouching && Vector3.Angle(this.slopeHit.normal, Vector3.up) > this.minSlopeAngle && (this.onIce || (!this.controller.isSprinting && this.controller.isSliding) || this.sprintSlideTrigger || this.slopeSlideTrigger2));
		this.speedFactor = Mathf.Clamp(Vector3.Angle(this.slopeHit.normal, Vector3.up), this.firstClamp, this.secondClamp) / (this.secondClamp - this.firstClamp);
		this.walkSpeedFactor = Mathf.Clamp(Vector3.Angle(this.slopeHit.normal, Vector3.up), this.walkFirstClamp, this.walkSecondClamp) / (this.secondClamp - this.firstClamp);
		if (this.isCrouchSlopeSliding)
		{
			this.slopeSlideMove = Vector3.Lerp(this.slopeSlideMove, new Vector3(this.slopeHit.normal.x, -this.slopeHit.normal.y, this.slopeHit.normal.z) * this.speedFactor * this.currentSpeed, this.currentAcceleration * Time.deltaTime);
			this.localSlopeSlideStopTrigger = true;
		}
		else
		{
			this.slopeSlideMove = Vector3.Lerp(new Vector3(this.slopeSlideMove.x, 0f, this.slopeSlideMove.z), Vector3.zero, this.currentDeceleration * Time.deltaTime);
			this.sprintSlideTrigger = false;
			this.slopeSlideTrigger2 = false;
			this.localSlopeSlideTrigger = true;
			this.slopeSlideTrigger = true;
		}
		if (this.onIce && this.controller.safeGrounded)
		{
			this.steepSlopeSlideMove = Vector3.Lerp(this.steepSlopeSlideMove, new Vector3(this.slopeHit.normal.x, 0f, this.slopeHit.normal.z) * Mathf.Lerp(this.minWalkIceSlideSpeed, this.maxWalkIceSlideSpeed, this.walkSpeedFactor), this.currentAcceleration * Time.deltaTime);
		}
		else
		{
			this.steepSlopeSlideMove = Vector3.Lerp(new Vector3(this.steepSlopeSlideMove.x, 0f, this.steepSlopeSlideMove.z), Vector3.zero, this.steepSlopeSlideDeceleration * Time.deltaTime);
		}
		if (!this.controller.isCrouching && !this.onIce)
		{
			this.slopeSlideMove = Vector3.zero;
		}
		if (this.localSlopeSlideTrigger && this.sprintSlideTrigger && this.isCrouchSlopeSliding && this.sprintLateTrigger)
		{
			this.sprintLateTrigger = false;
			this.sprintInTrigger = true;
			this.localSlopeSlideTrigger = false;
			this.slideCancelTimer = 2.1f;
			this.audio.volume = 1f * SoundManager.Instance._effectsSource.volume;
			this.initSoundVolume = this.audio.volume;
			this.SlideAudioPlay();
			this.stopped = true;
		}
		else if (this.localSlopeSlideTrigger && this.isCrouchSlopeSliding && this.sprintLateTrigger)
		{
			this.slopeSlideTrigger2 = true;
			this.sprintLateTrigger = false;
			this.sprintInTrigger = true;
			this.localSlopeSlideTrigger = false;
			this.slideCancelTimer = 2.1f;
			this.audio.volume = 1f * SoundManager.Instance._effectsSource.volume;
			this.initSoundVolume = this.audio.volume;
			this.stopped = true;
		}
		if (this.controller.isCrouching)
		{
			this.crouchOutTrigger = true;
		}
		if (this.crouchOutTrigger && !this.controller.isCrouching && this.audio.volume > 0.1f && this.sprintInTrigger)
		{
			this.initSoundVolume = this.audio.volume;
			this.sprintInTrigger = false;
			this.crouchOutTrigger = false;
			this.slideCancelTimer = 0f;
		}
		this.SlideFadeOut((!this.controller.isCrouching) ? 0.2f : (this.onIce ? this.iceFadeOutTime : (this.onConcrete ? this.concreteFadeOutTime : this.sandFadeOutTime)));
		if (this.localSlopeSlideStopTrigger && !this.isCrouchSlopeSliding)
		{
			this.initSoundVolume = this.audio.volume;
			this.localSlopeSlideStopTrigger = false;
			this.slideCancelTimer = 0f;
		}
		if (this.downRay)
		{
			string tag = this.slopeHit.transform.tag;
			if (tag == "Footsteps/Ice")
			{
				this.onIce = true;
				this.onSuperIce = false;
				this.onSand = false;
				this.onConcrete = false;
				this.currentSpeed = this.iceSpeed;
				this.currentAcceleration = this.iceAcceleration;
				this.currentDeceleration = this.iceDeceleration;
				return;
			}
			if (tag == "Footsteps/SuperIce")
			{
				this.onIce = true;
				this.onSuperIce = true;
				this.onSand = false;
				this.onConcrete = false;
				this.currentSpeed = this.iceSpeed;
				this.currentAcceleration = this.iceAcceleration;
				this.currentDeceleration = this.iceDeceleration;
				return;
			}
			if (tag == "Footsteps/Sand")
			{
				this.onIce = false;
				this.onSuperIce = false;
				this.onSand = true;
				this.onConcrete = false;
				this.currentSpeed = this.sandSpeed;
				this.currentAcceleration = this.sandAcceleration;
				this.currentDeceleration = this.sandDeceleration;
				return;
			}
			this.onIce = false;
			this.onSuperIce = false;
			this.onSand = false;
			this.onConcrete = true;
			this.currentSpeed = this.concreteSpeed;
			this.currentAcceleration = this.concreteAcceleration;
			this.currentDeceleration = this.concreteDeceleration;
		}
	}

	// Token: 0x0600035A RID: 858 RVA: 0x0001AD28 File Offset: 0x00018F28
	private void SlideFadeOut(float _duration)
	{
		this.slideCancelTimer += Time.deltaTime;
		if (this.slideCancelTimer <= _duration)
		{
			this.slideFadeInTimer = 0f;
			this.audio.volume = Mathf.Lerp(this.initSoundVolume, 0f, this.slideCancelTimer / _duration);
		}
		if ((this.audio.volume < 0.05f || (this.slideCancelTimer > 1f && !this.controller.isCrouching)) && this.stopped)
		{
			this.stopped = false;
			this.SlideAudioStop();
		}
	}

	// Token: 0x0600035B RID: 859 RVA: 0x0001ADBF File Offset: 0x00018FBF
	[ServerRpc]
	private void SlideAudioPlay()
	{
		this.RpcWriter___Server_SlideAudioPlay_2166136261();
	}

	// Token: 0x0600035C RID: 860 RVA: 0x0001ADC7 File Offset: 0x00018FC7
	[ServerRpc]
	private void SlideAudioStop()
	{
		this.RpcWriter___Server_SlideAudioStop_2166136261();
	}

	// Token: 0x0600035D RID: 861 RVA: 0x0001ADCF File Offset: 0x00018FCF
	private void OnDisable()
	{
		this.SlideAudioStop();
	}

	// Token: 0x0600035F RID: 863 RVA: 0x0001AEF4 File Offset: 0x000190F4
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_SlopeSlide_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_SlopeSlide_Assembly-CSharp.dll = true;
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_SlideAudioPlay_2166136261));
		base.RegisterServerRpc(1U, new ServerRpcDelegate(this.RpcReader___Server_SlideAudioStop_2166136261));
	}

	// Token: 0x06000360 RID: 864 RVA: 0x0001AF40 File Offset: 0x00019140
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_SlopeSlide_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_SlopeSlide_Assembly-CSharp.dll = true;
	}

	// Token: 0x06000361 RID: 865 RVA: 0x0001AF53 File Offset: 0x00019153
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000362 RID: 866 RVA: 0x0001AF64 File Offset: 0x00019164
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
		base.SendServerRpc(0U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000363 RID: 867 RVA: 0x0001B058 File Offset: 0x00019258
	private void RpcLogic___SlideAudioPlay_2166136261()
	{
		this.networkAudio.Play(0);
	}

	// Token: 0x06000364 RID: 868 RVA: 0x0001B068 File Offset: 0x00019268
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

	// Token: 0x06000365 RID: 869 RVA: 0x0001B09C File Offset: 0x0001929C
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
		base.SendServerRpc(1U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000366 RID: 870 RVA: 0x0001B190 File Offset: 0x00019390
	private void RpcLogic___SlideAudioStop_2166136261()
	{
		this.networkAudio.Stop();
	}

	// Token: 0x06000367 RID: 871 RVA: 0x0001B1A0 File Offset: 0x000193A0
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

	// Token: 0x06000368 RID: 872 RVA: 0x0001B1D1 File Offset: 0x000193D1
	public virtual void Awake___UserLogic()
	{
		this.controller = base.GetComponent<FirstPersonController>();
		this.characterController = base.GetComponent<CharacterController>();
	}

	// Token: 0x04000388 RID: 904
	public Vector3 slopeSlideMove;

	// Token: 0x04000389 RID: 905
	public Vector3 steepSlopeSlideMove;

	// Token: 0x0400038A RID: 906
	public bool isCrouchSlopeSliding;

	// Token: 0x0400038B RID: 907
	public bool isSteepSlopeSliding;

	// Token: 0x0400038C RID: 908
	public bool sliding;

	// Token: 0x0400038D RID: 909
	public bool slopeSlideTrigger;

	// Token: 0x0400038E RID: 910
	public bool slopeSlideTrigger2;

	// Token: 0x0400038F RID: 911
	public bool onIce;

	// Token: 0x04000390 RID: 912
	public bool onSuperIce;

	// Token: 0x04000391 RID: 913
	public bool onSand;

	// Token: 0x04000392 RID: 914
	public bool onConcrete;

	// Token: 0x04000393 RID: 915
	public bool sprintSlideTrigger;

	// Token: 0x04000394 RID: 916
	private FirstPersonController controller;

	// Token: 0x04000395 RID: 917
	private CharacterController characterController;

	// Token: 0x04000396 RID: 918
	private Slope slopeScript;

	// Token: 0x04000397 RID: 919
	[SerializeField]
	private NetworkAudioSource networkAudio;

	// Token: 0x04000398 RID: 920
	[SerializeField]
	private AudioSource audio;

	// Token: 0x04000399 RID: 921
	[SerializeField]
	private AudioClip slideOutClip;

	// Token: 0x0400039A RID: 922
	private bool downRay;

	// Token: 0x0400039B RID: 923
	private RaycastHit slopeHit;

	// Token: 0x0400039C RID: 924
	private RaycastHit slopeHit1;

	// Token: 0x0400039D RID: 925
	private RaycastHit slopeHit2;

	// Token: 0x0400039E RID: 926
	private RaycastHit slopeHit3;

	// Token: 0x0400039F RID: 927
	private RaycastHit slopeHit4;

	// Token: 0x040003A0 RID: 928
	private bool localSlopeSlideTrigger;

	// Token: 0x040003A1 RID: 929
	private bool localSlopeSlideStopTrigger;

	// Token: 0x040003A2 RID: 930
	private float slideTimer;

	// Token: 0x040003A3 RID: 931
	private float slideCancelTimer;

	// Token: 0x040003A4 RID: 932
	private float slideFadeInTimer;

	// Token: 0x040003A5 RID: 933
	private float initSoundVolume;

	// Token: 0x040003A6 RID: 934
	private bool crouchOutTrigger;

	// Token: 0x040003A7 RID: 935
	private bool sprintInTrigger;

	// Token: 0x040003A8 RID: 936
	private bool sprintLateTrigger;

	// Token: 0x040003A9 RID: 937
	public float speedFactor = 0.1f;

	// Token: 0x040003AA RID: 938
	public float walkSpeedFactor = 0.1f;

	// Token: 0x040003AB RID: 939
	public float currentSpeed = 1f;

	// Token: 0x040003AC RID: 940
	public float currentAcceleration = 1f;

	// Token: 0x040003AD RID: 941
	public float currentDeceleration = 1f;

	// Token: 0x040003AE RID: 942
	[SerializeField]
	private float concreteSpeed = 1f;

	// Token: 0x040003AF RID: 943
	[SerializeField]
	private float iceSpeed = 2f;

	// Token: 0x040003B0 RID: 944
	[SerializeField]
	private float minWalkIceSlideSpeed = 2f;

	// Token: 0x040003B1 RID: 945
	[SerializeField]
	private float maxWalkIceSlideSpeed = 4f;

	// Token: 0x040003B2 RID: 946
	[SerializeField]
	private float sandSpeed = 1f;

	// Token: 0x040003B3 RID: 947
	[SerializeField]
	private float concreteFadeOutTime = 2f;

	// Token: 0x040003B4 RID: 948
	[SerializeField]
	private float iceFadeOutTime = 5f;

	// Token: 0x040003B5 RID: 949
	[SerializeField]
	private float sandFadeOutTime = 1.5f;

	// Token: 0x040003B6 RID: 950
	[SerializeField]
	private float concreteAcceleration = 1f;

	// Token: 0x040003B7 RID: 951
	[SerializeField]
	private float iceAcceleration = 1f;

	// Token: 0x040003B8 RID: 952
	[SerializeField]
	private float sandAcceleration = 1f;

	// Token: 0x040003B9 RID: 953
	[SerializeField]
	private float concreteDeceleration;

	// Token: 0x040003BA RID: 954
	[SerializeField]
	private float iceDeceleration;

	// Token: 0x040003BB RID: 955
	[SerializeField]
	private float sandDeceleration;

	// Token: 0x040003BC RID: 956
	[SerializeField]
	private float firstClamp;

	// Token: 0x040003BD RID: 957
	[SerializeField]
	private float secondClamp = 50f;

	// Token: 0x040003BE RID: 958
	[SerializeField]
	private float minSlopeAngle = 13f;

	// Token: 0x040003BF RID: 959
	[SerializeField]
	private float walkFirstClamp = 10f;

	// Token: 0x040003C0 RID: 960
	[SerializeField]
	private float walkSecondClamp = 50f;

	// Token: 0x040003C1 RID: 961
	[SerializeField]
	private float minimumSteepness = 65f;

	// Token: 0x040003C2 RID: 962
	[SerializeField]
	private float steepSlopeSlideSpeed = 6f;

	// Token: 0x040003C3 RID: 963
	[SerializeField]
	private float steepSlopeSlideAcceleration = 4f;

	// Token: 0x040003C4 RID: 964
	[SerializeField]
	private float steepSlopeSlideDeceleration = 1f;

	// Token: 0x040003C5 RID: 965
	private bool stopped;

	// Token: 0x040003C6 RID: 966
	private bool dll;

	// Token: 0x040003C7 RID: 967
	private bool dll;
}
