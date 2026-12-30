using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200001B RID: 27
public class RNGWeaponButton : MonoBehaviour
{
	// Token: 0x060000B2 RID: 178 RVA: 0x000056BF File Offset: 0x000038BF
	private void Awake()
	{
		RNGWeaponButton.toggle = base.GetComponent<Toggle>();
		RNGWeaponButton.buttonSizeTween = base.GetComponent<ButtonSizeTween>();
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x000056D8 File Offset: 0x000038D8
	public void Update()
	{
		bool flag = SteamLobby.ownDlc0 && Settings.Instance.gamesPlayed >= 10f;
		if (RNGWeaponButton.toggle.interactable != flag)
		{
			RNGWeaponButton.toggle.interactable = flag;
		}
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x0000571C File Offset: 0x0000391C
	public void Toggle(bool state)
	{
		if (SpawnerManager.Instance && SpawnerManager.Instance.IsServer)
		{
			SpawnerManager.Instance.sync___set_value_randomiseWeapons(state, true);
		}
	}

	// Token: 0x040000A8 RID: 168
	public static Toggle toggle;

	// Token: 0x040000A9 RID: 169
	public static ButtonSizeTween buttonSizeTween;
}
