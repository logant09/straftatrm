using System;
using Newtonsoft.Json.Linq;

// Token: 0x02000120 RID: 288
public interface ISaveable
{
	// Token: 0x06000DC6 RID: 3526
	object SaveState();

	// Token: 0x06000DC7 RID: 3527
	void LoadState(JContainer state);
}
