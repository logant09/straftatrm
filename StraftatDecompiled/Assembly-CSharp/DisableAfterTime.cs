using System;
using System.Collections;
using UnityEngine;

// Token: 0x020000CC RID: 204
public class DisableAfterTime : MonoBehaviour
{
	// Token: 0x06000B1F RID: 2847 RVA: 0x0004FB09 File Offset: 0x0004DD09
	private void Start()
	{
		base.StartCoroutine(this.DisableTimer());
	}

	// Token: 0x06000B20 RID: 2848 RVA: 0x0004FB18 File Offset: 0x0004DD18
	private IEnumerator DisableTimer()
	{
		yield return new WaitForSeconds(this.time);
		base.transform.localScale = Vector3.one;
		base.gameObject.SetActive(false);
		yield break;
	}

	// Token: 0x06000B21 RID: 2849 RVA: 0x000023BA File Offset: 0x000005BA
	private void Update()
	{
	}

	// Token: 0x04000994 RID: 2452
	[SerializeField]
	private float time;
}
