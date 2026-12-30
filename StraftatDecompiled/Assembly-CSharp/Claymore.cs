using System;
using System.Collections;
using DG.Tweening;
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

// Token: 0x0200009F RID: 159
public class Claymore : NetworkBehaviour
{
	// Token: 0x06000734 RID: 1844 RVA: 0x0002F40B File Offset: 0x0002D60B
	private void OnEnable()
	{
		PauseManager.OnBeforeSpawn += this.StartNewRound;
	}

	// Token: 0x06000735 RID: 1845 RVA: 0x0002F41E File Offset: 0x0002D61E
	private void OnDisable()
	{
		PauseManager.OnBeforeSpawn -= this.StartNewRound;
		if (this.lineObject != null)
		{
			UnityEngine.Object.Destroy(this.lineObject);
		}
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x0002F44C File Offset: 0x0002D64C
	private void StartNewRound()
	{
		if (base.IsServer)
		{
			base.Despawn(null);
		}
	}

	// Token: 0x06000737 RID: 1847 RVA: 0x0002F470 File Offset: 0x0002D670
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000738 RID: 1848 RVA: 0x0002F484 File Offset: 0x0002D684
	private void Start()
	{
		base.StartCoroutine(this.ActivateTrap());
	}

	// Token: 0x06000739 RID: 1849 RVA: 0x0002F493 File Offset: 0x0002D693
	private IEnumerator ActivateTrap()
	{
		yield return new WaitForSeconds(1f);
		this.canExplode = true;
		this.audio.PlayOneShot(this.activationSound);
		RaycastHit raycastHit;
		if (Physics.Raycast(base.transform.position + base.transform.forward * 0.2f, base.transform.forward, out raycastHit, this.boxdimensions.z, this.playerLayer))
		{
			this.RenderObject(base.transform.forward, Vector3.Distance(raycastHit.point, base.transform.position));
			this.rayLength = Vector3.Distance(raycastHit.point, base.transform.position);
		}
		else
		{
			this.RenderObject(base.transform.forward, this.boxdimensions.z);
			this.rayLength = this.boxdimensions.z;
		}
		yield break;
	}

	// Token: 0x0600073A RID: 1850 RVA: 0x0002F4A4 File Offset: 0x0002D6A4
	private void Update()
	{
		RaycastHit raycastHit;
		if (this.canExplode && Physics.Raycast(base.transform.position, base.transform.forward, out raycastHit, this.rayLength, this.bodyLayer))
		{
			this.sync___set_value_detonated(true, true);
			this.canExplode = false;
		}
		if (this.SyncAccessor_detonated && this.activated)
		{
			this.HandleExplosion();
			this.sync___set_value_detonated(false, true);
			this.activated = false;
		}
	}

	// Token: 0x0600073B RID: 1851 RVA: 0x0002F520 File Offset: 0x0002D720
	public void HandleExplosion()
	{
		if (!base.IsOwner)
		{
			return;
		}
		this.explosionColliders = Physics.OverlapBox(base.transform.position + base.transform.forward * (this.rayLength / 2f), new Vector3(this.boxdimensions.x / 2f, this.boxdimensions.y / 2f, this.rayLength / 2f), Quaternion.LookRotation(base.transform.forward), this.bodyLayer);
		if (this.explosionColliders.Length != 0)
		{
			this.ph2 = new PlayerHealth[this.explosionColliders.Length];
			for (int i = 0; i < this.explosionColliders.Length; i++)
			{
				if (this.explosionColliders[i].GetComponentInParent<PlayerHealth>() != null)
				{
					this.ph2[i] = this.explosionColliders[i].GetComponentInParent<PlayerHealth>();
				}
			}
			for (int j = 0; j < this.ph2.Length; j++)
			{
				if (this.ph2[j] != null && base.IsOwner)
				{
					if (this.ph2[j].transform.gameObject == this.SyncAccessor__rootObject && !this.touched)
					{
						this.ph2[j].ChangeKilledState(true);
						this.ph2[j].RemoveHealth(10f);
						this.ph2[j].suicide = true;
						this.IncreaseSuicidesAmount();
						this.ph2[j].Explode(false, true, this.ph2[j].gameObject.name, this.ph2[j].transform.position - base.transform.position, this.ragdollEjectForce, base.transform.position, true);
						this.ph2[j].SetKiller(this.SyncAccessor__rootObject.transform);
						this.touched = true;
					}
					else if (this.ph2[j].transform.gameObject != this.SyncAccessor__rootObject && !this.touched2)
					{
						this.ph2[j].ChangeKilledState(true);
						this.ph2[j].RemoveHealth(10f);
						this.KillShockWave();
						this.SendKillLog(this.ph2[j]);
						this.ph2[j].Explode(false, true, this.ph2[j].gameObject.name, this.ph2[j].transform.position - base.transform.position, this.ragdollEjectForce, base.transform.position, true);
						this.ph2[j].SetKiller(this.SyncAccessor__rootObject.transform);
						this.touched2 = true;
					}
				}
			}
		}
		this.ExplodeServer();
	}

	// Token: 0x0600073C RID: 1852 RVA: 0x0002F803 File Offset: 0x0002DA03
	[ServerRpc(RunLocally = true)]
	private void ExplodeServer()
	{
		this.RpcWriter___Server_ExplodeServer_2166136261();
		this.RpcLogic___ExplodeServer_2166136261();
	}

	// Token: 0x0600073D RID: 1853 RVA: 0x0002F814 File Offset: 0x0002DA14
	[ObserversRpc]
	private void ExplodeObservers()
	{
		this.RpcWriter___Observers_ExplodeObservers_2166136261();
	}

	// Token: 0x0600073E RID: 1854 RVA: 0x0002F828 File Offset: 0x0002DA28
	private void SendKillLog(PlayerHealth enemyHealth)
	{
		Settings.Instance.RecordAchievementKill(enemyHealth, this.weaponName, false);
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
			this.weaponName,
			"</color></b> by <b><color=#",
			PauseManager.Instance.enemyNameLogColor,
			">",
			ClientInstance.Instance.PlayerNameTag,
			"</color></b>"
		}));
	}

	// Token: 0x0600073F RID: 1855 RVA: 0x0002F8E2 File Offset: 0x0002DAE2
	private void IncreaseSuicidesAmount()
	{
		if (this.suicide)
		{
			this.suicide = false;
			Settings.Instance.IncreaseSuicidesAmount();
		}
	}

	// Token: 0x06000740 RID: 1856 RVA: 0x0002F900 File Offset: 0x0002DB00
	public void KillShockWave()
	{
		if (!this.increaseKillAmount)
		{
			Settings.Instance.IncreaseKillsAmount();
			this.increaseKillAmount = true;
		}
		this.SyncAccessor__rootObject.GetComponent<FirstPersonController>().lensDistortion.intensity.value = this.SyncAccessor__rootObject.GetComponent<FirstPersonController>().killShockWaveStrength;
		this.SyncAccessor__rootObject.GetComponent<FirstPersonController>().colorGrading.saturation.value = -100f;
	}

	// Token: 0x06000741 RID: 1857 RVA: 0x0002F970 File Offset: 0x0002DB70
	private void RenderObject(Vector3 direction, float maxDistance)
	{
		this.lineObject = new GameObject("RaycastLine");
		LineRenderer lineRenderer = this.lineObject.AddComponent<LineRenderer>();
		lineRenderer.startWidth = 0.02f;
		lineRenderer.endWidth = 0.02f;
		lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
		lineRenderer.startColor = new Color(Color.red.r, Color.red.g, Color.red.b, 0.025f);
		lineRenderer.endColor = new Color(Color.red.r, Color.red.g, Color.red.b, 0.025f);
		Vector3 position = base.transform.position;
		lineRenderer.SetPosition(0, position);
		lineRenderer.SetPosition(1, position + direction * maxDistance);
	}

	// Token: 0x06000742 RID: 1858 RVA: 0x0002FA48 File Offset: 0x0002DC48
	[ServerRpc(RequireOwnership = false)]
	public void ChangeState()
	{
		this.RpcWriter___Server_ChangeState_2166136261();
	}

	// Token: 0x06000744 RID: 1860 RVA: 0x0002FA78 File Offset: 0x0002DC78
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_Claymore_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_Claymore_Assembly-CSharp.dll = true;
		this.syncVar___weapon = new SyncVar<Weapon>(this, 2U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.weapon);
		this.syncVar____rootObject = new SyncVar<GameObject>(this, 1U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this._rootObject);
		this.syncVar___detonated = new SyncVar<bool>(this, 0U, WritePermission.ServerOnly, ReadPermission.Observers, -1f, Channel.Reliable, this.detonated);
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_ExplodeServer_2166136261));
		base.RegisterObserversRpc(1U, new ClientRpcDelegate(this.RpcReader___Observers_ExplodeObservers_2166136261));
		base.RegisterServerRpc(2U, new ServerRpcDelegate(this.RpcReader___Server_ChangeState_2166136261));
		base.RegisterSyncVarRead(new SyncVarReadDelegate(this.ReadSyncVar___Claymore));
	}

	// Token: 0x06000745 RID: 1861 RVA: 0x0002FB6E File Offset: 0x0002DD6E
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_Claymore_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_Claymore_Assembly-CSharp.dll = true;
		this.syncVar___weapon.SetRegistered();
		this.syncVar____rootObject.SetRegistered();
		this.syncVar___detonated.SetRegistered();
	}

	// Token: 0x06000746 RID: 1862 RVA: 0x0002FBA2 File Offset: 0x0002DDA2
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000747 RID: 1863 RVA: 0x0002FBB0 File Offset: 0x0002DDB0
	private void RpcWriter___Server_ExplodeServer_2166136261()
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

	// Token: 0x06000748 RID: 1864 RVA: 0x0002FCA4 File Offset: 0x0002DEA4
	private void RpcLogic___ExplodeServer_2166136261()
	{
		this.ExplodeObservers();
	}

	// Token: 0x06000749 RID: 1865 RVA: 0x0002FCAC File Offset: 0x0002DEAC
	private void RpcReader___Server_ExplodeServer_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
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
		this.RpcLogic___ExplodeServer_2166136261();
	}

	// Token: 0x0600074A RID: 1866 RVA: 0x0002FCEC File Offset: 0x0002DEEC
	private void RpcWriter___Observers_ExplodeObservers_2166136261()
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

	// Token: 0x0600074B RID: 1867 RVA: 0x0002FD98 File Offset: 0x0002DF98
	private void RpcLogic___ExplodeObservers_2166136261()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Player");
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				float num = Vector3.Distance(base.transform.position, array[i].transform.position);
				array[i].GetComponent<PlayerHealth>().LocalScreenshake(this.duration, Mathf.Lerp(this.maxStrength, this.minStrength, Mathf.Clamp(num / this.maxDistance, 0f, 1f)), this.vibrato, this.randomness, this.shakeEase);
			}
		}
		UnityEngine.Object.Destroy(base.gameObject);
		UnityEngine.Object.Instantiate<GameObject>(this.explosionVfx, base.transform.position, Quaternion.identity);
		SoundManager.Instance.PlaySound(this.explosionClip);
	}

	// Token: 0x0600074C RID: 1868 RVA: 0x0002FE6C File Offset: 0x0002E06C
	private void RpcReader___Observers_ExplodeObservers_2166136261(PooledReader PooledReader0, Channel channel)
	{
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___ExplodeObservers_2166136261();
	}

	// Token: 0x0600074D RID: 1869 RVA: 0x0002FE8C File Offset: 0x0002E08C
	private void RpcWriter___Server_ChangeState_2166136261()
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
		base.SendServerRpc(2U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x0600074E RID: 1870 RVA: 0x0002FF26 File Offset: 0x0002E126
	public void RpcLogic___ChangeState_2166136261()
	{
		this.sync___set_value_detonated(true, true);
	}

	// Token: 0x0600074F RID: 1871 RVA: 0x0002FF30 File Offset: 0x0002E130
	private void RpcReader___Server_ChangeState_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___ChangeState_2166136261();
	}

	// Token: 0x17000078 RID: 120
	// (get) Token: 0x06000750 RID: 1872 RVA: 0x0002FF50 File Offset: 0x0002E150
	// (set) Token: 0x06000751 RID: 1873 RVA: 0x0002FF58 File Offset: 0x0002E158
	public bool SyncAccessor_detonated
	{
		get
		{
			return this.detonated;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.detonated = value;
			}
			this.syncVar___detonated.SetValue(value, value);
		}
	}

	// Token: 0x06000752 RID: 1874 RVA: 0x0002FF90 File Offset: 0x0002E190
	public virtual bool ReadSyncVar___Claymore(PooledReader PooledReader0, uint UInt321, bool Boolean2)
	{
		if (UInt321 == 2U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value_weapon(this.syncVar___weapon.GetValue(true), true);
				return true;
			}
			Weapon value = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___WeaponFishNet.Serializing.Generateds(PooledReader0);
			this.sync___set_value_weapon(value, Boolean2);
			return true;
		}
		else if (UInt321 == 1U)
		{
			if (PooledReader0 == null)
			{
				this.sync___set_value__rootObject(this.syncVar____rootObject.GetValue(true), true);
				return true;
			}
			GameObject value2 = PooledReader0.ReadGameObject();
			this.sync___set_value__rootObject(value2, Boolean2);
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
				this.sync___set_value_detonated(this.syncVar___detonated.GetValue(true), true);
				return true;
			}
			bool value3 = PooledReader0.ReadBoolean();
			this.sync___set_value_detonated(value3, Boolean2);
			return true;
		}
	}

	// Token: 0x17000079 RID: 121
	// (get) Token: 0x06000753 RID: 1875 RVA: 0x0003006A File Offset: 0x0002E26A
	// (set) Token: 0x06000754 RID: 1876 RVA: 0x00030072 File Offset: 0x0002E272
	public GameObject SyncAccessor__rootObject
	{
		get
		{
			return this._rootObject;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this._rootObject = value;
			}
			this.syncVar____rootObject.SetValue(value, value);
		}
	}

	// Token: 0x1700007A RID: 122
	// (get) Token: 0x06000755 RID: 1877 RVA: 0x000300A7 File Offset: 0x0002E2A7
	// (set) Token: 0x06000756 RID: 1878 RVA: 0x000300AF File Offset: 0x0002E2AF
	public Weapon SyncAccessor_weapon
	{
		get
		{
			return this.weapon;
		}
		set
		{
			if (value || !base.IsServer)
			{
				this.weapon = value;
			}
			this.syncVar___weapon.SetValue(value, value);
		}
	}

	// Token: 0x06000757 RID: 1879 RVA: 0x000300E4 File Offset: 0x0002E2E4
	public virtual void Awake___UserLogic()
	{
		this.audio = base.GetComponent<AudioSource>();
	}

	// Token: 0x0400064F RID: 1615
	[SerializeField]
	private Vector3 boxdimensions;

	// Token: 0x04000650 RID: 1616
	[SerializeField]
	private string weaponName;

	// Token: 0x04000651 RID: 1617
	private float rayLength;

	// Token: 0x04000652 RID: 1618
	[SerializeField]
	private LayerMask playerLayer;

	// Token: 0x04000653 RID: 1619
	[SerializeField]
	private LayerMask bodyLayer;

	// Token: 0x04000654 RID: 1620
	[SyncVar]
	public bool detonated;

	// Token: 0x04000655 RID: 1621
	[SerializeField]
	private float ragdollEjectForce = 3f;

	// Token: 0x04000656 RID: 1622
	[SerializeField]
	private GameObject explosionVfx;

	// Token: 0x04000657 RID: 1623
	[SerializeField]
	private AudioClip explosionClip;

	// Token: 0x04000658 RID: 1624
	[SerializeField]
	private AudioClip bipClip;

	// Token: 0x04000659 RID: 1625
	[SyncVar]
	public GameObject _rootObject;

	// Token: 0x0400065A RID: 1626
	[SerializeField]
	private GameObject graph;

	// Token: 0x0400065B RID: 1627
	[SerializeField]
	private AudioClip activationSound;

	// Token: 0x0400065C RID: 1628
	public bool canExplode;

	// Token: 0x0400065D RID: 1629
	private AudioSource audio;

	// Token: 0x0400065E RID: 1630
	private float bipTimer;

	// Token: 0x0400065F RID: 1631
	private PlayerHealth[] ph2;

	// Token: 0x04000660 RID: 1632
	[Header("Screenshake values")]
	[SerializeField]
	private float duration;

	// Token: 0x04000661 RID: 1633
	[SerializeField]
	private float minStrength;

	// Token: 0x04000662 RID: 1634
	[SerializeField]
	private float maxStrength;

	// Token: 0x04000663 RID: 1635
	[SerializeField]
	private int vibrato;

	// Token: 0x04000664 RID: 1636
	[SerializeField]
	private float randomness;

	// Token: 0x04000665 RID: 1637
	[SerializeField]
	private Ease shakeEase;

	// Token: 0x04000666 RID: 1638
	[SerializeField]
	private float maxDistance;

	// Token: 0x04000667 RID: 1639
	[SyncVar]
	public Weapon weapon;

	// Token: 0x04000668 RID: 1640
	public bool isOwner;

	// Token: 0x04000669 RID: 1641
	private bool touched;

	// Token: 0x0400066A RID: 1642
	private bool touched2;

	// Token: 0x0400066B RID: 1643
	private bool activated = true;

	// Token: 0x0400066C RID: 1644
	private Collider[] explosionColliders;

	// Token: 0x0400066D RID: 1645
	private bool sendKillLog;

	// Token: 0x0400066E RID: 1646
	private bool suicide = true;

	// Token: 0x0400066F RID: 1647
	private bool increaseKillAmount;

	// Token: 0x04000670 RID: 1648
	private GameObject lineObject;

	// Token: 0x04000671 RID: 1649
	private bool canActivate = true;

	// Token: 0x04000672 RID: 1650
	public SyncVar<bool> syncVar___detonated;

	// Token: 0x04000673 RID: 1651
	public SyncVar<GameObject> syncVar____rootObject;

	// Token: 0x04000674 RID: 1652
	public SyncVar<Weapon> syncVar___weapon;

	// Token: 0x04000675 RID: 1653
	private bool dll;

	// Token: 0x04000676 RID: 1654
	private bool dll;
}
