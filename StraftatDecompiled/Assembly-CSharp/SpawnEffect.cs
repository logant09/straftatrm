using System;
using UnityEngine;

// Token: 0x02000186 RID: 390
public class SpawnEffect : MonoBehaviour
{
	// Token: 0x060010A7 RID: 4263 RVA: 0x0006B210 File Offset: 0x00069410
	private void Start()
	{
		this.shaderProperty = Shader.PropertyToID("_cutoff");
		this._renderer = base.GetComponent<Renderer>();
		this.ps = base.GetComponentInChildren<ParticleSystem>();
		this.ps.main.duration = this.spawnEffectTime;
		this.ps.Play();
	}

	// Token: 0x060010A8 RID: 4264 RVA: 0x0006B26C File Offset: 0x0006946C
	private void Update()
	{
		if (this.timer < this.spawnEffectTime + this.pause)
		{
			this.timer += Time.deltaTime;
		}
		else
		{
			this.ps.Play();
			this.timer = 0f;
		}
		this._renderer.material.SetFloat(this.shaderProperty, this.fadeIn.Evaluate(Mathf.InverseLerp(0f, this.spawnEffectTime, this.timer)));
	}

	// Token: 0x04000EC0 RID: 3776
	public float spawnEffectTime = 2f;

	// Token: 0x04000EC1 RID: 3777
	public float pause = 1f;

	// Token: 0x04000EC2 RID: 3778
	public AnimationCurve fadeIn;

	// Token: 0x04000EC3 RID: 3779
	private ParticleSystem ps;

	// Token: 0x04000EC4 RID: 3780
	private float timer;

	// Token: 0x04000EC5 RID: 3781
	private Renderer _renderer;

	// Token: 0x04000EC6 RID: 3782
	private int shaderProperty;
}
