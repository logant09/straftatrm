using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

// Token: 0x02000122 RID: 290
public class SaveableEntity : MonoBehaviour
{
	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x0005D670 File Offset: 0x0005B870
	public string Id
	{
		get
		{
			return this.id;
		}
	}

	// Token: 0x06000DD5 RID: 3541 RVA: 0x0005D678 File Offset: 0x0005B878
	[ContextMenu("Generate Id")]
	private void GenerateId()
	{
		this.id = Guid.NewGuid().ToString();
	}

	// Token: 0x06000DD6 RID: 3542 RVA: 0x0005D6A0 File Offset: 0x0005B8A0
	public object SaveState()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (ISaveable saveable in base.GetComponents<ISaveable>())
		{
			dictionary[saveable.GetType().ToString()] = saveable.SaveState();
		}
		return dictionary;
	}

	// Token: 0x06000DD7 RID: 3543 RVA: 0x0005D6E4 File Offset: 0x0005B8E4
	public void LoadState(JContainer state)
	{
		Dictionary<string, JContainer> dictionary = state.ToObject<Dictionary<string, JContainer>>();
		foreach (ISaveable saveable in base.GetComponents<ISaveable>())
		{
			string key = saveable.GetType().ToString();
			JContainer state2;
			if (dictionary.TryGetValue(key, out state2))
			{
				saveable.LoadState(state2);
			}
		}
	}

	// Token: 0x04000BE4 RID: 3044
	[SerializeField]
	private string id;
}
