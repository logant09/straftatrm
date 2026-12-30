using System;
using UnityEngine;

// Token: 0x02000190 RID: 400
public class CFX_Demo_Translate : MonoBehaviour
{
	// Token: 0x060010C2 RID: 4290 RVA: 0x0006BA9C File Offset: 0x00069C9C
	private void Start()
	{
		this.dir = new Vector3(UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(0f, 360f));
		this.dir.Scale(this.rotation);
		base.transform.localEulerAngles = this.dir;
	}

	// Token: 0x060010C3 RID: 4291 RVA: 0x0006BB03 File Offset: 0x00069D03
	private void Update()
	{
		base.transform.Translate(this.axis * this.speed * Time.deltaTime, Space.Self);
	}

	// Token: 0x04000EF7 RID: 3831
	public float speed = 30f;

	// Token: 0x04000EF8 RID: 3832
	public Vector3 rotation = Vector3.forward;

	// Token: 0x04000EF9 RID: 3833
	public Vector3 axis = Vector3.forward;

	// Token: 0x04000EFA RID: 3834
	public bool gravity;

	// Token: 0x04000EFB RID: 3835
	private Vector3 dir;
}
