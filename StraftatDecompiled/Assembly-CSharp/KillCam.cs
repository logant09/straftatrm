using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x0200006C RID: 108
public class KillCam : MonoBehaviour
{
	// Token: 0x0600048D RID: 1165 RVA: 0x0001EDCB File Offset: 0x0001CFCB
	private void Awake()
	{
		this.freeCamCamera = base.GetComponent<Camera>();
		this.freeCamCamera.fieldOfView = Settings.Instance.normalFovValue;
	}

	// Token: 0x0600048E RID: 1166 RVA: 0x0001EDF0 File Offset: 0x0001CFF0
	private void Start()
	{
		this.switchCamText = GameObject.Find("SwitchCamText").GetComponent<TextMeshProUGUI>();
		this.playerNameText = GameObject.Find("PlayerNameText").GetComponent<TextMeshProUGUI>();
		this.playerHpText = GameObject.Find("PlayerHpText").GetComponent<TextMeshProUGUI>();
	}

	// Token: 0x0600048F RID: 1167 RVA: 0x0001EE3C File Offset: 0x0001D03C
	private void OnEnable()
	{
		PlayerControls inputActions = InputManager.inputActions;
		this.move = inputActions.Player.Move;
		this.move.Enable();
		this.interact = inputActions.Player.Interact;
		this.interact.Enable();
		this.run = inputActions.Player.Run;
		this.run.Enable();
		this.lookY = inputActions.Player.MouseY;
		this.lookY.Enable();
		this.lookX = inputActions.Player.MouseX;
		this.lookX.Enable();
		this.lookX.performed += delegate(InputAction.CallbackContext ctx)
		{
			this.mouseInput.x = ctx.ReadValue<float>();
		};
		this.lookY.performed += delegate(InputAction.CallbackContext ctx)
		{
			this.mouseInput.y = ctx.ReadValue<float>();
		};
	}

	// Token: 0x06000490 RID: 1168 RVA: 0x0001EF18 File Offset: 0x0001D118
	private void Update()
	{
		if (PauseManager.Instance.nonSteamworksTransport)
		{
			return;
		}
		float angle;
		float num;
		if (Settings.Instance.toggleTwoAxis)
		{
			angle = this.mouseInput.x * Settings.Instance.horizontalSensitivity * 0.1f * (float)(Settings.Instance.invertMouseX ? -1 : 1) * (float)(PauseManager.Instance.gamepad ? 14 : 1);
			num = this.mouseInput.y * Settings.Instance.verticalSensitivity * 0.1f * (float)(Settings.Instance.invertMouseY ? -1 : 1) * (float)(PauseManager.Instance.gamepad ? 14 : 1);
		}
		else
		{
			angle = this.mouseInput.x * Settings.Instance.mouseSensitivity * 0.1f * (float)(Settings.Instance.invertMouseX ? -1 : 1) * (float)(PauseManager.Instance.gamepad ? 14 : 1);
			num = this.mouseInput.y * Settings.Instance.mouseSensitivity * 0.1f * (float)(Settings.Instance.invertMouseY ? -1 : 1) * (float)(PauseManager.Instance.gamepad ? 14 : 1);
		}
		bool flag = this.run.ReadValue<float>() > 0.1f;
		float x = this.move.ReadValue<Vector2>().x;
		float y = this.move.ReadValue<Vector2>().y;
		int num2 = 0;
		if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.LeftControl))
		{
			num2 = -1;
		}
		if (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Space))
		{
			num2 = 1;
		}
		this.timer -= Time.deltaTime;
		if (this.enemy)
		{
			this.deltaPosition = this.enemy.position - this.tempPosition;
		}
		if (!this.midMatchJoin && !this.midMatchTrigger && GameObject.FindGameObjectsWithTag("PlayerGraphics").Length != 0 && LobbyController.Instance.LocalPlayerController.PlayerSpawner.player == null)
		{
			this.ragdoll = GameObject.FindGameObjectsWithTag("PlayerGraphics")[0].transform;
			Debug.Log("Mid match");
			this.midMatchJoin = true;
		}
		if (this.midMatchJoin)
		{
			this.switchCamText.text = "You joined mid match. You will be spawned next round.";
			this.midMatchTrigger = true;
			if (LobbyController.Instance.LocalPlayerController.PlayerSpawner.player != null)
			{
				this.midMatchJoin = false;
			}
		}
		if (this.enemy == null)
		{
			this.freeCam = false;
			this.switchCamText.text = "";
			this.playerHpText.text = "";
			this.playerNameText.text = "";
			this.triggerLookAtBody = true;
		}
		else if (!this.enemy.gameObject.activeSelf || (this.enemy.gameObject.name != "Graphics" && this.enemy.Find("Graphics") == null))
		{
			this.players = GameObject.FindGameObjectsWithTag("PlayerGraphics");
			if (this.players.Length != 0)
			{
				this.enemy = this.players[0].transform;
			}
			else
			{
				this.enemy = null;
			}
		}
		if (this.freeCam && !PauseManager.Instance.pause)
		{
			if (base.transform.parent != null)
			{
				base.transform.SetParent(null);
			}
			this.timer = -1f;
			base.transform.RotateAround(base.transform.position, Vector3.up, angle);
			base.transform.RotateAround(base.transform.position, base.transform.right, -num);
			base.transform.Translate(base.transform.right * x * (float)(flag ? 30 : 15) * Time.deltaTime, Space.World);
			base.transform.Translate(base.transform.up * (float)num2 * (float)(flag ? 30 : 15) * Time.deltaTime, Space.World);
			base.transform.Translate(base.transform.forward * y * (float)(flag ? 30 : 15) * Time.deltaTime, Space.World);
		}
		if (this.ragdoll)
		{
			if (this.interact.WasPerformedThisFrame() && !PauseManager.Instance.chatting && !this.freeCam)
			{
				this.freeCam = true;
				base.transform.DOKill(false);
				this.hasPressedFreecam = true;
			}
			if (this.triggerLookAtBody && !this.freeCam)
			{
				this.players = GameObject.FindGameObjectsWithTag("PlayerGraphics");
				if (this.players.Length != 0)
				{
					this.enemy = this.players[0].transform;
				}
				this.timer = 3f;
				Transform root = this.ragdoll;
				this.ragdoll = this.FindRecursive("Hips", root);
				this.triggerLookAtBody = false;
			}
			if (this.timer < 0f)
			{
				if (Input.GetKeyDown(KeyCode.H))
				{
					this.hideHud = !this.hideHud;
				}
				if (this.isDead)
				{
					if (this.hideHud)
					{
						this.switchCamText.text = "";
						this.playerHpText.text = "";
						this.playerNameText.text = "";
					}
					else if (this.freeCam)
					{
						this.playerHpText.text = "Free Camera";
						this.playerNameText.text = "";
						this.switchCamText.text = "Mouse Buttons to switch player. " + PauseManager.Instance.InteractPromptLetter + " to toggle free cam. H to hide HUD";
					}
					else
					{
						this.switchCamText.text = "Mouse Buttons to switch player. " + PauseManager.Instance.InteractPromptLetter + " to toggle free cam. H to hide HUD";
						if (this.enemy.GetComponent<PlayerHealth>() != null)
						{
							this.playerHpText.text = string.Format("Health : {0}", Mathf.Ceil(this.enemy.GetComponent<PlayerHealth>().SyncAccessor_health / 4f * 100f));
						}
						else if (this.enemy.GetComponentInParent<PlayerHealth>() != null)
						{
							this.playerHpText.text = string.Format("Health : {0}", Mathf.Ceil(this.enemy.GetComponentInParent<PlayerHealth>().SyncAccessor_health / 4f * 100f));
						}
						if (this.enemy.GetComponent<PlayerValues>() != null)
						{
							this.playerNameText.text = "Player : " + this.enemy.GetComponent<PlayerValues>().SyncAccessor_playerClient.PlayerName;
						}
						else if (this.enemy.GetComponentInParent<PlayerValues>() != null)
						{
							this.playerNameText.text = "Player : " + this.enemy.GetComponentInParent<PlayerValues>().SyncAccessor_playerClient.PlayerName;
						}
					}
				}
				this.players = GameObject.FindGameObjectsWithTag("PlayerGraphics");
				this.alivePlayerCount = this.players.Length;
				if (this.interact.WasPerformedThisFrame() && !PauseManager.Instance.chatting && this.freeCam && !this.hasPressedFreecam)
				{
					this.freeCam = false;
					if (this.spectatePlayerId == this.alivePlayerCount - 1)
					{
						this.spectatePlayerId = 0;
					}
					else
					{
						this.spectatePlayerId++;
					}
					this.spectatePlayerId = Mathf.Clamp(this.spectatePlayerId, 0, this.alivePlayerCount - 1);
					this.enemy = this.players[this.spectatePlayerId].transform;
				}
				if (Input.GetMouseButtonDown(0))
				{
					this.freeCam = false;
					if (this.spectatePlayerId == this.alivePlayerCount - 1)
					{
						this.spectatePlayerId = 0;
					}
					else
					{
						this.spectatePlayerId++;
					}
					this.spectatePlayerId = Mathf.Clamp(this.spectatePlayerId, 0, this.alivePlayerCount - 1);
					this.enemy = this.players[this.spectatePlayerId].transform;
				}
				if (Input.GetMouseButtonDown(1))
				{
					this.freeCam = false;
					if (this.spectatePlayerId == 0)
					{
						this.spectatePlayerId = this.alivePlayerCount - 1;
					}
					else
					{
						this.spectatePlayerId--;
					}
					this.spectatePlayerId = Mathf.Clamp(this.spectatePlayerId, 0, this.alivePlayerCount - 1);
					this.enemy = this.players[this.spectatePlayerId].transform;
				}
				if (!this.freeCam)
				{
					base.transform.DOMove(this.enemy.position + new Vector3(0f, 2.3f, 0f) - this.enemy.forward * (float)((this.alivePlayerCount > 1) ? 1 : -1) * 2.3f, (float)((this.timer > -1f) ? 1 : 0), false);
					base.transform.DOLookAt(this.enemy.position + new Vector3(0f, 1.7f, 0f), (this.timer > -1f) ? 0.4f : 0f, AxisConstraint.None, null);
				}
			}
			else if (!this.freeCam)
			{
				base.transform.DOLookAt(this.ragdoll.position, 0f, AxisConstraint.None, null);
				base.transform.position = this.firstPosition;
				base.transform.SetParent(null);
			}
		}
		if (Input.GetMouseButtonDown(0) && this.timer > 0f && this.timer < 2.7f)
		{
			this.timer = 0f;
		}
		if (this.enemy && !this.freeCam)
		{
			this.tempPosition = this.enemy.position;
		}
		this.hasPressedFreecam = false;
	}

	// Token: 0x06000491 RID: 1169 RVA: 0x0001F930 File Offset: 0x0001DB30
	private Transform FindRecursive(string name, Transform root)
	{
		Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>(true);
		Transform result = null;
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.gameObject.name == name)
			{
				result = transform;
				break;
			}
		}
		return result;
	}

	// Token: 0x06000492 RID: 1170 RVA: 0x0001F974 File Offset: 0x0001DB74
	private void OnDisable()
	{
		this.move.Disable();
		this.interact.Disable();
		this.run.Disable();
		this.lookY.Disable();
		this.lookX.Disable();
		this.switchCamText.text = "";
		this.playerHpText.text = "";
		this.playerNameText.text = "";
	}

	// Token: 0x040004A3 RID: 1187
	public InputAction move;

	// Token: 0x040004A4 RID: 1188
	public InputAction run;

	// Token: 0x040004A5 RID: 1189
	public InputAction interact;

	// Token: 0x040004A6 RID: 1190
	public InputAction lookX;

	// Token: 0x040004A7 RID: 1191
	public InputAction lookY;

	// Token: 0x040004A8 RID: 1192
	public Transform enemy;

	// Token: 0x040004A9 RID: 1193
	public Transform ragdoll;

	// Token: 0x040004AA RID: 1194
	public Vector3 firstPosition;

	// Token: 0x040004AB RID: 1195
	private bool killcam;

	// Token: 0x040004AC RID: 1196
	public bool triggerLookAtBody;

	// Token: 0x040004AD RID: 1197
	public bool ragdollCam;

	// Token: 0x040004AE RID: 1198
	public bool isDead;

	// Token: 0x040004AF RID: 1199
	private float timer;

	// Token: 0x040004B0 RID: 1200
	private Vector3 deltaPosition;

	// Token: 0x040004B1 RID: 1201
	private Vector3 tempPosition;

	// Token: 0x040004B2 RID: 1202
	private GameObject[] players;

	// Token: 0x040004B3 RID: 1203
	private int alivePlayerCount;

	// Token: 0x040004B4 RID: 1204
	private int spectatePlayerId;

	// Token: 0x040004B5 RID: 1205
	private TextMeshProUGUI switchCamText;

	// Token: 0x040004B6 RID: 1206
	private TextMeshProUGUI playerNameText;

	// Token: 0x040004B7 RID: 1207
	private TextMeshProUGUI playerHpText;

	// Token: 0x040004B8 RID: 1208
	private bool midMatchJoin;

	// Token: 0x040004B9 RID: 1209
	private bool midMatchTrigger;

	// Token: 0x040004BA RID: 1210
	private bool freeCam;

	// Token: 0x040004BB RID: 1211
	private bool hideHud;

	// Token: 0x040004BC RID: 1212
	private bool hasPressedFreecam;

	// Token: 0x040004BD RID: 1213
	private Camera freeCamCamera;

	// Token: 0x040004BE RID: 1214
	private Vector2 mouseInput;
}
