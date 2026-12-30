using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000F1 RID: 241
public class LoadListInstance : MonoBehaviour
{
	// Token: 0x06000C60 RID: 3168 RVA: 0x00055D04 File Offset: 0x00053F04
	private void Start()
	{
		this.text.text = this.name;
		for (int i = this.maps.Count - 1; i >= 0; i--)
		{
			string key = this.maps[i];
			Map map;
			if (!MapsManager.Instance.allMapsDict.TryGetValue(key, out map) || (!SteamLobby.ownDlc0 && map.isDlcExclusive))
			{
				this.maps.RemoveAt(i);
			}
		}
		this.maps.Sort();
	}

	// Token: 0x06000C61 RID: 3169 RVA: 0x00055D81 File Offset: 0x00053F81
	public void LoadPlaylist()
	{
		MapSelection.Instance.LoadScenes(this.maps.ToArray());
		PauseManager.Instance.WriteOfflineLog("You loaded " + this.name);
	}

	// Token: 0x04000A41 RID: 2625
	public List<string> maps = new List<string>();

	// Token: 0x04000A42 RID: 2626
	public new string name;

	// Token: 0x04000A43 RID: 2627
	public int index;

	// Token: 0x04000A44 RID: 2628
	[SerializeField]
	private TextMeshProUGUI text;

	// Token: 0x04000A45 RID: 2629
	[SerializeField]
	private Color selectedColor;

	// Token: 0x04000A46 RID: 2630
	[SerializeField]
	private Color deselectedColor;

	// Token: 0x04000A47 RID: 2631
	[SerializeField]
	private Button button;
}
