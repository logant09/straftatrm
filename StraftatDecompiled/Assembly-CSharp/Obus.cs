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

// Token: 0x020000B6 RID: 182
public class Obus : NetworkBehaviour
{
	// Token: 0x06000924 RID: 2340 RVA: 0x00040061 File Offset: 0x0003E261
	private void OnEnable()
	{
		PauseManager.OnBeforeSpawn += this.StartNewRound;
	}

	// Token: 0x06000925 RID: 2341 RVA: 0x00040074 File Offset: 0x0003E274
	private void OnDisable()
	{
		PauseManager.OnBeforeSpawn -= this.StartNewRound;
	}

	// Token: 0x06000926 RID: 2342 RVA: 0x00040088 File Offset: 0x0003E288
	private void StartNewRound()
	{
		if (base.IsServer)
		{
			base.Despawn(null);
		}
	}

	// Token: 0x06000927 RID: 2343 RVA: 0x000400AC File Offset: 0x0003E2AC
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000928 RID: 2344 RVA: 0x000400C0 File Offset: 0x0003E2C0
	private void Start()
	{
		this.isOwner = base.Owner.IsLocalClient;
	}

	// Token: 0x06000929 RID: 2345 RVA: 0x000400D3 File Offset: 0x0003E2D3
	[ObserversRpc(RunLocally = true)]
	public void Initialize(GameObject rootObject, GameObject gun, float passedTime)
	{
		this.RpcWriter___Observers_Initialize_3846171640(rootObject, gun, passedTime);
		this.RpcLogic___Initialize_3846171640(rootObject, gun, passedTime);
	}

	// Token: 0x0600092A RID: 2346 RVA: 0x000400F9 File Offset: 0x0003E2F9
	private void OnCollisionEnter()
	{
		if (!this.isOwner)
		{
			return;
		}
		this.hit = true;
	}

	// Token: 0x0600092B RID: 2347 RVA: 0x0004010C File Offset: 0x0003E30C
	private void Update()
	{
		float deltaTime = Time.deltaTime;
		float num = 0f;
		this.velocity = this.lastPosition - this.currentPosition;
		if (this.velocity.sqrMagnitude > 0f)
		{
			base.transform.rotation = Quaternion.LookRotation(-this.velocity);
		}
		if (this.hit)
		{
			this.explosionTimer -= deltaTime + num;
		}
		if (this.explosionTimer < 0f && this.explosionTimer > -2f && base.IsOwner && !this.calledExplode)
		{
			this.calledExplode = true;
			this.ExplodeServer(base.transform.position);
		}
		this.lastPosition = this.currentPosition;
	}

	// Token: 0x0600092C RID: 2348 RVA: 0x000401CF File Offset: 0x0003E3CF
	[ServerRpc(RunLocally = true)]
	private void ExplodeServer(Vector3 position)
	{
		this.RpcWriter___Server_ExplodeServer_4276783012(position);
		this.RpcLogic___ExplodeServer_4276783012(position);
	}

	// Token: 0x0600092D RID: 2349 RVA: 0x000401E8 File Offset: 0x0003E3E8
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void HandleExplosion(Vector3 position)
	{
		this.RpcWriter___Observers_HandleExplosion_4276783012(position);
		this.RpcLogic___HandleExplosion_4276783012(position);
	}

	// Token: 0x0600092E RID: 2350 RVA: 0x0004020C File Offset: 0x0003E40C
	public void KillShockWave()
	{
		Settings.Instance.IncreaseKillsAmount();
		this.increaseKillAmount = true;
		this._rootObject.GetComponent<FirstPersonController>().lensDistortion.intensity.value = this._rootObject.GetComponent<FirstPersonController>().killShockWaveStrength;
		this._rootObject.GetComponent<FirstPersonController>().colorGrading.saturation.value = -100f;
	}

	// Token: 0x0600092F RID: 2351 RVA: 0x00040274 File Offset: 0x0003E474
	private void SendKillLog(PlayerHealth enemyHealth)
	{
		Settings.Instance.RecordAchievementKill(enemyHealth, this.achievementWeaponName, false);
		this.sendKillLog = true;
		PauseManager.Instance.WriteLog(string.Concat(new string[]
		{
			"<b><color=#",
			PauseManager.Instance.selfNameLogColor,
			">",
			enemyHealth.SyncAccessor_playerValues.SyncAccessor_playerClient.PlayerNameTag,
			"</color></b> was killed with a <color=white>grenade launcher</color> by <b><color=#",
			PauseManager.Instance.enemyNameLogColor,
			">",
			ClientInstance.Instance.PlayerNameTag,
			"</color></b>"
		}));
	}

	// Token: 0x06000931 RID: 2353 RVA: 0x0004033C File Offset: 0x0003E53C
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_Obus_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_Obus_Assembly-CSharp.dll = true;
		base.RegisterObserversRpc(0U, new ClientRpcDelegate(this.RpcReader___Observers_Initialize_3846171640));
		base.RegisterServerRpc(1U, new ServerRpcDelegate(this.RpcReader___Server_ExplodeServer_4276783012));
		base.RegisterObserversRpc(2U, new ClientRpcDelegate(this.RpcReader___Observers_HandleExplosion_4276783012));
	}

	// Token: 0x06000932 RID: 2354 RVA: 0x0004039F File Offset: 0x0003E59F
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_Obus_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_Obus_Assembly-CSharp.dll = true;
	}

	// Token: 0x06000933 RID: 2355 RVA: 0x000403B2 File Offset: 0x0003E5B2
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000934 RID: 2356 RVA: 0x000403C0 File Offset: 0x0003E5C0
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

	// Token: 0x06000935 RID: 2357 RVA: 0x00040495 File Offset: 0x0003E695
	public void RpcLogic___Initialize_3846171640(GameObject rootObject, GameObject gun, float passedTime)
	{
		this._rootObject = rootObject;
		this._passedTime = passedTime;
		this._gun = gun;
		this.achievementWeaponName = gun.GetComponent<ItemBehaviour>().weaponName;
		this.explosionTimer = this.timeBeforeExplosion;
	}

	// Token: 0x06000936 RID: 2358 RVA: 0x000404CC File Offset: 0x0003E6CC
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

	// Token: 0x06000937 RID: 2359 RVA: 0x00040530 File Offset: 0x0003E730
	private void RpcWriter___Server_ExplodeServer_4276783012(Vector3 position)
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

	// Token: 0x06000938 RID: 2360 RVA: 0x00040631 File Offset: 0x0003E831
	private void RpcLogic___ExplodeServer_4276783012(Vector3 position)
	{
		this.HandleExplosion(position);
	}

	// Token: 0x06000939 RID: 2361 RVA: 0x0004063C File Offset: 0x0003E83C
	private void RpcReader___Server_ExplodeServer_4276783012(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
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
		this.RpcLogic___ExplodeServer_4276783012(position);
	}

	// Token: 0x0600093A RID: 2362 RVA: 0x0004068C File Offset: 0x0003E88C
	private void RpcWriter___Observers_HandleExplosion_4276783012(Vector3 position)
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

	// Token: 0x0600093B RID: 2363 RVA: 0x00040744 File Offset: 0x0003E944
	private void RpcLogic___HandleExplosion_4276783012(Vector3 position)
	{
		base.transform.position = position;
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.explosionRadius, this.bodyLayer);
		if (array.Length != 0 && this.isOwner)
		{
			this.ph2 = new PlayerHealth[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].transform.tag == "ShatterableGlass" && array[i].gameObject.GetComponent<ShatterableGlass>() != null)
				{
					array[i].gameObject.GetComponent<ShatterableGlass>().Shatter3D(array[i].transform.position, array[i].transform.position - base.transform.position);
				}
				if (array[i].GetComponentInParent<PlayerHealth>() != null)
				{
					this.ph2[i] = array[i].GetComponentInParent<PlayerHealth>();
				}
			}
			for (int j = 0; j < this.ph2.Length; j++)
			{
				if (this.ph2[j] != null && !this.ph2[j].SyncAccessor_isKilled)
				{
					if (this.ph2[j].transform.gameObject == this._rootObject)
					{
						Settings.Instance.IncreaseSuicidesAmount();
						this.ph2[j].ChangeKilledState(true);
						this.ph2[j].RemoveHealth(10f);
						this.ph2[j].Explode(false, true, this.ph2[j].gameObject.name, this.ph2[j].transform.position - base.transform.position, this.ragdollEjectForce, base.transform.position, true);
						this.ph2[j].SetKiller(this._rootObject.transform);
						this.touched = true;
					}
					else if (this.ph2[j].transform.gameObject != this._rootObject)
					{
						this.ph2[j].ChangeKilledState(true);
						this.ph2[j].RemoveHealth(10f);
						this.KillShockWave();
						this.SendKillLog(this.ph2[j]);
						this.ph2[j].Explode(false, true, this.ph2[j].gameObject.name, this.ph2[j].transform.position - base.transform.position, this.ragdollEjectForce, base.transform.position, true);
						this.ph2[j].SetKiller(this._rootObject.transform);
						this.touched2 |= Settings.Instance.IsAchievementOpponent(this.ph2[j]);
					}
				}
			}
		}
		if (this.touched && this.touched2)
		{
			Settings.Instance.EarnAchievement("Cooked");
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("Player");
		for (int k = 0; k < array2.Length; k++)
		{
			float num = Vector3.Distance(base.transform.position, array2[k].transform.position);
			array2[k].GetComponent<PlayerHealth>().LocalScreenshake(this.duration, Mathf.Lerp(this.maxStrength, this.minStrength, Mathf.Clamp(num / this.maxDistance, 0f, 1f)), this.vibrato, this.randomness, this.shakeEase);
		}
		UnityEngine.Object.Destroy(base.gameObject, 3f);
		base.enabled = false;
		this.graph.gameObject.SetActive(false);
		UnityEngine.Object.Instantiate<GameObject>(this.explosionVfx, base.transform.position, Quaternion.identity);
		UnityEngine.Object.Instantiate<GameObject>(this.explosionDecal, base.transform.position, Quaternion.identity);
		this.audio.Play();
	}

	// Token: 0x0600093C RID: 2364 RVA: 0x00040B38 File Offset: 0x0003ED38
	private void RpcReader___Observers_HandleExplosion_4276783012(PooledReader PooledReader0, Channel channel)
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
		this.RpcLogic___HandleExplosion_4276783012(position);
	}

	// Token: 0x0600093D RID: 2365 RVA: 0x00040B73 File Offset: 0x0003ED73
	public virtual void Awake___UserLogic()
	{
		this.audio = base.GetComponent<AudioSource>();
	}

	// Token: 0x0400076E RID: 1902
	public bool isOwner;

	// Token: 0x0400076F RID: 1903
	private Vector3 impact = Vector3.zero;

	// Token: 0x04000770 RID: 1904
	private CharacterController character;

	// Token: 0x04000771 RID: 1905
	[SerializeField]
	private float ragdollEjectForce;

	// Token: 0x04000772 RID: 1906
	[SerializeField]
	private LayerMask playerLayer;

	// Token: 0x04000773 RID: 1907
	[SerializeField]
	private LayerMask bodyLayer;

	// Token: 0x04000774 RID: 1908
	[SerializeField]
	private GameObject hitVfx;

	// Token: 0x04000775 RID: 1909
	[SerializeField]
	private GameObject explosionVfx;

	// Token: 0x04000776 RID: 1910
	[SerializeField]
	private AudioClip hitClip;

	// Token: 0x04000777 RID: 1911
	[SerializeField]
	private AudioClip explosionClip;

	// Token: 0x04000778 RID: 1912
	[SerializeField]
	private float rotateSpeed;

	// Token: 0x04000779 RID: 1913
	[SerializeField]
	private Vector3 rotateAxis;

	// Token: 0x0400077A RID: 1914
	[SerializeField]
	private Transform graph;

	// Token: 0x0400077B RID: 1915
	[SerializeField]
	private GameObject explosionDecal;

	// Token: 0x0400077C RID: 1916
	[SerializeField]
	private float timeBeforeExplosion = 2f;

	// Token: 0x0400077D RID: 1917
	[SerializeField]
	private float explosionRadius = 3f;

	// Token: 0x0400077E RID: 1918
	private float explosionTimer;

	// Token: 0x0400077F RID: 1919
	[SerializeField]
	private float rebondForce;

	// Token: 0x04000780 RID: 1920
	private bool isGrounded;

	// Token: 0x04000781 RID: 1921
	[Header("Screenshake values")]
	[SerializeField]
	private float duration;

	// Token: 0x04000782 RID: 1922
	[SerializeField]
	private float minStrength;

	// Token: 0x04000783 RID: 1923
	[SerializeField]
	private float maxStrength;

	// Token: 0x04000784 RID: 1924
	[SerializeField]
	private int vibrato;

	// Token: 0x04000785 RID: 1925
	[SerializeField]
	private float randomness;

	// Token: 0x04000786 RID: 1926
	[SerializeField]
	private Ease shakeEase;

	// Token: 0x04000787 RID: 1927
	[SerializeField]
	private float maxDistance;

	// Token: 0x04000788 RID: 1928
	private bool touched;

	// Token: 0x04000789 RID: 1929
	private bool touched2;

	// Token: 0x0400078A RID: 1930
	private GameObject _gun;

	// Token: 0x0400078B RID: 1931
	private string achievementWeaponName;

	// Token: 0x0400078C RID: 1932
	private PlayerHealth[] ph2;

	// Token: 0x0400078D RID: 1933
	private float _passedTime;

	// Token: 0x0400078E RID: 1934
	private GameObject _rootObject;

	// Token: 0x0400078F RID: 1935
	private AudioSource audio;

	// Token: 0x04000790 RID: 1936
	private Vector3 currentPosition;

	// Token: 0x04000791 RID: 1937
	private Vector3 lastPosition;

	// Token: 0x04000792 RID: 1938
	private Vector3 velocity;

	// Token: 0x04000793 RID: 1939
	private float safeTimer;

	// Token: 0x04000794 RID: 1940
	private bool hit;

	// Token: 0x04000795 RID: 1941
	private bool calledExplode;

	// Token: 0x04000796 RID: 1942
	private bool increaseKillAmount;

	// Token: 0x04000797 RID: 1943
	private bool sendKillLog;

	// Token: 0x04000798 RID: 1944
	private bool dll;

	// Token: 0x04000799 RID: 1945
	private bool dll;
}
