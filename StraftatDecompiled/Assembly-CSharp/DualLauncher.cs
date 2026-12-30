using System;
using System.Collections;
using System.Collections.Generic;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Object.Synchronizing;
using FishNet.Serializing;
using FishNet.Serializing.Generated;
using FishNet.Transporting;
using HeathenEngineering.PhysKit;
using UnityEngine;

// Token: 0x020000A3 RID: 163
public class DualLauncher : Weapon
{
	// Token: 0x06000762 RID: 1890 RVA: 0x00030284 File Offset: 0x0002E484
	private void Start()
	{
		this.grenadeTimer = this.timeBeforeExplosion;
	}

	// Token: 0x06000763 RID: 1891 RVA: 0x00030292 File Offset: 0x0002E492
	[ServerRpc(RunLocally = true)]
	private void SetBool(bool value)
	{
		this.RpcWriter___Server_SetBool_1140765316(value);
		this.RpcLogic___SetBool_1140765316(value);
	}

	// Token: 0x06000764 RID: 1892 RVA: 0x000302A8 File Offset: 0x0002E4A8
	private void Update()
	{
		base.WeaponUpdate();
		if (this.fireTimer > 0f)
		{
			this.fireTimer -= Time.deltaTime;
		}
		if (this.SyncAccessor_grenadeOpen && this.grenadeTimer == this.timeBeforeExplosion && this.grenade)
		{
			ParticleSystem particleSystem = UnityEngine.Object.Instantiate<ParticleSystem>(this.grenadeSmoke, base.transform.position + new Vector3(-0.007f, -0.121f, -0.031f), Quaternion.identity, this.shootPoint);
			particleSystem.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
			particleSystem.transform.forward = base.transform.up;
			this.GrenadeSFXServer(0);
			this.GrenadeSFXServer(1);
			this.douilleGrenade.transform.SetParent(null);
			this.douilleGrenade.AddComponent<Rigidbody>();
			Rigidbody component = this.douilleGrenade.GetComponent<Rigidbody>();
			component.interpolation = RigidbodyInterpolation.Interpolate;
			component.AddForce(base.transform.right * 0.4f + Vector3.up * 2f, ForceMode.Impulse);
			UnityEngine.Random.Range(-1, 1);
			component.AddTorque(base.transform.forward * 4f + base.transform.right * 4f, ForceMode.Impulse);
		}
		if (this.SyncAccessor_grenadeOpen)
		{
			this.grenadeTimer -= Time.deltaTime;
		}
		if (this.grenadeTimer <= 0.06f && this.grenade && this.SyncAccessor_grenadeOpen && base.IsOwner)
		{
			this.Fire();
		}
		if (base.gameObject.layer == 7)
		{
			return;
		}
		if (this.SyncAccessor_grenadeOpen && this.grenade && Input.GetKeyDown(KeyCode.F) && base.IsOwner && this.behaviour.playerPickup.currentEnvironmentInteractable == null)
		{
			this.Fire();
		}
		if (!base.IsOwner)
		{
			return;
		}
		if (this.grenade && this.grenadeTimer == this.timeBeforeExplosion)
		{
			if (!this.onePressShoot)
			{
				if ((this.invertFire ? this.fire2 : this.fire1).ReadValue<float>() > 0.1f && this.inRightHand)
				{
					this.SetBool(true);
				}
				if ((this.invertFire ? this.fire1 : this.fire2).ReadValue<float>() > 0.1f && this.inLeftHand)
				{
					this.SetBool(true);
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
					this.SetBool(true);
					this.isClicked = false;
				}
				if ((this.invertFire ? this.fire1 : this.fire2).ReadValue<float>() > 0.1f && this.inLeftHand)
				{
					this.SetBool(true);
					this.isClicked = false;
					return;
				}
			}
		}
		else
		{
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
	}

	// Token: 0x06000765 RID: 1893 RVA: 0x0003079E File Offset: 0x0002E99E
	private IEnumerator LaunchWithDelay()
	{
		yield return new WaitForSeconds(0.1f);
		this.Fire();
		yield break;
	}

	// Token: 0x06000766 RID: 1894 RVA: 0x000307B0 File Offset: 0x0002E9B0
	private void Fire()
	{
		if (PauseManager.Instance.pause || !this.playerController.SyncAccessor_canMove)
		{
			return;
		}
		if (!this.playerController.IsOwner)
		{
			return;
		}
		if (this.grenade && this.behaviour.playerPickup.currentEnvironmentInteractable != null)
		{
			return;
		}
		if (this.changePitchOnShoot)
		{
			this.audio.pitch = UnityEngine.Random.Range(0.97f, 1.03f);
		}
		if (this.fireTimer > 0f)
		{
			return;
		}
		this.fireTimer = this.timeBetweenFire;
		if (base.SyncAccessor_currentAmmo <= 0)
		{
			this.audio.PlayOneShot(this.nobulletClip);
			this.noAmmoClicks++;
			if (this.noAmmoClicks > 1 && this.inRightHand)
			{
				this.rootObject.GetComponent<PlayerPickup>().RightHandDrop();
			}
			if (this.noAmmoClicks > 1 && this.inLeftHand)
			{
				this.rootObject.GetComponent<PlayerPickup>().LeftHandDrop();
			}
		}
		if (base.SyncAccessor_currentAmmo <= 0)
		{
			this.audio.PlayOneShot(this.nobulletClip);
		}
		if (base.SyncAccessor_currentAmmo <= 0)
		{
			return;
		}
		if (this.kanye && this.kanyeShoot && this.kanyeBullets.Count > 1)
		{
			this.kanyeShoot = false;
			this.kanyeBullets[0].transform.SetParent(null);
			UnityEngine.Object.Destroy(this.kanyeBullets[0]);
			this.kanyeBullets.Remove(this.kanyeBullets[0]);
		}
		else if (this.kanye)
		{
			this.kanyeShoot = true;
		}
		Vector3 vector = this.cam.transform.position;
		Vector3 forward = this.cam.transform.forward;
		if (this.shrapnel)
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(vector, forward, out raycastHit, float.PositiveInfinity, this.defaultLayer))
			{
				vector = raycastHit.point;
				this.SpawnBulletTrailServer(raycastHit.point);
			}
			else
			{
				vector += forward * 15f;
				this.SpawnBulletTrailServer(vector);
			}
		}
		trickShotData data = default(trickShotData);
		if (this.trickShot)
		{
			data = new trickShotData
			{
				forward = this.trickShot.selfTransform.forward,
				speed = this.trickShot.speed,
				radius = this.trickShot.radius,
				prediction = this.trickShot.prediction.ToArray()
			};
		}
		if (this.needsAmmo)
		{
			base.sync___set_value_currentAmmo(base.SyncAccessor_currentAmmo - 1, true);
		}
		this.ServerFire(vector, forward, base.TimeManager.Tick, data, UnityEngine.Random.Range(0, int.MaxValue));
		if (this.playerKnockback != 0f)
		{
			this.playerController.AddForce(-this.cam.transform.forward, this.playerKnockback);
		}
		if (base.gameObject.name == "RocketLauncher(Clone)")
		{
			base.StartCoroutine(this.RocketJumpCheck(this.rootObject.transform.position));
		}
		base.CameraAnimation();
		base.WeaponAnimation();
	}

	// Token: 0x06000767 RID: 1895 RVA: 0x00030AD6 File Offset: 0x0002ECD6
	private IEnumerator RocketJumpCheck(Vector3 firstPosition)
	{
		yield return new WaitForSeconds(0.55f);
		if (this.rootObject != null && this.rootObject.transform.position.y - firstPosition.y > 2f)
		{
			Settings.Instance.rocketJumps += 1f;
		}
		yield break;
	}

	// Token: 0x06000768 RID: 1896 RVA: 0x00030AEC File Offset: 0x0002ECEC
	private void SpawnProjectile(Vector3 position, Vector3 direction, float passedTime, trickShotData trickShotData, NetworkConnection owner, int id)
	{
		if (PauseManager.BetweenRounds)
		{
			return;
		}
		if (this.grenade)
		{
			if (base.IsServer)
			{
				Quaternion rotation = Quaternion.LookRotation(direction);
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.trickShot.template.gameObject, position, rotation);
				base.ServerManager.Spawn(gameObject, owner);
				gameObject.GetComponent<PhysicsGrenade>().Initialize(this.rootObject, base.gameObject, passedTime, this.grenadeTimer);
				gameObject.GetComponent<BallisticPathFollowSyncer>().Shoot(trickShotData, id);
				return;
			}
			if (owner.IsLocalClient)
			{
				Quaternion rotation2 = Quaternion.LookRotation(direction);
				GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(this.trickShot.template.gameObject, position, rotation2);
				gameObject2.GetComponent<NetworkObject>().enabled = false;
				gameObject2.GetComponent<PhysicsGrenade>().enabled = false;
				gameObject2.GetComponent<BallisticPathFollowSyncer>().ShootNonRPC(trickShotData, id);
				return;
			}
		}
		else
		{
			if (this.shrapnel)
			{
				ShrapnelBallistic shrapnelBallistic = UnityEngine.Object.Instantiate<ShrapnelBallistic>(this.shrapnelProj, position, Quaternion.LookRotation(direction));
				shrapnelBallistic.Initialize(this.rootObject, base.gameObject, passedTime);
				shrapnelBallistic.isOwner = base.IsOwner;
				shrapnelBallistic.weapon = this;
				return;
			}
			if (this.obus)
			{
				if (base.IsServer)
				{
					Quaternion rotation3 = Quaternion.LookRotation(direction);
					GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(this.trickShot.template.gameObject, position, rotation3);
					base.ServerManager.Spawn(gameObject3, owner);
					gameObject3.GetComponent<Obus>().Initialize(this.rootObject, base.gameObject, passedTime);
					gameObject3.GetComponent<BallisticPathFollowSyncer>().Shoot(trickShotData, id);
					return;
				}
				if (owner.IsLocalClient)
				{
					Quaternion rotation4 = Quaternion.LookRotation(direction);
					GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(this.trickShot.template.gameObject, position, rotation4);
					gameObject4.GetComponent<NetworkObject>().enabled = false;
					gameObject4.GetComponent<Obus>().enabled = false;
					gameObject4.GetComponent<BallisticPathFollowSyncer>().ShootNonRPC(trickShotData, id);
					return;
				}
			}
			else if (this.bubble)
			{
				if (base.IsServer)
				{
					Quaternion rotation5 = Quaternion.LookRotation(direction);
					GameObject gameObject5 = UnityEngine.Object.Instantiate<GameObject>(this.trickShot.template.gameObject, position, rotation5);
					base.ServerManager.Spawn(gameObject5, owner);
					gameObject5.GetComponent<Bubble>().Initialize(this.rootObject, base.gameObject, passedTime);
					gameObject5.GetComponent<BallisticPathFollowSyncer>().Shoot(trickShotData, id);
					return;
				}
				if (owner.IsLocalClient)
				{
					Quaternion rotation6 = Quaternion.LookRotation(direction);
					GameObject gameObject6 = UnityEngine.Object.Instantiate<GameObject>(this.trickShot.template.gameObject, position, rotation6);
					gameObject6.GetComponent<NetworkObject>().enabled = false;
					gameObject6.GetComponent<Bubble>().enabled = false;
					gameObject6.GetComponent<BallisticPathFollowSyncer>().ShootNonRPC(trickShotData, id);
					return;
				}
			}
			else
			{
				if (this.rebond)
				{
					RebondBalle rebondBalle = UnityEngine.Object.Instantiate<RebondBalle>(this._projectile2, position, Quaternion.identity);
					rebondBalle.Initialize(direction, this.launchForce, passedTime, this.rootObject, base.gameObject);
					rebondBalle.weapon = this;
					return;
				}
				PredictedProjectile predictedProjectile = UnityEngine.Object.Instantiate<PredictedProjectile>(this._projectile, position, Quaternion.LookRotation(direction));
				predictedProjectile.Initialize(direction, this.launchForce, passedTime, this.rootObject, base.gameObject);
				predictedProjectile.isOwner = base.IsOwner;
				predictedProjectile.weapon = this;
			}
		}
	}

	// Token: 0x06000769 RID: 1897 RVA: 0x00030DF8 File Offset: 0x0002EFF8
	[ServerRpc(RunLocally = true)]
	private void ServerFire(Vector3 position, Vector3 direction, uint tick, trickShotData data, int id)
	{
		this.RpcWriter___Server_ServerFire_2601673839(position, direction, tick, data, id);
		this.RpcLogic___ServerFire_2601673839(position, direction, tick, data, id);
	}

	// Token: 0x0600076A RID: 1898 RVA: 0x00030E30 File Offset: 0x0002F030
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void ObserversFire(NetworkConnection owner, Vector3 position, Vector3 direction, uint tick, trickShotData data, int id)
	{
		this.RpcWriter___Observers_ObserversFire_1849124528(owner, position, direction, tick, data, id);
		this.RpcLogic___ObserversFire_1849124528(owner, position, direction, tick, data, id);
	}

	// Token: 0x0600076B RID: 1899 RVA: 0x00030E7C File Offset: 0x0002F07C
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void ShootObserversEffect()
	{
		this.RpcWriter___Observers_ShootObserversEffect_2166136261();
		this.RpcLogic___ShootObserversEffect_2166136261();
	}

	// Token: 0x0600076C RID: 1900 RVA: 0x00030E95 File Offset: 0x0002F095
	[ServerRpc(RunLocally = true)]
	private void GrenadeSFXServer(int j)
	{
		this.RpcWriter___Server_GrenadeSFXServer_3316948804(j);
		this.RpcLogic___GrenadeSFXServer_3316948804(j);
	}

	// Token: 0x0600076D RID: 1901 RVA: 0x00030EAB File Offset: 0x0002F0AB
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void GrenadeSFX(int j)
	{
		this.RpcWriter___Observers_GrenadeSFX_3316948804(j);
		this.RpcLogic___GrenadeSFX_3316948804(j);
	}

	// Token: 0x0600076E RID: 1902 RVA: 0x00027D4D File Offset: 0x00025F4D
	private void LocalSound(int index)
	{
		if (index == 0)
		{
			this.audio.PlayOneShot(this.headHitClip);
		}
	}

	// Token: 0x0600076F RID: 1903 RVA: 0x00030EC1 File Offset: 0x0002F0C1
	[ServerRpc(RunLocally = true)]
	private void SpawnBulletTrailServer(Vector3 hitPoint)
	{
		this.RpcWriter___Server_SpawnBulletTrailServer_4276783012(hitPoint);
		this.RpcLogic___SpawnBulletTrailServer_4276783012(hitPoint);
	}

	// Token: 0x06000770 RID: 1904 RVA: 0x00030ED8 File Offset: 0x0002F0D8
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void SpawnBulletTrail(Vector3 hitPoint)
	{
		this.RpcWriter___Observers_SpawnBulletTrail_4276783012(hitPoint);
		this.RpcLogic___SpawnBulletTrail_4276783012(hitPoint);
	}

	// Token: 0x06000772 RID: 1906 RVA: 0x00030F24 File Offset: 0x0002F124
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_DualLauncher_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_DualLauncher_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
		this.syncVar___grenadeOpen = new SyncVar<bool>(this, 1U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.grenadeOpen);
		base.RegisterServerRpc(15U, new ServerRpcDelegate(this.RpcReader___Server_SetBool_1140765316));
		base.RegisterServerRpc(16U, new ServerRpcDelegate(this.RpcReader___Server_ServerFire_2601673839));
		base.RegisterObserversRpc(17U, new ClientRpcDelegate(this.RpcReader___Observers_ObserversFire_1849124528));
		base.RegisterObserversRpc(18U, new ClientRpcDelegate(this.RpcReader___Observers_ShootObserversEffect_2166136261));
		base.RegisterServerRpc(19U, new ServerRpcDelegate(this.RpcReader___Server_GrenadeSFXServer_3316948804));
		base.RegisterObserversRpc(20U, new ClientRpcDelegate(this.RpcReader___Observers_GrenadeSFX_3316948804));
		base.RegisterServerRpc(21U, new ServerRpcDelegate(this.RpcReader___Server_SpawnBulletTrailServer_4276783012));
		base.RegisterObserversRpc(22U, new ClientRpcDelegate(this.RpcReader___Observers_SpawnBulletTrail_4276783012));
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___DualLauncher));
	}

	// Token: 0x06000773 RID: 1907 RVA: 0x0003103D File Offset: 0x0002F23D
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_DualLauncher_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_DualLauncher_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
		this.syncVar___grenadeOpen.SetRegistered();
	}

	// Token: 0x06000774 RID: 1908 RVA: 0x00031061 File Offset: 0x0002F261
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000775 RID: 1909 RVA: 0x00031070 File Offset: 0x0002F270
	private void RpcWriter___Server_SetBool_1140765316(bool value)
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
		writer.WriteBoolean(value);
		base.SendServerRpc(15U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000776 RID: 1910 RVA: 0x00031171 File Offset: 0x0002F371
	private void RpcLogic___SetBool_1140765316(bool value)
	{
		this.sync___set_value_grenadeOpen(value, true);
	}

	// Token: 0x06000777 RID: 1911 RVA: 0x0003117C File Offset: 0x0002F37C
	private void RpcReader___Server_SetBool_1140765316(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		bool value = PooledReader0.ReadBoolean();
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
		this.RpcLogic___SetBool_1140765316(value);
	}

	// Token: 0x06000778 RID: 1912 RVA: 0x000311CC File Offset: 0x0002F3CC
	private void RpcWriter___Server_ServerFire_2601673839(Vector3 position, Vector3 direction, uint tick, trickShotData data, int id)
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
		writer.WriteVector3(position);
		writer.WriteVector3(direction);
		writer.WriteUInt32(tick, AutoPackType.Packed);
		writer.Write___trickShotDataFishNet.Serializing.Generated(data);
		writer.WriteInt32(id, AutoPackType.Packed);
		base.SendServerRpc(16U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000779 RID: 1913 RVA: 0x0003130B File Offset: 0x0002F50B
	private void RpcLogic___ServerFire_2601673839(Vector3 position, Vector3 direction, uint tick, trickShotData data, int id)
	{
		this.ShootObserversEffect();
		this.ObserversFire(base.Owner, position, direction, tick, data, id);
	}

	// Token: 0x0600077A RID: 1914 RVA: 0x00031328 File Offset: 0x0002F528
	private void RpcReader___Server_ServerFire_2601673839(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		Vector3 position = PooledReader0.ReadVector3();
		Vector3 direction = PooledReader0.ReadVector3();
		uint tick = PooledReader0.ReadUInt32(AutoPackType.Packed);
		trickShotData data = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___trickShotDataFishNet.Serializing.Generateds(PooledReader0);
		int id = PooledReader0.ReadInt32(AutoPackType.Packed);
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
		this.RpcLogic___ServerFire_2601673839(position, direction, tick, data, id);
	}

	// Token: 0x0600077B RID: 1915 RVA: 0x000313C8 File Offset: 0x0002F5C8
	private void RpcWriter___Observers_ObserversFire_1849124528(NetworkConnection owner, Vector3 position, Vector3 direction, uint tick, trickShotData data, int id)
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
		writer.WriteNetworkConnection(owner);
		writer.WriteVector3(position);
		writer.WriteVector3(direction);
		writer.WriteUInt32(tick, AutoPackType.Packed);
		writer.Write___trickShotDataFishNet.Serializing.Generated(data);
		writer.WriteInt32(id, AutoPackType.Packed);
		base.SendObserversRpc(17U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x0600077C RID: 1916 RVA: 0x000314CC File Offset: 0x0002F6CC
	private void RpcLogic___ObserversFire_1849124528(NetworkConnection owner, Vector3 position, Vector3 direction, uint tick, trickShotData data, int id)
	{
		float num = (float)base.TimeManager.TimePassed(tick, false);
		num = Mathf.Min(0.3f, num);
		this.SpawnProjectile(position, direction, num, data, owner, id);
	}

	// Token: 0x0600077D RID: 1917 RVA: 0x00031504 File Offset: 0x0002F704
	private void RpcReader___Observers_ObserversFire_1849124528(PooledReader PooledReader0, Channel channel)
	{
		NetworkConnection owner = PooledReader0.ReadNetworkConnection();
		Vector3 position = PooledReader0.ReadVector3();
		Vector3 direction = PooledReader0.ReadVector3();
		uint tick = PooledReader0.ReadUInt32(AutoPackType.Packed);
		trickShotData data = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___trickShotDataFishNet.Serializing.Generateds(PooledReader0);
		int id = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___ObserversFire_1849124528(owner, position, direction, tick, data, id);
	}

	// Token: 0x0600077E RID: 1918 RVA: 0x000315A0 File Offset: 0x0002F7A0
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
		base.SendObserversRpc(18U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x0600077F RID: 1919 RVA: 0x0003164C File Offset: 0x0002F84C
	private void RpcLogic___ShootObserversEffect_2166136261()
	{
		this.audio.PlayOneShot(this.fireClip);
		if (Settings.Instance.reduceVFX)
		{
			return;
		}
		if (!this.grenade)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.muzzleFlash, this.muzzleFlashPoint.position, this.shootPoint.rotation);
			foreach (Transform transform in gameObject.transform.GetComponentsInChildren<Transform>(true))
			{
				if (transform.GetComponent<Light>() == null && transform.tag != "vfx" && base.IsOwner)
				{
					transform.gameObject.layer = 8;
				}
				if (transform.GetComponent<Light>() != null)
				{
					transform.GetComponent<Light>().intensity = this.lightIntensity;
				}
			}
			ParticleSystem[] componentsInChildren2 = gameObject.GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren2.Length; i++)
			{
				componentsInChildren2[i].Play();
			}
		}
	}

	// Token: 0x06000780 RID: 1920 RVA: 0x00031738 File Offset: 0x0002F938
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

	// Token: 0x06000781 RID: 1921 RVA: 0x00031764 File Offset: 0x0002F964
	private void RpcWriter___Server_GrenadeSFXServer_3316948804(int j)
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
		writer.WriteInt32(j, AutoPackType.Packed);
		base.SendServerRpc(19U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000782 RID: 1922 RVA: 0x0003186A File Offset: 0x0002FA6A
	private void RpcLogic___GrenadeSFXServer_3316948804(int j)
	{
		this.GrenadeSFX(j);
	}

	// Token: 0x06000783 RID: 1923 RVA: 0x00031874 File Offset: 0x0002FA74
	private void RpcReader___Server_GrenadeSFXServer_3316948804(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int j = PooledReader0.ReadInt32(AutoPackType.Packed);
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
		this.RpcLogic___GrenadeSFXServer_3316948804(j);
	}

	// Token: 0x06000784 RID: 1924 RVA: 0x000318C8 File Offset: 0x0002FAC8
	private void RpcWriter___Observers_GrenadeSFX_3316948804(int j)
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
		writer.WriteInt32(j, AutoPackType.Packed);
		base.SendObserversRpc(20U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000785 RID: 1925 RVA: 0x00031983 File Offset: 0x0002FB83
	private void RpcLogic___GrenadeSFX_3316948804(int j)
	{
		if (j == 0)
		{
			this.audio.PlayOneShot(this.douilleClip);
		}
		if (j == 1)
		{
			this.audio.PlayOneShot(this.beforeDetonationClip);
		}
	}

	// Token: 0x06000786 RID: 1926 RVA: 0x000319B0 File Offset: 0x0002FBB0
	private void RpcReader___Observers_GrenadeSFX_3316948804(PooledReader PooledReader0, Channel channel)
	{
		int j = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___GrenadeSFX_3316948804(j);
	}

	// Token: 0x06000787 RID: 1927 RVA: 0x000319F0 File Offset: 0x0002FBF0
	private void RpcWriter___Server_SpawnBulletTrailServer_4276783012(Vector3 hitPoint)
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
		writer.WriteVector3(hitPoint);
		base.SendServerRpc(21U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000788 RID: 1928 RVA: 0x00031AF1 File Offset: 0x0002FCF1
	private void RpcLogic___SpawnBulletTrailServer_4276783012(Vector3 hitPoint)
	{
		this.SpawnBulletTrail(hitPoint);
	}

	// Token: 0x06000789 RID: 1929 RVA: 0x00031AFC File Offset: 0x0002FCFC
	private void RpcReader___Server_SpawnBulletTrailServer_4276783012(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		Vector3 hitPoint = PooledReader0.ReadVector3();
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
		this.RpcLogic___SpawnBulletTrailServer_4276783012(hitPoint);
	}

	// Token: 0x0600078A RID: 1930 RVA: 0x00031B4C File Offset: 0x0002FD4C
	private void RpcWriter___Observers_SpawnBulletTrail_4276783012(Vector3 hitPoint)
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
		writer.WriteVector3(hitPoint);
		base.SendObserversRpc(22U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x0600078B RID: 1931 RVA: 0x00031C04 File Offset: 0x0002FE04
	private void RpcLogic___SpawnBulletTrail_4276783012(Vector3 hitPoint)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.bulletTrailLocal.gameObject, this.shootPoint.position, Quaternion.identity);
		LineRenderer component = gameObject.GetComponent<LineRenderer>();
		component.SetPosition(0, this.shootPoint.position);
		component.SetPosition(1, hitPoint);
		UnityEngine.Object.Destroy(gameObject, 0.4f);
	}

	// Token: 0x0600078C RID: 1932 RVA: 0x00031C5C File Offset: 0x0002FE5C
	private void RpcReader___Observers_SpawnBulletTrail_4276783012(PooledReader PooledReader0, Channel channel)
	{
		Vector3 hitPoint = PooledReader0.ReadVector3();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___SpawnBulletTrail_4276783012(hitPoint);
	}

	// Token: 0x1700007D RID: 125
	// (get) Token: 0x0600078D RID: 1933 RVA: 0x00031C97 File Offset: 0x0002FE97
	// (set) Token: 0x0600078E RID: 1934 RVA: 0x00031C9F File Offset: 0x0002FE9F
	public bool SyncAccessor_grenadeOpen
	{
		get
		{
			return this.grenadeOpen;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.grenadeOpen = value;
			}
			this.syncVar___grenadeOpen.SetValue(value, value);
		}
	}

	// Token: 0x0600078F RID: 1935 RVA: 0x00031CD4 File Offset: 0x0002FED4
	public virtual bool ReadSyncVar___DualLauncher(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 != 1U)
		{
			return false;
		}
		if (PooledReader0 == null)
		{
			this.sync___set_value_grenadeOpen(this.syncVar___grenadeOpen.GetValue(true), true);
			return true;
		}
		bool value = PooledReader0.ReadBoolean();
		this.sync___set_value_grenadeOpen(value, Boolean2);
		return true;
	}

	// Token: 0x06000790 RID: 1936 RVA: 0x00031D26 File Offset: 0x0002FF26
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		base.Awake();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000791 RID: 1937 RVA: 0x000023BA File Offset: 0x000005BA
	public override void Awake___UserLogic()
	{
	}

	// Token: 0x04000681 RID: 1665
	[Header("Weapon Specials")]
	[SerializeField]
	private float launchForce = 12f;

	// Token: 0x04000682 RID: 1666
	[SerializeField]
	private float playerKnockback = 2f;

	// Token: 0x04000683 RID: 1667
	[SerializeField]
	private PredictedProjectile _projectile;

	// Token: 0x04000684 RID: 1668
	[SerializeField]
	private ShrapnelBallistic shrapnelProj;

	// Token: 0x04000685 RID: 1669
	[SerializeField]
	private RebondBalle _projectile2;

	// Token: 0x04000686 RID: 1670
	[SerializeField]
	private HandGrenadeTwo _projectile3;

	// Token: 0x04000687 RID: 1671
	[SerializeField]
	private TrickShot trickShot;

	// Token: 0x04000688 RID: 1672
	[SerializeField]
	private Obus _projectile4;

	// Token: 0x04000689 RID: 1673
	private const float MAX_PASSED_TIME = 0.3f;

	// Token: 0x0400068A RID: 1674
	[SerializeField]
	private bool rebond;

	// Token: 0x0400068B RID: 1675
	[SerializeField]
	private bool grenade;

	// Token: 0x0400068C RID: 1676
	[SerializeField]
	private bool obus;

	// Token: 0x0400068D RID: 1677
	[SerializeField]
	private bool kanye;

	// Token: 0x0400068E RID: 1678
	[SerializeField]
	private bool kanyeShoot;

	// Token: 0x0400068F RID: 1679
	[SerializeField]
	private bool shrapnel;

	// Token: 0x04000690 RID: 1680
	[SerializeField]
	private bool bubble;

	// Token: 0x04000691 RID: 1681
	[SerializeField]
	private List<GameObject> kanyeBullets = new List<GameObject>();

	// Token: 0x04000692 RID: 1682
	private float fireTimer;

	// Token: 0x04000693 RID: 1683
	[Space]
	[SerializeField]
	private GameObject douilleGrenade;

	// Token: 0x04000694 RID: 1684
	[SerializeField]
	private float timeBeforeExplosion;

	// Token: 0x04000695 RID: 1685
	[SerializeField]
	private AudioClip douilleClip;

	// Token: 0x04000696 RID: 1686
	[SerializeField]
	private AudioClip beforeDetonationClip;

	// Token: 0x04000697 RID: 1687
	[SerializeField]
	private ParticleSystem grenadeSmoke;

	// Token: 0x04000698 RID: 1688
	private float grenadeTimer;

	// Token: 0x04000699 RID: 1689
	[SyncVar]
	public bool grenadeOpen;

	// Token: 0x0400069A RID: 1690
	public SyncVar<bool> syncVar___grenadeOpen;

	// Token: 0x0400069B RID: 1691
	private bool dll;

	// Token: 0x0400069C RID: 1692
	private bool dll;
}
