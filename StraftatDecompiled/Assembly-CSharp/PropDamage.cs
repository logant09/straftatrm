using System;
using FishNet.Object;
using UnityEngine;

// Token: 0x0200007D RID: 125
public class PropDamage : NetworkBehaviour
{
	// Token: 0x0600053D RID: 1341 RVA: 0x00022F2C File Offset: 0x0002112C
	public void Damage()
	{
		this.index++;
		if (this.index >= this.states.Length)
		{
			return;
		}
		base.GetComponent<AudioSource>().PlayOneShot(this.hitClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.hitClips.Length))]);
		this.states[this.index - 1].SetActive(false);
		this.states[this.index].SetActive(true);
	}

	// Token: 0x0600053F RID: 1343 RVA: 0x00022FA6 File Offset: 0x000211A6
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_PropDamage_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_PropDamage_Assembly-CSharp.dll = true;
	}

	// Token: 0x06000540 RID: 1344 RVA: 0x00022FB9 File Offset: 0x000211B9
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_PropDamage_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_PropDamage_Assembly-CSharp.dll = true;
	}

	// Token: 0x06000541 RID: 1345 RVA: 0x00022FCC File Offset: 0x000211CC
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000542 RID: 1346 RVA: 0x00022FCC File Offset: 0x000211CC
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000543 RID: 1347 RVA: 0x000023BA File Offset: 0x000005BA
	public virtual void Awake___UserLogic()
	{
	}

	// Token: 0x0400052D RID: 1325
	[SerializeField]
	private GameObject[] states;

	// Token: 0x0400052E RID: 1326
	[SerializeField]
	private AudioClip[] hitClips;

	// Token: 0x0400052F RID: 1327
	private int index;

	// Token: 0x04000530 RID: 1328
	private bool dll;

	// Token: 0x04000531 RID: 1329
	private bool dll;
}
