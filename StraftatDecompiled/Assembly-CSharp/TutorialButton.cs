using System;
using UnityEngine;

// Token: 0x02000162 RID: 354
public class TutorialButton : MonoBehaviour
{
	// Token: 0x06000FC6 RID: 4038 RVA: 0x00066BBF File Offset: 0x00064DBF
	private void Start()
	{
		if (PlayerPrefs.HasKey("tutorialClicked") && PlayerPrefs.GetInt("tutorialClicked") == 1)
		{
			base.gameObject.SetActive(false);
		}
	}

	// Token: 0x06000FC7 RID: 4039 RVA: 0x00066BE6 File Offset: 0x00064DE6
	public void DisableObject()
	{
		PlayerPrefs.SetInt("tutorialClicked", 1);
		base.gameObject.SetActive(false);
	}
}
