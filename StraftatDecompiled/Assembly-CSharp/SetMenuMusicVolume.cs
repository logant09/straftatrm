using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

// Token: 0x0200012A RID: 298
public class SetMenuMusicVolume : MonoBehaviour
{
	// Token: 0x170000CB RID: 203
	// (get) Token: 0x06000DFC RID: 3580 RVA: 0x0005DED1 File Offset: 0x0005C0D1
	// (set) Token: 0x06000DFD RID: 3581 RVA: 0x0005DED8 File Offset: 0x0005C0D8
	public static SetMenuMusicVolume Instance { get; private set; }

	// Token: 0x06000DFE RID: 3582 RVA: 0x0005DEE0 File Offset: 0x0005C0E0
	private void Awake()
	{
		if (SetMenuMusicVolume.Instance != null && SetMenuMusicVolume.Instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		SetMenuMusicVolume.Instance = this;
		this.audio = base.GetComponent<AudioSource>();
		this.audio.loop = false;
		this.customListener = base.GetComponent<AudioListener>();
		this.GetAllMusic();
		this.audio.spatialBlend = 0f;
		this.audio.reverbZoneMix = 0f;
		this.audio.minDistance = 5f;
		this.audio.maxDistance = 5f;
	}

	// Token: 0x06000DFF RID: 3583 RVA: 0x0005DF84 File Offset: 0x0005C184
	private void GetAllMusic()
	{
		this.trackTextInPlayer.text = "loading";
		this.trackText.text = "loading";
		this.playbackTimeText.text = "";
		this.audioPositionSlider.slider.value = 0f;
		if (!Directory.Exists(this.MusicFolderPath))
		{
			Directory.CreateDirectory(this.MusicFolderPath);
		}
		foreach (string text in (from f in Directory.GetFiles(this.MusicFolderPath)
		orderby f
		select f).ToArray<string>())
		{
			string key = Path.GetExtension(text).ToLower();
			AudioType audioType;
			if (SetMenuMusicVolume.ExtensionToAudioType.TryGetValue(key, out audioType))
			{
				string[] array2 = Path.GetFileNameWithoutExtension(text).Split('-', 3, StringSplitOptions.None);
				int trackNumber;
				if (array2.Length == 3 && int.TryParse(array2[0].Trim(), out trackNumber))
				{
					string trackName = array2[1].Trim();
					string artistName = array2[2].Trim();
					string absoluteUri = new Uri(text).AbsoluteUri;
					this.MusicTracks.Add(new MusicTrack(absoluteUri, trackName, artistName, trackNumber, audioType));
				}
			}
		}
		if (this.MusicTracks.Count == 0)
		{
			Debug.Log("No Music was found ):");
			this.trackTextInPlayer.text = "No Music Found D:";
			this.trackText.text = "No Music Found D:";
			this.playbackTimeText.text = "";
			this.audioPositionSlider.slider.value = 0f;
			return;
		}
		this.Shuffle();
		this.StartPlayingMusic();
	}

	// Token: 0x06000E00 RID: 3584 RVA: 0x0005E127 File Offset: 0x0005C327
	private void Start()
	{
		this.settings = Settings.Instance;
		this.soundManager = SoundManager.Instance;
	}

	// Token: 0x06000E01 RID: 3585 RVA: 0x0005E140 File Offset: 0x0005C340
	private void StartPlayingMusic()
	{
		int @int = PlayerPrefs.GetInt("SavedTrackNumber", 0);
		this.currentTrackIndex = this.TrackNumberToIndex.GetValueOrDefault(@int, 0);
		float @float = PlayerPrefs.GetFloat("SavedTrackPosition", 0f);
		bool paused = PlayerPrefs.GetInt("SavedTrackPaused", 0) == 1;
		base.StartCoroutine(this.LoadTrack(this.currentTrackIndex, @float, paused));
	}

	// Token: 0x06000E02 RID: 3586 RVA: 0x0005E1A0 File Offset: 0x0005C3A0
	private void OnApplicationQuit()
	{
		SteamLobby.Instance.LeaveLobby();
		if (this.loadingMusic)
		{
			return;
		}
		PlayerPrefs.SetInt("SavedTrackNumber", this.MusicTracks[this.currentTrackIndex].TrackNumber);
		PlayerPrefs.SetFloat("SavedTrackPosition", this.audio.time);
		PlayerPrefs.SetInt("SavedTrackPaused", this.audio.isPlaying ? 0 : 1);
		PlayerPrefs.Save();
	}

	// Token: 0x06000E03 RID: 3587 RVA: 0x0005E215 File Offset: 0x0005C415
	private void OnEnable()
	{
		SceneManager.sceneLoaded += this.OnSceneLoaded;
	}

	// Token: 0x06000E04 RID: 3588 RVA: 0x0005E228 File Offset: 0x0005C428
	private void OnDisable()
	{
		SceneManager.sceneLoaded -= this.OnSceneLoaded;
	}

	// Token: 0x06000E05 RID: 3589 RVA: 0x0005E23C File Offset: 0x0005C43C
	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		if (this.loadingMusic)
		{
			return;
		}
		if (scene.name == "MainMenu" && !this.audio.isPlaying && this.pauseButton.activeSelf)
		{
			this.audio.Play();
			this.loadingMainMenu = true;
		}
	}

	// Token: 0x06000E06 RID: 3590 RVA: 0x0005E294 File Offset: 0x0005C494
	private void Update()
	{
		if (PauseManager.Instance.inMainMenu)
		{
			this.musicPlayerTransform.position = ((this.optionsMenu.activeSelf || this.mapsPanel.transform.localScale != Vector3.zero) ? this.optionsPosition.position : this.playMenuPosition.position);
			this.musicPlayerTransform.localScale = ((this.optionsMenu.activeSelf || this.mapsPanel.transform.localScale != Vector3.zero) ? Vector3.one : new Vector3(0.75f, 0.75f, 0.75f));
			this.musicPlayerTransform.SetParent((this.optionsMenu.activeSelf || this.mapsPanel.transform.localScale != Vector3.zero) ? this.optionsPosition : this.playMenuPosition);
		}
		else
		{
			if (this.musicPlayerTransform.position != this.optionsPosition.position)
			{
				this.musicPlayerTransform.position = this.optionsPosition.position;
			}
			if (this.musicPlayerTransform.localScale != Vector3.one)
			{
				this.musicPlayerTransform.localScale = Vector3.one;
			}
			if (this.musicPlayerTransform.parent != this.optionsPosition)
			{
				this.musicPlayerTransform.SetParent(this.optionsPosition);
			}
		}
		this.UpdateMusic();
	}

	// Token: 0x06000E07 RID: 3591 RVA: 0x0005E41C File Offset: 0x0005C61C
	private void UpdateMusic()
	{
		if (this.loadingMusic)
		{
			return;
		}
		if (SceneManager.GetActiveScene().name == "MainMenu")
		{
			this.loadingMainMenu = false;
		}
		if (this.loadingMainMenu && !this.settings.inGameMusic)
		{
			return;
		}
		if (this.audio.volume != this.soundManager.menuMusicVolume)
		{
			this.audio.volume = this.soundManager.menuMusicVolume;
		}
		this.audio.mute = (SceneManager.GetActiveScene().name == "VictoryScene" || SceneManager.GetActiveScene().name == "EndGame");
		this.customListener.enabled = (SceneManager.GetActiveScene().name == "MovedObjectsHolder");
		if (SceneManager.GetActiveScene().name != "MainMenu" && !this.settings.inGameMusic && this.audio.isPlaying)
		{
			this.audio.Stop();
		}
		if (!this.audio.isPlaying)
		{
			return;
		}
		if (this.audio.time >= this.audio.clip.length - 0.1f)
		{
			this.NextTrack();
		}
		this.playbackTimeText.text = string.Format("{0}:{1}{2} / {3}:{4}{5}", new object[]
		{
			(int)(this.audio.time / 60f),
			(this.audio.time % 60f < 10f) ? "0" : "",
			(int)(this.audio.time % 60f),
			(int)(this.audio.clip.length / 60f),
			(this.audio.clip.length % 60f < 10f) ? "0" : "",
			(int)(this.audio.clip.length % 60f)
		});
	}

	// Token: 0x06000E08 RID: 3592 RVA: 0x0005E64C File Offset: 0x0005C84C
	public void NextTrack()
	{
		if (this.loadingMusic && !this.errorLoadingMusic)
		{
			return;
		}
		if (SceneManager.GetActiveScene().name != "MainMenu" && !this.settings.inGameMusic)
		{
			return;
		}
		this.currentTrackIndex = ((this.currentTrackIndex + 1 >= this.MusicTracks.Count) ? 0 : (this.currentTrackIndex + 1));
		base.StartCoroutine(this.LoadTrack(this.currentTrackIndex, 0f, false));
		this.pauseButton.SetActive(true);
		this.playButton.SetActive(false);
	}

	// Token: 0x06000E09 RID: 3593 RVA: 0x0005E6E8 File Offset: 0x0005C8E8
	public void PreviousTrack()
	{
		if (this.loadingMusic && !this.errorLoadingMusic)
		{
			return;
		}
		if (SceneManager.GetActiveScene().name != "MainMenu" && !this.settings.inGameMusic)
		{
			return;
		}
		this.currentTrackIndex = ((this.currentTrackIndex - 1 < 0) ? (this.MusicTracks.Count - 1) : (this.currentTrackIndex - 1));
		base.StartCoroutine(this.LoadTrack(this.currentTrackIndex, 0f, false));
		this.pauseButton.SetActive(true);
		this.playButton.SetActive(false);
	}

	// Token: 0x06000E0A RID: 3594 RVA: 0x0005E786 File Offset: 0x0005C986
	public void Pause()
	{
		if (this.loadingMusic)
		{
			return;
		}
		this.audio.Pause();
		this.pauseButton.SetActive(false);
		this.playButton.SetActive(true);
	}

	// Token: 0x06000E0B RID: 3595 RVA: 0x0005E7B4 File Offset: 0x0005C9B4
	public void Play()
	{
		if (this.loadingMusic)
		{
			return;
		}
		if (SceneManager.GetActiveScene().name != "MainMenu" && !this.settings.inGameMusic)
		{
			return;
		}
		this.audio.Play();
		this.pauseButton.SetActive(true);
		this.playButton.SetActive(false);
	}

	// Token: 0x06000E0C RID: 3596 RVA: 0x0005E814 File Offset: 0x0005CA14
	public void SetAudioPosition(float value)
	{
		if (this.loadingMusic)
		{
			return;
		}
		this.audio.time = Mathf.Lerp(0f, this.audio.clip.length, value);
	}

	// Token: 0x06000E0D RID: 3597 RVA: 0x0005E848 File Offset: 0x0005CA48
	public void Shuffle()
	{
		for (int i = 0; i < this.MusicTracks.Count; i++)
		{
			int index = UnityEngine.Random.Range(i, this.MusicTracks.Count);
			MusicTrack value = this.MusicTracks[i];
			this.MusicTracks[i] = this.MusicTracks[index];
			this.MusicTracks[index] = value;
			this.TrackNumberToIndex[this.MusicTracks[i].TrackNumber] = i;
		}
	}

	// Token: 0x06000E0E RID: 3598 RVA: 0x0005E8CC File Offset: 0x0005CACC
	private IEnumerator LoadTrack(int trackIndex, float position, bool paused)
	{
		this.loadingMusic = true;
		this.errorLoadingMusic = false;
		MusicTrack musicTrack = this.MusicTracks[trackIndex];
		this.trackTextInPlayer.text = "loading";
		this.trackText.text = "loading : " + musicTrack.TrackName + " - " + musicTrack.ArtistName;
		this.playbackTimeText.text = "";
		this.audioPositionSlider.slider.value = 0f;
		this.audio.Stop();
		using (UnityWebRequest webRequest = UnityWebRequestMultimedia.GetAudioClip(musicTrack.AudioPath, musicTrack.AudioType))
		{
			yield return webRequest.SendWebRequest();
			if (webRequest.result != UnityWebRequest.Result.Success)
			{
				Debug.Log("Failed to load music: " + musicTrack.AudioPath);
				Debug.LogError("Error: " + webRequest.error);
				this.trackTextInPlayer.text = "Unable to load " + musicTrack.TrackName + " - " + musicTrack.ArtistName;
				this.trackText.text = "Unable to load " + musicTrack.TrackName + " - " + musicTrack.ArtistName;
				this.playbackTimeText.text = "";
				this.audioPositionSlider.slider.value = 0f;
				this.errorLoadingMusic = true;
				yield break;
			}
			using (DownloadHandlerAudioClip downloadHandlerAudioClip = (DownloadHandlerAudioClip)webRequest.downloadHandler)
			{
				downloadHandlerAudioClip.streamAudio = true;
				if (webRequest.result != UnityWebRequest.Result.Success)
				{
					Debug.Log("Failed to load music: " + musicTrack.AudioPath);
					this.trackTextInPlayer.text = "Unable to load " + musicTrack.TrackName + " - " + musicTrack.ArtistName;
					this.trackText.text = "Unable to load " + musicTrack.TrackName + " - " + musicTrack.ArtistName;
					this.playbackTimeText.text = "";
					this.audioPositionSlider.slider.value = 0f;
					this.errorLoadingMusic = true;
					yield break;
				}
				AudioClip audioClip = downloadHandlerAudioClip.audioClip;
				audioClip.name = musicTrack.TrackName;
				this.audio.clip = audioClip;
				this.audio.time = position;
				if (paused)
				{
					this.audio.Pause();
				}
				else
				{
					this.audio.Play();
				}
				this.pauseButton.SetActive(!paused);
				this.playButton.SetActive(paused);
				this.trackTextInPlayer.text = musicTrack.TrackName + " - " + musicTrack.ArtistName;
				this.trackText.text = "music playing : " + musicTrack.TrackName + " - " + musicTrack.ArtistName;
				this.playbackTimeText.text = string.Concat(new string[]
				{
					((int)(position / 60f)).ToString(),
					":",
					(position % 60f < 10f) ? "0" : "",
					((int)(position % 60f)).ToString(),
					" / ",
					((int)(this.audio.clip.length / 60f)).ToString(),
					":",
					(this.audio.clip.length % 60f < 10f) ? "0" : "",
					((int)(this.audio.clip.length % 60f)).ToString()
				});
				this.audioPositionSlider.slider.value = position / this.audio.clip.length;
				this.loadingMusic = false;
				yield break;
			}
		}
		yield break;
		yield break;
	}

	// Token: 0x06000E0F RID: 3599 RVA: 0x0005E8F0 File Offset: 0x0005CAF0
	public void OpenMusicFolder()
	{
		if (!Directory.Exists(this.MusicFolderPath))
		{
			Directory.CreateDirectory(this.MusicFolderPath);
		}
		Process.Start(this.MusicFolderPath);
	}

	// Token: 0x04000C09 RID: 3081
	private string MusicFolderPath = Path.Combine(Application.streamingAssetsPath, "Music");

	// Token: 0x04000C0A RID: 3082
	public static readonly Dictionary<string, AudioType> ExtensionToAudioType = new Dictionary<string, AudioType>
	{
		{
			".mp3",
			AudioType.MPEG
		},
		{
			".ogg",
			AudioType.OGGVORBIS
		},
		{
			".wav",
			AudioType.WAV
		},
		{
			".aiff",
			AudioType.AIFF
		},
		{
			".aif",
			AudioType.AIFF
		}
	};

	// Token: 0x04000C0B RID: 3083
	[HideInInspector]
	public List<MusicTrack> MusicTracks = new List<MusicTrack>();

	// Token: 0x04000C0C RID: 3084
	private readonly Dictionary<int, int> TrackNumberToIndex = new Dictionary<int, int>();

	// Token: 0x04000C0D RID: 3085
	private bool loadingMusic = true;

	// Token: 0x04000C0E RID: 3086
	private bool errorLoadingMusic;

	// Token: 0x04000C0F RID: 3087
	[SerializeField]
	private TextMeshProUGUI trackText;

	// Token: 0x04000C10 RID: 3088
	[SerializeField]
	private TextMeshProUGUI trackTextInPlayer;

	// Token: 0x04000C11 RID: 3089
	[SerializeField]
	private TextMeshProUGUI playbackTimeText;

	// Token: 0x04000C12 RID: 3090
	[SerializeField]
	private GameObject pauseButton;

	// Token: 0x04000C13 RID: 3091
	[SerializeField]
	private GameObject playButton;

	// Token: 0x04000C14 RID: 3092
	[SerializeField]
	private AudioPositionSlider audioPositionSlider;

	// Token: 0x04000C15 RID: 3093
	[Space]
	[SerializeField]
	private Transform musicPlayerTransform;

	// Token: 0x04000C16 RID: 3094
	[SerializeField]
	private Transform optionsPosition;

	// Token: 0x04000C17 RID: 3095
	[SerializeField]
	private Transform playMenuPosition;

	// Token: 0x04000C18 RID: 3096
	[SerializeField]
	private GameObject optionsMenu;

	// Token: 0x04000C19 RID: 3097
	[SerializeField]
	private GameObject mapsPanel;

	// Token: 0x04000C1A RID: 3098
	[Space]
	[HideInInspector]
	public AudioSource audio;

	// Token: 0x04000C1B RID: 3099
	private Settings settings;

	// Token: 0x04000C1C RID: 3100
	private SoundManager soundManager;

	// Token: 0x04000C1D RID: 3101
	private AudioListener customListener;

	// Token: 0x04000C1E RID: 3102
	public int currentTrackIndex;

	// Token: 0x04000C20 RID: 3104
	private bool loadingMainMenu;
}
