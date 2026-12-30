using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x02000059 RID: 89
public class DisableTimeAttackParkour : InteractEnvironment
{
	// Token: 0x060003E4 RID: 996 RVA: 0x0001CA9C File Offset: 0x0001AC9C
	private void Start()
	{
		this.restPos = base.transform.localPosition;
		this.timerManager = UnityEngine.Object.FindObjectOfType<TimerManager>();
		this.text.text = (this.timerManager.enabled ? "Disable Parkour Races" : "Enable Parkour Races");
	}

	// Token: 0x060003E5 RID: 997 RVA: 0x0001CAE9 File Offset: 0x0001ACE9
	public override void OnFocus()
	{
		PauseManager.Instance.interactPopup.gameObject.SetActive(true);
		PauseManager.Instance.interactPopup.text = this.popupText.ToLower();
		this.focused = true;
	}

	// Token: 0x060003E6 RID: 998 RVA: 0x0001CB21 File Offset: 0x0001AD21
	public override void OnInteract(Transform player)
	{
		this.timerManager.Enable(!this.timerManager.enabled);
		this.text.text = (this.timerManager.enabled ? "Disable time attack course" : "Enable time attack course");
	}

	// Token: 0x060003E7 RID: 999 RVA: 0x0001CB60 File Offset: 0x0001AD60
	public override void OnLoseFocus()
	{
		this.focused = false;
	}

	// Token: 0x060003E8 RID: 1000 RVA: 0x0001CB6C File Offset: 0x0001AD6C
	private void Update()
	{
		Vector3 b = this.focused ? (this.restPos + new Vector3(this.focusOffset, 0f, 0f)) : (this.act ? (this.restPos + new Vector3(this.pressOffset, 0f, 0f)) : this.restPos);
		base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, b, this.moveSpeed * Time.deltaTime);
	}

	// Token: 0x060003EA RID: 1002 RVA: 0x0001CC2C File Offset: 0x0001AE2C
	public override void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_DisableTimeAttackParkour_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_DisableTimeAttackParkour_Assembly-CSharp.dll = true;
		base.NetworkInitialize___Early();
	}

	// Token: 0x060003EB RID: 1003 RVA: 0x0001CC45 File Offset: 0x0001AE45
	public override void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_DisableTimeAttackParkour_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_DisableTimeAttackParkour_Assembly-CSharp.dll = true;
		base.NetworkInitialize__Late();
	}

	// Token: 0x060003EC RID: 1004 RVA: 0x0001CC5E File Offset: 0x0001AE5E
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060003ED RID: 1005 RVA: 0x0001CC6C File Offset: 0x0001AE6C
	public override void Awake()
	{
		this.NetworkInitialize___Early();
		base.Awake();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060003EE RID: 1006 RVA: 0x000023BA File Offset: 0x000005BA
	public override void Awake___UserLogic()
	{
	}

	// Token: 0x0400042E RID: 1070
	[SerializeField]
	private InputAction menu;

	// Token: 0x0400042F RID: 1071
	[SerializeField]
	private InputAction menu2;

	// Token: 0x04000430 RID: 1072
	private Vector3 restPos;

	// Token: 0x04000431 RID: 1073
	[SerializeField]
	private float focusOffset = 0.15f;

	// Token: 0x04000432 RID: 1074
	[SerializeField]
	private float pressOffset = 0.33f;

	// Token: 0x04000433 RID: 1075
	[SerializeField]
	private float moveSpeed = 12f;

	// Token: 0x04000434 RID: 1076
	[Space]
	[SerializeField]
	private TMP_Text text;

	// Token: 0x04000435 RID: 1077
	private TimerManager timerManager;

	// Token: 0x04000436 RID: 1078
	private bool act;

	// Token: 0x04000437 RID: 1079
	private bool focused;

	// Token: 0x04000438 RID: 1080
	private bool rematch = true;

	// Token: 0x04000439 RID: 1081
	private bool dll;

	// Token: 0x0400043A RID: 1082
	private bool dll;
}
