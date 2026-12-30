using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000042 RID: 66
public class Screenshake : MonoBehaviour
{
	// Token: 0x06000348 RID: 840 RVA: 0x0001A385 File Offset: 0x00018585
	private void Start()
	{
		this.startingPos = Vector3.zero;
	}

	// Token: 0x06000349 RID: 841 RVA: 0x0001A394 File Offset: 0x00018594
	private void Update()
	{
		this.timer -= Time.deltaTime;
		if (this.start)
		{
			this.timer = this.duration;
			this.start = false;
			base.StartCoroutine(this.Shaking());
		}
		if (this.timer < 0f)
		{
			base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, this.startingPos, 4f * Time.deltaTime);
		}
	}

	// Token: 0x0600034A RID: 842 RVA: 0x0001A414 File Offset: 0x00018614
	private IEnumerator Shaking()
	{
		float elapsedTime = 0f;
		while (elapsedTime < this.duration)
		{
			elapsedTime += Time.deltaTime;
			float d = this.strengthCurve.Evaluate(elapsedTime / this.duration);
			base.transform.localPosition = this.startingPos + UnityEngine.Random.insideUnitSphere * d;
			yield return null;
		}
		base.transform.localPosition = this.startingPos;
		yield break;
	}

	// Token: 0x0400036B RID: 875
	public bool start;

	// Token: 0x0400036C RID: 876
	public float smallFallDuration = 1f;

	// Token: 0x0400036D RID: 877
	public float bigFallDuration = 1f;

	// Token: 0x0400036E RID: 878
	[HideInInspector]
	public float duration = 1f;

	// Token: 0x0400036F RID: 879
	public AnimationCurve smallCurve;

	// Token: 0x04000370 RID: 880
	public AnimationCurve bigCurve;

	// Token: 0x04000371 RID: 881
	[HideInInspector]
	public AnimationCurve strengthCurve;

	// Token: 0x04000372 RID: 882
	private float timer;

	// Token: 0x04000373 RID: 883
	private Vector3 startingPos;
}
