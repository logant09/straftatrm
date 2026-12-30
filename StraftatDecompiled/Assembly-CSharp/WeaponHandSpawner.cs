using System;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using UnityEngine;

// Token: 0x020000C6 RID: 198
public class WeaponHandSpawner : Weapon
{
	// Token: 0x06000AA3 RID: 2723 RVA: 0x0004C8D4 File Offset: 0x0004AAD4
	private void Update()
	{
		base.WeaponUpdate();
		if (this.fireTimer > 0f)
		{
			this.fireTimer -= Time.deltaTime;
		}
		if (base.gameObject.layer == 7)
		{
			if (this.previewObject.gameObject.activeSelf)
			{
				this.previewObject.gameObject.SetActive(false);
			}
			return;
		}
		this.HandlePlacement();
		if (!this.onePressShoot)
		{
			if ((this.invertFire ? this.fire2 : this.fire1).ReadValue<float>() > 0.1f && this.inRightHand)
			{
				this.Fire();
			}
			if ((this.invertFire ? this.fire1 : this.fire2).ReadValue<float>() > 0.1f && this.inLeftHand)
			{
				this.Fire();
			}
		}
		else
		{
			if ((this.invertFire ? this.fire2 : this.fire1).ReadValue<float>() < 0.1f && this.inRightHand)
			{
				this.isClicked = true;
			}
			if ((this.invertFire ? this.fire1 : this.fire2).ReadValue<float>() < 0.1f && this.inLeftHand)
			{
				this.isClicked = true;
			}
		}
		if (this.isClicked && (this.onePressShoot || (!this.reloadWeapon && base.SyncAccessor_currentAmmo <= 0)))
		{
			if ((this.invertFire ? this.fire2 : this.fire1).ReadValue<float>() > 0.1f && this.inRightHand)
			{
				this.Fire();
				this.isClicked = false;
			}
			if ((this.invertFire ? this.fire1 : this.fire2).ReadValue<float>() > 0.1f && this.inLeftHand)
			{
				this.Fire();
				this.isClicked = false;
			}
		}
	}

	// Token: 0x06000AA4 RID: 2724 RVA: 0x0004CA9C File Offset: 0x0004AC9C
	private void HandlePlacement()
	{
		if (!base.IsOwner)
		{
			return;
		}
		RaycastHit raycastHit;
		if (Physics.Raycast(this.cam.transform.position, this.cam.transform.forward, out raycastHit, this.maxInteractionDistance, this.landLayer))
		{
			this.interactionDistance = raycastHit.distance;
		}
		else
		{
			this.interactionDistance = this.maxInteractionDistance;
		}
		RaycastHit raycastHit2;
		if (Physics.Raycast(this.rootObject.transform.position + Vector3.up, this.rootObject.transform.forward, out raycastHit2, this.maxInteractionDistance, this.landLayer))
		{
			this.interactionDistanceFront = raycastHit2.distance;
		}
		else
		{
			this.interactionDistanceFront = this.maxInteractionDistance;
		}
		RaycastHit raycastHit3;
		this.place = (Physics.Raycast(this.cam.transform.position, this.cam.transform.forward, out raycastHit3, this.interactionDistance + 0.1f, this.landLayer) && (this.apmine ? (Vector3.Angle(raycastHit.normal, Vector3.up) >= 0f) : (this.claymore ? (Vector3.Angle(raycastHit.normal, Vector3.up) > 70f) : (Vector3.Angle(raycastHit.normal, Vector3.up) < 65f))));
		RaycastHit raycastHit4;
		this.placeDown = (Physics.Raycast(this.rootObject.transform.position + this.rootObject.transform.forward * this.interactionDistanceFront + Vector3.up, -Vector3.up, out raycastHit4, 2f, this.landLayer) && Vector3.Angle(raycastHit4.normal, Vector3.up) < 65f);
		if (this.place)
		{
			this.previewObject.gameObject.layer = 0;
			this.position = raycastHit3.point;
			this.previewObject.transform.up = raycastHit.normal;
			this.previewObject.position = this.position;
			this.rotation = (this.claymore ? Quaternion.LookRotation(raycastHit3.normal) : this.previewObject.rotation);
			if (!this.previewObject.gameObject.activeSelf)
			{
				this.previewObject.gameObject.SetActive(true);
			}
			this.canPlace = true;
			return;
		}
		if (this.canPlaceMaxDistance && this.placeDown && this.proximityMine)
		{
			this.previewObject.gameObject.layer = 0;
			this.position = raycastHit4.point;
			this.previewObject.transform.up = raycastHit4.normal;
			this.previewObject.position = this.position;
			this.rotation = this.previewObject.rotation;
			if (!this.previewObject.gameObject.activeSelf)
			{
				this.previewObject.gameObject.SetActive(true);
			}
			this.canPlace = true;
			return;
		}
		if (this.previewObject.gameObject.activeSelf)
		{
			this.previewObject.gameObject.SetActive(false);
			this.canPlace = false;
		}
	}

	// Token: 0x06000AA5 RID: 2725 RVA: 0x0004CDFC File Offset: 0x0004AFFC
	private void Fire()
	{
		if (PauseManager.Instance.pause || this.behaviour.playerPickup.currentEnvironmentInteractable != null)
		{
			return;
		}
		if (!this.playerController.IsOwner || !this.playerController.SyncAccessor_canMove)
		{
			return;
		}
		if (this.fireTimer > 0f)
		{
			return;
		}
		this.fireTimer = this.timeBetweenFire;
		if (base.SyncAccessor_currentAmmo <= 0)
		{
			this.audio.PlayOneShot(this.nobulletClip);
		}
		if (base.SyncAccessor_currentAmmo <= 0)
		{
			return;
		}
		if (!this.canPlace)
		{
			return;
		}
		this.SpawnObject(this.objToSpawn, this.position, this.rotation);
		this.RemoveAmmo();
		base.CameraAnimation();
		base.WeaponAnimation();
	}

	// Token: 0x06000AA6 RID: 2726 RVA: 0x0004CEBA File Offset: 0x0004B0BA
	[ServerRpc(RunLocally = true)]
	private void RemoveAmmo()
	{
		this.RpcWriter___Server_RemoveAmmo_2166136261();
		this.RpcLogic___RemoveAmmo_2166136261();
	}

	// Token: 0x06000AA7 RID: 2727 RVA: 0x0004CEC8 File Offset: 0x0004B0C8
	[ServerRpc]
	public void SpawnObject(GameObject obj, Vector3 position, Quaternion rotation)
	{
		this.RpcWriter___Server_SpawnObject_2587446063(obj, position, rotation);
	}

	// Token: 0x06000AA8 RID: 2728 RVA: 0x0004CEE7 File Offset: 0x0004B0E7
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void ShootObserversEffect()
	{
		this.RpcWriter___Observers_ShootObserversEffect_2166136261();
		this.RpcLogic___ShootObserversEffect_2166136261();
	}

	// Token: 0x06000AA9 RID: 2729 RVA: 0x00027D4D File Offset: 0x00025F4D
	private void LocalSound(int index)
	{
		if (index == 0)
		{
			this.audio.PlayOneShot(this.headHitClip);
		}
	}

	// Token: 0x06000AAB RID: 2731 RVA: 0x0004CF08 File Offset: 0x0004B108
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_WeaponHandSpawner_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_WeaponHandSpawner_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
		base.RegisterServerRpc(15U, new ServerRpcDelegate(this.RpcReader___Server_RemoveAmmo_2166136261));
		base.RegisterServerRpc(16U, new ServerRpcDelegate(this.RpcReader___Server_SpawnObject_2587446063));
		base.RegisterObserversRpc(17U, new ClientRpcDelegate(this.RpcReader___Observers_ShootObserversEffect_2166136261));
	}

	// Token: 0x06000AAC RID: 2732 RVA: 0x0004CF71 File Offset: 0x0004B171
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_WeaponHandSpawner_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_WeaponHandSpawner_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
	}

	// Token: 0x06000AAD RID: 2733 RVA: 0x0004CF8A File Offset: 0x0004B18A
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000AAE RID: 2734 RVA: 0x0004CF98 File Offset: 0x0004B198
	private void RpcWriter___Server_RemoveAmmo_2166136261()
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
		base.SendServerRpc(15U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000AAF RID: 2735 RVA: 0x0004D08C File Offset: 0x0004B28C
	private void RpcLogic___RemoveAmmo_2166136261()
	{
		base.sync___set_value_currentAmmo(base.SyncAccessor_currentAmmo - 1, true);
	}

	// Token: 0x06000AB0 RID: 2736 RVA: 0x0004D0A0 File Offset: 0x0004B2A0
	private void RpcReader___Server_RemoveAmmo_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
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
		this.RpcLogic___RemoveAmmo_2166136261();
	}

	// Token: 0x06000AB1 RID: 2737 RVA: 0x0004D0E0 File Offset: 0x0004B2E0
	private void RpcWriter___Server_SpawnObject_2587446063(GameObject obj, Vector3 position, Quaternion rotation)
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
		writer.WriteGameObject(obj);
		writer.WriteVector3(position);
		writer.WriteQuaternion(rotation, AutoPackType.Packed);
		base.SendServerRpc(16U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000AB2 RID: 2738 RVA: 0x0004D200 File Offset: 0x0004B400
	public void RpcLogic___SpawnObject_2587446063(GameObject obj, Vector3 position, Quaternion rotation)
	{
		if (PauseManager.BetweenRounds)
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(obj, position, rotation);
		base.ServerManager.Spawn(gameObject, base.Owner);
		if (this.proximityMine || this.apmine)
		{
			gameObject.GetComponent<ProximityMine>().sync___set_value__rootObject(this.rootObject, true);
			gameObject.GetComponent<ProximityMine>().sync___set_value_weapon(this, true);
			return;
		}
		if (this.claymore)
		{
			gameObject.GetComponent<Claymore>().sync___set_value__rootObject(this.rootObject, true);
			gameObject.GetComponent<Claymore>().sync___set_value_weapon(this, true);
		}
	}

	// Token: 0x06000AB3 RID: 2739 RVA: 0x0004D288 File Offset: 0x0004B488
	private void RpcReader___Server_SpawnObject_2587446063(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		Vector3 vector = PooledReader0.ReadVector3();
		Quaternion quaternion = PooledReader0.ReadQuaternion(AutoPackType.Packed);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___SpawnObject_2587446063(obj, vector, quaternion);
	}

	// Token: 0x06000AB4 RID: 2740 RVA: 0x0004D2F4 File Offset: 0x0004B4F4
	private void RpcWriter___Observers_ShootObserversEffect_2166136261()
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
		base.SendObserversRpc(17U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000AB5 RID: 2741 RVA: 0x0004D39D File Offset: 0x0004B59D
	private void RpcLogic___ShootObserversEffect_2166136261()
	{
		this.audio.PlayOneShot(this.fireClip);
		bool reduceVFX = Settings.Instance.reduceVFX;
	}

	// Token: 0x06000AB6 RID: 2742 RVA: 0x0004D3BC File Offset: 0x0004B5BC
	private void RpcReader___Observers_ShootObserversEffect_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___ShootObserversEffect_2166136261();
	}

	// Token: 0x06000AB7 RID: 2743 RVA: 0x0004D3E6 File Offset: 0x0004B5E6
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		base.Awake();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000AB8 RID: 2744 RVA: 0x000023BA File Offset: 0x000005BA
	public override void Awake___UserLogic()
	{
	}

	// Token: 0x040008F4 RID: 2292
	[Header("Weapon Specials")]
	[SerializeField]
	private GameObject objToSpawn;

	// Token: 0x040008F5 RID: 2293
	[SerializeField]
	private Transform previewObject;

	// Token: 0x040008F6 RID: 2294
	[SerializeField]
	private LayerMask landLayer;

	// Token: 0x040008F7 RID: 2295
	[SerializeField]
	private float maxInteractionDistance = 5f;

	// Token: 0x040008F8 RID: 2296
	[SerializeField]
	private bool canPlaceMaxDistance;

	// Token: 0x040008F9 RID: 2297
	private float interactionDistance;

	// Token: 0x040008FA RID: 2298
	private float interactionDistanceFront;

	// Token: 0x040008FB RID: 2299
	[SerializeField]
	private bool proximityMine;

	// Token: 0x040008FC RID: 2300
	[SerializeField]
	private bool claymore;

	// Token: 0x040008FD RID: 2301
	[SerializeField]
	private bool apmine;

	// Token: 0x040008FE RID: 2302
	private float fireTimer;

	// Token: 0x040008FF RID: 2303
	private bool canPlace;

	// Token: 0x04000900 RID: 2304
	private Vector3 position;

	// Token: 0x04000901 RID: 2305
	private Quaternion calculatorRot;

	// Token: 0x04000902 RID: 2306
	private Quaternion rotation;

	// Token: 0x04000903 RID: 2307
	private bool place;

	// Token: 0x04000904 RID: 2308
	private bool placeDown;

	// Token: 0x04000905 RID: 2309
	private bool dll;

	// Token: 0x04000906 RID: 2310
	private bool dll;
}
