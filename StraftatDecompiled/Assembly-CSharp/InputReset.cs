using System;
using UnityEngine;

// Token: 0x02000036 RID: 54
[DefaultExecutionOrder(-1000)]
public class InputReset : MonoBehaviour
{
	// Token: 0x06000224 RID: 548 RVA: 0x000122A2 File Offset: 0x000104A2
	public void Awake()
	{
		InputManager.RestartEngine();
	}
}
