using System;
using FishNet.Object;
using UnityEngine;

// Token: 0x02000047 RID: 71
public class Suppression : NetworkBehaviour
{
	// Token: 0x06000369 RID: 873 RVA: 0x0001B1EB File Offset: 0x000193EB
	private void Start()
	{
		this.audio = base.GetComponent<AudioSource>();
	}

	// Token: 0x0600036A RID: 874 RVA: 0x0001B1F9 File Offset: 0x000193F9
	public void SuppressionTrigger()
	{
		if (base.IsOwner)
		{
			this.audio.PlayOneShot(this.supClip[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.supClip.Length))]);
			this.camPP.TrigSup();
		}
	}

	// Token: 0x0600036C RID: 876 RVA: 0x0001B234 File Offset: 0x00019434
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_Suppression_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_Suppression_Assembly-CSharp.dll = true;
	}

	// Token: 0x0600036D RID: 877 RVA: 0x0001B247 File Offset: 0x00019447
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_Suppression_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_Suppression_Assembly-CSharp.dll = true;
	}

	// Token: 0x0600036E RID: 878 RVA: 0x0001B25A File Offset: 0x0001945A
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600036F RID: 879 RVA: 0x0001B25A File Offset: 0x0001945A
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000370 RID: 880 RVA: 0x000023BA File Offset: 0x000005BA
	public virtual void Awake___UserLogic()
	{
	}

	// Token: 0x040003C8 RID: 968
	private AudioSource audio;

	// Token: 0x040003C9 RID: 969
	[SerializeField]
	private AudioClip[] supClip;

	// Token: 0x040003CA RID: 970
	[SerializeField]
	private CameraEffect camPP;

	// Token: 0x040003CB RID: 971
	private bool dll;

	// Token: 0x040003CC RID: 972
	private bool dll;
}
