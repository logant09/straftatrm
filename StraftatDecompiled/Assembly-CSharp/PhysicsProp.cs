using System;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Object.Synchronizing;
using FishNet.Serializing;
using FishNet.Serializing.Generated;
using FishNet.Transporting;
using UnityEngine;

// Token: 0x02000073 RID: 115
public class PhysicsProp : InteractEnvironment
{
	// Token: 0x060004AD RID: 1197 RVA: 0x0001FDA6 File Offset: 0x0001DFA6
	private void Start()
	{
		this.audio = base.GetComponent<AudioSource>();
		this.physics = base.GetComponent<CharacterController>();
		this.col = base.GetComponent<BoxCollider>();
	}

	// Token: 0x060004AE RID: 1198 RVA: 0x0001FDCC File Offset: 0x0001DFCC
	public override void OnFocus()
	{
		PauseManager.Instance.interactPopup.gameObject.SetActive(true);
		PauseManager.Instance.interactPopup.text = string.Concat(new string[]
		{
			this.SyncAccessor_grabbed ? "drop" : "grab",
			" ",
			this.popupText.ToLower(),
			" [",
			PauseManager.Instance.InteractPromptLetter,
			"]"
		});
	}

	// Token: 0x060004AF RID: 1199 RVA: 0x0001FE54 File Offset: 0x0001E054
	public override void OnInteract(Transform player)
	{
		FirstPersonController component = player.GetComponent<FirstPersonController>();
		if (this.SyncAccessor_grabbed && this.SyncAccessor_playerThatHasGrabbedBarrel != component)
		{
			return;
		}
		this.LocalPickup = component.playerPickupScript;
		if (!this.LocalPickup.heldEnvironmentInteractable)
		{
			this.LocalPickup.heldEnvironmentInteractable = this;
		}
		else if (this.LocalPickup.heldEnvironmentInteractable != this)
		{
			return;
		}
		this.shouldPlaySfx2 = true;
		if (this.SyncAccessor_grabbed && this.SyncAccessor_playerThatHasGrabbedBarrel == component)
		{
			this.AddForce(this.cam.forward, this.launchForce);
		}
		this.throwTimer = 0.3f;
		this.CmdInteract(component);
		this.cam = player.GetComponentInChildren<Camera>().transform;
	}

	// Token: 0x060004B0 RID: 1200 RVA: 0x000023BA File Offset: 0x000005BA
	public override void OnLoseFocus()
	{
	}

	// Token: 0x060004B1 RID: 1201 RVA: 0x0001FF16 File Offset: 0x0001E116
	[ServerRpc(RunLocally = true, RequireOwnership = false)]
	private void CmdInteract(FirstPersonController player)
	{
		this.RpcWriter___Server_CmdInteract_1903182658(player);
		this.RpcLogic___CmdInteract_1903182658(player);
	}

	// Token: 0x060004B2 RID: 1202 RVA: 0x0001FF2C File Offset: 0x0001E12C
	[ServerRpc(RunLocally = true, RequireOwnership = false)]
	private void SetGrabbed(bool newGrabbed)
	{
		this.RpcWriter___Server_SetGrabbed_1140765316(newGrabbed);
		this.RpcLogic___SetGrabbed_1140765316(newGrabbed);
	}

	// Token: 0x060004B3 RID: 1203 RVA: 0x0001FF42 File Offset: 0x0001E142
	[ServerRpc(RunLocally = true, RequireOwnership = false)]
	private void SetPlayer(FirstPersonController player)
	{
		this.RpcWriter___Server_SetPlayer_1903182658(player);
		this.RpcLogic___SetPlayer_1903182658(player);
	}

	// Token: 0x060004B4 RID: 1204 RVA: 0x0001FF58 File Offset: 0x0001E158
	[ServerRpc(RunLocally = true)]
	private void PlaySfx()
	{
		this.RpcWriter___Server_PlaySfx_2166136261();
		this.RpcLogic___PlaySfx_2166136261();
	}

	// Token: 0x060004B5 RID: 1205 RVA: 0x0001FF66 File Offset: 0x0001E166
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void PlaySfxObservers()
	{
		this.RpcWriter___Observers_PlaySfxObservers_2166136261();
		this.RpcLogic___PlaySfxObservers_2166136261();
	}

	// Token: 0x060004B6 RID: 1206 RVA: 0x0001FF74 File Offset: 0x0001E174
	private void Update()
	{
		this.throwTimer -= Time.deltaTime;
		this.canThrow = (this.throwTimer < 0f);
		if (this.col.isTrigger != this.SyncAccessor_grabbed)
		{
			this.col.isTrigger = this.SyncAccessor_grabbed;
		}
		if (this.physics.enabled == this.SyncAccessor_grabbed)
		{
			this.physics.enabled = !this.SyncAccessor_grabbed;
		}
		FirstPersonController player = ClientInstance.Instance.PlayerSpawner.player;
		if (player && player != this.SyncAccessor_playerThatHasGrabbedBarrel && player.playerPickupScript.heldEnvironmentInteractable == this)
		{
			player.playerPickupScript.heldEnvironmentInteractable = null;
			this.LocalPickup = null;
		}
		if (!base.IsOwner)
		{
			return;
		}
		if (this.SyncAccessor_grabbed)
		{
			if (this.SyncAccessor_playerThatHasGrabbedBarrel)
			{
				PlayerHealth component = this.SyncAccessor_playerThatHasGrabbedBarrel.GetComponent<PlayerHealth>();
				if (component && component.SyncAccessor_isKilled)
				{
					this.SetGrabbed(false);
					this.SetPlayer(null);
				}
			}
			else
			{
				this.SetGrabbed(false);
			}
			RaycastHit raycastHit;
			if (Physics.Raycast(this.cam.position, this.cam.forward, out raycastHit, this.distanceFromPlayer, this.defaultMask))
			{
				if (this.shouldPlaySfx)
				{
					this.shouldPlaySfx = false;
					this.PlaySfx();
				}
				base.transform.position = raycastHit.point - this.cam.forward * (this.col.size.z / 2f);
			}
			else
			{
				base.transform.position = this.cam.position + this.cam.forward * this.distanceFromPlayer;
				this.shouldPlaySfx = true;
			}
			this.moveDirection = Vector3.zero;
			this.customForceFinal = Vector3.zero;
			this.canHit = true;
			if (this.canThrow && (Input.GetMouseButton(0) || InputManager.inputActions.Player.Interact.WasPerformedThisFrame()))
			{
				this.OnInteract(this.SyncAccessor_playerThatHasGrabbedBarrel.transform);
				this.throwTimer = 0.3f;
				return;
			}
		}
		else
		{
			if (!this.physics.isGrounded)
			{
				this.moveDirection.y = this.moveDirection.y - this.gravity * Time.deltaTime;
			}
			this.physics.Move((this.moveDirection + this.customForceFinal) * Time.deltaTime);
			if (this.impact.magnitude > 0.2f)
			{
				this.customForceFinal = this.impact;
			}
			else
			{
				this.customForceFinal = Vector3.zero;
			}
			if (this.physics.isGrounded)
			{
				this.impact.y = 0f;
			}
			this.impact = Vector3.Lerp(this.impact, Vector3.zero, ((!this.physics.isGrounded) ? this.airdeceleration : this.deceleration) * Time.deltaTime);
			if (this.LocalPickup && this.LocalPickup.heldEnvironmentInteractable == this)
			{
				this.LocalPickup.heldEnvironmentInteractable = null;
				this.LocalPickup = null;
			}
		}
	}

	// Token: 0x060004B7 RID: 1207 RVA: 0x000202B8 File Offset: 0x0001E4B8
	private void OnControllerColliderHit(ControllerColliderHit collision)
	{
		this.customForceFinal = Vector3.zero;
		if (collision.transform.GetComponentInParent<PlayerHealth>() && this.canHit && this.impact.magnitude > 2.5f)
		{
			this.canHit = false;
			UnityEngine.Object.Instantiate<GameObject>(this.bloodImpact, collision.point, Quaternion.LookRotation(collision.normal));
			if (collision.transform.GetComponentInParent<PlayerHealth>().SyncAccessor_health - this.damage <= 0f)
			{
				Settings.Instance.propKills += 1f;
				this.KillShockWave();
				this.SendKillLog(collision.transform.GetComponentInParent<PlayerHealth>());
			}
			collision.transform.GetComponentInParent<PlayerHealth>().RemoveHealth(this.damage);
			this.BumpPlayerServer(this.impact, 120f, collision.transform.GetComponentInParent<PlayerHealth>());
		}
		if (this.shouldPlaySfx2)
		{
			this.shouldPlaySfx2 = false;
			this.PlaySfx();
		}
	}

	// Token: 0x060004B8 RID: 1208 RVA: 0x000203BC File Offset: 0x0001E5BC
	private void SendKillLog(PlayerHealth enemyHealth)
	{
		if (base.IsOwner)
		{
			Settings.Instance.RecordAchievementKill(enemyHealth, "", false);
		}
		if (this.sendKillLog)
		{
			return;
		}
		this.sendKillLog = true;
		PauseManager.Instance.WriteLog(string.Concat(new string[]
		{
			"<b><color=#",
			PauseManager.Instance.selfNameLogColor,
			">",
			enemyHealth.SyncAccessor_playerValues.SyncAccessor_playerClient.PlayerNameTag,
			"</color></b> was killed with a <b><color=white>",
			this.popupText.ToLower(),
			"</color></b> by <b><color=#",
			PauseManager.Instance.enemyNameLogColor,
			">",
			ClientInstance.Instance.PlayerNameTag,
			"</color></b>"
		}));
	}

	// Token: 0x060004B9 RID: 1209 RVA: 0x00020484 File Offset: 0x0001E684
	public void KillShockWave()
	{
		if (!this.increaseKillAmount)
		{
			Settings.Instance.IncreaseKillsAmount();
			this.increaseKillAmount = true;
		}
		FirstPersonController player = ClientInstance.Instance.PlayerSpawner.player;
		if (!player)
		{
			return;
		}
		player.lensDistortion.intensity.value = player.killShockWaveStrength;
		player.colorGrading.saturation.value = -100f;
	}

	// Token: 0x060004BA RID: 1210 RVA: 0x000204EE File Offset: 0x0001E6EE
	[ServerRpc]
	private void BumpPlayerServer(Vector3 direction, float force, PlayerHealth ph)
	{
		this.RpcWriter___Server_BumpPlayerServer_1076951378(direction, force, ph);
	}

	// Token: 0x060004BB RID: 1211 RVA: 0x00020502 File Offset: 0x0001E702
	[TargetRpc]
	private void BumpPlayer(NetworkConnection conn, PlayerHealth enemyHealth, float force, Vector3 direction)
	{
		this.RpcWriter___Target_BumpPlayer_2429708885(conn, enemyHealth, force, direction);
	}

	// Token: 0x060004BC RID: 1212 RVA: 0x0002051A File Offset: 0x0001E71A
	public void AddForce(Vector3 dir, float force)
	{
		dir.Normalize();
		this.impact += dir.normalized * force / this.mass;
	}

	// Token: 0x060004BE RID: 1214 RVA: 0x000205B8 File Offset: 0x0001E7B8
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_PhysicsProp_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_PhysicsProp_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
		this.syncVar___playerThatHasGrabbedBarrel = new SyncVar<FirstPersonController>(this, 1U, WritePermission.ClientUnsynchronized, ReadPermission.Observers, -1f, Channel.Reliable, this.playerThatHasGrabbedBarrel);
		this.syncVar___grabbed = new SyncVar<bool>(this, 0U, WritePermission.ClientUnsynchronized, ReadPermission.Observers, -1f, Channel.Reliable, this.grabbed);
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_CmdInteract_1903182658));
		base.RegisterServerRpc(1U, new ServerRpcDelegate(this.RpcReader___Server_SetGrabbed_1140765316));
		base.RegisterServerRpc(2U, new ServerRpcDelegate(this.RpcReader___Server_SetPlayer_1903182658));
		base.RegisterServerRpc(3U, new ServerRpcDelegate(this.RpcReader___Server_PlaySfx_2166136261));
		base.RegisterObserversRpc(4U, new ClientRpcDelegate(this.RpcReader___Observers_PlaySfxObservers_2166136261));
		base.RegisterServerRpc(5U, new ServerRpcDelegate(this.RpcReader___Server_BumpPlayerServer_1076951378));
		base.RegisterTargetRpc(6U, new ClientRpcDelegate(this.RpcReader___Target_BumpPlayer_2429708885));
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___PhysicsProp));
	}

	// Token: 0x060004BF RID: 1215 RVA: 0x000206E5 File Offset: 0x0001E8E5
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_PhysicsProp_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_PhysicsProp_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
		this.syncVar___playerThatHasGrabbedBarrel.SetRegistered();
		this.syncVar___grabbed.SetRegistered();
	}

	// Token: 0x060004C0 RID: 1216 RVA: 0x00020714 File Offset: 0x0001E914
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060004C1 RID: 1217 RVA: 0x00020724 File Offset: 0x0001E924
	private void RpcWriter___Server_CmdInteract_1903182658(FirstPersonController player)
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
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.Write___FirstPersonControllerFishNet.Serializing.Generated(player);
		base.SendServerRpc(0U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060004C2 RID: 1218 RVA: 0x000207CB File Offset: 0x0001E9CB
	private void RpcLogic___CmdInteract_1903182658(FirstPersonController player)
	{
		this.SetGrabbed(!this.SyncAccessor_grabbed);
		this.SetPlayer(this.SyncAccessor_grabbed ? player : null);
	}

	// Token: 0x060004C3 RID: 1219 RVA: 0x000207F0 File Offset: 0x0001E9F0
	private void RpcReader___Server_CmdInteract_1903182658(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		FirstPersonController player = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___FirstPersonControllerFishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___CmdInteract_1903182658(player);
	}

	// Token: 0x060004C4 RID: 1220 RVA: 0x00020830 File Offset: 0x0001EA30
	private void RpcWriter___Server_SetGrabbed_1140765316(bool newGrabbed)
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
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteBoolean(newGrabbed);
		base.SendServerRpc(1U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060004C5 RID: 1221 RVA: 0x000208D7 File Offset: 0x0001EAD7
	private void RpcLogic___SetGrabbed_1140765316(bool newGrabbed)
	{
		this.sync___set_value_grabbed(newGrabbed, true);
	}

	// Token: 0x060004C6 RID: 1222 RVA: 0x000208E4 File Offset: 0x0001EAE4
	private void RpcReader___Server_SetGrabbed_1140765316(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		bool newGrabbed = PooledReader0.ReadBoolean();
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___SetGrabbed_1140765316(newGrabbed);
	}

	// Token: 0x060004C7 RID: 1223 RVA: 0x00020924 File Offset: 0x0001EB24
	private void RpcWriter___Server_SetPlayer_1903182658(FirstPersonController player)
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
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.Write___FirstPersonControllerFishNet.Serializing.Generated(player);
		base.SendServerRpc(2U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060004C8 RID: 1224 RVA: 0x000209CB File Offset: 0x0001EBCB
	private void RpcLogic___SetPlayer_1903182658(FirstPersonController player)
	{
		this.sync___set_value_playerThatHasGrabbedBarrel(player, true);
	}

	// Token: 0x060004C9 RID: 1225 RVA: 0x000209D8 File Offset: 0x0001EBD8
	private void RpcReader___Server_SetPlayer_1903182658(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		FirstPersonController player = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___FirstPersonControllerFishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsServer)
		{
			return;
		}
		if (conn.IsLocalClient)
		{
			return;
		}
		this.RpcLogic___SetPlayer_1903182658(player);
	}

	// Token: 0x060004CA RID: 1226 RVA: 0x00020A18 File Offset: 0x0001EC18
	private void RpcWriter___Server_PlaySfx_2166136261()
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
		base.SendServerRpc(3U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060004CB RID: 1227 RVA: 0x00020B0C File Offset: 0x0001ED0C
	private void RpcLogic___PlaySfx_2166136261()
	{
		this.PlaySfxObservers();
	}

	// Token: 0x060004CC RID: 1228 RVA: 0x00020B14 File Offset: 0x0001ED14
	private void RpcReader___Server_PlaySfx_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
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
		this.RpcLogic___PlaySfx_2166136261();
	}

	// Token: 0x060004CD RID: 1229 RVA: 0x00020B54 File Offset: 0x0001ED54
	private void RpcWriter___Observers_PlaySfxObservers_2166136261()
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
		base.SendObserversRpc(4U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060004CE RID: 1230 RVA: 0x00020BFD File Offset: 0x0001EDFD
	private void RpcLogic___PlaySfxObservers_2166136261()
	{
		this.audio.PlayOneShot(this.hitClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.hitClips.Length))]);
	}

	// Token: 0x060004CF RID: 1231 RVA: 0x00020C28 File Offset: 0x0001EE28
	private void RpcReader___Observers_PlaySfxObservers_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___PlaySfxObservers_2166136261();
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x00020C54 File Offset: 0x0001EE54
	private void RpcWriter___Server_BumpPlayerServer_1076951378(Vector3 direction, float force, PlayerHealth ph)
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
		writer.WriteVector3(direction);
		writer.WriteSingle(force, AutoPackType.Unpacked);
		writer.Write___PlayerHealthFishNet.Serializing.Generated(ph);
		base.SendServerRpc(5U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060004D1 RID: 1233 RVA: 0x00020D74 File Offset: 0x0001EF74
	private void RpcLogic___BumpPlayerServer_1076951378(Vector3 direction, float force, PlayerHealth ph)
	{
		this.BumpPlayer(ph.SyncAccessor_playerValues.SyncAccessor_playerClient.transform.GetComponent<NetworkObject>().Owner, ph, force, direction);
	}

	// Token: 0x060004D2 RID: 1234 RVA: 0x00020D9C File Offset: 0x0001EF9C
	private void RpcReader___Server_BumpPlayerServer_1076951378(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		Vector3 direction = PooledReader0.ReadVector3();
		float force = PooledReader0.ReadSingle(AutoPackType.Unpacked);
		PlayerHealth ph = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___PlayerHealthFishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___BumpPlayerServer_1076951378(direction, force, ph);
	}

	// Token: 0x060004D3 RID: 1235 RVA: 0x00020E08 File Offset: 0x0001F008
	private void RpcWriter___Target_BumpPlayer_2429708885(NetworkConnection conn, PlayerHealth enemyHealth, float force, Vector3 direction)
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
		writer.Write___PlayerHealthFishNet.Serializing.Generated(enemyHealth);
		writer.WriteSingle(force, AutoPackType.Unpacked);
		writer.WriteVector3(direction);
		base.SendTargetRpc(6U, writer, channel, DataOrderType.Default, conn, false, true);
		writer.Store();
	}

	// Token: 0x060004D4 RID: 1236 RVA: 0x00020EDC File Offset: 0x0001F0DC
	private void RpcLogic___BumpPlayer_2429708885(NetworkConnection conn, PlayerHealth enemyHealth, float force, Vector3 direction)
	{
		enemyHealth.bounceDirection = direction;
		enemyHealth.bounceForce = force;
		enemyHealth.shouldBounce = true;
		enemyHealth.shouldDropWeapon = true;
	}

	// Token: 0x060004D5 RID: 1237 RVA: 0x00020EFC File Offset: 0x0001F0FC
	private void RpcReader___Target_BumpPlayer_2429708885(PooledReader PooledReader0, Channel channel)
	{
		PlayerHealth enemyHealth = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___PlayerHealthFishNet.Serializing.Generateds(PooledReader0);
		float force = PooledReader0.ReadSingle(AutoPackType.Unpacked);
		Vector3 direction = PooledReader0.ReadVector3();
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___BumpPlayer_2429708885(base.LocalConnection, enemyHealth, force, direction);
	}

	// Token: 0x1700006E RID: 110
	// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00020F5A File Offset: 0x0001F15A
	// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00020F62 File Offset: 0x0001F162
	public bool SyncAccessor_grabbed
	{
		get
		{
			return this.grabbed;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.grabbed = value;
			}
			this.syncVar___grabbed.SetValue(value, value);
		}
	}

	// Token: 0x060004D8 RID: 1240 RVA: 0x00020F98 File Offset: 0x0001F198
	public virtual bool ReadSyncVar___PhysicsProp(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 == 1U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_playerThatHasGrabbedBarrel(this.syncVar___playerThatHasGrabbedBarrel.GetValue(true), true);
				return true;
			}
			FirstPersonController value = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___FirstPersonControllerFishNet.Serializing.Generateds(PooledReader0);
			this.sync___set_value_playerThatHasGrabbedBarrel(value, Boolean2);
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
				this.sync___set_value_grabbed(this.syncVar___grabbed.GetValue(true), true);
				return true;
			}
			bool value2 = PooledReader0.ReadBoolean();
			this.sync___set_value_grabbed(value2, Boolean2);
			return true;
		}
	}

	// Token: 0x1700006F RID: 111
	// (get) Token: 0x060004D9 RID: 1241 RVA: 0x0002102E File Offset: 0x0001F22E
	// (set) Token: 0x060004DA RID: 1242 RVA: 0x00021036 File Offset: 0x0001F236
	public FirstPersonController SyncAccessor_playerThatHasGrabbedBarrel
	{
		get
		{
			return this.playerThatHasGrabbedBarrel;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.playerThatHasGrabbedBarrel = value;
			}
			this.syncVar___playerThatHasGrabbedBarrel.SetValue(value, value);
		}
	}

	// Token: 0x060004DB RID: 1243 RVA: 0x0002106B File Offset: 0x0001F26B
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		base.Awake();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060004DC RID: 1244 RVA: 0x000023BA File Offset: 0x000005BA
	public override void Awake___UserLogic()
	{
	}

	// Token: 0x040004CD RID: 1229
	[SyncVar(WritePermissions = WritePermission.ClientUnsynchronized)]
	public bool grabbed;

	// Token: 0x040004CE RID: 1230
	private CharacterController physics;

	// Token: 0x040004CF RID: 1231
	[SerializeField]
	private LayerMask defaultMask;

	// Token: 0x040004D0 RID: 1232
	[SerializeField]
	private float launchForce = 25f;

	// Token: 0x040004D1 RID: 1233
	[SerializeField]
	private float distanceFromPlayer = 2.5f;

	// Token: 0x040004D2 RID: 1234
	[SerializeField]
	private float damage = 1f;

	// Token: 0x040004D3 RID: 1235
	[SerializeField]
	private AudioClip[] hitClips;

	// Token: 0x040004D4 RID: 1236
	[SerializeField]
	private GameObject bloodImpact;

	// Token: 0x040004D5 RID: 1237
	[SyncVar(WritePermissions = WritePermission.ClientUnsynchronized)]
	public FirstPersonController playerThatHasGrabbedBarrel;

	// Token: 0x040004D6 RID: 1238
	private Transform cam;

	// Token: 0x040004D7 RID: 1239
	[Space]
	[SerializeField]
	public float gravity = 20f;

	// Token: 0x040004D8 RID: 1240
	public Vector3 moveDirection;

	// Token: 0x040004D9 RID: 1241
	private AudioSource audio;

	// Token: 0x040004DA RID: 1242
	private BoxCollider col;

	// Token: 0x040004DB RID: 1243
	private bool canHit;

	// Token: 0x040004DC RID: 1244
	private bool canThrow;

	// Token: 0x040004DD RID: 1245
	private float throwTimer;

	// Token: 0x040004DE RID: 1246
	private PlayerPickup LocalPickup;

	// Token: 0x040004DF RID: 1247
	private bool shouldPlaySfx;

	// Token: 0x040004E0 RID: 1248
	private bool shouldPlaySfx2;

	// Token: 0x040004E1 RID: 1249
	private bool sendKillLog;

	// Token: 0x040004E2 RID: 1250
	private bool increaseKillAmount;

	// Token: 0x040004E3 RID: 1251
	[SerializeField]
	private float mass = 1f;

	// Token: 0x040004E4 RID: 1252
	private Vector3 impact = Vector3.zero;

	// Token: 0x040004E5 RID: 1253
	private Vector3 customForceFinal;

	// Token: 0x040004E6 RID: 1254
	[SerializeField]
	public float airdeceleration = 3f;

	// Token: 0x040004E7 RID: 1255
	[SerializeField]
	public float deceleration = 5f;

	// Token: 0x040004E8 RID: 1256
	public SyncVar<bool> syncVar___grabbed;

	// Token: 0x040004E9 RID: 1257
	public SyncVar<FirstPersonController> syncVar___playerThatHasGrabbedBarrel;

	// Token: 0x040004EA RID: 1258
	private bool dll;

	// Token: 0x040004EB RID: 1259
	private bool dll;
}
