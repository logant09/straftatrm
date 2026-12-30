using System;
using System.Collections;
using DG.Tweening;
using FishNet;
using FishNet.Component.Animating;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Serializing.Generated;
using FishNet.Transporting;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000B0 RID: 176
public class MeleeWeapon : Weapon
{
	// Token: 0x06000879 RID: 2169 RVA: 0x0003A4D4 File Offset: 0x000386D4
	private void Update()
	{
		base.WeaponUpdate();
		if (this.fireTimer > 0f)
		{
			this.fireTimer -= Time.deltaTime;
		}
		if (this.behaviour.outofhandsAnim != "")
		{
			this.attackAnimator.Animator.SetBool(this.behaviour.outofhandsAnim, base.gameObject.layer == 7);
		}
		if (base.gameObject.layer == 7)
		{
			return;
		}
		if (this.minusScale && this.inLeftHand)
		{
			base.transform.localScale = new Vector3(-1f, 1f, 1f);
		}
		if (this.fireTimer < this.timeBetweenBaseAttack - this.baseAttackDuration && !this.playerController.isAiming)
		{
			this.collisionScript.canHit = false;
		}
		else if (this.fireTimer < this.timeBetweenSecondAttack - this.secondAttackDuration && this.playerController.isAiming)
		{
			this.collisionScript.canHit = false;
			this.secondAttackPlaying = false;
		}
		if (this.fireTimer < this.timeBetweenBaseAttack - this.baseAttackDuration && !this.playerController.isAiming)
		{
			this.collisionScript.canHitEnvi = false;
		}
		else if (this.fireTimer < this.timeBetweenSecondAttack - this.secondAttackDuration && this.playerController.isAiming)
		{
			this.collisionScript.canHitEnvi = false;
		}
		if (!this.onePressShoot)
		{
			if ((this.invertFire ? this.fire2 : this.fire1).ReadValue<float>() > 0.1f && this.inRightHand && (this.reloadWeapon || base.SyncAccessor_currentAmmo > 0))
			{
				this.Fire();
			}
			if ((this.invertFire ? this.fire1 : this.fire2).ReadValue<float>() > 0.1f && this.inLeftHand && (this.reloadWeapon || base.SyncAccessor_currentAmmo > 0))
			{
				this.Fire();
			}
			if ((this.invertFire ? this.fire2 : this.fire1).ReadValue<float>() > 0.1f && this.inRightHand && this.akAnim && base.SyncAccessor_currentAmmo > 0)
			{
				this.camAnimScript.rotateBack = false;
			}
			else if ((this.invertFire ? this.fire1 : this.fire2).ReadValue<float>() > 0.1f && this.inLeftHand && this.akAnim && base.SyncAccessor_currentAmmo > 0)
			{
				this.camAnimScript.rotateBack = false;
			}
			else
			{
				this.camAnimScript.rotateBack = true;
			}
			if (!this.reloadWeapon && base.SyncAccessor_currentAmmo <= 0)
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
			this.camAnimScript.rotateBack = true;
		}
		if (this.isClicked)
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
		if (this.shot && this.timeBetweenFire < 0.2f && this.onePressShoot)
		{
			this.Fire();
		}
		if (this.fireTimer > 0.1f && this.secondAttackDelay > 0f && this.secondAttackPlaying)
		{
			this.playerController.isZooming = true;
			this.zoomTrigger = true;
			return;
		}
		if (this.zoomTrigger && !this.collisionScript.canHit && this.secondAttackDelay > 0f)
		{
			this.playerController.isZooming = false;
			this.zoomTrigger = false;
		}
	}

	// Token: 0x0600087A RID: 2170 RVA: 0x0003A96C File Offset: 0x00038B6C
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
		if (this.fireTimer > 0f)
		{
			return;
		}
		base.StartCoroutine(this.FireCoroutine());
		if (this.firstAttackStartClip != null && (!this.behaviour.aimWeapon || !this.playerController.isAiming))
		{
			this.ShootServerEffect(2);
		}
		else if (this.secondAttackStartClip != null && this.behaviour.aimWeapon && this.playerController.isAiming)
		{
			this.ShootServerEffect(3);
		}
		this.fireTimer = ((this.behaviour.aimWeapon && this.playerController.isAiming) ? this.timeBetweenSecondAttack : this.timeBetweenBaseAttack);
		this.secondAttackPlaying = (this.behaviour.aimWeapon && this.playerController.isAiming);
		this.attackAnimator.SetTrigger((this.behaviour.aimWeapon && this.playerController.isAiming) ? this.secondAttackAnim : (this.inLeftHand ? this.baseAttackLeftAnim : this.baseAttackAnim));
	}

	// Token: 0x0600087B RID: 2171 RVA: 0x0003AAB4 File Offset: 0x00038CB4
	private IEnumerator FireCoroutine()
	{
		yield return new WaitForSeconds((this.behaviour.aimWeapon && this.playerController.isAiming) ? this.secondAttackDelay : this.firstAttackDelay);
		this.TriggerAttack();
		if (this.revolverShake)
		{
			base.CameraRevolverAnimation();
		}
		else
		{
			base.CameraAnimation();
		}
		yield break;
	}

	// Token: 0x0600087C RID: 2172 RVA: 0x0003AAC4 File Offset: 0x00038CC4
	private void TriggerAttack()
	{
		this.ShootServerEffect((this.behaviour.aimWeapon && this.playerController.isAiming) ? 1 : 0);
		this.collisionScript.canHit = true;
		this.collisionScript.canHitEnvi = true;
		if (this.bforce && this.propulsion)
		{
			this.playerController.BForce(this.cam.transform.forward, (this.behaviour.aimWeapon && this.playerController.isAiming) ? this.secondPropulsionAmount : this.basePropulsionAmount, true, false, this.bforceDecel, true);
			return;
		}
		if (this.propulsion)
		{
			this.playerController.CustomAddForce(this.cam.transform.forward, (this.behaviour.aimWeapon && this.playerController.isAiming) ? this.secondPropulsionAmount : this.basePropulsionAmount);
		}
	}

	// Token: 0x0600087D RID: 2173 RVA: 0x0003ABB5 File Offset: 0x00038DB5
	public void BounceHolder()
	{
		if (!this.bounceHolder)
		{
			return;
		}
		if (this.playerKnockback != 0f)
		{
			this.playerController.AddForce(-this.cam.transform.forward, this.playerKnockback);
		}
	}

	// Token: 0x0600087E RID: 2174 RVA: 0x0003ABF4 File Offset: 0x00038DF4
	public void HitServer(PlayerHealth enemyHealth, Vector3 hitPosition, Vector3 hitNormal, string hitName)
	{
		this.BumpPlayerServer(this.cam.transform.forward + Vector3.up * 2f, this.repulseForce, enemyHealth);
		float num = this.secondAttackPlaying ? this.secondAttackDamage : this.baseAttackDamage;
		if (enemyHealth.gameObject == base.transform.root.gameObject)
		{
			return;
		}
		if (base.FriendlyFireCheck(enemyHealth))
		{
			return;
		}
		if (hitName == "Head_Col")
		{
			num *= this.headMultiplier;
			Settings.Instance.IncreaseHeadshotsAmount();
		}
		else
		{
			Settings.Instance.IncreaseBodyshotsAmount();
		}
		UnityEngine.Object.Instantiate<GameObject>(this.bodyImpact, hitPosition, Quaternion.LookRotation(hitNormal));
		UnityEngine.Object.Instantiate<GameObject>(this.bloodSplatter, hitPosition, Quaternion.identity);
		if (this.behaviour.aimWeapon && this.playerController.isAiming)
		{
			UnityEngine.Object.Instantiate<GameObject>(this.headImpact, hitPosition, Quaternion.LookRotation(hitNormal));
			UnityEngine.Object.Instantiate<GameObject>(this.genericBodyImpact, hitPosition, Quaternion.LookRotation(hitNormal));
		}
		if (this.marker == null)
		{
			this.marker = UnityEngine.Object.Instantiate<GameObject>(this.hitMarker, Crosshair.Instance.transform.position, Quaternion.identity, PauseManager.Instance.transform);
			this.marker.transform.DOPunchScale((hitName == "Head_Col") ? new Vector3(2.5f, 2.5f, 2.5f) : Vector3.one, 0.3f, 8, 2f);
			if (hitName == "Head_Col")
			{
				this.marker.GetComponent<Image>().color = Color.red;
			}
			UnityEngine.Object.Destroy(this.marker, 0.3f);
		}
		else
		{
			UnityEngine.Object.Destroy(this.marker);
			this.marker = UnityEngine.Object.Instantiate<GameObject>(this.hitMarker, Crosshair.Instance.transform.position, Quaternion.identity, PauseManager.Instance.transform);
			this.marker.transform.DOPunchScale((hitName == "Head_Col") ? new Vector3(2.5f, 2.5f, 2.5f) : Vector3.one, 0.3f, 8, 2f);
			if (hitName == "Head_Col")
			{
				this.marker.GetComponent<Image>().color = Color.red;
			}
			UnityEngine.Object.Destroy(this.marker, 0.3f);
		}
		if (hitName == "Head_Col")
		{
			this.LocalSound(0);
			this.LocalSound(1);
		}
		else
		{
			this.LocalSound(1);
		}
		if (enemyHealth.SyncAccessor_health - num <= 0f)
		{
			this.LocalSound(2);
			enemyHealth.Explode(false, false, hitName, this.cam.transform.forward, this.ragdollEjectForce, hitPosition, true);
			enemyHealth.graphics.SetActive(false);
			enemyHealth.GetComponent<CharacterController>().enabled = false;
			Settings.Instance.RecordAchievementKill(enemyHealth, this.behaviour.weaponName, true);
			PauseManager.Instance.WriteLog(string.Concat(new string[]
			{
				"<b><color=#",
				PauseManager.Instance.selfNameLogColor,
				">",
				enemyHealth.SyncAccessor_playerValues.SyncAccessor_playerClient.PlayerNameTag,
				"</color></b> was ",
				(hitName == "Head_Col") ? "beheaded" : "slain",
				" with ",
				base.StartsWithVowel(this.behaviour.weaponName) ? "an" : "a",
				" <b><color=white>",
				this.behaviour.weaponName,
				"</color></b> by <b><color=#",
				PauseManager.Instance.enemyNameLogColor,
				">",
				ClientInstance.Instance.PlayerNameTag,
				"</color></b>"
			}));
			base.KillShockWave();
			this.KillServer(enemyHealth);
			enemyHealth.DisablePlayerObjectWhenKilled();
			return;
		}
		this.GiveDamage(num, enemyHealth, hitName);
	}

	// Token: 0x0600087F RID: 2175 RVA: 0x0003B002 File Offset: 0x00039202
	[ServerRpc(RunLocally = true)]
	private void RemoveAmmo()
	{
		this.RpcWriter___Server_RemoveAmmo_2166136261();
		this.RpcLogic___RemoveAmmo_2166136261();
	}

	// Token: 0x06000880 RID: 2176 RVA: 0x0003B010 File Offset: 0x00039210
	[ServerRpc(RunLocally = true)]
	private void GiveDamage(float damageToGive, PlayerHealth enemyHealth, string name)
	{
		this.RpcWriter___Server_GiveDamage_324487999(damageToGive, enemyHealth, name);
		this.RpcLogic___GiveDamage_324487999(damageToGive, enemyHealth, name);
	}

	// Token: 0x06000881 RID: 2177 RVA: 0x0003B038 File Offset: 0x00039238
	[ServerRpc(RequireOwnership = false)]
	private void KillServer(PlayerHealth enemyHealth)
	{
		this.RpcWriter___Server_KillServer_1722911636(enemyHealth);
	}

	// Token: 0x06000882 RID: 2178 RVA: 0x0003B04F File Offset: 0x0003924F
	[TargetRpc]
	private void KillObserver(NetworkConnection conn, ClientInstance client, PlayerHealth enemyHealth)
	{
		this.RpcWriter___Target_KillObserver_123853379(conn, client, enemyHealth);
	}

	// Token: 0x06000883 RID: 2179 RVA: 0x0003B063 File Offset: 0x00039263
	[ObserversRpc]
	private void HitFeeback(PlayerHealth enemyHealth)
	{
		this.RpcWriter___Observers_HitFeeback_1722911636(enemyHealth);
	}

	// Token: 0x06000884 RID: 2180 RVA: 0x0003B06F File Offset: 0x0003926F
	[ObserversRpc]
	private void NextRound()
	{
		this.RpcWriter___Observers_NextRound_2166136261();
	}

	// Token: 0x06000885 RID: 2181 RVA: 0x0003B077 File Offset: 0x00039277
	[ServerRpc(RunLocally = true)]
	private void ShootServerEffect(int x)
	{
		this.RpcWriter___Server_ShootServerEffect_3316948804(x);
		this.RpcLogic___ShootServerEffect_3316948804(x);
	}

	// Token: 0x06000886 RID: 2182 RVA: 0x0003B08D File Offset: 0x0003928D
	[ServerRpc]
	private void BumpPlayerServer(Vector3 direction, float force, PlayerHealth ph)
	{
		this.RpcWriter___Server_BumpPlayerServer_1076951378(direction, force, ph);
	}

	// Token: 0x06000887 RID: 2183 RVA: 0x0003B0A1 File Offset: 0x000392A1
	[TargetRpc]
	private void BumpPlayer(NetworkConnection conn, PlayerHealth enemyHealth, float force, Vector3 direction)
	{
		this.RpcWriter___Target_BumpPlayer_2429708885(conn, enemyHealth, force, direction);
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x0003B0BC File Offset: 0x000392BC
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void ShootObserversEffect(int x)
	{
		this.RpcWriter___Observers_ShootObserversEffect_3316948804(x);
		this.RpcLogic___ShootObserversEffect_3316948804(x);
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x0003B0DD File Offset: 0x000392DD
	[ServerRpc(RunLocally = true)]
	private void SpawnVFXServer(int index, Vector3 hitPoint, Vector3 hitNormal, string surface, Transform parent)
	{
		this.RpcWriter___Server_SpawnVFXServer_606331033(index, hitPoint, hitNormal, surface, parent);
		this.RpcLogic___SpawnVFXServer_606331033(index, hitPoint, hitNormal, surface, parent);
	}

	// Token: 0x0600088A RID: 2186 RVA: 0x0003B114 File Offset: 0x00039314
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void SpawnVFX(int index, Vector3 hitPoint, Vector3 hitNormal, string surface, Transform parent)
	{
		this.RpcWriter___Observers_SpawnVFX_606331033(index, hitPoint, hitNormal, surface, parent);
		this.RpcLogic___SpawnVFX_606331033(index, hitPoint, hitNormal, surface, parent);
	}

	// Token: 0x0600088B RID: 2187 RVA: 0x0003B158 File Offset: 0x00039358
	private void LocalSound(int index)
	{
		if (index == 0)
		{
			this.audio.PlayOneShot(this.headHitClip);
		}
		if (index == 1)
		{
			this.audio.PlayOneShot(this.bodyHitClip);
		}
		if (index == 2)
		{
			this.audio.PlayOneShot(this.deathClip);
		}
		if (index == 3)
		{
			this.audio.PlayOneShot(this.secondAttackClip);
		}
	}

	// Token: 0x0600088D RID: 2189 RVA: 0x0003B20C File Offset: 0x0003940C
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_MeleeWeapon_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_MeleeWeapon_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
		base.RegisterServerRpc(15U, new ServerRpcDelegate(this.RpcReader___Server_RemoveAmmo_2166136261));
		base.RegisterServerRpc(16U, new ServerRpcDelegate(this.RpcReader___Server_GiveDamage_324487999));
		base.RegisterServerRpc(17U, new ServerRpcDelegate(this.RpcReader___Server_KillServer_1722911636));
		base.RegisterTargetRpc(18U, new ClientRpcDelegate(this.RpcReader___Target_KillObserver_123853379));
		base.RegisterObserversRpc(19U, new ClientRpcDelegate(this.RpcReader___Observers_HitFeeback_1722911636));
		base.RegisterObserversRpc(20U, new ClientRpcDelegate(this.RpcReader___Observers_NextRound_2166136261));
		base.RegisterServerRpc(21U, new ServerRpcDelegate(this.RpcReader___Server_ShootServerEffect_3316948804));
		base.RegisterServerRpc(22U, new ServerRpcDelegate(this.RpcReader___Server_BumpPlayerServer_1076951378));
		base.RegisterTargetRpc(23U, new ClientRpcDelegate(this.RpcReader___Target_BumpPlayer_2429708885));
		base.RegisterObserversRpc(24U, new ClientRpcDelegate(this.RpcReader___Observers_ShootObserversEffect_3316948804));
		base.RegisterServerRpc(25U, new ServerRpcDelegate(this.RpcReader___Server_SpawnVFXServer_606331033));
		base.RegisterObserversRpc(26U, new ClientRpcDelegate(this.RpcReader___Observers_SpawnVFX_606331033));
	}

	// Token: 0x0600088E RID: 2190 RVA: 0x0003B344 File Offset: 0x00039544
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_MeleeWeapon_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_MeleeWeapon_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
	}

	// Token: 0x0600088F RID: 2191 RVA: 0x0003B35D File Offset: 0x0003955D
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000890 RID: 2192 RVA: 0x0003B36C File Offset: 0x0003956C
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

	// Token: 0x06000891 RID: 2193 RVA: 0x0002D774 File Offset: 0x0002B974
	private void RpcLogic___RemoveAmmo_2166136261()
	{
		if (this.reloadWeapon)
		{
			this.chargedBullets -= 1f;
			return;
		}
		base.sync___set_value_currentAmmo(base.SyncAccessor_currentAmmo - 1, true);
	}

	// Token: 0x06000892 RID: 2194 RVA: 0x0003B460 File Offset: 0x00039660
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

	// Token: 0x06000893 RID: 2195 RVA: 0x0003B4A0 File Offset: 0x000396A0
	private void RpcWriter___Server_GiveDamage_324487999(float damageToGive, PlayerHealth enemyHealth, string name)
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
		writer.WriteSingle(damageToGive, AutoPackType.Unpacked);
		writer.Write___PlayerHealthFishNet.Serializing.Generated(enemyHealth);
		writer.WriteString(name);
		base.SendServerRpc(16U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000894 RID: 2196 RVA: 0x0003B5C0 File Offset: 0x000397C0
	private void RpcLogic___GiveDamage_324487999(float damageToGive, PlayerHealth enemyHealth, string name)
	{
		enemyHealth.sync___set_value_killer(this.rootObject.transform, true);
		enemyHealth.sync___set_value_health(enemyHealth.SyncAccessor_health - damageToGive, true);
		enemyHealth.KillCam();
		this.HitFeeback(enemyHealth);
		enemyHealth.Dismemberment(name);
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x0003B5F8 File Offset: 0x000397F8
	private void RpcReader___Server_GiveDamage_324487999(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		float damageToGive = PooledReader0.ReadSingle(AutoPackType.Unpacked);
		PlayerHealth enemyHealth = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___PlayerHealthFishNet.Serializing.Generateds(PooledReader0);
		string name = PooledReader0.ReadString();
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
		this.RpcLogic___GiveDamage_324487999(damageToGive, enemyHealth, name);
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x0003B670 File Offset: 0x00039870
	private void RpcWriter___Server_KillServer_1722911636(PlayerHealth enemyHealth)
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
		writer.Write___PlayerHealthFishNet.Serializing.Generated(enemyHealth);
		base.SendServerRpc(17U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x0003B718 File Offset: 0x00039918
	private void RpcLogic___KillServer_1722911636(PlayerHealth enemyHealth)
	{
		enemyHealth.sync___set_value_isShot(true, true);
		enemyHealth.sync___set_value_health(-8f, true);
		GameManager.Instance.PlayerDied(enemyHealth.SyncAccessor_playerValues.SyncAccessor_playerClient.PlayerId, enemyHealth.SyncAccessor_spawnGeneration);
		if (this.rootObject != null)
		{
			enemyHealth.sync___set_value_killer(this.rootObject.transform, true);
		}
		this.KillObserver(enemyHealth.SyncAccessor_playerValues.SyncAccessor_playerClient.transform.GetComponent<NetworkObject>().Owner, enemyHealth.SyncAccessor_playerValues.SyncAccessor_playerClient, enemyHealth);
		this.NextRound();
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x0003B7AC File Offset: 0x000399AC
	private void RpcReader___Server_KillServer_1722911636(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		PlayerHealth enemyHealth = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___PlayerHealthFishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___KillServer_1722911636(enemyHealth);
	}

	// Token: 0x06000899 RID: 2201 RVA: 0x0003B7E0 File Offset: 0x000399E0
	private void RpcWriter___Target_KillObserver_123853379(NetworkConnection conn, ClientInstance client, PlayerHealth enemyHealth)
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
		writer.Write___ClientInstanceFishNet.Serializing.Generated(client);
		writer.Write___PlayerHealthFishNet.Serializing.Generated(enemyHealth);
		base.SendTargetRpc(18U, writer, channel, DataOrderType.Default, conn, false, true);
		writer.Store();
	}

	// Token: 0x0600089A RID: 2202 RVA: 0x000285EE File Offset: 0x000267EE
	private void RpcLogic___KillObserver_123853379(NetworkConnection conn, ClientInstance client, PlayerHealth enemyHealth)
	{
		enemyHealth.shouldDropWeapon = true;
		enemyHealth.isDeadFromTargetRpc = true;
		if (this.rootObject != null)
		{
			GameObject.Find("Main Camera").GetComponent<KillCam>().enemy = this.rootObject.transform;
		}
	}

	// Token: 0x0600089B RID: 2203 RVA: 0x0003B8A4 File Offset: 0x00039AA4
	private void RpcReader___Target_KillObserver_123853379(PooledReader PooledReader0, Channel channel)
	{
		ClientInstance client = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___ClientInstanceFishNet.Serializing.Generateds(PooledReader0);
		PlayerHealth enemyHealth = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___PlayerHealthFishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___KillObserver_123853379(base.LocalConnection, client, enemyHealth);
	}

	// Token: 0x0600089C RID: 2204 RVA: 0x0003B8EC File Offset: 0x00039AEC
	private void RpcWriter___Observers_HitFeeback_1722911636(PlayerHealth enemyHealth)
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
		base.SendObserversRpc(19U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x0600089D RID: 2205 RVA: 0x0002872A File Offset: 0x0002692A
	private void RpcLogic___HitFeeback_1722911636(PlayerHealth enemyHealth)
	{
		enemyHealth.HitFeeback();
	}

	// Token: 0x0600089E RID: 2206 RVA: 0x0003B9A4 File Offset: 0x00039BA4
	private void RpcReader___Observers_HitFeeback_1722911636(PooledReader PooledReader0, Channel channel)
	{
		PlayerHealth enemyHealth = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___PlayerHealthFishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___HitFeeback_1722911636(enemyHealth);
	}

	// Token: 0x0600089F RID: 2207 RVA: 0x0003B9D8 File Offset: 0x00039BD8
	private void RpcWriter___Observers_NextRound_2166136261()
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
		base.SendObserversRpc(20U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x060008A0 RID: 2208 RVA: 0x000023BA File Offset: 0x000005BA
	private void RpcLogic___NextRound_2166136261()
	{
	}

	// Token: 0x060008A1 RID: 2209 RVA: 0x0003BA84 File Offset: 0x00039C84
	private void RpcReader___Observers_NextRound_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___NextRound_2166136261();
	}

	// Token: 0x060008A2 RID: 2210 RVA: 0x0003BAA4 File Offset: 0x00039CA4
	private void RpcWriter___Server_ShootServerEffect_3316948804(int x)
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
		writer.WriteInt32(x, AutoPackType.Packed);
		base.SendServerRpc(21U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060008A3 RID: 2211 RVA: 0x0003BBAA File Offset: 0x00039DAA
	private void RpcLogic___ShootServerEffect_3316948804(int x)
	{
		this.ShootObserversEffect(x);
	}

	// Token: 0x060008A4 RID: 2212 RVA: 0x0003BBB4 File Offset: 0x00039DB4
	private void RpcReader___Server_ShootServerEffect_3316948804(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int x = PooledReader0.ReadInt32(AutoPackType.Packed);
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
		this.RpcLogic___ShootServerEffect_3316948804(x);
	}

	// Token: 0x060008A5 RID: 2213 RVA: 0x0003BC08 File Offset: 0x00039E08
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
		base.SendServerRpc(22U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060008A6 RID: 2214 RVA: 0x0003BD28 File Offset: 0x00039F28
	private void RpcLogic___BumpPlayerServer_1076951378(Vector3 direction, float force, PlayerHealth ph)
	{
		this.BumpPlayer(ph.SyncAccessor_playerValues.SyncAccessor_playerClient.transform.GetComponent<NetworkObject>().Owner, ph, force, direction);
	}

	// Token: 0x060008A7 RID: 2215 RVA: 0x0003BD50 File Offset: 0x00039F50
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

	// Token: 0x060008A8 RID: 2216 RVA: 0x0003BDBC File Offset: 0x00039FBC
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
		base.SendTargetRpc(23U, writer, channel, DataOrderType.Default, conn, false, true);
		writer.Store();
	}

	// Token: 0x060008A9 RID: 2217 RVA: 0x0003BE90 File Offset: 0x0003A090
	private void RpcLogic___BumpPlayer_2429708885(NetworkConnection conn, PlayerHealth enemyHealth, float force, Vector3 direction)
	{
		enemyHealth.bounceDirection = direction;
		enemyHealth.bounceForce = force;
		enemyHealth.shouldBounce = true;
	}

	// Token: 0x060008AA RID: 2218 RVA: 0x0003BEA8 File Offset: 0x0003A0A8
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

	// Token: 0x060008AB RID: 2219 RVA: 0x0003BF08 File Offset: 0x0003A108
	private void RpcWriter___Observers_ShootObserversEffect_3316948804(int x)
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
		writer.WriteInt32(x, AutoPackType.Packed);
		base.SendObserversRpc(24U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060008AC RID: 2220 RVA: 0x0003BFC4 File Offset: 0x0003A1C4
	private void RpcLogic___ShootObserversEffect_3316948804(int x)
	{
		if (x == 0)
		{
			this.audio.PlayOneShot(this.fireClip);
			return;
		}
		if (x == 1)
		{
			this.audio.PlayOneShot(this.secondAttackClip);
			return;
		}
		if (x == 2)
		{
			this.audio.PlayOneShot(this.firstAttackStartClip);
			return;
		}
		if (x == 3)
		{
			this.audio.PlayOneShot(this.secondAttackStartClip);
		}
	}

	// Token: 0x060008AD RID: 2221 RVA: 0x0003C028 File Offset: 0x0003A228
	private void RpcReader___Observers_ShootObserversEffect_3316948804(PooledReader PooledReader0, Channel channel)
	{
		int x = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___ShootObserversEffect_3316948804(x);
	}

	// Token: 0x060008AE RID: 2222 RVA: 0x0003C068 File Offset: 0x0003A268
	private void RpcWriter___Server_SpawnVFXServer_606331033(int index, Vector3 hitPoint, Vector3 hitNormal, string surface, Transform parent)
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
		writer.WriteInt32(index, AutoPackType.Packed);
		writer.WriteVector3(hitPoint);
		writer.WriteVector3(hitNormal);
		writer.WriteString(surface);
		writer.WriteTransform(parent);
		base.SendServerRpc(25U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x0003C1A2 File Offset: 0x0003A3A2
	private void RpcLogic___SpawnVFXServer_606331033(int index, Vector3 hitPoint, Vector3 hitNormal, string surface, Transform parent)
	{
		this.SpawnVFX(index, hitPoint, hitNormal, surface, parent);
	}

	// Token: 0x060008B0 RID: 2224 RVA: 0x0003C1B4 File Offset: 0x0003A3B4
	private void RpcReader___Server_SpawnVFXServer_606331033(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int index = PooledReader0.ReadInt32(AutoPackType.Packed);
		Vector3 hitPoint = PooledReader0.ReadVector3();
		Vector3 hitNormal = PooledReader0.ReadVector3();
		string surface = PooledReader0.ReadString();
		Transform parent = PooledReader0.ReadTransform();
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
		this.RpcLogic___SpawnVFXServer_606331033(index, hitPoint, hitNormal, surface, parent);
	}

	// Token: 0x060008B1 RID: 2225 RVA: 0x0003C24C File Offset: 0x0003A44C
	private void RpcWriter___Observers_SpawnVFX_606331033(int index, Vector3 hitPoint, Vector3 hitNormal, string surface, Transform parent)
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
		writer.WriteInt32(index, AutoPackType.Packed);
		writer.WriteVector3(hitPoint);
		writer.WriteVector3(hitNormal);
		writer.WriteString(surface);
		writer.WriteTransform(parent);
		base.SendObserversRpc(26U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060008B2 RID: 2226 RVA: 0x0003C33C File Offset: 0x0003A53C
	private void RpcLogic___SpawnVFX_606331033(int index, Vector3 hitPoint, Vector3 hitNormal, string surface, Transform parent)
	{
		if (Settings.Instance.reduceVFX)
		{
			return;
		}
		uint num = <PrivateImplementationDetails>.ComputeStringHash(surface);
		if (num <= 1825421690U)
		{
			if (num <= 977466297U)
			{
				if (num <= 464173256U)
				{
					if (num != 456440475U)
					{
						if (num == 464173256U)
						{
							if (surface == "Footsteps/Concrete/Dalles")
							{
								if (index == 0)
								{
									UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
								}
								if (index == 1)
								{
									UnityEngine.Object.Instantiate<GameObject>(this.bulletHole, hitPoint, Quaternion.LookRotation(hitNormal), parent);
									goto IL_6A0;
								}
								goto IL_6A0;
							}
						}
					}
					else if (surface == "Footsteps/Sand")
					{
						if (index == 0)
						{
							UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
						}
						if (index == 1)
						{
							UnityEngine.Object.Instantiate<GameObject>(this.sandHitFx, hitPoint, Quaternion.LookRotation(hitNormal), parent);
							goto IL_6A0;
						}
						goto IL_6A0;
					}
				}
				else if (num != 913360285U)
				{
					if (num == 977466297U)
					{
						if (surface == "Footsteps/Concrete/Solide")
						{
							if (index == 0)
							{
								UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
							}
							if (index == 1)
							{
								UnityEngine.Object.Instantiate<GameObject>(this.bulletHole, hitPoint, Quaternion.LookRotation(hitNormal), parent);
								goto IL_6A0;
							}
							goto IL_6A0;
						}
					}
				}
				else if (surface == "Grenade")
				{
					goto IL_6A0;
				}
			}
			else if (num <= 1429664136U)
			{
				if (num != 1378315797U)
				{
					if (num == 1429664136U)
					{
						if (surface == "Footsteps/Water")
						{
							if (index == 0)
							{
								UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
							}
							if (index == 1)
							{
								UnityEngine.Object.Instantiate<GameObject>(this.waterHitFx, hitPoint, Quaternion.LookRotation(hitNormal), parent);
								goto IL_6A0;
							}
							goto IL_6A0;
						}
					}
				}
				else if (surface == "Footsteps/Moquette")
				{
					if (index == 0)
					{
						UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
					}
					if (index == 1)
					{
						UnityEngine.Object.Instantiate<GameObject>(this.softbodyHitFx, hitPoint, Quaternion.LookRotation(hitNormal), parent);
						goto IL_6A0;
					}
					goto IL_6A0;
				}
			}
			else if (num != 1610969363U)
			{
				if (num != 1624496828U)
				{
					if (num == 1825421690U)
					{
						if (surface == "Footsteps/Wood/Creux")
						{
							if (index == 0)
							{
								UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
							}
							if (index == 1)
							{
								UnityEngine.Object.Instantiate<GameObject>(this.woodHitFx, hitPoint, Quaternion.LookRotation(hitNormal), parent);
								goto IL_6A0;
							}
							goto IL_6A0;
						}
					}
				}
				else if (surface == "Footsteps/Concrete/Default")
				{
					if (index == 0)
					{
						UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
					}
					if (index == 1)
					{
						UnityEngine.Object.Instantiate<GameObject>(this.bulletHole, hitPoint, Quaternion.LookRotation(hitNormal), parent);
						goto IL_6A0;
					}
					goto IL_6A0;
				}
			}
			else if (surface == "Footsteps/Concrete/PleinAir")
			{
				if (index == 0)
				{
					UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
				}
				if (index == 1)
				{
					UnityEngine.Object.Instantiate<GameObject>(this.bulletHole, hitPoint, Quaternion.LookRotation(hitNormal), parent);
					goto IL_6A0;
				}
				goto IL_6A0;
			}
		}
		else if (num <= 2833365437U)
		{
			if (num <= 2180110808U)
			{
				if (num != 1954265137U)
				{
					if (num == 2180110808U)
					{
						if (surface == "Footsteps/Dirt")
						{
							if (index == 0)
							{
								UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
							}
							if (index == 1)
							{
								UnityEngine.Object.Instantiate<GameObject>(this.dirtHitFx, hitPoint, Quaternion.LookRotation(hitNormal), parent);
								goto IL_6A0;
							}
							goto IL_6A0;
						}
					}
				}
				else if (surface == "NoSound")
				{
					goto IL_6A0;
				}
			}
			else if (num != 2251139421U)
			{
				if (num != 2400559108U)
				{
					if (num == 2833365437U)
					{
						if (surface == "Footsteps/Metal/Pipe2")
						{
							if (index == 0)
							{
								UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
							}
							if (index == 1)
							{
								UnityEngine.Object.Instantiate<GameObject>(this.metalHitFx, hitPoint, Quaternion.LookRotation(hitNormal), parent);
								goto IL_6A0;
							}
							goto IL_6A0;
						}
					}
				}
				else if (surface == "Footsteps/Matelas")
				{
					if (index == 0)
					{
						UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
					}
					if (index == 1)
					{
						UnityEngine.Object.Instantiate<GameObject>(this.softbodyHitFx, hitPoint, Quaternion.LookRotation(hitNormal), parent);
						goto IL_6A0;
					}
					goto IL_6A0;
				}
			}
			else if (surface == "Footsteps/Metal/Pipe")
			{
				if (index == 0)
				{
					UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
				}
				if (index == 1)
				{
					UnityEngine.Object.Instantiate<GameObject>(this.tauleHitFx, hitPoint, Quaternion.LookRotation(hitNormal), parent);
					goto IL_6A0;
				}
				goto IL_6A0;
			}
		}
		else if (num <= 3455850406U)
		{
			if (num != 3075599786U)
			{
				if (num == 3455850406U)
				{
					if (surface == "Footsteps/Graviers")
					{
						if (index == 0)
						{
							UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
						}
						if (index == 1)
						{
							UnityEngine.Object.Instantiate<GameObject>(this.bulletHole, hitPoint, Quaternion.LookRotation(hitNormal), parent);
							goto IL_6A0;
						}
						goto IL_6A0;
					}
				}
			}
			else if (surface == "Footsteps/Wood/Sec")
			{
				if (index == 0)
				{
					UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
				}
				if (index == 1)
				{
					UnityEngine.Object.Instantiate<GameObject>(this.woodHitFx, hitPoint, Quaternion.LookRotation(hitNormal), parent);
					goto IL_6A0;
				}
				goto IL_6A0;
			}
		}
		else if (num != 3492154005U)
		{
			if (num != 3807801418U)
			{
				if (num == 3848897750U)
				{
					if (surface == "Mine")
					{
						goto IL_6A0;
					}
				}
			}
			else if (surface == "Footsteps/Metal/Grille")
			{
				if (index == 0)
				{
					UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
				}
				if (index == 1)
				{
					UnityEngine.Object.Instantiate<GameObject>(this.tauleHitFx, hitPoint, Quaternion.LookRotation(hitNormal), parent);
					goto IL_6A0;
				}
				goto IL_6A0;
			}
		}
		else if (surface == "Footsteps/Grass")
		{
			if (index == 0)
			{
				UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
			}
			if (index == 1)
			{
				UnityEngine.Object.Instantiate<GameObject>(this.dirtHitFx, hitPoint, Quaternion.LookRotation(hitNormal), parent);
				goto IL_6A0;
			}
			goto IL_6A0;
		}
		if (index == 0)
		{
			UnityEngine.Object.Instantiate<GameObject>(this.genericImpact, hitPoint, Quaternion.LookRotation(hitNormal), parent);
		}
		if (index == 1)
		{
			UnityEngine.Object.Instantiate<GameObject>(this.bulletHole, hitPoint, Quaternion.LookRotation(hitNormal), parent);
		}
		IL_6A0:
		if (index == 2)
		{
			UnityEngine.Object.Instantiate<GameObject>(this.bodyImpact, hitPoint, Quaternion.identity, parent);
		}
	}

	// Token: 0x060008B3 RID: 2227 RVA: 0x0003CA04 File Offset: 0x0003AC04
	private void RpcReader___Observers_SpawnVFX_606331033(PooledReader PooledReader0, Channel channel)
	{
		int index = PooledReader0.ReadInt32(AutoPackType.Packed);
		Vector3 hitPoint = PooledReader0.ReadVector3();
		Vector3 hitNormal = PooledReader0.ReadVector3();
		string surface = PooledReader0.ReadString();
		Transform parent = PooledReader0.ReadTransform();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___SpawnVFX_606331033(index, hitPoint, hitNormal, surface, parent);
	}

	// Token: 0x060008B4 RID: 2228 RVA: 0x0003CA88 File Offset: 0x0003AC88
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		base.Awake();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060008B5 RID: 2229 RVA: 0x000023BA File Offset: 0x000005BA
	public override void Awake___UserLogic()
	{
	}

	// Token: 0x0400072E RID: 1838
	[Header("Weapon Specials")]
	[SerializeField]
	private GameObject collisionObj;

	// Token: 0x0400072F RID: 1839
	[SerializeField]
	private MeleeChildCollision collisionScript;

	// Token: 0x04000730 RID: 1840
	[SerializeField]
	private NetworkAnimator attackAnimator;

	// Token: 0x04000731 RID: 1841
	[SerializeField]
	private string baseAttackAnim;

	// Token: 0x04000732 RID: 1842
	[SerializeField]
	private string baseAttackLeftAnim;

	// Token: 0x04000733 RID: 1843
	[SerializeField]
	private string secondAttackAnim;

	// Token: 0x04000734 RID: 1844
	[SerializeField]
	private float timeBetweenBaseAttack = 0.7f;

	// Token: 0x04000735 RID: 1845
	[SerializeField]
	private float timeBetweenSecondAttack = 1f;

	// Token: 0x04000736 RID: 1846
	[SerializeField]
	private float baseAttackDuration = 0.2f;

	// Token: 0x04000737 RID: 1847
	[SerializeField]
	private float secondAttackDuration = 0.4f;

	// Token: 0x04000738 RID: 1848
	[SerializeField]
	private bool propulsion;

	// Token: 0x04000739 RID: 1849
	[SerializeField]
	private float basePropulsionAmount;

	// Token: 0x0400073A RID: 1850
	[SerializeField]
	private float secondPropulsionAmount;

	// Token: 0x0400073B RID: 1851
	[SerializeField]
	private bool bforce;

	// Token: 0x0400073C RID: 1852
	[SerializeField]
	private float bforceDecel = 9f;

	// Token: 0x0400073D RID: 1853
	[SerializeField]
	private float baseAttackDamage;

	// Token: 0x0400073E RID: 1854
	[SerializeField]
	private float secondAttackDamage;

	// Token: 0x0400073F RID: 1855
	[SerializeField]
	private AudioClip secondAttackClip;

	// Token: 0x04000740 RID: 1856
	[SerializeField]
	private AudioClip firstAttackStartClip;

	// Token: 0x04000741 RID: 1857
	[SerializeField]
	private AudioClip secondAttackStartClip;

	// Token: 0x04000742 RID: 1858
	[Space]
	[SerializeField]
	private bool bounceHolder;

	// Token: 0x04000743 RID: 1859
	[SerializeField]
	private float repulseForce;

	// Token: 0x04000744 RID: 1860
	[SerializeField]
	private float playerKnockback;

	// Token: 0x04000745 RID: 1861
	public int hitsAmount = 1;

	// Token: 0x04000746 RID: 1862
	[Space]
	[SerializeField]
	private float firstAttackDelay;

	// Token: 0x04000747 RID: 1863
	[SerializeField]
	private float secondAttackDelay;

	// Token: 0x04000748 RID: 1864
	[SerializeField]
	private bool minusScale;

	// Token: 0x04000749 RID: 1865
	private float fireTimer;

	// Token: 0x0400074A RID: 1866
	private bool touched;

	// Token: 0x0400074B RID: 1867
	private bool zoomTrigger;

	// Token: 0x0400074C RID: 1868
	private bool secondAttackPlaying;

	// Token: 0x0400074D RID: 1869
	private bool hitOK;

	// Token: 0x0400074E RID: 1870
	private bool dll;

	// Token: 0x0400074F RID: 1871
	private bool dll;
}
