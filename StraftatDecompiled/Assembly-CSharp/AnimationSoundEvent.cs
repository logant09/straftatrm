using System;
using FishNet.Object;
using UnityEngine;

// Token: 0x0200004F RID: 79
public class AnimationSoundEvent : NetworkBehaviour
{
	// Token: 0x06000397 RID: 919 RVA: 0x0001BC8C File Offset: 0x00019E8C
	private void Start()
	{
		if (base.GetComponent<AudioSource>() != null)
		{
			this.audio = base.GetComponent<AudioSource>();
			return;
		}
		this.audio = base.gameObject.AddComponent<AudioSource>();
	}

	// Token: 0x06000398 RID: 920 RVA: 0x0001BCBA File Offset: 0x00019EBA
	public void PlaySound(int index)
	{
		this.audio.PlayOneShot(this.clips[index]);
	}

	// Token: 0x06000399 RID: 921 RVA: 0x0001BCBA File Offset: 0x00019EBA
	private void PlaySoundObservers(int index)
	{
		this.audio.PlayOneShot(this.clips[index]);
	}

	// Token: 0x0600039B RID: 923 RVA: 0x0001BCCF File Offset: 0x00019ECF
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_AnimationSoundEvent_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_AnimationSoundEvent_Assembly-CSharp.dll = true;
	}

	// Token: 0x0600039C RID: 924 RVA: 0x0001BCE2 File Offset: 0x00019EE2
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_AnimationSoundEvent_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_AnimationSoundEvent_Assembly-CSharp.dll = true;
	}

	// Token: 0x0600039D RID: 925 RVA: 0x0001BCF5 File Offset: 0x00019EF5
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600039E RID: 926 RVA: 0x0001BCF5 File Offset: 0x00019EF5
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600039F RID: 927 RVA: 0x000023BA File Offset: 0x000005BA
	public virtual void Awake___UserLogic()
	{
	}

	// Token: 0x040003F4 RID: 1012
	private AudioSource audio;

	// Token: 0x040003F5 RID: 1013
	[SerializeField]
	private AudioClip[] clips;

	// Token: 0x040003F6 RID: 1014
	private bool dll;

	// Token: 0x040003F7 RID: 1015
	private bool dll;
}
