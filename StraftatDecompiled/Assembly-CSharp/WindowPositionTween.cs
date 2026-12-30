using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020001B0 RID: 432
public class WindowPositionTween : MonoBehaviour
{
	// Token: 0x06001164 RID: 4452 RVA: 0x0006F668 File Offset: 0x0006D868
	private void Update()
	{
		if (this.options)
		{
			SceneManager.GetActiveScene().name != "MainMenu";
		}
		if (SceneManager.GetActiveScene().name != "MainMenu")
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Escape) || Input.GetButtonDown("Menu"))
		{
			if (PauseManager.Instance.gamepad)
			{
				if (this.panel.activeSelf)
				{
					PauseManager.Instance.ChangeSelectedItem(this.optionsButton);
				}
				else
				{
					PauseManager.Instance.ChangeSelectedItem(this.resumeButton);
				}
			}
			this.panel.SetActive(!this.panel.activeSelf);
		}
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x0006F718 File Offset: 0x0006D918
	public void ChangeWindowState()
	{
		base.transform.DOKill(false);
		if (base.transform.localScale == Vector3.zero)
		{
			base.transform.localScale = Vector3.one;
			return;
		}
		base.transform.localScale = Vector3.zero;
	}

	// Token: 0x04000FAD RID: 4013
	[SerializeField]
	private GameObject panel;

	// Token: 0x04000FAE RID: 4014
	[SerializeField]
	private GameObject optionsButton;

	// Token: 0x04000FAF RID: 4015
	[SerializeField]
	private GameObject resumeButton;

	// Token: 0x04000FB0 RID: 4016
	[SerializeField]
	private float tweenDuration = 0.2f;

	// Token: 0x04000FB1 RID: 4017
	[SerializeField]
	private Ease easeType;

	// Token: 0x04000FB2 RID: 4018
	[SerializeField]
	private bool options;
}
