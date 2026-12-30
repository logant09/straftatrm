using System;
using UnityEngine;

// Token: 0x02000094 RID: 148
public class LineRendererEffect : MonoBehaviour
{
	// Token: 0x06000612 RID: 1554 RVA: 0x0002688B File Offset: 0x00024A8B
	private void Awake()
	{
		this.line = base.GetComponent<LineRenderer>();
	}

	// Token: 0x06000613 RID: 1555 RVA: 0x00026899 File Offset: 0x00024A99
	private void Update()
	{
		this.timer -= Time.deltaTime;
		if (this.timer < 0f)
		{
			this.line.startColor == this.colorOne;
		}
	}

	// Token: 0x040005DB RID: 1499
	private LineRenderer line;

	// Token: 0x040005DC RID: 1500
	[SerializeField]
	private Color colorOne;

	// Token: 0x040005DD RID: 1501
	[SerializeField]
	private Color colorTwo;

	// Token: 0x040005DE RID: 1502
	private float timer;
}
