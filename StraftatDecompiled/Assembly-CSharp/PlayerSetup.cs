using System;
using System.Collections;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Object.Synchronizing;
using FishNet.Serializing;
using FishNet.Transporting;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x0200003D RID: 61
public class PlayerSetup : NetworkBehaviour
{
	// Token: 0x060002E4 RID: 740 RVA: 0x00018081 File Offset: 0x00016281
	private IEnumerator GetPlayersName()
	{
		yield return new WaitForSeconds(0.5f);
		yield break;
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x0001808C File Offset: 0x0001628C
	public override void OnStartClient()
	{
		base.OnStartClient();
		if (!base.IsOwner)
		{
			for (int i = 0; i < this.componentsToDisableForEnemy.Length; i++)
			{
				this.componentsToDisableForEnemy[i].enabled = false;
			}
			for (int j = 0; j < this.gameObjectToDisableForEnemy.Length; j++)
			{
				this.gameObjectToDisableForEnemy[j].SetActive(false);
			}
			base.enabled = false;
		}
		else
		{
			for (int k = 0; k < this.gameObjectsToDisableForMe.Length; k++)
			{
				this.gameObjectsToDisableForMe[k].gameObject.SetActive(false);
			}
			for (int l = 0; l < this.componentsToDisableForMe.Length; l++)
			{
				this.componentsToDisableForMe[l].enabled = false;
			}
			for (int m = 0; m < this.audioMuteForMe.Length; m++)
			{
				this.audioMuteForMe[m].mute = true;
			}
			for (int n = 0; n < this.cameras.Length; n++)
			{
				this.cameras[n].enabled = true;
			}
			if (PauseManager.Instance.minimalistUi != null)
			{
				this.HideHUD(Settings.Instance.minimalistUi);
			}
			if (Settings.Instance.qualitySetting < 2)
			{
				if (Settings.Instance.qualitySetting == 1)
				{
					this.cameras[0].cullingMask = this.lowMask;
					this.cameras[1].enabled = false;
				}
				if (Settings.Instance.qualitySetting == 0)
				{
					this.cameras[0].cullingMask = this.lowMask;
					this.cameras[1].enabled = false;
					this.cameras[2].enabled = false;
					this.HideHUD(true);
				}
			}
			else
			{
				this.cameras[0].cullingMask = this.highMask;
			}
			if (Settings.Instance.motionBlur)
			{
				this.ChangeMotionBlur(true);
			}
			this.CmdChangeDress(base.gameObject, CosmeticsManager.Instance.currenthat, base.transform.forward);
			this.hatToWearPosition.gameObject.SetActive(false);
			base.gameObject.layer = 6;
			this.SetGameLayerRecursive(this.graphics, 16);
			Collider[] componentsInChildren = this.suppression.GetComponentsInChildren<Collider>();
			for (int num = 0; num < componentsInChildren.Length; num++)
			{
				componentsInChildren[num].enabled = false;
			}
			if (GameObject.Find("Main Camera") != null)
			{
				GameObject.Find("Main Camera").GetComponent<KillCam>().ragdoll = null;
				GameObject.Find("Main Camera").GetComponent<KillCam>().enemy = null;
			}
			FirstPersonController component = base.GetComponent<FirstPersonController>();
			Settings.Instance.localPlayer = component;
			Crosshair.Instance.player = component;
			PauseManager.Instance.ChangeAmmoText("---", "", true);
			PauseManager.Instance.ChangeAmmoText("---", "", false);
			PlayerManager component2 = base.GetComponent<PlayerValues>().SyncAccessor_playerClient.GetComponent<PlayerManager>();
			component2.player = component;
			component2.WaitForRoundStartCoroutineStart();
			if (SceneMotor.Instance != null && SceneMotor.Instance.testMap && base.GetComponentInChildren<HUDTween>() != null)
			{
				base.GetComponentInChildren<HUDTween>().MoveUp();
			}
		}
		this.graphics.transform.localPosition = new Vector3(0f, -0.2f, 0f);
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x000183D0 File Offset: 0x000165D0
	public void ChangeMotionBlur(bool state)
	{
		MotionBlur motionBlur;
		if (base.GetComponent<FirstPersonController>().volume.profile.TryGetSettings<MotionBlur>(out motionBlur))
		{
			motionBlur.enabled.value = state;
		}
	}

	// Token: 0x060002E7 RID: 743 RVA: 0x00018402 File Offset: 0x00016602
	[ServerRpc]
	public void EnableTaserEffectServer()
	{
		this.RpcWriter___Server_EnableTaserEffectServer_2166136261();
	}

	// Token: 0x060002E8 RID: 744 RVA: 0x0001840A File Offset: 0x0001660A
	[ObserversRpc(RunLocally = true)]
	private void EnableTaserEffectClient()
	{
		this.RpcWriter___Observers_EnableTaserEffectClient_2166136261();
		this.RpcLogic___EnableTaserEffectClient_2166136261();
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x00018418 File Offset: 0x00016618
	[ServerRpc(RunLocally = true)]
	public void ChangeSkinWidth(float value)
	{
		this.RpcWriter___Server_ChangeSkinWidth_431000436(value);
		this.RpcLogic___ChangeSkinWidth_431000436(value);
	}

	// Token: 0x060002EA RID: 746 RVA: 0x0001842E File Offset: 0x0001662E
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	public void ChangeSkinWidthObservers(float value)
	{
		this.RpcWriter___Observers_ChangeSkinWidthObservers_431000436(value);
		this.RpcLogic___ChangeSkinWidthObservers_431000436(value);
	}

	// Token: 0x060002EB RID: 747 RVA: 0x00018444 File Offset: 0x00016644
	public void HideHUD(bool hide)
	{
		this.hudObject.SetActive(!hide);
		PauseManager.Instance.minimalistUi.SetActive(hide);
		if (this.hudObject.activeSelf && !PauseManager.Instance.onStartRoundScreen && base.GetComponent<FirstPersonController>().SyncAccessor_canMove)
		{
			base.GetComponentInChildren<HUDTween>().MoveUp();
		}
	}

	// Token: 0x060002EC RID: 748 RVA: 0x000184A4 File Offset: 0x000166A4
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060002ED RID: 749 RVA: 0x000184C3 File Offset: 0x000166C3
	private void Start()
	{
		PauseManager.Instance.serverStarted = true;
		this.controller = base.GetComponent<FirstPersonController>();
	}

	// Token: 0x060002EE RID: 750 RVA: 0x000184DC File Offset: 0x000166DC
	private void Update()
	{
		if (Camera.main != null)
		{
			this.sceneCamera = Camera.main;
			Camera.main.enabled = false;
			this.sceneCamera.GetComponent<AudioListener>().enabled = false;
		}
		if (Settings.Instance.localPlayer == null)
		{
			Settings.Instance.localPlayer = base.GetComponent<FirstPersonController>();
		}
		if (!this.controller.SyncAccessor_canMove && this.wasMoving)
		{
			Debug.Log(this.wasMoving);
			this.StunMatServer(1);
			this.wasMoving = false;
			this.canMoveAgain = true;
			return;
		}
		if (this.canMoveAgain && this.controller.SyncAccessor_canMove)
		{
			this.StunMatServer(0);
			this.canMoveAgain = false;
			this.wasMoving = true;
		}
	}

	// Token: 0x060002EF RID: 751 RVA: 0x000185A4 File Offset: 0x000167A4
	[ServerRpc]
	private void CmdChangeDress(GameObject player, GameObject temphat, Vector3 direction)
	{
		this.RpcWriter___Server_CmdChangeDress_1876325648(player, temphat, direction);
	}

	// Token: 0x060002F0 RID: 752 RVA: 0x000185B8 File Offset: 0x000167B8
	[ObserversRpc(BufferLast = true)]
	private void ChangeDress(GameObject player, GameObject temphat, Vector3 direction)
	{
		this.RpcWriter___Observers_ChangeDress_1876325648(player, temphat, direction);
	}

	// Token: 0x060002F1 RID: 753 RVA: 0x000185D7 File Offset: 0x000167D7
	[ServerRpc(RunLocally = true)]
	private void StunMatServer(int i)
	{
		this.RpcWriter___Server_StunMatServer_3316948804(i);
		this.RpcLogic___StunMatServer_3316948804(i);
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x000185F0 File Offset: 0x000167F0
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void StunMatObservers(int i)
	{
		this.RpcWriter___Observers_StunMatObservers_3316948804(i);
		this.RpcLogic___StunMatObservers_3316948804(i);
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x00018611 File Offset: 0x00016811
	public void StartLights()
	{
		base.StartCoroutine(this.StartingRound());
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x00018620 File Offset: 0x00016820
	private IEnumerator StartingRound()
	{
		this.startLights.SetActive(true);
		yield return new WaitForSeconds(1.5f);
		this.startLights.SetActive(false);
		yield break;
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x00018630 File Offset: 0x00016830
	private void OnDisable()
	{
		Settings.Instance.localPlayer = null;
		if (this.sceneCamera != null)
		{
			this.sceneCamera.enabled = true;
			this.sceneCamera.GetComponent<AudioListener>().enabled = true;
		}
		if (base.IsOwner)
		{
			this.EnemyHealth();
		}
		if (base.IsOwner)
		{
			PauseManager.Instance.minimalistUi.SetActive(false);
		}
		if (base.IsOwner)
		{
			PauseManager.Instance.ShowEnemyHealth(this.enemyHealth, base.GetComponent<PlayerHealth>());
		}
		PauseManager.Instance.MoveAmmoDisplay(false, true);
		PauseManager.Instance.MoveAmmoDisplay(false, false);
		PauseManager.Instance.ChangeAmmoText("---", "", true);
		PauseManager.Instance.ChangeAmmoText("---", "", false);
	}

	// Token: 0x060002F6 RID: 758 RVA: 0x000186FC File Offset: 0x000168FC
	public void EnemyHealth()
	{
		if (GameObject.FindGameObjectsWithTag("Player").Length == 0)
		{
			this.enemyHealth = 0f;
			return;
		}
		if (!(this.sceneCamera != null))
		{
			foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("Player"))
			{
				if (gameObject.GetComponent<PlayerHealth>() != base.GetComponent<PlayerHealth>())
				{
					this.enemyHealth = gameObject.GetComponent<PlayerHealth>().SyncAccessor_health;
					return;
				}
			}
			return;
		}
		if (!(this.sceneCamera.GetComponent<KillCam>().enemy != null))
		{
			foreach (GameObject gameObject2 in GameObject.FindGameObjectsWithTag("Player"))
			{
				if (gameObject2.GetComponent<PlayerHealth>() != base.GetComponent<PlayerHealth>())
				{
					this.enemyHealth = gameObject2.GetComponent<PlayerHealth>().SyncAccessor_health;
					return;
				}
			}
			return;
		}
		if (this.sceneCamera.GetComponent<KillCam>().enemy.GetComponent<PlayerHealth>() != null)
		{
			this.enemyHealth = this.sceneCamera.GetComponent<KillCam>().enemy.GetComponent<PlayerHealth>().SyncAccessor_health;
			return;
		}
		if (this.sceneCamera.GetComponent<KillCam>().enemy.GetComponentInParent<PlayerHealth>() != null)
		{
			this.enemyHealth = this.sceneCamera.GetComponent<KillCam>().enemy.GetComponentInParent<PlayerHealth>().SyncAccessor_health;
			return;
		}
		foreach (GameObject gameObject3 in GameObject.FindGameObjectsWithTag("Player"))
		{
			if (gameObject3.GetComponent<PlayerHealth>() != base.GetComponent<PlayerHealth>())
			{
				this.enemyHealth = gameObject3.GetComponent<PlayerHealth>().SyncAccessor_health;
				return;
			}
		}
	}

	// Token: 0x060002F7 RID: 759 RVA: 0x00018898 File Offset: 0x00016A98
	private void SetGameLayerRecursive(GameObject _go, int _layer)
	{
		_go.layer = _layer;
		foreach (object obj in _go.transform)
		{
			Transform transform = (Transform)obj;
			transform.gameObject.layer = _layer;
			if (transform.GetComponentInChildren<Transform>() != null)
			{
				this.SetGameLayerRecursive(transform.gameObject, _layer);
			}
		}
	}

	// Token: 0x060002F9 RID: 761 RVA: 0x0001892C File Offset: 0x00016B2C
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_PlayerSetup_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_PlayerSetup_Assembly-CSharp.dll = true;
		this.syncVar___cig = new SyncVar<int>(this, 1U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.cig);
		this.syncVar___mat = new SyncVar<int>(this, 0U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.mat);
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_EnableTaserEffectServer_2166136261));
		base.RegisterObserversRpc(1U, new ClientRpcDelegate(this.RpcReader___Observers_EnableTaserEffectClient_2166136261));
		base.RegisterServerRpc(2U, new ServerRpcDelegate(this.RpcReader___Server_ChangeSkinWidth_431000436));
		base.RegisterObserversRpc(3U, new ClientRpcDelegate(this.RpcReader___Observers_ChangeSkinWidthObservers_431000436));
		base.RegisterServerRpc(4U, new ServerRpcDelegate(this.RpcReader___Server_CmdChangeDress_1876325648));
		base.RegisterObserversRpc(5U, new ClientRpcDelegate(this.RpcReader___Observers_ChangeDress_1876325648));
		base.RegisterServerRpc(6U, new ServerRpcDelegate(this.RpcReader___Server_StunMatServer_3316948804));
		base.RegisterObserversRpc(7U, new ClientRpcDelegate(this.RpcReader___Observers_StunMatObservers_3316948804));
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___PlayerSetup));
	}

	// Token: 0x060002FA RID: 762 RVA: 0x00018A6A File Offset: 0x00016C6A
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_PlayerSetup_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_PlayerSetup_Assembly-CSharp.dll = true;
		this.syncVar___cig.SetRegistered();
		this.syncVar___mat.SetRegistered();
	}

	// Token: 0x060002FB RID: 763 RVA: 0x00018A93 File Offset: 0x00016C93
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060002FC RID: 764 RVA: 0x00018AA4 File Offset: 0x00016CA4
	private void RpcWriter___Server_EnableTaserEffectServer_2166136261()
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		base.SendServerRpc(0U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060002FD RID: 765 RVA: 0x00018B98 File Offset: 0x00016D98
	public void RpcLogic___EnableTaserEffectServer_2166136261()
	{
		this.EnableTaserEffectClient();
	}

	// Token: 0x060002FE RID: 766 RVA: 0x00018BA0 File Offset: 0x00016DA0
	private void RpcReader___Server_EnableTaserEffectServer_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___EnableTaserEffectServer_2166136261();
	}

	// Token: 0x060002FF RID: 767 RVA: 0x00018BD4 File Offset: 0x00016DD4
	private void RpcWriter___Observers_EnableTaserEffectClient_2166136261()
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		base.SendObserversRpc(1U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000300 RID: 768 RVA: 0x00018C7D File Offset: 0x00016E7D
	private void RpcLogic___EnableTaserEffectClient_2166136261()
	{
		this.wasMoving = true;
	}

	// Token: 0x06000301 RID: 769 RVA: 0x00018C88 File Offset: 0x00016E88
	private void RpcReader___Observers_EnableTaserEffectClient_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___EnableTaserEffectClient_2166136261();
	}

	// Token: 0x06000302 RID: 770 RVA: 0x00018CB4 File Offset: 0x00016EB4
	private void RpcWriter___Server_ChangeSkinWidth_431000436(float value)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteSingle(value, AutoPackType.Unpacked);
		base.SendServerRpc(2U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000303 RID: 771 RVA: 0x00018DBA File Offset: 0x00016FBA
	public void RpcLogic___ChangeSkinWidth_431000436(float value)
	{
		this.ChangeSkinWidthObservers(value);
	}

	// Token: 0x06000304 RID: 772 RVA: 0x00018DC4 File Offset: 0x00016FC4
	private void RpcReader___Server_ChangeSkinWidth_431000436(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		float value = PooledReader0.ReadSingle(AutoPackType.Unpacked);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___ChangeSkinWidth_431000436(value);
	}

	// Token: 0x06000305 RID: 773 RVA: 0x00018E18 File Offset: 0x00017018
	private void RpcWriter___Observers_ChangeSkinWidthObservers_431000436(float value)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteSingle(value, AutoPackType.Unpacked);
		base.SendObserversRpc(3U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000306 RID: 774 RVA: 0x00018ED3 File Offset: 0x000170D3
	public void RpcLogic___ChangeSkinWidthObservers_431000436(float value)
	{
		this.graphics.transform.localPosition = new Vector3(0f, -value, 0f);
	}

	// Token: 0x06000307 RID: 775 RVA: 0x00018EF8 File Offset: 0x000170F8
	private void RpcReader___Observers_ChangeSkinWidthObservers_431000436(PooledReader PooledReader0, Channel channel)
	{
		float value = PooledReader0.ReadSingle(AutoPackType.Unpacked);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___ChangeSkinWidthObservers_431000436(value);
	}

	// Token: 0x06000308 RID: 776 RVA: 0x00018F38 File Offset: 0x00017138
	private void RpcWriter___Server_CmdChangeDress_1876325648(GameObject player, GameObject temphat, Vector3 direction)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteGameObject(player);
		writer.WriteGameObject(temphat);
		writer.WriteVector3(direction);
		base.SendServerRpc(4U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000309 RID: 777 RVA: 0x00019053 File Offset: 0x00017253
	private void RpcLogic___CmdChangeDress_1876325648(GameObject player, GameObject temphat, Vector3 direction)
	{
		this.ChangeDress(player, temphat, direction);
	}

	// Token: 0x0600030A RID: 778 RVA: 0x00019060 File Offset: 0x00017260
	private void RpcReader___Server_CmdChangeDress_1876325648(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject player = PooledReader0.ReadGameObject();
		GameObject temphat = PooledReader0.ReadGameObject();
		Vector3 direction = PooledReader0.ReadVector3();
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___CmdChangeDress_1876325648(player, temphat, direction);
	}

	// Token: 0x0600030B RID: 779 RVA: 0x000190C4 File Offset: 0x000172C4
	private void RpcWriter___Observers_ChangeDress_1876325648(GameObject player, GameObject temphat, Vector3 direction)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteGameObject(player);
		writer.WriteGameObject(temphat);
		writer.WriteVector3(direction);
		base.SendObserversRpc(5U, writer, channel, DataOrderType.Default, true, false, false);
		writer.Store();
	}

	// Token: 0x0600030C RID: 780 RVA: 0x00019194 File Offset: 0x00017394
	private void RpcLogic___ChangeDress_1876325648(GameObject player, GameObject temphat, Vector3 direction)
	{
		if (temphat != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(temphat, this.hatToWearPosition.position, Quaternion.identity, this.hatToWearPosition);
			gameObject.AddComponent<HatPosition>();
			gameObject.tag = "Hat";
			gameObject.layer = 18;
			this.hat = gameObject;
			gameObject.GetComponent<HatPosition>().reference = this.hatToWearPosition;
			gameObject.transform.forward = direction;
			gameObject.SetActive(true);
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(CosmeticsManager.Instance.cigs[this.SyncAccessor_cig], this.hatToWearPosition.position, Quaternion.identity, this.hatToWearPosition);
		gameObject2.AddComponent<HatPosition>();
		gameObject2.GetComponent<HatPosition>().reference = this.hatToWearPosition;
		gameObject2.SetActive(true);
		player.GetComponent<PlayerSetup>().normalMat = CosmeticsManager.Instance.mats[this.SyncAccessor_mat];
		GameObject[] array = this.meshesToChange;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].GetComponent<SkinnedMeshRenderer>().material = CosmeticsManager.Instance.mats[this.SyncAccessor_mat];
		}
		array = this.fpArmsSuits;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].GetComponent<SkinnedMeshRenderer>().material = CosmeticsManager.Instance.fparmsMats[this.SyncAccessor_mat];
		}
		if (!base.IsOwner && LobbyController.Instance.LocalPlayerController)
		{
			int teamId = ScoreManager.Instance.GetTeamId(base.GetComponent<PlayerValues>().SyncAccessor_playerClient.PlayerId);
			int teamId2 = ScoreManager.Instance.GetTeamId(LobbyController.Instance.LocalPlayerController.PlayerId);
			if (teamId == teamId2)
			{
				foreach (GameObject gameObject3 in this.gameObjectsToDisableForMe)
				{
					if (gameObject3.name == "SM_Aboubi_Head00")
					{
						Material[] materials = gameObject3.GetComponent<SkinnedMeshRenderer>().materials;
						materials[0].SetFloat("_ASEOutlineWidth", 0.02f * OutlineHandler.OutlineWidthMultiplier);
						materials[0].SetColor("_ASEOutlineColor", OutlineHandler.TeamColor);
						gameObject3.GetComponent<SkinnedMeshRenderer>().materials = materials;
					}
					else
					{
						Material[] materials2 = gameObject3.GetComponent<SkinnedMeshRenderer>().materials;
						materials2[0].SetFloat("_ASEOutlineWidth", 0.04f * OutlineHandler.OutlineWidthMultiplier);
						materials2[0].SetColor("_ASEOutlineColor", OutlineHandler.TeamColor);
						gameObject3.GetComponent<SkinnedMeshRenderer>().materials = materials2;
					}
				}
				return;
			}
			if (GameManager.Instance.SyncAccessor_EnemyOutlinesEnabled)
			{
				foreach (GameObject gameObject4 in this.gameObjectsToDisableForMe)
				{
					if (gameObject4.name == "SM_Aboubi_Head00")
					{
						Material[] materials3 = gameObject4.GetComponent<SkinnedMeshRenderer>().materials;
						materials3[0].SetFloat("_ASEOutlineWidth", 0.02f * OutlineHandler.OutlineWidthMultiplier);
						materials3[0].SetColor("_ASEOutlineColor", OutlineHandler.EnemyColor);
						gameObject4.GetComponent<SkinnedMeshRenderer>().materials = materials3;
					}
					else
					{
						Material[] materials4 = gameObject4.GetComponent<SkinnedMeshRenderer>().materials;
						materials4[0].SetFloat("_ASEOutlineWidth", 0.04f * OutlineHandler.OutlineWidthMultiplier);
						materials4[0].SetColor("_ASEOutlineColor", OutlineHandler.EnemyColor);
						gameObject4.GetComponent<SkinnedMeshRenderer>().materials = materials4;
					}
				}
			}
		}
	}

	// Token: 0x0600030D RID: 781 RVA: 0x000194CC File Offset: 0x000176CC
	private void RpcReader___Observers_ChangeDress_1876325648(PooledReader PooledReader0, Channel channel)
	{
		GameObject player = PooledReader0.ReadGameObject();
		GameObject temphat = PooledReader0.ReadGameObject();
		Vector3 direction = PooledReader0.ReadVector3();
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___ChangeDress_1876325648(player, temphat, direction);
	}

	// Token: 0x0600030E RID: 782 RVA: 0x00019520 File Offset: 0x00017720
	private void RpcWriter___Server_StunMatServer_3316948804(int i)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteInt32(i, AutoPackType.Packed);
		base.SendServerRpc(6U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x0600030F RID: 783 RVA: 0x00019626 File Offset: 0x00017826
	private void RpcLogic___StunMatServer_3316948804(int i)
	{
		this.StunMatObservers(i);
	}

	// Token: 0x06000310 RID: 784 RVA: 0x00019630 File Offset: 0x00017830
	private void RpcReader___Server_StunMatServer_3316948804(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int i = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___StunMatServer_3316948804(i);
	}

	// Token: 0x06000311 RID: 785 RVA: 0x00019684 File Offset: 0x00017884
	private void RpcWriter___Observers_StunMatObservers_3316948804(int i)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteInt32(i, AutoPackType.Packed);
		base.SendObserversRpc(7U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000312 RID: 786 RVA: 0x00019740 File Offset: 0x00017940
	private void RpcLogic___StunMatObservers_3316948804(int i)
	{
		this.stunVFX.SetActive(i == 1);
		foreach (GameObject gameObject in this.fpArms)
		{
			Material[] materials = gameObject.GetComponent<SkinnedMeshRenderer>().materials;
			materials[0].SetFloat("Float2", (float)i);
			gameObject.GetComponent<SkinnedMeshRenderer>().materials = materials;
		}
		foreach (GameObject gameObject2 in this.gameObjectsToDisableForMe)
		{
			if (gameObject2.name == "SM_Aboubi_Head00" || gameObject2.name == "SK_Aboubi00_Hand_Left00" || gameObject2.name == "SK_Aboubi00_Hand_Right00")
			{
				Material[] materials2 = gameObject2.GetComponent<SkinnedMeshRenderer>().materials;
				materials2[0].SetFloat("Float2", (float)i);
				gameObject2.GetComponent<SkinnedMeshRenderer>().materials = materials2;
			}
			else
			{
				Material[] materials3 = gameObject2.GetComponent<SkinnedMeshRenderer>().materials;
				materials3[0].SetFloat("Float2", (float)i);
				gameObject2.GetComponent<SkinnedMeshRenderer>().materials = materials3;
			}
		}
	}

	// Token: 0x06000313 RID: 787 RVA: 0x0001984C File Offset: 0x00017A4C
	private void RpcReader___Observers_StunMatObservers_3316948804(PooledReader PooledReader0, Channel channel)
	{
		int i = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___StunMatObservers_3316948804(i);
	}

	// Token: 0x17000057 RID: 87
	// (get) Token: 0x06000314 RID: 788 RVA: 0x0001988C File Offset: 0x00017A8C
	// (set) Token: 0x06000315 RID: 789 RVA: 0x00019894 File Offset: 0x00017A94
	public int SyncAccessor_mat
	{
		get
		{
			return this.mat;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.mat = value;
			}
			this.syncVar___mat.SetValue(value, value);
		}
	}

	// Token: 0x06000316 RID: 790 RVA: 0x000198CC File Offset: 0x00017ACC
	public virtual bool ReadSyncVar___PlayerSetup(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 == 1U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_cig(this.syncVar___cig.GetValue(true), true);
				return true;
			}
			int value = PooledReader0.ReadInt32(AutoPackType.Packed);
			this.sync___set_value_cig(value, Boolean2);
			return true;
		}
		else
		{
			if (UInt321 != 0U)
			{
				return false;
			}
			if (PooledReader0 == null)
			{
				this.sync___set_value_mat(this.syncVar___mat.GetValue(true), true);
				return true;
			}
			int value2 = PooledReader0.ReadInt32(AutoPackType.Packed);
			this.sync___set_value_mat(value2, Boolean2);
			return true;
		}
	}

	// Token: 0x17000058 RID: 88
	// (get) Token: 0x06000317 RID: 791 RVA: 0x0001996C File Offset: 0x00017B6C
	// (set) Token: 0x06000318 RID: 792 RVA: 0x00019974 File Offset: 0x00017B74
	public int SyncAccessor_cig
	{
		get
		{
			return this.cig;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.cig = value;
			}
			this.syncVar___cig.SetValue(value, value);
		}
	}

	// Token: 0x06000319 RID: 793 RVA: 0x000199AC File Offset: 0x00017BAC
	public virtual void Awake___UserLogic()
	{
		for (int i = 0; i < this.cameras.Length; i++)
		{
			this.cameras[i].enabled = false;
		}
	}

	// Token: 0x04000333 RID: 819
	[SerializeField]
	private Behaviour[] componentsToDisableForEnemy;

	// Token: 0x04000334 RID: 820
	[SerializeField]
	private GameObject[] gameObjectToDisableForEnemy;

	// Token: 0x04000335 RID: 821
	[SerializeField]
	private Behaviour[] componentsToDisableForMe;

	// Token: 0x04000336 RID: 822
	[SerializeField]
	private AudioSource[] audioMuteForMe;

	// Token: 0x04000337 RID: 823
	[SerializeField]
	private GameObject[] gameObjectsToDisableForMe;

	// Token: 0x04000338 RID: 824
	[SerializeField]
	private GameObject[] fpArms;

	// Token: 0x04000339 RID: 825
	[SerializeField]
	private GameObject stunVFX;

	// Token: 0x0400033A RID: 826
	[SerializeField]
	private GameObject colliderParent;

	// Token: 0x0400033B RID: 827
	[SerializeField]
	private GameObject graphics;

	// Token: 0x0400033C RID: 828
	[SerializeField]
	private GameObject suppression;

	// Token: 0x0400033D RID: 829
	[SerializeField]
	private Camera[] cameras;

	// Token: 0x0400033E RID: 830
	[SerializeField]
	private LayerMask lowMask;

	// Token: 0x0400033F RID: 831
	[SerializeField]
	private LayerMask highMask;

	// Token: 0x04000340 RID: 832
	[SyncVar]
	public int mat;

	// Token: 0x04000341 RID: 833
	[SyncVar]
	public int cig;

	// Token: 0x04000342 RID: 834
	[Space]
	[SerializeField]
	private GameObject startLights;

	// Token: 0x04000343 RID: 835
	[SerializeField]
	private GameObject hudObject;

	// Token: 0x04000344 RID: 836
	public Camera sceneCamera;

	// Token: 0x04000345 RID: 837
	private float timer = 1f;

	// Token: 0x04000346 RID: 838
	private bool mainCameraActive;

	// Token: 0x04000347 RID: 839
	private FirstPersonController controller;

	// Token: 0x04000348 RID: 840
	[HideInInspector]
	public bool wasMoving;

	// Token: 0x04000349 RID: 841
	private bool canMoveAgain;

	// Token: 0x0400034A RID: 842
	private bool dress;

	// Token: 0x0400034B RID: 843
	public GameObject hat;

	// Token: 0x0400034C RID: 844
	public Material normalMat;

	// Token: 0x0400034D RID: 845
	[SerializeField]
	private Material normalHeadMat;

	// Token: 0x0400034E RID: 846
	[SerializeField]
	private Material stunMat;

	// Token: 0x0400034F RID: 847
	[SerializeField]
	private Material stunHeadMat;

	// Token: 0x04000350 RID: 848
	private float enemyHealth;

	// Token: 0x04000351 RID: 849
	public GameObject[] meshesToChange;

	// Token: 0x04000352 RID: 850
	public GameObject[] fpArmsSuits;

	// Token: 0x04000353 RID: 851
	public Transform hatToWearPosition;

	// Token: 0x04000354 RID: 852
	public SyncVar<int> syncVar___mat;

	// Token: 0x04000355 RID: 853
	public SyncVar<int> syncVar___cig;

	// Token: 0x04000356 RID: 854
	private bool dll;

	// Token: 0x04000357 RID: 855
	private bool dll;
}
