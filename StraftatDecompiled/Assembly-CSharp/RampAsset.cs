using System;
using UnityEngine;

// Token: 0x02000187 RID: 391
[CreateAssetMenu]
public class RampAsset : ScriptableObject
{
	// Token: 0x04000EC7 RID: 3783
	public Gradient gradient = new Gradient();

	// Token: 0x04000EC8 RID: 3784
	public int size = 16;

	// Token: 0x04000EC9 RID: 3785
	public bool up;

	// Token: 0x04000ECA RID: 3786
	public bool overwriteExisting = true;
}
