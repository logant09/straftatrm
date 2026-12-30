using System;
using System.Collections.Generic;
using DG.Tweening;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using UnityEngine;

// Token: 0x020000B7 RID: 183
public class PhysicsGrenade : NetworkBehaviour
{
	// Token: 0x0600093E RID: 2366 RVA: 0x00040B81 File Offset: 0x0003ED81
	private void OnEnable()
	{
		PauseManager.OnBeforeSpawn += this.StartNewRound;
	}

	// Token: 0x0600093F RID: 2367 RVA: 0x00040B94 File Offset: 0x0003ED94
	private void OnDisable()
	{
		PauseManager.OnBeforeSpawn -= this.StartNewRound;
	}

	// Token: 0x06000940 RID: 2368 RVA: 0x00040BA8 File Offset: 0x0003EDA8
	private void StartNewRound()
	{
		if (base.IsServer)
		{
			base.Despawn(null);
		}
	}

	// Token: 0x06000941 RID: 2369 RVA: 0x00040BCC File Offset: 0x0003EDCC
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000942 RID: 2370 RVA: 0x00040BE0 File Offset: 0x0003EDE0
	private void Start()
	{
		this.isOwner = base.Owner.IsLocalClient;
	}

	// Token: 0x06000943 RID: 2371 RVA: 0x00040BF3 File Offset: 0x0003EDF3
	[ObserversRpc(RunLocally = true)]
	public void Initialize(GameObject rootObject, GameObject gun, float passedTime, float grenadeOpenSince)
	{
		this.RpcWriter___Observers_Initialize_4208556499(rootObject, gun, passedTime, grenadeOpenSince);
		this.RpcLogic___Initialize_4208556499(rootObject, gun, passedTime, grenadeOpenSince);
	}

	// Token: 0x06000944 RID: 2372 RVA: 0x00040C24 File Offset: 0x0003EE24
	private void Update()
	{
		float deltaTime = Time.deltaTime;
		float num = 0f;
		this.velocity = this.lastPosition - this.currentPosition;
		this.explosionTimer -= deltaTime + num;
		this.graph.Rotate(this.rotateAxis * this.rotateSpeed * Time.deltaTime);
		if (this.explosionTimer < 0f && this.explosionTimer > -2f && base.IsOwner && !this.exploded)
		{
			this.exploded = true;
			if (PauseManager.BetweenRounds)
			{
				return;
			}
			this.ServerHandlerExplosion(base.transform.position);
		}
		this.lastPosition = this.currentPosition;
	}

	// Token: 0x06000945 RID: 2373 RVA: 0x00040CE0 File Offset: 0x0003EEE0
	[ServerRpc(RunLocally = true)]
	private void ServerHandlerExplosion(Vector3 position)
	{
		this.RpcWriter___Server_ServerHandlerExplosion_4276783012(position);
		this.RpcLogic___ServerHandlerExplosion_4276783012(position);
	}

	// Token: 0x06000946 RID: 2374 RVA: 0x00040CF8 File Offset: 0x0003EEF8
	[ObserversRpc(RunLocally = true, ExcludeOwner = true)]
	private void HandleExplosion(Vector3 position)
	{
		this.RpcWriter___Observers_HandleExplosion_4276783012(position);
		this.RpcLogic___HandleExplosion_4276783012(position);
	}

	// Token: 0x06000947 RID: 2375 RVA: 0x00040D1C File Offset: 0x0003EF1C
	private void SendKillLog(PlayerHealth enemyHealth)
	{
		Settings.Instance.RecordAchievementKill(enemyHealth, this.weaponName, false);
		this.sendKillLog = true;
		PauseManager.Instance.WriteLog(string.Concat(new string[]
		{
			"<b><color=#",
			PauseManager.Instance.selfNameLogColor,
			">",
			enemyHealth.SyncAccessor_playerValues.SyncAccessor_playerClient.PlayerNameTag,
			"</color></b> was killed with a <b><color=white>",
			this.weaponName,
			"</color></b> by <b><color=#",
			PauseManager.Instance.enemyNameLogColor,
			">",
			ClientInstance.Instance.PlayerNameTag,
			"</color></b>"
		}));
	}

	// Token: 0x06000948 RID: 2376 RVA: 0x00040DCD File Offset: 0x0003EFCD
	private void IncreaseSuicidesAmount()
	{
		if (this.suicide)
		{
			this.suicide = false;
			Settings.Instance.IncreaseSuicidesAmount();
		}
	}

	// Token: 0x06000949 RID: 2377 RVA: 0x00040DE8 File Offset: 0x0003EFE8
	public void KillShockWave()
	{
		Settings.Instance.IncreaseKillsAmount();
		this.increaseKillAmount = true;
		this._rootObject.GetComponent<FirstPersonController>().lensDistortion.intensity.value = this._rootObject.GetComponent<FirstPersonController>().killShockWaveStrength;
		this._rootObject.GetComponent<FirstPersonController>().colorGrading.saturation.value = -100f;
	}

	// Token: 0x0600094A RID: 2378 RVA: 0x00040E50 File Offset: 0x0003F050
	private void RenderObject(Vector3 direction, float maxDistance)
	{
		GameObject gameObject = new GameObject("RaycastLine");
		LineRenderer lineRenderer = gameObject.AddComponent<LineRenderer>();
		LineFade lineFade = gameObject.AddComponent<LineFade>();
		lineFade.decreaseInSize = false;
		lineFade.decreaseInSizeSpeed = 10f;
		lineFade.color = Color.white;
		lineFade.speed = 9f;
		lineRenderer.startWidth = 0.02f;
		lineRenderer.endWidth = 0.01f;
		lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
		lineRenderer.startColor = Color.white;
		lineRenderer.endColor = Color.white;
		Vector3 position = base.transform.position;
		lineRenderer.SetPosition(0, position);
		lineRenderer.SetPosition(1, position + direction * maxDistance);
		lineRenderer.startColor = Color.white;
		lineRenderer.endColor = Color.white;
		UnityEngine.Object.Destroy(gameObject, 2.5f);
	}

	// Token: 0x0600094B RID: 2379 RVA: 0x00040F28 File Offset: 0x0003F128
	private void OnCollisionEnter(Collision col)
	{
		if (this.hits > this.maxHits)
		{
			return;
		}
		if (this.explosionTimer < 0f)
		{
			return;
		}
		this.audio.PlayOneShot(this.hitClip, 0.56f);
		this.hits++;
	}

	// Token: 0x0600094D RID: 2381 RVA: 0x00040FCC File Offset: 0x0003F1CC
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_PhysicsGrenade_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_PhysicsGrenade_Assembly-CSharp.dll = true;
		base.RegisterObserversRpc(0U, new ClientRpcDelegate(this.RpcReader___Observers_Initialize_4208556499));
		base.RegisterServerRpc(1U, new ServerRpcDelegate(this.RpcReader___Server_ServerHandlerExplosion_4276783012));
		base.RegisterObserversRpc(2U, new ClientRpcDelegate(this.RpcReader___Observers_HandleExplosion_4276783012));
	}

	// Token: 0x0600094E RID: 2382 RVA: 0x0004102F File Offset: 0x0003F22F
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_PhysicsGrenade_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_PhysicsGrenade_Assembly-CSharp.dll = true;
	}

	// Token: 0x0600094F RID: 2383 RVA: 0x00041042 File Offset: 0x0003F242
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000950 RID: 2384 RVA: 0x00041050 File Offset: 0x0003F250
	private void RpcWriter___Observers_Initialize_4208556499(GameObject rootObject, GameObject gun, float passedTime, float grenadeOpenSince)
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
		writer.WriteSingle(grenadeOpenSince, AutoPackType.Unpacked);
		base.SendObserversRpc(0U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000951 RID: 2385 RVA: 0x00041137 File Offset: 0x0003F337
	public void RpcLogic___Initialize_4208556499(GameObject rootObject, GameObject gun, float passedTime, float grenadeOpenSince)
	{
		this._rootObject = rootObject;
		this._passedTime = passedTime;
		this._gun = gun;
		this.explosionTimer = grenadeOpenSince;
		this.audio.PlayOneShot(this.swooshClip);
	}

	// Token: 0x06000952 RID: 2386 RVA: 0x00041168 File Offset: 0x0003F368
	private void RpcReader___Observers_Initialize_4208556499(PooledReader PooledReader0, Channel channel)
	{
		GameObject rootObject = PooledReader0.ReadGameObject();
		GameObject gun = PooledReader0.ReadGameObject();
		float passedTime = PooledReader0.ReadSingle(AutoPackType.Unpacked);
		float grenadeOpenSince = PooledReader0.ReadSingle(AutoPackType.Unpacked);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___Initialize_4208556499(rootObject, gun, passedTime, grenadeOpenSince);
	}

	// Token: 0x06000953 RID: 2387 RVA: 0x000411E0 File Offset: 0x0003F3E0
	private void RpcWriter___Server_ServerHandlerExplosion_4276783012(Vector3 position)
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

	// Token: 0x06000954 RID: 2388 RVA: 0x000412E1 File Offset: 0x0003F4E1
	private void RpcLogic___ServerHandlerExplosion_4276783012(Vector3 position)
	{
		this.HandleExplosion(position);
	}

	// Token: 0x06000955 RID: 2389 RVA: 0x000412EC File Offset: 0x0003F4EC
	private void RpcReader___Server_ServerHandlerExplosion_4276783012(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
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
		this.RpcLogic___ServerHandlerExplosion_4276783012(position);
	}

	// Token: 0x06000956 RID: 2390 RVA: 0x0004133C File Offset: 0x0003F53C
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

	// Token: 0x06000957 RID: 2391 RVA: 0x000413F4 File Offset: 0x0003F5F4
	private void RpcLogic___HandleExplosion_4276783012(Vector3 position)
	{
		int num = Mathf.RoundToInt(position.x / 5f) * 5;
		int num2 = Mathf.RoundToInt(position.z / 5f) * 5;
		int seed = num * 10000 + num2;
		base.transform.position = position;
		Collider[] array = new Collider[1];
		List<Collider> list = new List<Collider>();
		if (!this.fragGrenade)
		{
			array = Physics.OverlapSphere(base.transform.position, this.explosionRadius, this.bodyLayer);
		}
		else
		{
			System.Random random = new System.Random(seed);
			int num3 = 0;
			while ((float)num3 < this.numberOfRays)
			{
				double num4 = random.NextDouble() * 2.0 * 3.1415927410125732;
				double num5 = Math.Acos(2.0 * random.NextDouble() - 1.0);
				float x = (float)(Math.Sin(num5) * Math.Cos(num4));
				float y = (float)(Math.Sin(num5) * Math.Sin(num4));
				float z = (float)Math.Cos(num5);
				Vector3 normalized = new Vector3(x, y, z).normalized;
				RaycastHit raycastHit;
				if (Physics.Raycast(base.transform.position, normalized, out raycastHit, this.explosionRadius, this.bodyLayer))
				{
					list.Add(raycastHit.transform.GetComponent<Collider>());
				}
				this.RenderObject(normalized, (raycastHit.collider == null) ? this.explosionRadius : Vector3.Distance(base.transform.position, raycastHit.point));
				num3++;
			}
			array = new Collider[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				array[i] = list[i];
			}
		}
		bool flag = false;
		bool flag2 = false;
		if (array.Length != 0)
		{
			this.ph2 = new PlayerHealth[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j].transform.tag == "ShatterableGlass" && array[j].gameObject.GetComponent<ShatterableGlass>() != null)
				{
					array[j].gameObject.GetComponent<ShatterableGlass>().Shatter3D(array[j].transform.position, array[j].transform.position - base.transform.position);
				}
				if (array[j].GetComponentInParent<PlayerHealth>() != null)
				{
					this.ph2[j] = array[j].GetComponentInParent<PlayerHealth>();
					if (this.bloodSplatter && this.makeBlood && !this.stunGrenade)
					{
						UnityEngine.Object.Instantiate<GameObject>(this.bloodSplatter, array[j].transform.position, Quaternion.Euler(0f, (float)UnityEngine.Random.Range(0, 360), 0f));
						this.makeBlood = false;
					}
				}
			}
			for (int k = 0; k < this.ph2.Length; k++)
			{
				if (this.ph2[k] != null && this.isOwner && !this.ph2[k].SyncAccessor_isKilled)
				{
					if (!this.stunGrenade)
					{
						this.ph2[k].ChangeKilledState(true);
						this.ph2[k].RemoveHealth(10f);
						if (this.ph2[k].transform.gameObject == this._rootObject)
						{
							flag = true;
							this.IncreaseSuicidesAmount();
							this.ph2[k].suicide = true;
						}
						else
						{
							flag2 |= Settings.Instance.IsAchievementOpponent(this.ph2[k]);
							this.KillShockWave();
							this.SendKillLog(this.ph2[k]);
						}
						this.ph2[k].Explode(false, true, this.ph2[k].gameObject.name, this.ph2[k].transform.position - base.transform.position, this.ragdollEjectForce, base.transform.position, true);
						this.ph2[k].SetKiller(this._rootObject.transform);
					}
					if (this.stunGrenade)
					{
						this.ph2[k].TaserEnemy(this.ph2[k], this.stunTime);
					}
				}
			}
		}
		if (flag && flag2)
		{
			Settings.Instance.EarnAchievement("Cooked");
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("Player");
		for (int l = 0; l < array2.Length; l++)
		{
			float num6 = Vector3.Distance(base.transform.position, array2[l].transform.position);
			array2[l].GetComponent<PlayerHealth>().LocalScreenshake(this.duration, Mathf.Lerp(this.maxStrength, this.minStrength, Mathf.Clamp(num6 / this.maxDistance, 0f, 1f)), this.vibrato, this.randomness, this.shakeEase);
		}
		UnityEngine.Object.Destroy(base.gameObject, 3f);
		base.enabled = false;
		this.graph.gameObject.SetActive(false);
		if (!this.fragGrenade)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.explosionVfx, base.transform.position, Quaternion.identity);
			if (gameObject.transform.Find("ball") != null)
			{
				gameObject.transform.Find("ball").localScale = this.vfxScale;
			}
		}
		UnityEngine.Object.Instantiate<GameObject>(this.explosionDecal, base.transform.position, Quaternion.identity);
		this.audio.Play();
	}

	// Token: 0x06000958 RID: 2392 RVA: 0x0004199C File Offset: 0x0003FB9C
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

	// Token: 0x06000959 RID: 2393 RVA: 0x000419D7 File Offset: 0x0003FBD7
	public virtual void Awake___UserLogic()
	{
		this.audio = base.GetComponent<AudioSource>();
	}

	// Token: 0x0400079A RID: 1946
	[SerializeField]
	private string weaponName;

	// Token: 0x0400079B RID: 1947
	public bool isOwner;

	// Token: 0x0400079C RID: 1948
	private Vector3 impact = Vector3.zero;

	// Token: 0x0400079D RID: 1949
	private CharacterController character;

	// Token: 0x0400079E RID: 1950
	[SerializeField]
	private float ragdollEjectForce;

	// Token: 0x0400079F RID: 1951
	[SerializeField]
	private LayerMask playerLayer;

	// Token: 0x040007A0 RID: 1952
	[SerializeField]
	private LayerMask bodyLayer;

	// Token: 0x040007A1 RID: 1953
	[SerializeField]
	private GameObject hitVfx;

	// Token: 0x040007A2 RID: 1954
	[SerializeField]
	private GameObject explosionVfx;

	// Token: 0x040007A3 RID: 1955
	[SerializeField]
	private AudioClip hitClip;

	// Token: 0x040007A4 RID: 1956
	[SerializeField]
	private AudioClip explosionClip;

	// Token: 0x040007A5 RID: 1957
	[SerializeField]
	private AudioClip swooshClip;

	// Token: 0x040007A6 RID: 1958
	[SerializeField]
	private float rotateSpeed;

	// Token: 0x040007A7 RID: 1959
	[SerializeField]
	private Vector3 rotateAxis;

	// Token: 0x040007A8 RID: 1960
	[SerializeField]
	private Vector3 vfxScale = Vector3.one;

	// Token: 0x040007A9 RID: 1961
	[SerializeField]
	private Transform graph;

	// Token: 0x040007AA RID: 1962
	[SerializeField]
	private GameObject explosionDecal;

	// Token: 0x040007AB RID: 1963
	[SerializeField]
	private GameObject bloodSplatter;

	// Token: 0x040007AC RID: 1964
	[SerializeField]
	private float timeBeforeExplosion = 2f;

	// Token: 0x040007AD RID: 1965
	[SerializeField]
	private float explosionRadius = 3f;

	// Token: 0x040007AE RID: 1966
	private float explosionTimer;

	// Token: 0x040007AF RID: 1967
	[SerializeField]
	private float rebondForce;

	// Token: 0x040007B0 RID: 1968
	private bool isGrounded;

	// Token: 0x040007B1 RID: 1969
	[Header("Screenshake values")]
	[SerializeField]
	private float duration;

	// Token: 0x040007B2 RID: 1970
	[SerializeField]
	private float minStrength;

	// Token: 0x040007B3 RID: 1971
	[SerializeField]
	private float maxStrength;

	// Token: 0x040007B4 RID: 1972
	[SerializeField]
	private int vibrato;

	// Token: 0x040007B5 RID: 1973
	[SerializeField]
	private float randomness;

	// Token: 0x040007B6 RID: 1974
	[SerializeField]
	private Ease shakeEase;

	// Token: 0x040007B7 RID: 1975
	[SerializeField]
	private float maxDistance;

	// Token: 0x040007B8 RID: 1976
	private bool touched;

	// Token: 0x040007B9 RID: 1977
	private bool touched2;

	// Token: 0x040007BA RID: 1978
	private GameObject _gun;

	// Token: 0x040007BB RID: 1979
	private PlayerHealth[] ph2;

	// Token: 0x040007BC RID: 1980
	private float _passedTime;

	// Token: 0x040007BD RID: 1981
	private GameObject _rootObject;

	// Token: 0x040007BE RID: 1982
	private AudioSource audio;

	// Token: 0x040007BF RID: 1983
	private Vector3 currentPosition;

	// Token: 0x040007C0 RID: 1984
	private Vector3 lastPosition;

	// Token: 0x040007C1 RID: 1985
	private Vector3 velocity;

	// Token: 0x040007C2 RID: 1986
	[SerializeField]
	private bool fragGrenade;

	// Token: 0x040007C3 RID: 1987
	[SerializeField]
	private float numberOfRays;

	// Token: 0x040007C4 RID: 1988
	[SerializeField]
	private bool stunGrenade;

	// Token: 0x040007C5 RID: 1989
	[SerializeField]
	private float stunTime;

	// Token: 0x040007C6 RID: 1990
	private float safeTimer;

	// Token: 0x040007C7 RID: 1991
	private bool exploded;

	// Token: 0x040007C8 RID: 1992
	private bool makeBlood = true;

	// Token: 0x040007C9 RID: 1993
	private bool sendKillLog;

	// Token: 0x040007CA RID: 1994
	private bool suicide = true;

	// Token: 0x040007CB RID: 1995
	private bool increaseKillAmount;

	// Token: 0x040007CC RID: 1996
	private int maxHits = 5;

	// Token: 0x040007CD RID: 1997
	private int hits;

	// Token: 0x040007CE RID: 1998
	private bool dll;

	// Token: 0x040007CF RID: 1999
	private bool dll;
}
