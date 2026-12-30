using System;
using TMPro;
using UnityEngine;

// Token: 0x02000161 RID: 353
public class TurningGlow : MonoBehaviour
{
	// Token: 0x06000FC3 RID: 4035 RVA: 0x00066B56 File Offset: 0x00064D56
	private void Awake()
	{
		this.c = this.textLabel.color;
	}

	// Token: 0x06000FC4 RID: 4036 RVA: 0x00066B6C File Offset: 0x00064D6C
	private void Update()
	{
		this.glowTimer += Time.deltaTime * this.glowSpeed;
		this.textLabel.fontMaterial.SetFloat(ShaderUtilities.ID_LightAngle, 3f + Mathf.Sin(this.glowTimer) * this.glowAmount);
	}

	// Token: 0x04000E11 RID: 3601
	[SerializeField]
	private TMP_Text textLabel;

	// Token: 0x04000E12 RID: 3602
	private float glowTimer;

	// Token: 0x04000E13 RID: 3603
	public float glowSpeed;

	// Token: 0x04000E14 RID: 3604
	public float glowAmount;

	// Token: 0x04000E15 RID: 3605
	private Color c;
}
