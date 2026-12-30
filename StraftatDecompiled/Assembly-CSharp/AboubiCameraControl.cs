using System;
using UnityEngine;

// Token: 0x02000147 RID: 327
public class AboubiCameraControl : MonoBehaviour
{
	// Token: 0x06000F50 RID: 3920 RVA: 0x00065295 File Offset: 0x00063495
	private void Start()
	{
		this.pauseManager = PauseManager.Instance;
	}

	// Token: 0x06000F51 RID: 3921 RVA: 0x000652A4 File Offset: 0x000634A4
	private void Update()
	{
		if (this.cam.enabled != (this.pauseManager.inMainMenu || this.pauseManager.tabScreen.activeSelf))
		{
			this.cam.enabled = (this.pauseManager.inMainMenu || this.pauseManager.tabScreen.activeSelf);
		}
	}

	// Token: 0x04000D85 RID: 3461
	[SerializeField]
	private Camera cam;

	// Token: 0x04000D86 RID: 3462
	private PauseManager pauseManager;
}
