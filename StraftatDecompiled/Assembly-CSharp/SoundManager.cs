using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000138 RID: 312
public class SoundManager : MonoBehaviour
{
	// Token: 0x06000E90 RID: 3728 RVA: 0x00061C35 File Offset: 0x0005FE35
	private void Awake()
	{
		if (SoundManager.Instance == null)
		{
			SoundManager.Instance = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		this.settings = base.GetComponent<Settings>();
	}

	// Token: 0x06000E91 RID: 3729 RVA: 0x00061C6E File Offset: 0x0005FE6E
	private void Start()
	{
		this.pauseManager = PauseManager.Instance;
	}

	// Token: 0x06000E92 RID: 3730 RVA: 0x00061C7C File Offset: 0x0005FE7C
	private void Update()
	{
		if (!this.highpassFilter || !this.lowpassFilter)
		{
			return;
		}
		if (!this.pauseManager.inMainMenu)
		{
			this.highpassFilter.cutoffFrequency = 10f;
			this.lowpassFilter.cutoffFrequency = 22000f;
			return;
		}
		if (this.SetLowpass)
		{
			this.highpassFilter.cutoffFrequency = Mathf.Lerp(this.highpassFilter.cutoffFrequency, 10f, this.lerpSpeed * Time.deltaTime);
			this.lowpassFilter.cutoffFrequency = Mathf.Lerp(this.lowpassFilter.cutoffFrequency, this.lowpass, this.lerpSpeed * Time.deltaTime);
			return;
		}
		if (this.SetHighpass)
		{
			this.highpassFilter.cutoffFrequency = Mathf.Lerp(this.highpassFilter.cutoffFrequency, this.highpass, this.lerpSpeed * Time.deltaTime);
			this.lowpassFilter.cutoffFrequency = Mathf.Lerp(this.lowpassFilter.cutoffFrequency, 22000f, this.lerpSpeed * Time.deltaTime);
			return;
		}
		this.highpassFilter.cutoffFrequency = Mathf.Lerp(this.highpassFilter.cutoffFrequency, 10f, this.lerpSpeed * 0.05f * Time.deltaTime);
		this.lowpassFilter.cutoffFrequency = Mathf.Lerp(this.lowpassFilter.cutoffFrequency, 22000f, this.lerpSpeed * 0.05f * Time.deltaTime);
	}

	// Token: 0x06000E93 RID: 3731 RVA: 0x00061DFA File Offset: 0x0005FFFA
	public void PlaySound(AudioClip clip)
	{
		this._effectsSource.pitch = 1f;
		this._effectsSource.PlayOneShot(clip);
	}

	// Token: 0x06000E94 RID: 3732 RVA: 0x00061E18 File Offset: 0x00060018
	public void PlaySoundWithPitch(AudioClip clip, float pitch)
	{
		this._effectsSource.pitch = pitch;
		this._effectsSource.PlayOneShot(clip);
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x00061E32 File Offset: 0x00060032
	public void PlayAmbientSound(AudioClip clip)
	{
		this._ambientSource.PlayOneShot(clip);
	}

	// Token: 0x06000E96 RID: 3734 RVA: 0x00061E40 File Offset: 0x00060040
	public void PlayMusic(AudioClip clip, int loop)
	{
		this._musicSource.PlayOneShot(clip);
		if (loop == 1)
		{
			this._musicSource.loop = true;
		}
		if (loop == 0)
		{
			this._musicSource.loop = false;
		}
	}

	// Token: 0x06000E97 RID: 3735 RVA: 0x00061E6D File Offset: 0x0006006D
	public void StopAllMusic()
	{
		this._musicSource.Stop();
	}

	// Token: 0x06000E98 RID: 3736 RVA: 0x00061E7A File Offset: 0x0006007A
	public void StopSound()
	{
		this._effectsSource.Stop();
	}

	// Token: 0x06000E99 RID: 3737 RVA: 0x00061E87 File Offset: 0x00060087
	public void ChangeMasterVolume(float value)
	{
		AudioListener.volume = value;
	}

	// Token: 0x06000E9A RID: 3738 RVA: 0x00061E8F File Offset: 0x0006008F
	public void ChangeMusicVolume(float value)
	{
		this._musicSource.volume = value;
	}

	// Token: 0x06000E9B RID: 3739 RVA: 0x00061E9D File Offset: 0x0006009D
	public void ChangeEffectVolume(float value)
	{
		this._effectsSource.volume = value;
	}

	// Token: 0x06000E9C RID: 3740 RVA: 0x00061EAB File Offset: 0x000600AB
	public void ChangeAmbientVolume(float value)
	{
		this._ambientSource.volume = value;
	}

	// Token: 0x06000E9D RID: 3741 RVA: 0x00061EB9 File Offset: 0x000600B9
	public void ChangeMasterVolumeSlider(Slider value)
	{
		AudioListener.volume = value.value;
		PlayerPrefs.SetFloat("masterVolume", AudioListener.volume);
	}

	// Token: 0x06000E9E RID: 3742 RVA: 0x00061ED5 File Offset: 0x000600D5
	public void ChangeMusicVolumeSlider(Slider value)
	{
		this._musicSource.volume = value.value;
		PlayerPrefs.SetFloat("musicVolume", this._musicSource.volume);
	}

	// Token: 0x06000E9F RID: 3743 RVA: 0x00061EFD File Offset: 0x000600FD
	public void ChangeEffectVolumeSlider(Slider value)
	{
		this._effectsSource.volume = value.value;
		PlayerPrefs.SetFloat("effectsVolume", this._effectsSource.volume);
	}

	// Token: 0x06000EA0 RID: 3744 RVA: 0x00061F25 File Offset: 0x00060125
	public void ChangeAmbientVolumeSlider(Slider value)
	{
		this._ambientSource.volume = value.value;
		PlayerPrefs.SetFloat("ambientVolume", this._ambientSource.volume);
	}

	// Token: 0x06000EA1 RID: 3745 RVA: 0x00061F4D File Offset: 0x0006014D
	public void ChangeMenuMusicVolumeSlider(Slider value)
	{
		this.menuMusicVolume = value.value;
		PlayerPrefs.SetFloat("menuMusicVolume", this.menuMusicVolume);
	}

	// Token: 0x06000EA2 RID: 3746 RVA: 0x00061F6B File Offset: 0x0006016B
	public void ToggleEffects()
	{
		this._effectsSource.mute = !this._effectsSource.mute;
	}

	// Token: 0x06000EA3 RID: 3747 RVA: 0x00061F86 File Offset: 0x00060186
	public void ToggleMusic()
	{
		this._musicSource.mute = !this._musicSource.mute;
	}

	// Token: 0x04000CD3 RID: 3283
	public static SoundManager Instance;

	// Token: 0x04000CD4 RID: 3284
	public PauseManager pauseManager;

	// Token: 0x04000CD5 RID: 3285
	private Settings settings;

	// Token: 0x04000CD6 RID: 3286
	[SerializeField]
	public AudioSource _musicSource;

	// Token: 0x04000CD7 RID: 3287
	[SerializeField]
	public AudioSource _effectsSource;

	// Token: 0x04000CD8 RID: 3288
	[SerializeField]
	public AudioSource _ambientSource;

	// Token: 0x04000CD9 RID: 3289
	[SerializeField]
	private AudioLowPassFilter lowpassFilter;

	// Token: 0x04000CDA RID: 3290
	[SerializeField]
	private AudioHighPassFilter highpassFilter;

	// Token: 0x04000CDB RID: 3291
	[SerializeField]
	private float lowpass = 12000f;

	// Token: 0x04000CDC RID: 3292
	[SerializeField]
	private float highpass = 14000f;

	// Token: 0x04000CDD RID: 3293
	public bool SetLowpass;

	// Token: 0x04000CDE RID: 3294
	public bool SetHighpass;

	// Token: 0x04000CDF RID: 3295
	public float menuMusicVolume = 1f;

	// Token: 0x04000CE0 RID: 3296
	public float lerpSpeed = 1f;
}
