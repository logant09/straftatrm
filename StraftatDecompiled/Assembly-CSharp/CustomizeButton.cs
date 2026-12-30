using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200000E RID: 14
public class CustomizeButton : MonoBehaviour
{
	// Token: 0x0600005C RID: 92 RVA: 0x00003CA8 File Offset: 0x00001EA8
	public void Update()
	{
		if (!SpawnerManager.Instance)
		{
			return;
		}
		if (!SteamLobby.ownDlc0)
		{
			this.text.text = "DLC Exclusive";
			this._buttonSizeTween.customText = "DLC Exclusive";
			this.button.interactable = false;
			return;
		}
		this.text.text = (SpawnerManager.Instance.SyncAccessor_randomiseWeapons ? "Randomizer Settings" : "Swapper Settings");
		this._buttonSizeTween.customText = (SpawnerManager.Instance.SyncAccessor_randomiseWeapons ? "Randomizer" : "Swapper");
		this.button.interactable = true;
	}

	// Token: 0x0600005D RID: 93 RVA: 0x00003D48 File Offset: 0x00001F48
	public void PressedButton()
	{
		if (!SpawnerManager.Instance)
		{
			return;
		}
		if (SpawnerManager.Instance.SyncAccessor_randomiseWeapons)
		{
			this.weaponRandomizationMenu.ToggleMenu();
			return;
		}
		this.weaponRemapper.gameObject.SetActive(true);
	}

	// Token: 0x04000062 RID: 98
	[SerializeField]
	private TMP_Text text;

	// Token: 0x04000063 RID: 99
	[SerializeField]
	private WeaponRandomizationMenu weaponRandomizationMenu;

	// Token: 0x04000064 RID: 100
	[SerializeField]
	private WeaponRemapper weaponRemapper;

	// Token: 0x04000065 RID: 101
	[SerializeField]
	private ButtonSizeTween _buttonSizeTween;

	// Token: 0x04000066 RID: 102
	[SerializeField]
	private Button button;
}
