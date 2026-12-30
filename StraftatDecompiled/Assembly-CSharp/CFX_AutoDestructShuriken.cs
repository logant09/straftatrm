using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000198 RID: 408
[RequireComponent(typeof(ParticleSystem))]
public class CFX_AutoDestructShuriken : MonoBehaviour
{
	// Token: 0x060010F6 RID: 4342 RVA: 0x0006D48C File Offset: 0x0006B68C
	private void OnEnable()
	{
		base.StartCoroutine("CheckIfAlive");
	}

	// Token: 0x060010F7 RID: 4343 RVA: 0x0006D49A File Offset: 0x0006B69A
	private IEnumerator CheckIfAlive()
	{
		do
		{
			yield return new WaitForSeconds(0.5f);
		}
		while (base.GetComponent<ParticleSystem>().IsAlive(true));
		if (this.OnlyDeactivate)
		{
			base.gameObject.SetActive(false);
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		yield break;
	}

	// Token: 0x04000F40 RID: 3904
	public bool OnlyDeactivate;
}
