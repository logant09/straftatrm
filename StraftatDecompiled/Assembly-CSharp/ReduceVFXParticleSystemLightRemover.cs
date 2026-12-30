using System;
using UnityEngine;

// Token: 0x020000D0 RID: 208
public class ReduceVFXParticleSystemLightRemover : MonoBehaviour
{
	// Token: 0x06000B2D RID: 2861 RVA: 0x0004FDB8 File Offset: 0x0004DFB8
	private void Awake()
	{
		if (!Settings.Instance.reduceVFX)
		{
			return;
		}
		ParticleSystem[] array = this.particles;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].lights.enabled = false;
		}
	}

	// Token: 0x04000999 RID: 2457
	[SerializeField]
	private ParticleSystem[] particles;
}
