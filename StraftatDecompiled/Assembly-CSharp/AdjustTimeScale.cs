using System;
using TMPro;
using UnityEngine;

// Token: 0x02000188 RID: 392
public class AdjustTimeScale : MonoBehaviour
{
	// Token: 0x060010AB RID: 4267 RVA: 0x0006B32F File Offset: 0x0006952F
	private void Start()
	{
		this.textMesh = base.GetComponent<TextMeshProUGUI>();
	}

	// Token: 0x060010AC RID: 4268 RVA: 0x0006B340 File Offset: 0x00069540
	private void Update()
	{
		if (Input.GetAxis("Mouse ScrollWheel") > 0f)
		{
			if (Time.timeScale < 1f)
			{
				Time.timeScale += 0.1f;
			}
			Time.fixedDeltaTime = 0.02f * Time.timeScale;
			if (this.textMesh != null)
			{
				this.textMesh.text = "Time Scale : " + Math.Round((double)Time.timeScale, 2).ToString();
				return;
			}
		}
		else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
		{
			if (Time.timeScale >= 0.2f)
			{
				Time.timeScale -= 0.1f;
			}
			Time.fixedDeltaTime = 0.02f * Time.timeScale;
			if (this.textMesh != null)
			{
				this.textMesh.text = "Time Scale : " + Math.Round((double)Time.timeScale, 2).ToString();
			}
		}
	}

	// Token: 0x060010AD RID: 4269 RVA: 0x0006B439 File Offset: 0x00069639
	private void OnApplicationQuit()
	{
		Time.timeScale = 1f;
		Time.fixedDeltaTime = 0.02f;
	}

	// Token: 0x04000ECB RID: 3787
	private TextMeshProUGUI textMesh;
}
