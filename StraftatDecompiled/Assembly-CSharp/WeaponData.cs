using System;

// Token: 0x0200016A RID: 362
[Serializable]
public struct WeaponData
{
	// Token: 0x06000FE8 RID: 4072 RVA: 0x000677AD File Offset: 0x000659AD
	public WeaponData(string weaponName, uint spawnChance, bool isSpawnable)
	{
		this.WeaponName = weaponName;
		this.SpawnChance = spawnChance;
		this.IsSpawnable = isSpawnable;
	}

	// Token: 0x04000E44 RID: 3652
	public string WeaponName;

	// Token: 0x04000E45 RID: 3653
	public uint SpawnChance;

	// Token: 0x04000E46 RID: 3654
	public bool IsSpawnable;
}
