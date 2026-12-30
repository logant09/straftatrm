using System;
using UnityEngine;

// Token: 0x02000053 RID: 83
public class ClientPersist : MonoBehaviour
{
	// Token: 0x060003C6 RID: 966 RVA: 0x0001C34A File Offset: 0x0001A54A
	private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x060003C7 RID: 967 RVA: 0x000023BA File Offset: 0x000005BA
	private void Update()
	{
	}
}
