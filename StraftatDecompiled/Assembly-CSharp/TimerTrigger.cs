using System;
using UnityEngine;

// Token: 0x02000013 RID: 19
public class TimerTrigger : MonoBehaviour
{
	// Token: 0x0600007E RID: 126 RVA: 0x000048E0 File Offset: 0x00002AE0
	private void Start()
	{
		this.timerManager = UnityEngine.Object.FindObjectOfType<TimerManager>();
		this.courseName = base.transform.parent.name;
		this.renderer = base.GetComponent<Renderer>();
		this.matDefault = this.renderer.material;
		this.HideMat();
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00004934 File Offset: 0x00002B34
	public void SetMatActive(string course, int checkpointNumber)
	{
		if (this.courseName != course)
		{
			return;
		}
		if (this.type != TimerTrigger.TriggerType.Checkpoint)
		{
			return;
		}
		if (checkpointNumber == base.transform.GetSiblingIndex() - 1)
		{
			this.renderer.material = this.checkpointMatActive;
			return;
		}
		this.ResetMat();
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00004982 File Offset: 0x00002B82
	private void SetMatActiveFirstCheckpoint(string c)
	{
		if (this.courseName != c)
		{
			return;
		}
		if (this.type != TimerTrigger.TriggerType.Checkpoint)
		{
			return;
		}
		this.renderer.material = this.checkpointMatActive;
	}

	// Token: 0x06000081 RID: 129 RVA: 0x000049AE File Offset: 0x00002BAE
	private void SetMatVisible(string c)
	{
		if (this.courseName != c)
		{
			return;
		}
		if (this.type != TimerTrigger.TriggerType.Start)
		{
			return;
		}
		this.ResetMat();
	}

	// Token: 0x06000082 RID: 130 RVA: 0x000049CE File Offset: 0x00002BCE
	private void SetMatInvisible(string c)
	{
		if (this.courseName != c)
		{
			return;
		}
		if (this.type != TimerTrigger.TriggerType.Start)
		{
			return;
		}
		this.HideMat();
	}

	// Token: 0x06000083 RID: 131 RVA: 0x000049EE File Offset: 0x00002BEE
	public void ResetMat()
	{
		this.renderer.material = this.matDefault;
	}

	// Token: 0x06000084 RID: 132 RVA: 0x00004A01 File Offset: 0x00002C01
	public void HideMat()
	{
		if (this.type == TimerTrigger.TriggerType.Start)
		{
			this.ResetMat();
			return;
		}
		this.renderer.material = this.timerManager.invisibleMat;
	}

	// Token: 0x06000085 RID: 133 RVA: 0x00004A28 File Offset: 0x00002C28
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer == 6)
		{
			if (this.type == TimerTrigger.TriggerType.Start)
			{
				for (int i = 0; i < base.transform.parent.childCount; i++)
				{
					base.transform.parent.GetChild(i).SendMessage("SetMatVisible", this.courseName);
				}
				this.timerManager.SendMessage("TStart", this.courseName, SendMessageOptions.DontRequireReceiver);
				base.transform.parent.GetChild(base.transform.GetSiblingIndex() + 1).SendMessage("SetMatActiveFirstCheckpoint", this.courseName);
				this.timerManager.player = other.GetComponent<FirstPersonController>();
				this.timerManager.currentStartPoint = base.transform;
			}
			if (this.type == TimerTrigger.TriggerType.Checkpoint)
			{
				this.timerManager.SendMessage("TCheckpoint", new object[]
				{
					this.courseName,
					base.transform.GetSiblingIndex() - 1,
					base.transform.parent.childCount - 3
				}, SendMessageOptions.DontRequireReceiver);
			}
			if (this.type == TimerTrigger.TriggerType.End)
			{
				for (int j = 0; j < base.transform.parent.childCount; j++)
				{
					base.transform.parent.GetChild(j).SendMessage("SetMatInvisible", this.courseName);
				}
				this.timerManager.SendMessage("TEnd", SendMessageOptions.DontRequireReceiver);
			}
			if (this.type == TimerTrigger.TriggerType.ShowUI && !this.timerManager.timerStarted)
			{
				this.timerManager.SendMessage("TShowUI", this.courseName, SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	// Token: 0x06000086 RID: 134 RVA: 0x00004BCE File Offset: 0x00002DCE
	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject.layer == 6 && this.type == TimerTrigger.TriggerType.ShowUI)
		{
			this.timerManager.SendMessage("THideUI", this.courseName, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x04000085 RID: 133
	[SerializeField]
	private TimerTrigger.TriggerType type;

	// Token: 0x04000086 RID: 134
	private TimerManager timerManager;

	// Token: 0x04000087 RID: 135
	private string courseName;

	// Token: 0x04000088 RID: 136
	private Renderer renderer;

	// Token: 0x04000089 RID: 137
	private Material matDefault;

	// Token: 0x0400008A RID: 138
	public Material checkpointMatActive;

	// Token: 0x02000014 RID: 20
	public enum TriggerType
	{
		// Token: 0x0400008C RID: 140
		Start,
		// Token: 0x0400008D RID: 141
		Checkpoint,
		// Token: 0x0400008E RID: 142
		End,
		// Token: 0x0400008F RID: 143
		ShowUI
	}
}
