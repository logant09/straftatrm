using System;
using UnityEngine;

// Token: 0x020000EA RID: 234
public class EventSystemObject : MonoBehaviour
{
	// Token: 0x06000BFB RID: 3067 RVA: 0x00053ACA File Offset: 0x00051CCA
	private void Awake()
	{
		if (EventSystemObject.Instance == null)
		{
			EventSystemObject.Instance = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			return;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x04000A0F RID: 2575
	public static EventSystemObject Instance;
}
