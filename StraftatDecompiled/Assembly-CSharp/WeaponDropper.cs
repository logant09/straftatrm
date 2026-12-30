using System;
using UnityEngine;

// Token: 0x0200008D RID: 141
public class WeaponDropper : Spawner
{
	// Token: 0x060005CE RID: 1486 RVA: 0x000250E0 File Offset: 0x000232E0
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060005CF RID: 1487 RVA: 0x000250F4 File Offset: 0x000232F4
	private void OnEnable()
	{
		PauseManager.OnRoundStarted += this.StartNewRound;
	}

	// Token: 0x060005D0 RID: 1488 RVA: 0x00025107 File Offset: 0x00023307
	private void OnDisable()
	{
		PauseManager.OnRoundStarted -= this.StartNewRound;
	}

	// Token: 0x060005D1 RID: 1489 RVA: 0x0002511A File Offset: 0x0002331A
	private void StartNewRound()
	{
		this.ReadyToSpawn = true;
	}

	// Token: 0x060005D2 RID: 1490 RVA: 0x00025123 File Offset: 0x00023323
	protected override void Update()
	{
		if (!this.ReadyToSpawn)
		{
			return;
		}
		base.Update();
	}

	// Token: 0x060005D3 RID: 1491 RVA: 0x00025134 File Offset: 0x00023334
	public override void Spawn()
	{
		GameObject gameObject;
		if (SpawnerManager.Instance.SyncAccessor_randomiseWeapons)
		{
			gameObject = SpawnerManager.Instance.GetRandomSpawnableWeapon();
		}
		else
		{
			gameObject = this.itemsToSpawn[UnityEngine.Random.Range(0, this.itemsToSpawn.Length)];
			string text;
			if (SpawnerManager.Instance.SyncAccessor_swapGuns && SpawnerManager.Instance.Swaps.TryGetValue(gameObject.name, out text))
			{
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				GameObject gameObject2;
				if (SpawnerManager.NameToWeaponDict.TryGetValue(text, out gameObject2))
				{
					gameObject = gameObject2;
				}
			}
		}
		if (gameObject == null)
		{
			return;
		}
		Vector3 position = base.transform.position + Vector3.up / 2f;
		GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(gameObject, position, Quaternion.identity);
		base.ServerManager.Spawn(gameObject3, null);
		gameObject3.GetComponent<ItemBehaviour>().DispenserDrop(this.ejectDirection);
	}

	// Token: 0x060005D5 RID: 1493 RVA: 0x00025218 File Offset: 0x00023418
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_WeaponDropper_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_WeaponDropper_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
	}

	// Token: 0x060005D6 RID: 1494 RVA: 0x00025231 File Offset: 0x00023431
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_WeaponDropper_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_WeaponDropper_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
	}

	// Token: 0x060005D7 RID: 1495 RVA: 0x0002524A File Offset: 0x0002344A
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060005D8 RID: 1496 RVA: 0x00025258 File Offset: 0x00023458
	public override void Awake___UserLogic()
	{
		this.WaitTillTaken = false;
	}

	// Token: 0x04000582 RID: 1410
	public GameObject[] itemsToSpawn;

	// Token: 0x04000583 RID: 1411
	private bool ReadyToSpawn;

	// Token: 0x04000584 RID: 1412
	[SerializeField]
	private Vector3 ejectDirection = Vector3.zero;

	// Token: 0x04000585 RID: 1413
	private bool dll;

	// Token: 0x04000586 RID: 1414
	private bool dll;
}
