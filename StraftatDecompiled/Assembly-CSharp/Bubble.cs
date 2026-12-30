using System;
using DG.Tweening;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using UnityEngine;

// Token: 0x02000099 RID: 153
public class Bubble : NetworkBehaviour
{
	// Token: 0x06000699 RID: 1689 RVA: 0x0002AD07 File Offset: 0x00028F07
	private void OnEnable()
	{
		PauseManager.OnBeforeSpawn += this.StartNewRound;
	}

	// Token: 0x0600069A RID: 1690 RVA: 0x0002AD1A File Offset: 0x00028F1A
	private void OnDisable()
	{
		PauseManager.OnBeforeSpawn -= this.StartNewRound;
	}

	// Token: 0x0600069B RID: 1691 RVA: 0x0002AD30 File Offset: 0x00028F30
	private void StartNewRound()
	{
		if (base.IsServer)
		{
			base.Despawn(null);
		}
	}

	// Token: 0x0600069C RID: 1692 RVA: 0x0002AD54 File Offset: 0x00028F54
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600069D RID: 1693 RVA: 0x0002AD68 File Offset: 0x00028F68
	public void Start()
	{
		this.isOwner = base.Owner.IsLocalClient;
	}

	// Token: 0x0600069E RID: 1694 RVA: 0x0002AD7B File Offset: 0x00028F7B
	[ObserversRpc(RunLocally = true)]
	public void Initialize(GameObject rootObject, GameObject gun, float passedTime)
	{
		this.RpcWriter___Observers_Initialize_3846171640(rootObject, gun, passedTime);
		this.RpcLogic___Initialize_3846171640(rootObject, gun, passedTime);
	}

	// Token: 0x0600069F RID: 1695 RVA: 0x0002ADA4 File Offset: 0x00028FA4
	private void OnCollisionEnter(Collision other)
	{
		if (!this.isOwner)
		{
			return;
		}
		if (other.transform.gameObject.layer == 11 || other.transform.gameObject.layer == 16)
		{
			this.ph2 = other.transform.GetComponentInParent<PlayerHealth>();
			if (this.ph2.SyncAccessor_health - this.damage <= 0f)
			{
				this.ph2.ChangeKilledState(true);
				this.KillShockWave();
				this.SendKillLog(this.ph2);
				this.ph2.Explode(false, true, this.ph2.gameObject.name, this.ph2.transform.position - base.transform.position, this.ragdollEjectForce, base.transform.position, true);
			}
			this.ph2.SetKiller(this._rootObject.transform);
			this.ph2.RemoveHealth(this.damage);
			UnityEngine.Object.Instantiate<GameObject>(this.hitVfx, base.transform.position, Quaternion.identity);
			this.HandleExplosion(base.transform.position);
		}
	}

	// Token: 0x060006A0 RID: 1696 RVA: 0x0002AED0 File Offset: 0x000290D0
	private void Update()
	{
		float deltaTime = Time.deltaTime;
		float num = 0f;
		this.velocity = this.lastPosition - this.currentPosition;
		this.explosionTimer -= deltaTime + num;
		if (base.IsOwner && this.explosionTimer < 0f)
		{
			this.HandleExplosion(base.transform.position);
		}
		this.lastPosition = this.currentPosition;
	}

	// Token: 0x060006A1 RID: 1697 RVA: 0x0002AF42 File Offset: 0x00029142
	private void HandleExplosion(Vector3 position)
	{
		if (this.calledExplode)
		{
			return;
		}
		this.calledExplode = true;
		this.HandleExplosionServer(position);
	}

	// Token: 0x060006A2 RID: 1698 RVA: 0x0002AF5B File Offset: 0x0002915B
	[ServerRpc(RunLocally = true)]
	private void HandleExplosionServer(Vector3 position)
	{
		this.RpcWriter___Server_HandleExplosionServer_4276783012(position);
		this.RpcLogic___HandleExplosionServer_4276783012(position);
	}

	// Token: 0x060006A3 RID: 1699 RVA: 0x0002AF74 File Offset: 0x00029174
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void Explode(Vector3 position)
	{
		this.RpcWriter___Observers_Explode_4276783012(position);
		this.RpcLogic___Explode_4276783012(position);
	}

	// Token: 0x060006A4 RID: 1700 RVA: 0x0002AF98 File Offset: 0x00029198
	public void KillShockWave()
	{
		if (!this.increaseKillAmount)
		{
			Settings.Instance.IncreaseKillsAmount();
			this.increaseKillAmount = true;
		}
		this._rootObject.GetComponent<FirstPersonController>().lensDistortion.intensity.value = this._rootObject.GetComponent<FirstPersonController>().killShockWaveStrength;
		this._rootObject.GetComponent<FirstPersonController>().colorGrading.saturation.value = -100f;
	}

	// Token: 0x060006A5 RID: 1701 RVA: 0x0002B008 File Offset: 0x00029208
	private void SendKillLog(PlayerHealth enemyHealth)
	{
		Settings.Instance.RecordAchievementKill(enemyHealth, this.achievementWeaponName, false);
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
			"</color></b> was killed with the Bublee by <b><color=#",
			PauseManager.Instance.enemyNameLogColor,
			">",
			ClientInstance.Instance.PlayerNameTag,
			"</color></b>"
		}));
	}

	// Token: 0x060006A7 RID: 1703 RVA: 0x0002B0D0 File Offset: 0x000292D0
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_Bubble_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_Bubble_Assembly-CSharp.dll = true;
		base.RegisterObserversRpc(0U, new ClientRpcDelegate(this.RpcReader___Observers_Initialize_3846171640));
		base.RegisterServerRpc(1U, new ServerRpcDelegate(this.RpcReader___Server_HandleExplosionServer_4276783012));
		base.RegisterObserversRpc(2U, new ClientRpcDelegate(this.RpcReader___Observers_Explode_4276783012));
	}

	// Token: 0x060006A8 RID: 1704 RVA: 0x0002B133 File Offset: 0x00029333
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_Bubble_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_Bubble_Assembly-CSharp.dll = true;
	}

	// Token: 0x060006A9 RID: 1705 RVA: 0x0002B146 File Offset: 0x00029346
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060006AA RID: 1706 RVA: 0x0002B154 File Offset: 0x00029354
	private void RpcWriter___Observers_Initialize_3846171640(GameObject rootObject, GameObject gun, float passedTime)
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
		writer.WriteGameObject(rootObject);
		writer.WriteGameObject(gun);
		writer.WriteSingle(passedTime, AutoPackType.Unpacked);
		base.SendObserversRpc(0U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x060006AB RID: 1707 RVA: 0x0002B229 File Offset: 0x00029429
	public void RpcLogic___Initialize_3846171640(GameObject rootObject, GameObject gun, float passedTime)
	{
		this._rootObject = rootObject;
		this._passedTime = passedTime;
		this._gun = gun;
		this.achievementWeaponName = gun.GetComponent<ItemBehaviour>().weaponName;
		this.explosionTimer = this.timeBeforeDestroy;
	}

	// Token: 0x060006AC RID: 1708 RVA: 0x0002B260 File Offset: 0x00029460
	private void RpcReader___Observers_Initialize_3846171640(PooledReader PooledReader0, Channel channel)
	{
		GameObject rootObject = PooledReader0.ReadGameObject();
		GameObject gun = PooledReader0.ReadGameObject();
		float passedTime = PooledReader0.ReadSingle(AutoPackType.Unpacked);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___Initialize_3846171640(rootObject, gun, passedTime);
	}

	// Token: 0x060006AD RID: 1709 RVA: 0x0002B2C4 File Offset: 0x000294C4
	private void RpcWriter___Server_HandleExplosionServer_4276783012(Vector3 position)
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
		base.SendServerRpc(1U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x060006AE RID: 1710 RVA: 0x0002B3C5 File Offset: 0x000295C5
	private void RpcLogic___HandleExplosionServer_4276783012(Vector3 position)
	{
		this.Explode(position);
	}

	// Token: 0x060006AF RID: 1711 RVA: 0x0002B3D0 File Offset: 0x000295D0
	private void RpcReader___Server_HandleExplosionServer_4276783012(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		Vector3 position = PooledReader0.ReadVector3();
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
		this.RpcLogic___HandleExplosionServer_4276783012(position);
	}

	// Token: 0x060006B0 RID: 1712 RVA: 0x0002B420 File Offset: 0x00029620
	private void RpcWriter___Observers_Explode_4276783012(Vector3 position)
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
		writer.WriteVector3(position);
		base.SendObserversRpc(2U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x060006B1 RID: 1713 RVA: 0x0002B4D8 File Offset: 0x000296D8
	private void RpcLogic___Explode_4276783012(Vector3 position)
	{
		base.transform.position = position;
		UnityEngine.Object.Destroy(base.gameObject, 3f);
		base.enabled = false;
		base.GetComponent<Collider>().enabled = false;
		this.graph.gameObject.SetActive(false);
		UnityEngine.Object.Instantiate<GameObject>(this.hitVfx, base.transform.position, Quaternion.identity);
		this.audio.Play();
		GameObject[] array = GameObject.FindGameObjectsWithTag("Player");
		for (int i = 0; i < array.Length; i++)
		{
			float num = Vector3.Distance(base.transform.position, array[i].transform.position);
			array[i].GetComponent<PlayerHealth>().LocalScreenshake(this.duration, Mathf.Lerp(this.maxStrength, this.minStrength, Mathf.Clamp(num / this.maxDistance, 0f, 1f)), this.vibrato, this.randomness, this.shakeEase);
		}
	}

	// Token: 0x060006B2 RID: 1714 RVA: 0x0002B5D0 File Offset: 0x000297D0
	private void RpcReader___Observers_Explode_4276783012(PooledReader PooledReader0, Channel channel)
	{
		Vector3 position = PooledReader0.ReadVector3();
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___Explode_4276783012(position);
	}

	// Token: 0x060006B3 RID: 1715 RVA: 0x0002B60B File Offset: 0x0002980B
	public virtual void Awake___UserLogic()
	{
		this.audio = base.GetComponent<AudioSource>();
	}

	// Token: 0x04000600 RID: 1536
	public bool isOwner;

	// Token: 0x04000601 RID: 1537
	private Vector3 impact = Vector3.zero;

	// Token: 0x04000602 RID: 1538
	private CharacterController character;

	// Token: 0x04000603 RID: 1539
	[SerializeField]
	private float ragdollEjectForce;

	// Token: 0x04000604 RID: 1540
	[SerializeField]
	private float damage;

	// Token: 0x04000605 RID: 1541
	[SerializeField]
	private GameObject hitVfx;

	// Token: 0x04000606 RID: 1542
	[SerializeField]
	private AudioClip hitClip;

	// Token: 0x04000607 RID: 1543
	[SerializeField]
	private Transform graph;

	// Token: 0x04000608 RID: 1544
	[SerializeField]
	private float timeBeforeDestroy = 5f;

	// Token: 0x04000609 RID: 1545
	private float explosionTimer;

	// Token: 0x0400060A RID: 1546
	[Header("Screenshake values")]
	[SerializeField]
	private float duration;

	// Token: 0x0400060B RID: 1547
	[SerializeField]
	private float minStrength;

	// Token: 0x0400060C RID: 1548
	[SerializeField]
	private float maxStrength;

	// Token: 0x0400060D RID: 1549
	[SerializeField]
	private int vibrato;

	// Token: 0x0400060E RID: 1550
	[SerializeField]
	private float randomness;

	// Token: 0x0400060F RID: 1551
	[SerializeField]
	private Ease shakeEase;

	// Token: 0x04000610 RID: 1552
	[SerializeField]
	private float maxDistance;

	// Token: 0x04000611 RID: 1553
	private bool touched;

	// Token: 0x04000612 RID: 1554
	private bool touched2;

	// Token: 0x04000613 RID: 1555
	private GameObject _gun;

	// Token: 0x04000614 RID: 1556
	private string achievementWeaponName;

	// Token: 0x04000615 RID: 1557
	private PlayerHealth ph2;

	// Token: 0x04000616 RID: 1558
	private float _passedTime;

	// Token: 0x04000617 RID: 1559
	private GameObject _rootObject;

	// Token: 0x04000618 RID: 1560
	private AudioSource audio;

	// Token: 0x04000619 RID: 1561
	private Vector3 currentPosition;

	// Token: 0x0400061A RID: 1562
	private Vector3 lastPosition;

	// Token: 0x0400061B RID: 1563
	private Vector3 velocity;

	// Token: 0x0400061C RID: 1564
	private float safeTimer;

	// Token: 0x0400061D RID: 1565
	private bool hit;

	// Token: 0x0400061E RID: 1566
	private bool calledExplode;

	// Token: 0x0400061F RID: 1567
	private bool increaseKillAmount;

	// Token: 0x04000620 RID: 1568
	private bool sendKillLog;

	// Token: 0x04000621 RID: 1569
	private bool dll;

	// Token: 0x04000622 RID: 1570
	private bool dll;
}
