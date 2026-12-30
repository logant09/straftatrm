using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000153 RID: 339
public class MenuController : MonoBehaviour
{
	// Token: 0x06000F87 RID: 3975 RVA: 0x0006609C File Offset: 0x0006429C
	private void Awake()
	{
		if (MenuController.Instance == null)
		{
			MenuController.Instance = this;
		}
		DepthOfField depthOfField;
		if (this.blurCamera.profile.TryGetSettings<DepthOfField>(out depthOfField))
		{
			this.depth = depthOfField;
		}
	}

	// Token: 0x06000F88 RID: 3976 RVA: 0x000660D7 File Offset: 0x000642D7
	private void Start()
	{
		this.depth.enabled.value = false;
	}

	// Token: 0x06000F89 RID: 3977 RVA: 0x000023BA File Offset: 0x000005BA
	private void Update()
	{
	}

	// Token: 0x06000F8A RID: 3978 RVA: 0x000660EA File Offset: 0x000642EA
	public void OpenGame()
	{
		if (this.startMenu.activeSelf)
		{
			SoundManager.Instance.PlaySound(this.openingClip);
		}
		this.ActivateMenu(this.playMenu);
	}

	// Token: 0x06000F8B RID: 3979 RVA: 0x00066118 File Offset: 0x00064318
	public void ActivateMenu(GameObject menu)
	{
		SoundManager.Instance.SetHighpass = false;
		SoundManager.Instance.SetLowpass = false;
		this.depth.enabled.value = true;
		this.mapsMenu.SetActive(false);
		this.hatsMenu.SetActive(false);
		this.playMenu.SetActive(false);
		this.statsMenu.SetActive(false);
		this.progressMenu.SetActive(false);
		this.startMenu.SetActive(false);
		this.buttonBar.SetActive(true);
		this.hud.SetActive(true);
		menu.SetActive(true);
		if (menu == this.playMenu)
		{
			this.backButton.SetActive(false);
			this.startScreenButton.SetActive(true);
		}
		else
		{
			this.backButton.SetActive(true);
			this.startScreenButton.SetActive(false);
		}
		if (menu == this.mapsMenu)
		{
			MapsManager.Instance.OpenFirstPlaylist();
		}
		if (menu == this.mapsMenu)
		{
			SoundManager.Instance.SetHighpass = true;
		}
		if (menu == this.hatsMenu)
		{
			SoundManager.Instance.SetLowpass = true;
		}
	}

	// Token: 0x06000F8C RID: 3980 RVA: 0x00066240 File Offset: 0x00064440
	public void OpenStartMenu()
	{
		this.mapsMenu.SetActive(false);
		this.hatsMenu.SetActive(false);
		this.playMenu.SetActive(false);
		this.statsMenu.SetActive(false);
		this.progressMenu.SetActive(false);
		this.startMenu.SetActive(true);
		this.buttonBar.SetActive(false);
		this.hud.SetActive(false);
		this.depth.enabled.value = false;
		PauseManager.Instance.ChangeSelectedItem(this.PlayButton);
	}

	// Token: 0x04000DDA RID: 3546
	[SerializeField]
	private PostProcessVolume blurCamera;

	// Token: 0x04000DDB RID: 3547
	[SerializeField]
	private DepthOfField depth;

	// Token: 0x04000DDC RID: 3548
	[SerializeField]
	private GameObject mapsMenu;

	// Token: 0x04000DDD RID: 3549
	public GameObject hatsMenu;

	// Token: 0x04000DDE RID: 3550
	public GameObject playMenu;

	// Token: 0x04000DDF RID: 3551
	[SerializeField]
	private GameObject statsMenu;

	// Token: 0x04000DE0 RID: 3552
	[SerializeField]
	private GameObject progressMenu;

	// Token: 0x04000DE1 RID: 3553
	public GameObject startMenu;

	// Token: 0x04000DE2 RID: 3554
	[SerializeField]
	private GameObject buttonBar;

	// Token: 0x04000DE3 RID: 3555
	[SerializeField]
	private GameObject hud;

	// Token: 0x04000DE4 RID: 3556
	[SerializeField]
	private AudioClip openingClip;

	// Token: 0x04000DE5 RID: 3557
	[Space]
	[SerializeField]
	private GameObject backButton;

	// Token: 0x04000DE6 RID: 3558
	[SerializeField]
	private GameObject startScreenButton;

	// Token: 0x04000DE7 RID: 3559
	public static MenuController Instance;

	// Token: 0x04000DE8 RID: 3560
	[Space]
	[SerializeField]
	private GameObject PlayButton;
}
