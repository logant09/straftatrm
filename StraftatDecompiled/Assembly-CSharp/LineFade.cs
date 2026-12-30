using System;
using UnityEngine;

// Token: 0x0200001A RID: 26
public class LineFade : MonoBehaviour
{
	// Token: 0x060000AF RID: 175 RVA: 0x000055ED File Offset: 0x000037ED
	private void Start()
	{
		this.lr = base.GetComponent<LineRenderer>();
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x000055FC File Offset: 0x000037FC
	private void Update()
	{
		this.color.a = Mathf.Lerp(this.color.a, 0f, Time.deltaTime * this.speed);
		this.lr.startColor = this.color;
		this.lr.endColor = this.color;
		if (this.decreaseInSize)
		{
			this.lr.SetPosition(this.lr.positionCount - 1, Vector3.Lerp(this.lr.GetPosition(this.lr.positionCount - 1), this.lr.GetPosition(0), Time.deltaTime * this.decreaseInSizeSpeed));
		}
	}

	// Token: 0x040000A3 RID: 163
	public Color color;

	// Token: 0x040000A4 RID: 164
	public bool decreaseInSize;

	// Token: 0x040000A5 RID: 165
	public float decreaseInSizeSpeed;

	// Token: 0x040000A6 RID: 166
	public float speed = 10f;

	// Token: 0x040000A7 RID: 167
	private LineRenderer lr;
}
