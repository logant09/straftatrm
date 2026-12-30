using System;
using TMPro;
using UnityEngine;

// Token: 0x02000163 RID: 355
public class TutorialText : MonoBehaviour
{
	// Token: 0x06000FC9 RID: 4041 RVA: 0x00066C00 File Offset: 0x00064E00
	private void Start()
	{
		this.initScale = base.transform.localScale;
		base.transform.localScale = new Vector3(-this.initScale.x, this.initScale.y, this.initScale.z);
		this.text = base.GetComponent<TMP_Text>();
	}

	// Token: 0x06000FCA RID: 4042 RVA: 0x00066C5C File Offset: 0x00064E5C
	private void Update()
	{
		if (this.target == null && GameObject.FindGameObjectWithTag("Player") != null)
		{
			this.target = GameObject.FindGameObjectWithTag("Player").transform;
		}
		if (this.target == null)
		{
			return;
		}
		Vector3 worldPosition = new Vector3(this.target.position.x, base.transform.position.y, this.target.position.z);
		base.transform.LookAt(worldPosition);
		Color color = new Color(this.text.color.r, this.text.color.g, this.text.color.b, Mathf.Lerp(0f, 1f, 1f - (Vector3.Distance(this.target.position, base.transform.position) - this.minDistance) / this.maxDistance));
		this.text.color = color;
	}

	// Token: 0x04000E16 RID: 3606
	[SerializeField]
	private float maxDistance = 8f;

	// Token: 0x04000E17 RID: 3607
	[SerializeField]
	private float minDistance = 5f;

	// Token: 0x04000E18 RID: 3608
	private Transform target;

	// Token: 0x04000E19 RID: 3609
	private TMP_Text text;

	// Token: 0x04000E1A RID: 3610
	private Vector3 initScale;
}
