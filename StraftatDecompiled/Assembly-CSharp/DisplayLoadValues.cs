using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

// Token: 0x0200014C RID: 332
public class DisplayLoadValues : MonoBehaviour
{
	// Token: 0x06000F64 RID: 3940 RVA: 0x00065673 File Offset: 0x00063873
	private void Start()
	{
		base.StartCoroutine(this.LoadValues());
	}

	// Token: 0x06000F65 RID: 3941 RVA: 0x00065682 File Offset: 0x00063882
	private IEnumerator LoadValues()
	{
		yield return new WaitForSeconds(0.1f);
		if (this.toggleTwoAxis)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.toggleTwoAxis;
		}
		if (this.invertMouseX)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.invertMouseX;
		}
		if (this.invertMouseY)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.invertMouseY;
		}
		if (this.sprintToggle)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.sprintToggle;
		}
		if (this.aimToggle)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.aimToggle;
		}
		if (this.leanToggle)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.leanToggle;
		}
		if (this.crouchToggle)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.crouchToggle;
		}
		if (this.reverseSprintBind)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.reverseSprintBind;
		}
		if (this.enableVoiceChat)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.enableVoiceChat;
		}
		if (this.isFullscreen)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.isFullscreen;
		}
		if (this.minimalistUi)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.minimalistUi;
		}
		if (this.motionBlur)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.motionBlur;
		}
		if (this.inverseFireBinding)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.inverseFireBinding;
		}
		if (this.voiceChatMode)
		{
			base.GetComponent<TMP_Dropdown>().value = (int)Settings.Instance.voiceChatMode;
		}
		if (this.inGameMusic)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.inGameMusic;
		}
		if (this.enableFixedCrosshair)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.enableFixedCrosshair;
		}
		if (this.showSpeedometer)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.showSpeedometer;
		}
		if (this.disableCrosshair)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.disableCrosshair;
		}
		if (this.exclusiveFullscreen)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.exclusiveFullscreen;
		}
		if (this.mouseSensitivity)
		{
			base.GetComponent<Slider>().value = PlayerPrefs.GetFloat("mouseSensitivity");
		}
		if (this.mouseAimScopeSensitivity)
		{
			base.GetComponent<Slider>().value = PlayerPrefs.GetFloat("mouseAimScopeSensitivity");
		}
		if (this.mouseAimSensitivity)
		{
			base.GetComponent<Slider>().value = PlayerPrefs.GetFloat("mouseAimSensitivity");
		}
		if (this.mouseXSensitivity)
		{
			base.GetComponent<Slider>().value = PlayerPrefs.GetFloat("mouseXSensitivity");
		}
		if (this.mouseYSensitivity)
		{
			base.GetComponent<Slider>().value = PlayerPrefs.GetFloat("mouseYSensitivity");
		}
		if (this.fovValue)
		{
			base.GetComponent<Slider>().value = PlayerPrefs.GetFloat("fovValue");
		}
		if (this.brightness)
		{
			base.GetComponent<Slider>().value = PlayerPrefs.GetFloat("brightness");
		}
		if (this.damageIntensity)
		{
			base.GetComponent<Slider>().value = PlayerPrefs.GetFloat("damageIntensity");
		}
		if (this.voiceChatVolume)
		{
			base.GetComponent<Slider>().value = PlayerPrefs.GetFloat("voiceChatVolume");
		}
		if (this.effectsVolume)
		{
			base.GetComponent<Slider>().value = PlayerPrefs.GetFloat("effectsVolume");
		}
		if (this.musicVolume)
		{
			base.GetComponent<Slider>().value = PlayerPrefs.GetFloat("musicVolume");
		}
		if (this.masterVolume)
		{
			base.GetComponent<Slider>().value = PlayerPrefs.GetFloat("masterVolume");
		}
		if (this.menuMusicVolume)
		{
			base.GetComponent<Slider>().value = PlayerPrefs.GetFloat("menuMusicVolume");
		}
		if (this.ambientVolume)
		{
			base.GetComponent<Slider>().value = PlayerPrefs.GetFloat("ambientVolume");
		}
		if (this.targetFps)
		{
			int num = PlayerPrefs.GetInt("targetFps");
			if (num < 30)
			{
				num = 30;
			}
			base.GetComponent<TMP_InputField>().text = num.ToString();
		}
		if (this.targetFpsToggle)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.targetFpsToggle;
		}
		if (this.graphics)
		{
			base.GetComponent<TMP_Dropdown>().value = PlayerPrefs.GetInt("qualitySetting");
		}
		if (this.useVsync)
		{
			base.GetComponent<Toggle>().isOn = (PlayerPrefs.GetInt("useVsync") == 1);
		}
		if (this.reduceVFX)
		{
			base.GetComponent<Toggle>().isOn = Settings.Instance.reduceVFX;
		}
		yield break;
	}

	// Token: 0x04000D96 RID: 3478
	[SerializeField]
	private bool toggleTwoAxis;

	// Token: 0x04000D97 RID: 3479
	[SerializeField]
	private bool invertMouseX;

	// Token: 0x04000D98 RID: 3480
	[SerializeField]
	private bool invertMouseY;

	// Token: 0x04000D99 RID: 3481
	[SerializeField]
	private bool sprintToggle;

	// Token: 0x04000D9A RID: 3482
	[SerializeField]
	private bool aimToggle;

	// Token: 0x04000D9B RID: 3483
	[SerializeField]
	private bool leanToggle;

	// Token: 0x04000D9C RID: 3484
	[SerializeField]
	private bool crouchToggle;

	// Token: 0x04000D9D RID: 3485
	[SerializeField]
	private bool enableVoiceChat;

	// Token: 0x04000D9E RID: 3486
	[SerializeField]
	private bool voiceChatVolume;

	// Token: 0x04000D9F RID: 3487
	[SerializeField]
	private bool reverseSprintBind;

	// Token: 0x04000DA0 RID: 3488
	[SerializeField]
	private bool inverseFireBinding;

	// Token: 0x04000DA1 RID: 3489
	[SerializeField]
	private bool mouseSensitivity;

	// Token: 0x04000DA2 RID: 3490
	[SerializeField]
	private bool mouseAimScopeSensitivity;

	// Token: 0x04000DA3 RID: 3491
	[SerializeField]
	private bool mouseAimSensitivity;

	// Token: 0x04000DA4 RID: 3492
	[SerializeField]
	private bool mouseXSensitivity;

	// Token: 0x04000DA5 RID: 3493
	[SerializeField]
	private bool mouseYSensitivity;

	// Token: 0x04000DA6 RID: 3494
	[SerializeField]
	private bool fovValue;

	// Token: 0x04000DA7 RID: 3495
	[SerializeField]
	private bool brightness;

	// Token: 0x04000DA8 RID: 3496
	[SerializeField]
	private bool damageIntensity;

	// Token: 0x04000DA9 RID: 3497
	[SerializeField]
	private bool effectsVolume;

	// Token: 0x04000DAA RID: 3498
	[SerializeField]
	private bool ambientVolume;

	// Token: 0x04000DAB RID: 3499
	[SerializeField]
	private bool musicVolume;

	// Token: 0x04000DAC RID: 3500
	[SerializeField]
	private bool masterVolume;

	// Token: 0x04000DAD RID: 3501
	[SerializeField]
	private bool menuMusicVolume;

	// Token: 0x04000DAE RID: 3502
	[SerializeField]
	private bool targetFps;

	// Token: 0x04000DAF RID: 3503
	[SerializeField]
	private bool targetFpsToggle;

	// Token: 0x04000DB0 RID: 3504
	[SerializeField]
	private bool useVsync;

	// Token: 0x04000DB1 RID: 3505
	[SerializeField]
	private bool graphics;

	// Token: 0x04000DB2 RID: 3506
	[SerializeField]
	private bool isFullscreen;

	// Token: 0x04000DB3 RID: 3507
	[SerializeField]
	private bool minimalistUi;

	// Token: 0x04000DB4 RID: 3508
	[SerializeField]
	private bool motionBlur;

	// Token: 0x04000DB5 RID: 3509
	[FormerlySerializedAs("pushToTalk")]
	[SerializeField]
	private bool voiceChatMode;

	// Token: 0x04000DB6 RID: 3510
	[SerializeField]
	private bool exclusiveFullscreen;

	// Token: 0x04000DB7 RID: 3511
	[SerializeField]
	private bool enableFixedCrosshair;

	// Token: 0x04000DB8 RID: 3512
	[SerializeField]
	private bool showSpeedometer;

	// Token: 0x04000DB9 RID: 3513
	[SerializeField]
	private bool disableCrosshair;

	// Token: 0x04000DBA RID: 3514
	[SerializeField]
	private bool inGameMusic;

	// Token: 0x04000DBB RID: 3515
	[SerializeField]
	private bool reduceVFX;
}
