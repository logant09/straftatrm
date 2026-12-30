using System;
using UnityEngine;

// Token: 0x0200006B RID: 107
public class ItemSpawner : Spawner
{
	// Token: 0x06000482 RID: 1154 RVA: 0x0001EC4B File Offset: 0x0001CE4B
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000483 RID: 1155 RVA: 0x0001EC5F File Offset: 0x0001CE5F
	private void OnEnable()
	{
		PauseManager.OnBeforeSpawn += this.StartNewRound;
	}

	// Token: 0x06000484 RID: 1156 RVA: 0x0001EC72 File Offset: 0x0001CE72
	private new void Start()
	{
		this.StartNewRound();
	}

	// Token: 0x06000485 RID: 1157 RVA: 0x0001EC7A File Offset: 0x0001CE7A
	private void OnDisable()
	{
		PauseManager.OnBeforeSpawn -= this.StartNewRound;
	}

	// Token: 0x06000486 RID: 1158 RVA: 0x0001EC8D File Offset: 0x0001CE8D
	public void StartNewRound()
	{
		this.CountdownTimer = 0f;
	}

	// Token: 0x06000487 RID: 1159 RVA: 0x0001EC9C File Offset: 0x0001CE9C
	public override void Spawn()
	{
		GameObject gameObject = this.itemToSpawn;
		if (SpawnerManager.Instance)
		{
			string text;
			if (SpawnerManager.Instance.SyncAccessor_randomiseWeapons)
			{
				gameObject = SpawnerManager.Instance.GetRandomSpawnableWeapon();
			}
			else if (SpawnerManager.Instance.SyncAccessor_swapGuns && SpawnerManager.Instance.Swaps.TryGetValue(gameObject.name, out text))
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
		Vector3 position = base.transform.position + Vector3.up * 0.5f;
		Quaternion rotation = Quaternion.LookRotation(base.transform.right);
		GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(gameObject, position, rotation, base.transform);
		base.ServerManager.Spawn(gameObject3, null);
		this.ItemBehaviour = gameObject3.GetComponent<ItemBehaviour>();
	}

	// Token: 0x06000489 RID: 1161 RVA: 0x0001ED82 File Offset: 0x0001CF82
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_ItemSpawner_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_ItemSpawner_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
	}

	// Token: 0x0600048A RID: 1162 RVA: 0x0001ED9B File Offset: 0x0001CF9B
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_ItemSpawner_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_ItemSpawner_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
	}

	// Token: 0x0600048B RID: 1163 RVA: 0x0001EDB4 File Offset: 0x0001CFB4
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600048C RID: 1164 RVA: 0x0001EDC2 File Offset: 0x0001CFC2
	public override void Awake___UserLogic()
	{
		this.WaitTillTaken = true;
	}

	// Token: 0x040004A0 RID: 1184
	public GameObject itemToSpawn;

	// Token: 0x040004A1 RID: 1185
	private bool dll;

	// Token: 0x040004A2 RID: 1186
	private bool dll;
}
