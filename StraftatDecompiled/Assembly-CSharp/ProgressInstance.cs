using System;
using UnityEngine;

// Token: 0x02000110 RID: 272
[Serializable]
public class ProgressInstance
{
	// Token: 0x04000B63 RID: 2915
	public int xpToUnlock;

	// Token: 0x04000B64 RID: 2916
	public CosmeticInstance cosmetic;

	// Token: 0x04000B65 RID: 2917
	public string[] maps;

	// Token: 0x04000B66 RID: 2918
	public bool unlocked;

	// Token: 0x04000B67 RID: 2919
	public bool dlcExlusive;

	// Token: 0x04000B68 RID: 2920
	[HideInInspector]
	public int index;
}
