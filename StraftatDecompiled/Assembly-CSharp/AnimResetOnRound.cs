using System;
using FishNet.Component.Transforming;
using UnityEngine;

// Token: 0x0200004E RID: 78
public class AnimResetOnRound : MonoBehaviour
{
	// Token: 0x06000390 RID: 912 RVA: 0x0001BB77 File Offset: 0x00019D77
	private void OnEnable()
	{
		PauseManager.OnRoundStarted += this.StartNewRound;
		PauseManager.OnBeforeSpawn += this.BeforeSpawn;
	}

	// Token: 0x06000391 RID: 913 RVA: 0x0001BB9B File Offset: 0x00019D9B
	private void OnDisable()
	{
		PauseManager.OnRoundStarted -= this.StartNewRound;
		PauseManager.OnBeforeSpawn -= this.BeforeSpawn;
	}

	// Token: 0x06000392 RID: 914 RVA: 0x0001BBBF File Offset: 0x00019DBF
	private void Awake()
	{
		this.animator = base.GetComponent<Animator>();
		this.animator.enabled = false;
	}

	// Token: 0x06000393 RID: 915 RVA: 0x0001BBD9 File Offset: 0x00019DD9
	private void Start()
	{
		if (base.GetComponent<NetworkTransform>() != null)
		{
			base.GetComponent<NetworkTransform>().enabled = false;
		}
		if (SceneMotor.Instance.testMap || PauseManager.Instance.nonSteamworksTransport)
		{
			this.animator.enabled = true;
		}
	}

	// Token: 0x06000394 RID: 916 RVA: 0x0001BC19 File Offset: 0x00019E19
	public void StartNewRound()
	{
		this.animator.enabled = true;
		if (!this.ResetOnRound)
		{
			return;
		}
		this.animator.Rebind();
		this.animator.Update(0f);
	}

	// Token: 0x06000395 RID: 917 RVA: 0x0001BC4B File Offset: 0x00019E4B
	public void BeforeSpawn()
	{
		if (!this.ResetOnRound)
		{
			return;
		}
		this.animator.Rebind();
		this.animator.Update(0f);
		this.animator.enabled = false;
	}

	// Token: 0x040003F2 RID: 1010
	[SerializeField]
	private bool ResetOnRound = true;

	// Token: 0x040003F3 RID: 1011
	private Animator animator;
}
