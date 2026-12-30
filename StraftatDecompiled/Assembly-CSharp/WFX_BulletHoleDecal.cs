using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200019B RID: 411
[RequireComponent(typeof(MeshFilter))]
public class WFX_BulletHoleDecal : MonoBehaviour
{
	// Token: 0x06001103 RID: 4355 RVA: 0x0006D63C File Offset: 0x0006B83C
	private void Awake()
	{
		this.color = base.GetComponent<Renderer>().material.GetColor("_TintColor");
		this.orgAlpha = this.color.a;
	}

	// Token: 0x06001104 RID: 4356 RVA: 0x0006D66C File Offset: 0x0006B86C
	private void OnEnable()
	{
		int num = UnityEngine.Random.Range(0, (int)(this.frames.x * this.frames.y));
		int num2 = (int)((float)num % this.frames.x);
		int num3 = (int)((float)num / this.frames.y);
		Vector2[] array = new Vector2[4];
		for (int i = 0; i < 4; i++)
		{
			array[i].x = (WFX_BulletHoleDecal.quadUVs[i].x + (float)num2) * (1f / this.frames.x);
			array[i].y = (WFX_BulletHoleDecal.quadUVs[i].y + (float)num3) * (1f / this.frames.y);
		}
		base.GetComponent<MeshFilter>().mesh.uv = array;
		if (this.randomRotation)
		{
			base.transform.Rotate(0f, 0f, UnityEngine.Random.Range(0f, 360f), Space.Self);
		}
		this.life = this.lifetime;
		this.fadeout = this.life * (this.fadeoutpercent / 100f);
		this.color.a = this.orgAlpha;
		base.GetComponent<Renderer>().material.SetColor("_TintColor", this.color);
		base.StopAllCoroutines();
		base.StartCoroutine("holeUpdate");
	}

	// Token: 0x06001105 RID: 4357 RVA: 0x0006D7CC File Offset: 0x0006B9CC
	private IEnumerator holeUpdate()
	{
		while (this.life > 0f)
		{
			this.life -= Time.deltaTime;
			if (this.life <= this.fadeout)
			{
				this.color.a = Mathf.Lerp(0f, this.orgAlpha, this.life / this.fadeout);
				base.GetComponent<Renderer>().material.SetColor("_TintColor", this.color);
			}
			yield return null;
		}
		yield break;
	}

	// Token: 0x04000F4B RID: 3915
	private static Vector2[] quadUVs = new Vector2[]
	{
		new Vector2(0f, 0f),
		new Vector2(0f, 1f),
		new Vector2(1f, 0f),
		new Vector2(1f, 1f)
	};

	// Token: 0x04000F4C RID: 3916
	public float lifetime = 10f;

	// Token: 0x04000F4D RID: 3917
	public float fadeoutpercent = 80f;

	// Token: 0x04000F4E RID: 3918
	public Vector2 frames;

	// Token: 0x04000F4F RID: 3919
	public bool randomRotation;

	// Token: 0x04000F50 RID: 3920
	public bool deactivate;

	// Token: 0x04000F51 RID: 3921
	private float life;

	// Token: 0x04000F52 RID: 3922
	private float fadeout;

	// Token: 0x04000F53 RID: 3923
	private Color color;

	// Token: 0x04000F54 RID: 3924
	private float orgAlpha;
}
