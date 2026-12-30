using System;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x02000040 RID: 64
public class PlayerShoot : NetworkBehaviour
{
	// Token: 0x06000326 RID: 806 RVA: 0x00019AB4 File Offset: 0x00017CB4
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000327 RID: 807 RVA: 0x00019AC8 File Offset: 0x00017CC8
	private void OnEnable()
	{
		this.fire1 = this.playerControls.Player.LeftClick;
		this.fire1.Enable();
		this.fire1.performed += this.Fire;
		this.fire2 = this.playerControls.Player.RightClick;
		this.fire2.Enable();
		this.fire2.performed += this.Fire;
	}

	// Token: 0x06000328 RID: 808 RVA: 0x00019B4C File Offset: 0x00017D4C
	private void OnDisable()
	{
		this.fire1.Disable();
		this.fire1.performed -= this.Fire;
		this.fire2.Disable();
		this.fire2.performed -= this.Fire;
	}

	// Token: 0x06000329 RID: 809 RVA: 0x00019B9D File Offset: 0x00017D9D
	private void Update()
	{
		if (this.fireTimer > 0f)
		{
			this.fireTimer -= Time.deltaTime;
		}
	}

	// Token: 0x0600032A RID: 810 RVA: 0x00019BC0 File Offset: 0x00017DC0
	private void Fire(InputAction.CallbackContext ctx)
	{
		if (!base.IsOwner)
		{
			return;
		}
		if (this.fireTimer > 0f)
		{
			return;
		}
		this.ShootServer((float)this.damage, this.cam.transform.position, this.cam.transform.forward);
		this.fireTimer = this.timeBetweenFire;
	}

	// Token: 0x0600032B RID: 811 RVA: 0x00019C20 File Offset: 0x00017E20
	[ServerRpc(RequireOwnership = false)]
	private void ShootServer(float damageToGive, Vector3 position, Vector3 direction)
	{
		this.RpcWriter___Server_ShootServer_1867452766(damageToGive, position, direction);
	}

	// Token: 0x0600032D RID: 813 RVA: 0x00019C59 File Offset: 0x00017E59
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_PlayerShoot_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_PlayerShoot_Assembly-CSharp.dll = true;
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_ShootServer_1867452766));
	}

	// Token: 0x0600032E RID: 814 RVA: 0x00019C83 File Offset: 0x00017E83
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_PlayerShoot_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_PlayerShoot_Assembly-CSharp.dll = true;
	}

	// Token: 0x0600032F RID: 815 RVA: 0x00019C96 File Offset: 0x00017E96
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000330 RID: 816 RVA: 0x00019CA4 File Offset: 0x00017EA4
	private void RpcWriter___Server_ShootServer_1867452766(float damageToGive, Vector3 position, Vector3 direction)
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
		writer.WriteSingle(damageToGive, AutoPackType.Unpacked);
		writer.WriteVector3(position);
		writer.WriteVector3(direction);
		base.SendServerRpc(0U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000331 RID: 817 RVA: 0x00019D6C File Offset: 0x00017F6C
	private void RpcLogic___ShootServer_1867452766(float damageToGive, Vector3 position, Vector3 direction)
	{
		RaycastHit raycastHit;
		PlayerHealth playerHealth;
		if (Physics.Raycast(position, direction, out raycastHit, float.PositiveInfinity) && raycastHit.transform.TryGetComponent<PlayerHealth>(out playerHealth) && raycastHit.transform.gameObject != base.gameObject)
		{
			PlayerHealth playerHealth2 = playerHealth;
			playerHealth2.sync___set_value_health(playerHealth2.SyncAccessor_health - damageToGive, true);
		}
		RaycastHit raycastHit2;
		DollHealth dollHealth;
		if (Physics.Raycast(position, direction, out raycastHit2, float.PositiveInfinity) && raycastHit2.transform.TryGetComponent<DollHealth>(out dollHealth))
		{
			dollHealth.health -= damageToGive;
		}
	}

	// Token: 0x06000332 RID: 818 RVA: 0x00019DF0 File Offset: 0x00017FF0
	private void RpcReader___Server_ShootServer_1867452766(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		float damageToGive = PooledReader0.ReadSingle(AutoPackType.Unpacked);
		Vector3 position = PooledReader0.ReadVector3();
		Vector3 direction = PooledReader0.ReadVector3();
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___ShootServer_1867452766(damageToGive, position, direction);
	}

	// Token: 0x06000333 RID: 819 RVA: 0x00019E48 File Offset: 0x00018048
	public virtual void Awake___UserLogic()
	{
		this.playerControls = InputManager.inputActions;
		this.cam = base.transform.GetChild(0).GetComponent<Camera>();
	}

	// Token: 0x0400035D RID: 861
	public PlayerControls playerControls;

	// Token: 0x0400035E RID: 862
	private InputAction fire1;

	// Token: 0x0400035F RID: 863
	private InputAction fire2;

	// Token: 0x04000360 RID: 864
	[SerializeField]
	private LayerMask playerLayer;

	// Token: 0x04000361 RID: 865
	public float timeBetweenFire = 0.2f;

	// Token: 0x04000362 RID: 866
	public int damage = 1;

	// Token: 0x04000363 RID: 867
	private float fireTimer;

	// Token: 0x04000364 RID: 868
	private Camera cam;

	// Token: 0x04000365 RID: 869
	private bool dll;

	// Token: 0x04000366 RID: 870
	private bool dll;
}
