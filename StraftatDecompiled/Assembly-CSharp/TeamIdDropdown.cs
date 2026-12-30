using System;
using UnityEngine;

// Token: 0x02000085 RID: 133
public class TeamIdDropdown : MonoBehaviour
{
	// Token: 0x06000581 RID: 1409 RVA: 0x00023C19 File Offset: 0x00021E19
	private void OnEnable()
	{
		base.GetComponentInParent<PlayerListItem>().OnDropdownTeamIdEnabled();
	}
}
