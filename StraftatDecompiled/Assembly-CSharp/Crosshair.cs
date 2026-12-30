using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

// Token: 0x020000E9 RID: 233
public class Crosshair : MonoBehaviour
{
	// Token: 0x06000BF7 RID: 3063 RVA: 0x00053731 File Offset: 0x00051931
	private void Awake()
	{
		if (Crosshair.Instance == null)
		{
			Crosshair.Instance = this;
		}
		this.image = base.GetComponent<Image>();
	}

	// Token: 0x06000BF8 RID: 3064 RVA: 0x00053752 File Offset: 0x00051952
	private void Start()
	{
		this.settings = Settings.Instance;
	}

	// Token: 0x06000BF9 RID: 3065 RVA: 0x00053760 File Offset: 0x00051960
	private void Update()
	{
		if (SceneManager.GetActiveScene().name == "MainMenu")
		{
			this.image.sprite = this.invisibleCrosshair;
			this.scopeImage.sprite = this.invisibleCrosshair;
		}
		this.image.enabled = !this.settings.disableCrosshair;
		if (!this.player)
		{
			return;
		}
		Sprite sprite = (!this.player.playerPickupScript.SyncAccessor_hasObjectInHand && !this.player.playerPickupScript.SyncAccessor_hasObjectInLeftHand) ? this.nogunCrosshair : ((this.canScopeAim && this.player.playerPickupScript.SyncAccessor_hasObjectInHand && this.aimCrosshair != null && this.player.isAiming && this.player.zoomFOV < this.settings.normalFovValue - this.aimCrosshairLimit) ? this.invisibleCrosshair : ((this.player.isSprinting || !this.player.safeGrounded) ? this.sprintCrosshair : this.standCrosshair));
		Sprite sprite2 = (this.player.playerPickupScript.SyncAccessor_hasObjectInHand && this.player.gameObject.activeSelf && this.canScopeAim && this.aimCrosshair != null && this.player.isAiming && (this.player.playerCamera.fieldOfView < this.settings.normalFovValue - this.aimCrosshairLimit || this.instantAimLens)) ? this.aimCrosshair : this.invisibleCrosshair;
		if (this.settings.enableFixedCrosshair)
		{
			sprite = ((!this.player.playerPickupScript.SyncAccessor_hasObjectInHand && !this.player.playerPickupScript.SyncAccessor_hasObjectInLeftHand) ? this.fixedCrosshair : ((this.canScopeAim && this.player.playerPickupScript.SyncAccessor_hasObjectInHand && this.aimCrosshair != null && this.player.isAiming && this.player.zoomFOV < this.settings.normalFovValue - this.aimCrosshairLimit) ? this.invisibleCrosshair : ((this.player.isSprinting || !this.player.safeGrounded) ? this.fixedCrosshair : this.fixedCrosshair)));
			if (this.rectTransform.sizeDelta != this.fixedCrosshairSize)
			{
				this.rectTransform.sizeDelta = this.fixedCrosshairSize;
			}
		}
		else if (this.rectTransform.sizeDelta != this.defaultCrosshairSize)
		{
			this.rectTransform.sizeDelta = this.defaultCrosshairSize;
		}
		if (this.image.sprite != sprite)
		{
			this.image.sprite = sprite;
		}
		if (this.scopeImage.sprite != sprite2)
		{
			this.scopeImage.sprite = sprite2;
		}
		if (this.hatObj)
		{
			this.hatObj.SetActive(true);
		}
		if (Camera.main)
		{
			this.image.sprite = this.invisibleCrosshair;
			this.scopeImage.sprite = this.invisibleCrosshair;
		}
	}

	// Token: 0x040009FB RID: 2555
	public RectTransform rectTransform;

	// Token: 0x040009FC RID: 2556
	public static Crosshair Instance;

	// Token: 0x040009FD RID: 2557
	public Image image;

	// Token: 0x040009FE RID: 2558
	public Image scopeImage;

	// Token: 0x040009FF RID: 2559
	public Sprite invisibleCrosshair;

	// Token: 0x04000A00 RID: 2560
	public Sprite nogunCrosshair;

	// Token: 0x04000A01 RID: 2561
	public Sprite standCrosshair;

	// Token: 0x04000A02 RID: 2562
	public Sprite sprintCrosshair;

	// Token: 0x04000A03 RID: 2563
	public Sprite aimCrosshair;

	// Token: 0x04000A04 RID: 2564
	[HideInInspector]
	public Sprite fixedCrosshair;

	// Token: 0x04000A05 RID: 2565
	[HideInInspector]
	public Vector2 fixedCrosshairSize;

	// Token: 0x04000A06 RID: 2566
	private Vector2 defaultCrosshairSize = new Vector2(400f, 400f);

	// Token: 0x04000A07 RID: 2567
	[FormerlySerializedAs("FixedCrosshair")]
	public Sprite defaultFixedCrosshair;

	// Token: 0x04000A08 RID: 2568
	public bool canScopeAim;

	// Token: 0x04000A09 RID: 2569
	public AudioClip headshotHitClip;

	// Token: 0x04000A0A RID: 2570
	[SerializeField]
	private float aimCrosshairLimit = 18f;

	// Token: 0x04000A0B RID: 2571
	public FirstPersonController player;

	// Token: 0x04000A0C RID: 2572
	private Settings settings;

	// Token: 0x04000A0D RID: 2573
	public GameObject hatObj;

	// Token: 0x04000A0E RID: 2574
	public bool instantAimLens;
}
