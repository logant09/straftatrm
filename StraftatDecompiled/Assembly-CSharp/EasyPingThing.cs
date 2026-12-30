using System;
using FishNet;
using TMPro;
using UnityEngine;

// Token: 0x02000015 RID: 21
[RequireComponent(typeof(TextMeshProUGUI))]
public class EasyPingThing : MonoBehaviour
{
	// Token: 0x06000088 RID: 136 RVA: 0x00004BFE File Offset: 0x00002DFE
	private void Awake()
	{
		this.textMesh = base.GetComponent<TextMeshProUGUI>();
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00004C0C File Offset: 0x00002E0C
	private void Update()
	{
		this.textMesh.text = this.prefix + InstanceFinder.TimeManager.RoundTripTime.ToString() + this.suffix;
	}

	// Token: 0x04000090 RID: 144
	[SerializeField]
	private string prefix = "Ping: ";

	// Token: 0x04000091 RID: 145
	[SerializeField]
	private string suffix = " ms";

	// Token: 0x04000092 RID: 146
	private TextMeshProUGUI textMesh;
}
