using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

// Token: 0x02000050 RID: 80
public class BabbdiPostProcess : MonoBehaviour
{
	// Token: 0x060003A0 RID: 928 RVA: 0x0001BD04 File Offset: 0x00019F04
	private void Start()
	{
		if (SceneManager.GetActiveScene().name != "Babbdi")
		{
			return;
		}
		this.colorfulFog.enabled = true;
		this.weaponCam.enabled = false;
		this.volume.enabled = false;
	}

	// Token: 0x040003F8 RID: 1016
	[SerializeField]
	private ColorfulFog colorfulFog;

	// Token: 0x040003F9 RID: 1017
	[SerializeField]
	private PostProcessVolume volume;

	// Token: 0x040003FA RID: 1018
	[SerializeField]
	private PostProcessVolume weaponCam;
}
