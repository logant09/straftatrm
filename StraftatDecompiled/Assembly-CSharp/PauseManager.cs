using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using FishNet;
using FishySteamworks;
using HeathenEngineering.SteamworksIntegration.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x02000101 RID: 257
public class PauseManager : MonoBehaviour
{
	// Token: 0x06000CD7 RID: 3287 RVA: 0x000584BC File Offset: 0x000566BC
	public void ShowInfoPopup(string text)
	{
		if (this.TextToShow.Count > 0 || this.infoPopup.activeSelf)
		{
			this.TextToShow.Add(text);
			return;
		}
		this.infoPopup.SetActive(true);
		this.infoPopup.GetComponentInChildren<TextMeshProUGUI>().text = text;
	}

	// Token: 0x06000CD8 RID: 3288 RVA: 0x00058510 File Offset: 0x00056710
	public void ShowNextInfoPopup()
	{
		if (this.TextToShow.Count == 0)
		{
			this.infoPopup.SetActive(false);
			return;
		}
		this.infoPopup.GetComponentInChildren<TextMeshProUGUI>().text = this.TextToShow[0];
		this.TextToShow.RemoveAt(0);
	}

	// Token: 0x14000001 RID: 1
	// (add) Token: 0x06000CD9 RID: 3289 RVA: 0x00058560 File Offset: 0x00056760
	// (remove) Token: 0x06000CDA RID: 3290 RVA: 0x00058594 File Offset: 0x00056794
	public static event PauseManager.StartRoundAction OnRoundStarted;

	// Token: 0x06000CDB RID: 3291 RVA: 0x000585C7 File Offset: 0x000567C7
	public void InvokeRoundStarted()
	{
		PauseManager.BetweenRounds = false;
		PauseManager.StartRoundAction onRoundStarted = PauseManager.OnRoundStarted;
		if (onRoundStarted == null)
		{
			return;
		}
		onRoundStarted();
	}

	// Token: 0x14000002 RID: 2
	// (add) Token: 0x06000CDC RID: 3292 RVA: 0x000585E0 File Offset: 0x000567E0
	// (remove) Token: 0x06000CDD RID: 3293 RVA: 0x00058614 File Offset: 0x00056814
	public static event PauseManager.BeforeSpawnAction OnBeforeSpawn;

	// Token: 0x06000CDE RID: 3294 RVA: 0x00058647 File Offset: 0x00056847
	public void InvokeBeforeSpawn()
	{
		PauseManager.BetweenRounds = true;
		PauseManager.BeforeSpawnAction onBeforeSpawn = PauseManager.OnBeforeSpawn;
		if (onBeforeSpawn == null)
		{
			return;
		}
		onBeforeSpawn();
	}

	// Token: 0x06000CDF RID: 3295 RVA: 0x00058660 File Offset: 0x00056860
	private void Awake()
	{
		if (PauseManager.Instance == null)
		{
			PauseManager.Instance = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			if (this.optionsMenu != null)
			{
				this.optionsMenu.SetActive(true);
				this.optionsMenu.transform.localScale = Vector3.zero;
			}
			this.ChatBox = GameObject.Find("ChatInputField2");
			this.nonSteamworksTransport = (InstanceFinder.TransportManager.Transport != InstanceFinder.NetworkManager.gameObject.GetComponent<FishySteamworks>());
			this._playerInput = InputManager.inputActions;
			return;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000CE0 RID: 3296 RVA: 0x00058708 File Offset: 0x00056908
	private void OnEnable()
	{
		this.menu.Enable();
		this.menu.performed += this.Menu;
		this.gamepadAny = this._playerInput.Player.AnyGamepad;
		this.gamepadAny.Enable();
		this.gamepadAny.performed += this.ChangeControlSchemeGamepad;
		this.keyboardAny = this._playerInput.Player.Any;
		this.keyboardAny.Enable();
		this.keyboardAny.performed += this.ChangeControlSchemeKeyboard;
	}

	// Token: 0x06000CE1 RID: 3297 RVA: 0x000587B0 File Offset: 0x000569B0
	private void OnDisable()
	{
		this.menu.Disable();
		this.menu.performed -= this.Menu;
		this.gamepadAny.Disable();
		this.gamepadAny.performed -= this.ChangeControlSchemeGamepad;
		this.keyboardAny.Disable();
		this.keyboardAny.performed -= this.ChangeControlSchemeKeyboard;
	}

	// Token: 0x06000CE2 RID: 3298 RVA: 0x00058823 File Offset: 0x00056A23
	public void WriteLog(string text)
	{
		if (!InstanceFinder.NetworkManager.IsOffline)
		{
			MatchLogs.Instance.WriteLog(text);
		}
	}

	// Token: 0x06000CE3 RID: 3299 RVA: 0x0005883C File Offset: 0x00056A3C
	public void WriteOfflineLog(string text)
	{
		MatchLogsOffline.Instance.WriteLog(text);
	}

	// Token: 0x06000CE4 RID: 3300 RVA: 0x00058849 File Offset: 0x00056A49
	public void CopyLobbyID()
	{
		GUIUtility.systemCopyBuffer = SteamLobby.Instance.CurrentLobbyID.ToString();
		this.WriteOfflineLog("Successfully copied lobby id");
	}

	// Token: 0x06000CE5 RID: 3301 RVA: 0x0005886C File Offset: 0x00056A6C
	private void Update()
	{
		if (this.gamepad && this.interactPromptTextGamepad)
		{
			this.InteractPromptLetter = this.interactPromptTextGamepad.text;
		}
		else if (this.interactPromptText)
		{
			this.InteractPromptLetter = this.interactPromptText.text;
		}
		else
		{
			this.InteractPromptLetter = "?";
		}
		this.HandleServerState();
		this.HandleServerStateWhenOnePlayerIsLeft();
		this.HandleInputDetection();
		if (this.onEndRoundScreen)
		{
			this.deadText.text = "";
		}
		if (this.ChatBox)
		{
			this.chatting = (this.ChatBox.activeSelf && this.canChat);
			if (ClientInstance.Instance && ClientInstance.Instance.SyncAccessor_IsTyping != this.chatting)
			{
				ClientInstance.Instance.SetTyping(this.chatting);
			}
		}
		if (!this.inMainMenu && SceneManager.GetActiveScene().name == "MainMenu")
		{
			this.gameStarted = false;
			Debug.Log("Returned to main menu");
			SceneMotor.Instance.testMap = false;
			this.friendListScript.UpdateDisplay();
			this.StoppingMapCoroutine();
			ProgressManager.Instance.RunAllPopups();
			Screen.fullScreen = Settings.Instance.isFullscreen;
			if (RoundManager.Instance != null)
			{
				RoundManager.Instance.StopCoroutine();
			}
			GameObject gameObject = GameObject.Find("--END ROUND SCREEN--");
			if (gameObject != null)
			{
				gameObject.transform.localScale = Vector3.zero;
			}
			Settings.Instance.UpdateElo();
			MapsManager.Instance.inExplorationMap = false;
			this.enemyHealthText.text = "";
			this.deadText.text = "";
		}
		this.inMainMenu = (SceneManager.GetActiveScene().name == "MainMenu");
		if (this.inMainMenu)
		{
			if (Application.targetFrameRate != 90)
			{
				Application.targetFrameRate = 90;
			}
		}
		else if (Settings.Instance.targetFpsToggle)
		{
			if (Application.targetFrameRate != Settings.Instance.targetFps)
			{
				Application.targetFrameRate = Settings.Instance.targetFps;
			}
		}
		else if (Application.targetFrameRate != -1)
		{
			Application.targetFrameRate = -1;
		}
		this.inVictoryMenu = (SceneManager.GetActiveScene().name == "VictoryScene");
		if (this.serverDownPopup)
		{
			this.otherPauseBools = (this.serverDownPopup.activeSelf || this.tabScreen.activeSelf || this.onePlayerLeftPopup.activeSelf);
		}
		if (SceneManager.GetActiveScene().name == "MainMenu")
		{
			if (!this.mainMenu.activeSelf && !this.optionsMenu.activeSelf)
			{
				this.mainMenu.SetActive(true);
			}
			else if (this.optionsMenu.activeSelf)
			{
				this.mainMenu.SetActive(false);
			}
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			this.steamPlaying = true;
		}
		if (this.tabScreen)
		{
			if (!this.inMainMenu)
			{
				this.tabScreen.SetActive(Input.GetKey(KeyCode.Tab));
			}
			else
			{
				this.tabScreen.SetActive(false);
			}
		}
		this.VoiceChat();
		if (SceneManager.GetActiveScene().name == "MainMenu")
		{
			return;
		}
		if (!this.nonSteamworksTransport)
		{
			this.pause = this.pauseMenu.activeSelf;
		}
		this.mainMenu.SetActive(false);
		Crosshair.Instance.image.enabled = !this.pauseMenu.activeSelf;
		if (this.pause || this.otherPauseBools)
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			return;
		}
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}

	// Token: 0x06000CE6 RID: 3302 RVA: 0x00058C24 File Offset: 0x00056E24
	private void LateUpdate()
	{
		if (this.gamepad)
		{
			if (EventSystem.current.currentSelectedGameObject == null)
			{
				if (UnityEngine.Object.FindObjectsOfType<Button>().Length != 0)
				{
					EventSystem.current.SetSelectedGameObject(UnityEngine.Object.FindObjectsOfType<Button>()[0].gameObject);
					return;
				}
			}
			else if (!EventSystem.current.currentSelectedGameObject.activeInHierarchy && UnityEngine.Object.FindObjectsOfType<Button>().Length != 0)
			{
				EventSystem.current.SetSelectedGameObject(UnityEngine.Object.FindObjectsOfType<Button>()[0].gameObject);
			}
		}
	}

	// Token: 0x06000CE7 RID: 3303 RVA: 0x000023BA File Offset: 0x000005BA
	private void HandleInputDetection()
	{
	}

	// Token: 0x06000CE8 RID: 3304 RVA: 0x00058C9C File Offset: 0x00056E9C
	private void ChangeControlSchemeGamepad(InputAction.CallbackContext ctx)
	{
		if (Gamepad.current != null)
		{
			if (MenuController.Instance != null && MenuController.Instance.startMenu.activeSelf)
			{
				MenuController.Instance.OpenGame();
			}
			this.gamepad = true;
			if (EventSystem.current.currentSelectedGameObject == null)
			{
				if (UnityEngine.Object.FindObjectsOfType<Button>().Length != 0)
				{
					EventSystem.current.SetSelectedGameObject(UnityEngine.Object.FindObjectsOfType<Button>()[0].gameObject);
					return;
				}
			}
			else if (!EventSystem.current.currentSelectedGameObject.activeSelf && UnityEngine.Object.FindObjectsOfType<Button>().Length != 0)
			{
				EventSystem.current.SetSelectedGameObject(UnityEngine.Object.FindObjectsOfType<Button>()[0].gameObject);
			}
		}
	}

	// Token: 0x06000CE9 RID: 3305 RVA: 0x00058D42 File Offset: 0x00056F42
	private void ChangeControlSchemeKeyboard(InputAction.CallbackContext ctx)
	{
		if (MenuController.Instance != null && MenuController.Instance.startMenu.activeSelf)
		{
			MenuController.Instance.OpenGame();
		}
		this.gamepad = false;
	}

	// Token: 0x06000CEA RID: 3306 RVA: 0x00058D73 File Offset: 0x00056F73
	public void ChangeSelectedItem(GameObject obj)
	{
		if (!this.gamepad)
		{
			return;
		}
		EventSystem.current.firstSelectedGameObject = obj;
		EventSystem.current.SetSelectedGameObject(obj);
	}

	// Token: 0x06000CEB RID: 3307 RVA: 0x00058D94 File Offset: 0x00056F94
	private void Menu(InputAction.CallbackContext ctx)
	{
		if (this.nonSteamworksTransport)
		{
			this.pause = !this.pause;
			return;
		}
		if (this.optionsMenu.activeSelf)
		{
			this.optionsMenu.SetActive(false);
		}
		if (SceneManager.GetActiveScene().name == "MainMenu")
		{
			return;
		}
		this.pauseMenu.SetActive(!this.pauseMenu.activeSelf);
		if (this.pauseMenu.activeSelf)
		{
			this.ChangeSelectedItem(this.resumeButton3D);
		}
		this.firstInterface3D.ChooseState(true);
		this.firstInterface.SetActive(true);
		this.secondInterface.SetActive(false);
		if (this.pause)
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}
	}

	// Token: 0x06000CEC RID: 3308 RVA: 0x00058E56 File Offset: 0x00057056
	public void StartGameSteam()
	{
		this.gameStarted = true;
		SceneMotor.Instance.ServerStartGameScene();
	}

	// Token: 0x06000CED RID: 3309 RVA: 0x00058E69 File Offset: 0x00057069
	public void SetActiveOpposite(GameObject obj)
	{
		obj.SetActive(!obj.activeSelf);
	}

	// Token: 0x06000CEE RID: 3310 RVA: 0x00058E7A File Offset: 0x0005707A
	public void SetActiveOppositeScale(Transform obj)
	{
		obj.localScale = ((obj.localScale.x == 0f) ? Vector3.one : Vector3.zero);
	}

	// Token: 0x06000CEF RID: 3311 RVA: 0x00058EA0 File Offset: 0x000570A0
	public void QuitGame()
	{
		Application.Quit();
	}

	// Token: 0x06000CF0 RID: 3312 RVA: 0x00058EA8 File Offset: 0x000570A8
	public void MoveAmmoDisplay(bool up, bool right)
	{
		if (right)
		{
			this.rightGunAmmo.transform.DOMove(up ? new Vector3(this.rightGunAmmo.transform.position.x, this.posRightUp.position.y, this.rightGunAmmo.transform.position.z) : new Vector3(this.rightGunAmmo.transform.position.x, this.posRightDown.position.y, this.rightGunAmmo.transform.position.z), 0.3f, false).SetEase(Ease.OutSine);
			return;
		}
		this.leftGunAmmo.transform.DOMove(up ? new Vector3(this.leftGunAmmo.transform.position.x, this.posLeftUp.position.y, this.leftGunAmmo.transform.position.z) : new Vector3(this.leftGunAmmo.transform.position.x, this.posLeftDown.position.y, this.leftGunAmmo.transform.position.z), 0.3f, false).SetEase(Ease.OutSine);
	}

	// Token: 0x06000CF1 RID: 3313 RVA: 0x00058FFC File Offset: 0x000571FC
	public void ChangeAmmoText(string text, string reloadText, bool right)
	{
		if (right)
		{
			this.rightGunAmmo.text = reloadText + text;
			return;
		}
		this.leftGunAmmo.text = reloadText + text;
	}

	// Token: 0x06000CF2 RID: 3314 RVA: 0x00059026 File Offset: 0x00057226
	public void PlayMenuClip(AudioClip clip)
	{
		SoundManager.Instance.PlaySound(clip);
	}

	// Token: 0x06000CF3 RID: 3315 RVA: 0x00059033 File Offset: 0x00057233
	private void HandleServerState()
	{
		if (InstanceFinder.ClientManager && !InstanceFinder.ClientManager.Started && this.serverStarted)
		{
			this.serverStarted = false;
			this.serverTimer = -2f;
			this.DisplayServerDownPopup();
		}
	}

	// Token: 0x06000CF4 RID: 3316 RVA: 0x00059070 File Offset: 0x00057270
	private void HandleServerStateWhenOnePlayerIsLeft()
	{
		if (this.inMainMenu)
		{
			return;
		}
		if (SceneMotor.Instance != null && SceneMotor.Instance.testMap)
		{
			return;
		}
		if (!SteamLobby.Instance)
		{
			return;
		}
		if (InstanceFinder.NetworkManager.IsServer && SteamLobby.Instance.players.Count == 1 && !Application.isEditor && this.serverStarted)
		{
			this.serverStarted = false;
			SteamLobby.Instance.LeaveMatch();
			this.WriteOfflineLog("Player 2 left your lobby.");
		}
	}

	// Token: 0x06000CF5 RID: 3317 RVA: 0x000590F8 File Offset: 0x000572F8
	private void StoppingMapCoroutine()
	{
		if (this.RoundDelayCoroutine == null)
		{
			return;
		}
		base.StopCoroutine(this.RoundDelayCoroutine);
		this.startRoundBackDrop.GetComponent<Image>().DOColor(new Color(this.startRoundBackDrop.GetComponent<Image>().color.r, this.startRoundBackDrop.GetComponent<Image>().color.g, this.startRoundBackDrop.GetComponent<Image>().color.b, 0f), 0f);
		this.startRoundImageOne.DOMove(this.startRoundImageOneRestPos.position, 0f, false).SetEase(Ease.OutSine);
		this.startRoundImageTwo.DOMove(this.startRoundImageTwoRestPos.position, 0f, false).SetEase(Ease.OutSine);
		this.startRoundImageThree.DOMove(this.startRoundImageThreeRestPos.position, 0f, false).SetEase(Ease.OutSine);
		this.startRoundText.text = "";
		this.startRoundTextTitle.text = "";
		this.container.localScale = Vector3.zero;
		base.StartCoroutine(this.ChangeBoolStartRound());
		this.canShow = true;
		this.startRound = false;
		this.RoundDelayCoroutine = null;
	}

	// Token: 0x06000CF6 RID: 3318 RVA: 0x00059234 File Offset: 0x00057434
	public void StartRoundDelay(float timeTillMovementStarts)
	{
		if (!this.canShow || this.inMainMenu || this.inVictoryMenu)
		{
			Debug.Log(string.Format("Cannot start round delay animation, canShow: {0}, inMainMenu: {1}, inVictoryMenu: {2}", this.canShow, this.inMainMenu, this.inVictoryMenu));
			return;
		}
		this.RoundDelayCoroutine = base.StartCoroutine(this.StartRoundDelayCoroutine(timeTillMovementStarts));
	}

	// Token: 0x06000CF7 RID: 3319 RVA: 0x0005929D File Offset: 0x0005749D
	private IEnumerator StartRoundDelayCoroutine(float timeTillMovementStarts)
	{
		yield return null;
		this.canShow = false;
		this.onStartRoundScreen = false;
		float num = 1.2f;
		float num2 = 1.8f;
		float num3 = num;
		int take = ScoreManager.Instance ? ScoreManager.Instance.SyncAccessor_TakeIndex : 0;
		int visualTake = take + 1;
		if (take == 0)
		{
			num3 += num2;
		}
		float num4 = timeTillMovementStarts - num3;
		if (num4 < 0f)
		{
			Debug.Log("Not enough time to play the the full animation!!");
			num4 = 0f;
		}
		yield return new WaitForSeconds(num4);
		if (take == 0)
		{
			this.container.localScale = Vector3.one;
			this.setText.text = "round " + SceneMotor.Instance.sceneIndex.ToString();
			this.mapText.text = SceneManager.GetActiveScene().name;
			this.startRoundBackDrop.GetComponent<Image>().color = new Color(this.startRoundBackDrop.GetComponent<Image>().color.r, this.startRoundBackDrop.GetComponent<Image>().color.g, this.startRoundBackDrop.GetComponent<Image>().color.b, 0.92f);
			SoundManager.Instance.PlaySound(RoundManager.Instance.swooshClip[0]);
			this.startRoundImageOne.DOMove(this.startRoundImageOneActivePos.position, 0.4f, false).SetEase(Ease.OutSine);
			this.startRoundImageTwo.DOMove(this.startRoundImageTwoActivePos.position, 0.4f, false).SetEase(Ease.OutSine);
			this.startRoundImageThree.DOMove(this.startRoundImageThreeActivePos.position, 0.4f, false).SetEase(Ease.OutSine);
			yield return new WaitForSeconds(1.8f);
			this.startRoundBackDrop.GetComponent<Image>().DOColor(new Color(this.startRoundBackDrop.GetComponent<Image>().color.r, this.startRoundBackDrop.GetComponent<Image>().color.g, this.startRoundBackDrop.GetComponent<Image>().color.b, 0f), 0.4f);
			this.startRoundImageOne.DOMove(this.startRoundImageOneRestPos.position, 0.4f, false).SetEase(Ease.OutSine);
			this.startRoundImageTwo.DOMove(this.startRoundImageTwoRestPos.position, 0.4f, false).SetEase(Ease.OutSine);
			this.startRoundImageThree.DOMove(this.startRoundImageThreeRestPos.position, 0.4f, false).SetEase(Ease.OutSine);
			SoundManager.Instance.PlaySound(RoundManager.Instance.swooshClip[1]);
		}
		this.InvokeRoundStarted();
		yield return new WaitForSeconds(0.4f);
		this.startRoundTextTitle.text = "TAKE " + visualTake.ToString();
		SoundManager.Instance.PlaySound(this.startMatchClip);
		this.crosshair.SetActive(false);
		this.startRoundText.text = "GET";
		yield return new WaitForSeconds(0.4f);
		this.startRoundText.text = "READY";
		yield return new WaitForSeconds(0.4f);
		this.startRoundText.text = "GO!";
		this.crosshair.SetActive(true);
		this.onStartRoundScreen = true;
		yield return new WaitForSeconds(0.4f);
		this.startRoundText.text = "";
		this.startRoundTextTitle.text = "";
		this.container.localScale = Vector3.zero;
		base.StartCoroutine(this.ChangeBoolStartRound());
		this.canShow = true;
		yield break;
	}

	// Token: 0x06000CF8 RID: 3320 RVA: 0x000592B3 File Offset: 0x000574B3
	private IEnumerator ChangeBoolStartRound()
	{
		yield return new WaitForSeconds(0.4f);
		this.onStartRoundScreen = false;
		yield break;
	}

	// Token: 0x06000CF9 RID: 3321 RVA: 0x000592C2 File Offset: 0x000574C2
	public void ShowEnemyHealth(float h, PlayerHealth ph)
	{
		base.StartCoroutine(this.ShowEnemyHealthCoroutine(h, ph));
	}

	// Token: 0x06000CFA RID: 3322 RVA: 0x000592D3 File Offset: 0x000574D3
	private IEnumerator ShowEnemyHealthCoroutine(float h, PlayerHealth ph)
	{
		yield return new WaitForSeconds(0.2f);
		if (ph.SyncAccessor_health <= 0f)
		{
			if (!GameManager.Instance.SyncAccessor_roundWasWon)
			{
				this.enemyHealthText.text = "ENEMY HEALTH : " + Mathf.Ceil(h / 4f * 100f).ToString() + " HP";
			}
			if (!GameManager.Instance.SyncAccessor_roundWasWon)
			{
				this.deadText.text = "DEAD";
			}
		}
		yield return new WaitForSeconds(2.7f);
		this.enemyHealthText.text = "";
		this.deadText.text = "";
		yield break;
	}

	// Token: 0x06000CFB RID: 3323 RVA: 0x000592F0 File Offset: 0x000574F0
	public void SetActiveAfterSecond(GameObject obj)
	{
		base.StartCoroutine(this.SetActiveAfterSecondCoroutine(obj));
	}

	// Token: 0x06000CFC RID: 3324 RVA: 0x00059300 File Offset: 0x00057500
	private IEnumerator SetActiveAfterSecondCoroutine(GameObject obj)
	{
		yield return new WaitForSeconds(this.time);
		obj.SetActive(true);
		yield break;
	}

	// Token: 0x06000CFD RID: 3325 RVA: 0x00059316 File Offset: 0x00057516
	public void SetActiveOppositeAfterSecond(GameObject obj)
	{
		base.StartCoroutine(this.SetActiveOppositeAfterSecondCoroutine(obj));
	}

	// Token: 0x06000CFE RID: 3326 RVA: 0x00059326 File Offset: 0x00057526
	private IEnumerator SetActiveOppositeAfterSecondCoroutine(GameObject obj)
	{
		obj.SetActive(!obj.activeSelf);
		yield return new WaitForSeconds(this.time2);
		obj.SetActive(!obj.activeSelf);
		yield break;
	}

	// Token: 0x06000CFF RID: 3327 RVA: 0x0005933C File Offset: 0x0005753C
	public void DisplayServerDownPopup()
	{
		this.serverDownPopup.SetActive(true);
	}

	// Token: 0x06000D00 RID: 3328 RVA: 0x0005934A File Offset: 0x0005754A
	private void VoiceChat()
	{
		if (this.chatting)
		{
			return;
		}
		if (!this.voiceChatText)
		{
			return;
		}
		if (this.isRecording)
		{
			this.voiceChatText.SetActive(true);
			return;
		}
		this.voiceChatText.SetActive(false);
	}

	// Token: 0x06000D01 RID: 3329 RVA: 0x00059384 File Offset: 0x00057584
	public void ShowInviteViewport(bool show, Transform viewport)
	{
		if (show)
		{
			viewport.DOMove(this.shownInvitePos.position, 0.3f, false);
			return;
		}
		viewport.DOMove(this.hiddenInvitePos.position, 0.3f, false);
	}

	// Token: 0x06000D02 RID: 3330 RVA: 0x000593BA File Offset: 0x000575BA
	public void PlaySoundWithGamepad()
	{
		if (!this.gamepad)
		{
			return;
		}
		SoundManager.Instance.PlaySound(this.genericMenuClip);
	}

	// Token: 0x04000ABB RID: 2747
	public bool pause;

	// Token: 0x04000ABC RID: 2748
	public bool gamepad;

	// Token: 0x04000ABD RID: 2749
	public bool chatting;

	// Token: 0x04000ABE RID: 2750
	public bool startRound;

	// Token: 0x04000ABF RID: 2751
	public bool rebinding;

	// Token: 0x04000AC0 RID: 2752
	public bool serverStarted;

	// Token: 0x04000AC1 RID: 2753
	public bool inMainMenu;

	// Token: 0x04000AC2 RID: 2754
	public bool inVictoryMenu;

	// Token: 0x04000AC3 RID: 2755
	public bool otherPauseBools;

	// Token: 0x04000AC4 RID: 2756
	public bool gameStarted;

	// Token: 0x04000AC5 RID: 2757
	[SerializeField]
	private bool canChat;

	// Token: 0x04000AC6 RID: 2758
	[Space]
	[SerializeField]
	private FriendList friendListScript;

	// Token: 0x04000AC7 RID: 2759
	[Space]
	[HideInInspector]
	public bool steamPlaying;

	// Token: 0x04000AC8 RID: 2760
	private GameObject ChatBox;

	// Token: 0x04000AC9 RID: 2761
	public GameObject sequenceDisplayGameObject;

	// Token: 0x04000ACA RID: 2762
	public static PauseManager Instance;

	// Token: 0x04000ACB RID: 2763
	[SerializeField]
	private InputAction menu;

	// Token: 0x04000ACC RID: 2764
	[SerializeField]
	private InputAction gamepadAny;

	// Token: 0x04000ACD RID: 2765
	[SerializeField]
	private InputAction keyboardAny;

	// Token: 0x04000ACE RID: 2766
	private PlayerControls _playerInput;

	// Token: 0x04000ACF RID: 2767
	[SerializeField]
	private GameObject pauseMenu;

	// Token: 0x04000AD0 RID: 2768
	public GameObject tabScreen;

	// Token: 0x04000AD1 RID: 2769
	[SerializeField]
	private GameObject firstInterface;

	// Token: 0x04000AD2 RID: 2770
	[SerializeField]
	private GameObject secondInterface;

	// Token: 0x04000AD3 RID: 2771
	[SerializeField]
	private GameObject mainMenu;

	// Token: 0x04000AD4 RID: 2772
	[SerializeField]
	private GameObject resumeButton3D;

	// Token: 0x04000AD5 RID: 2773
	[SerializeField]
	private GameObject optionsMenu;

	// Token: 0x04000AD6 RID: 2774
	public GameObject minimalistUi;

	// Token: 0x04000AD7 RID: 2775
	public TextMeshProUGUI minimalistHealthText;

	// Token: 0x04000AD8 RID: 2776
	public TextMeshProUGUI minimalFpsText;

	// Token: 0x04000AD9 RID: 2777
	public TextMeshProUGUI minimalPingText;

	// Token: 0x04000ADA RID: 2778
	[SerializeField]
	private MoveUIObject firstInterface3D;

	// Token: 0x04000ADB RID: 2779
	[SerializeField]
	private GameObject serverDownPopup;

	// Token: 0x04000ADC RID: 2780
	[SerializeField]
	private GameObject onePlayerLeftPopup;

	// Token: 0x04000ADD RID: 2781
	[SerializeField]
	private GameObject infoPopup;

	// Token: 0x04000ADE RID: 2782
	private List<string> TextToShow = new List<string>();

	// Token: 0x04000ADF RID: 2783
	public TextMeshProUGUI rightGunAmmo;

	// Token: 0x04000AE0 RID: 2784
	public TextMeshProUGUI leftGunAmmo;

	// Token: 0x04000AE1 RID: 2785
	public TextMeshProUGUI rightGunAmmoReload;

	// Token: 0x04000AE2 RID: 2786
	public TextMeshProUGUI leftGunAmmoReload;

	// Token: 0x04000AE3 RID: 2787
	public TextMeshProUGUI grabPopup;

	// Token: 0x04000AE4 RID: 2788
	public TextMeshProUGUI interactPopup;

	// Token: 0x04000AE5 RID: 2789
	[SerializeField]
	private Transform posRightDown;

	// Token: 0x04000AE6 RID: 2790
	[SerializeField]
	private Transform posRightUp;

	// Token: 0x04000AE7 RID: 2791
	[SerializeField]
	private Transform posLeftDown;

	// Token: 0x04000AE8 RID: 2792
	[SerializeField]
	private Transform posLeftUp;

	// Token: 0x04000AE9 RID: 2793
	public AudioClip matchChatClip;

	// Token: 0x04000AEA RID: 2794
	public AudioClip genericMenuClip;

	// Token: 0x04000AEB RID: 2795
	public AudioClip pressMenuClip;

	// Token: 0x04000AEC RID: 2796
	public AudioClip releaseMenuClip;

	// Token: 0x04000AED RID: 2797
	public AudioClip closeMenuClip;

	// Token: 0x04000AEE RID: 2798
	public AudioClip[] deathAudioClip;

	// Token: 0x04000AEF RID: 2799
	public bool nonSteamworksTransport;

	// Token: 0x04000AF0 RID: 2800
	[Space]
	public string selfNameLogColor;

	// Token: 0x04000AF1 RID: 2801
	public string enemyNameLogColor;

	// Token: 0x04000AF3 RID: 2803
	public static bool BetweenRounds;

	// Token: 0x04000AF5 RID: 2805
	[SerializeField]
	private TextMeshProUGUI interactPromptText;

	// Token: 0x04000AF6 RID: 2806
	[SerializeField]
	private TextMeshProUGUI interactPromptTextGamepad;

	// Token: 0x04000AF7 RID: 2807
	public string InteractPromptLetter;

	// Token: 0x04000AF8 RID: 2808
	private float serverTimer = -2f;

	// Token: 0x04000AF9 RID: 2809
	[Space]
	[SerializeField]
	private TextMeshProUGUI startRoundText;

	// Token: 0x04000AFA RID: 2810
	[SerializeField]
	private TextMeshProUGUI startRoundTextTitle;

	// Token: 0x04000AFB RID: 2811
	[SerializeField]
	private TextMeshProUGUI enemyHealthText;

	// Token: 0x04000AFC RID: 2812
	[SerializeField]
	private TextMeshProUGUI deadText;

	// Token: 0x04000AFD RID: 2813
	[SerializeField]
	private AudioClip startMatchClip;

	// Token: 0x04000AFE RID: 2814
	[SerializeField]
	private GameObject crosshair;

	// Token: 0x04000AFF RID: 2815
	[Space]
	[Header("Start Round Screens")]
	[SerializeField]
	private TextMeshProUGUI setText;

	// Token: 0x04000B00 RID: 2816
	[SerializeField]
	private TextMeshProUGUI mapText;

	// Token: 0x04000B01 RID: 2817
	[Space]
	[SerializeField]
	private Transform container;

	// Token: 0x04000B02 RID: 2818
	[SerializeField]
	private Transform startRoundBackDrop;

	// Token: 0x04000B03 RID: 2819
	[SerializeField]
	private Transform startRoundImageOne;

	// Token: 0x04000B04 RID: 2820
	[SerializeField]
	private Transform startRoundImageTwo;

	// Token: 0x04000B05 RID: 2821
	[SerializeField]
	private Transform startRoundImageThree;

	// Token: 0x04000B06 RID: 2822
	[Space]
	[SerializeField]
	private Transform startRoundImageOneRestPos;

	// Token: 0x04000B07 RID: 2823
	[SerializeField]
	private Transform startRoundImageOneActivePos;

	// Token: 0x04000B08 RID: 2824
	[Space]
	[SerializeField]
	private Transform startRoundImageTwoRestPos;

	// Token: 0x04000B09 RID: 2825
	[SerializeField]
	private Transform startRoundImageTwoActivePos;

	// Token: 0x04000B0A RID: 2826
	[Space]
	[SerializeField]
	private Transform startRoundImageThreeRestPos;

	// Token: 0x04000B0B RID: 2827
	[SerializeField]
	private Transform startRoundImageThreeActivePos;

	// Token: 0x04000B0C RID: 2828
	public bool onStartRoundScreen;

	// Token: 0x04000B0D RID: 2829
	public bool onEndRoundScreen;

	// Token: 0x04000B0E RID: 2830
	private Coroutine RoundDelayCoroutine;

	// Token: 0x04000B0F RID: 2831
	private bool canShow = true;

	// Token: 0x04000B10 RID: 2832
	[SerializeField]
	private float time;

	// Token: 0x04000B11 RID: 2833
	[SerializeField]
	private float time2 = 1f;

	// Token: 0x04000B12 RID: 2834
	[Space]
	[SerializeField]
	private GameObject voiceChatText;

	// Token: 0x04000B13 RID: 2835
	public bool isRecording;

	// Token: 0x04000B14 RID: 2836
	[Space]
	[SerializeField]
	private Transform hiddenInvitePos;

	// Token: 0x04000B15 RID: 2837
	[SerializeField]
	private Transform shownInvitePos;

	// Token: 0x02000102 RID: 258
	// (Invoke) Token: 0x06000D05 RID: 3333
	public delegate void StartRoundAction();

	// Token: 0x02000103 RID: 259
	// (Invoke) Token: 0x06000D09 RID: 3337
	public delegate void BeforeSpawnAction();
}
