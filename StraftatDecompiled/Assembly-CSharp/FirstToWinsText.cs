using System;
using FishNet;
using TMPro;
using UnityEngine;

// Token: 0x0200005E RID: 94
public class FirstToWinsText : MonoBehaviour
{
	// Token: 0x06000431 RID: 1073 RVA: 0x0001DB1C File Offset: 0x0001BD1C
	private void Awake()
	{
		if (!this.onEndRoundScreen)
		{
			this.buttonScript = base.GetComponent<ButtonSizeTween>();
		}
	}

	// Token: 0x06000432 RID: 1074 RVA: 0x0001DB32 File Offset: 0x0001BD32
	private void Start()
	{
		this.pauseManager = PauseManager.Instance;
	}

	// Token: 0x06000433 RID: 1075 RVA: 0x0001DB40 File Offset: 0x0001BD40
	private void Update()
	{
		if (!this.onEndRoundScreen)
		{
			if (SceneMotor.Instance == null)
			{
				return;
			}
			if (this.sceneMotor == null)
			{
				this.sceneMotor = SceneMotor.Instance;
			}
			if (InstanceFinder.NetworkManager.IsServer)
			{
				base.transform.localScale = Vector3.zero;
			}
			else
			{
				base.transform.localScale = Vector3.one;
			}
			this.text.text = string.Format("Win {0} Rounds", this.sceneMotor.SyncAccessor_roundAmount);
			this.buttonScript.customText = string.Format("First Player who wins {0} Rounds wins the Match", this.sceneMotor.SyncAccessor_roundAmount);
			return;
		}
		else
		{
			if (!this.pauseManager.onEndRoundScreen)
			{
				base.transform.localScale = Vector3.zero;
				return;
			}
			base.transform.localScale = Vector3.one;
			if (SceneMotor.Instance == null)
			{
				return;
			}
			if (this.sceneMotor == null)
			{
				this.sceneMotor = SceneMotor.Instance;
			}
			this.text.text = string.Format("First To {0}", this.sceneMotor.SyncAccessor_roundAmount);
			return;
		}
	}

	// Token: 0x0400045F RID: 1119
	[SerializeField]
	private bool onEndRoundScreen;

	// Token: 0x04000460 RID: 1120
	[SerializeField]
	private TextMeshProUGUI text;

	// Token: 0x04000461 RID: 1121
	private SceneMotor sceneMotor;

	// Token: 0x04000462 RID: 1122
	private ButtonSizeTween buttonScript;

	// Token: 0x04000463 RID: 1123
	private PauseManager pauseManager;
}
