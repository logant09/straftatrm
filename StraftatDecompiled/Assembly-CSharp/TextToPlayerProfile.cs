using System;
using TMPro;
using UnityEngine;

// Token: 0x0200015F RID: 351
public class TextToPlayerProfile : MonoBehaviour
{
	// Token: 0x06000FBC RID: 4028 RVA: 0x00066ADF File Offset: 0x00064CDF
	private void Start()
	{
		base.GetComponent<TextMeshProUGUI>().text = PlayerNameGradientManager.Instance.GetPersonaName() + "'s lobby";
	}
}
