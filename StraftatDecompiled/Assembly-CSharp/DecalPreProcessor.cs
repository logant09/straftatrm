using System;
using ch.sycoforge.Decal;
using UnityEngine;

// Token: 0x02000181 RID: 385
[RequireComponent(typeof(EasyDecal))]
public class DecalPreProcessor : MonoBehaviour
{
	// Token: 0x06001099 RID: 4249 RVA: 0x0006AE78 File Offset: 0x00069078
	private void Awake()
	{
		base.GetComponent<EasyDecal>().Distance = UnityEngine.Random.Range(0.0001f, 0.001f);
	}
}
