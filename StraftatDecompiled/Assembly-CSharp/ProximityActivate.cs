using System;
using UnityEngine;

// Token: 0x02000189 RID: 393
public class ProximityActivate : MonoBehaviour
{
	// Token: 0x060010AF RID: 4271 RVA: 0x0006B450 File Offset: 0x00069650
	private void Start()
	{
		this.originRotation = base.transform.rotation;
		this.alpha = (float)(this.activeState ? 1 : -1);
		if (this.activator == null)
		{
			this.activator = Camera.main.transform;
		}
		this.infoIcon.SetActive(this.infoPanel != null);
	}

	// Token: 0x060010B0 RID: 4272 RVA: 0x0006B4B8 File Offset: 0x000696B8
	private bool IsTargetNear()
	{
		if ((this.distanceActivator.position - this.activator.position).sqrMagnitude < this.distance * this.distance)
		{
			if (this.lookAtActivator != null)
			{
				Vector3 vector = this.lookAtActivator.position - this.activator.position;
				if (Vector3.Dot(this.activator.forward, vector.normalized) > 0.95f)
				{
					return true;
				}
			}
			Vector3 vector2 = this.target.transform.position - this.activator.position;
			if (Vector3.Dot(this.activator.forward, vector2.normalized) > 0.95f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060010B1 RID: 4273 RVA: 0x0006B588 File Offset: 0x00069788
	private void Update()
	{
		if (!this.activeState)
		{
			if (this.IsTargetNear())
			{
				this.alpha = 1f;
				this.activeState = true;
			}
		}
		else if (!this.IsTargetNear())
		{
			this.alpha = -1f;
			this.activeState = false;
			this.enableInfoPanel = false;
		}
		this.target.alpha = Mathf.Clamp01(this.target.alpha + this.alpha * Time.deltaTime);
		if (this.infoPanel != null)
		{
			if (Input.GetKeyDown(KeyCode.Space))
			{
				this.enableInfoPanel = !this.enableInfoPanel;
			}
			this.infoPanel.alpha = Mathf.Lerp(this.infoPanel.alpha, Mathf.Clamp01(this.enableInfoPanel ? this.alpha : 0f), Time.deltaTime * 10f);
		}
		if (this.lookAtCamera)
		{
			if (this.activeState)
			{
				this.targetRotation = Quaternion.LookRotation(this.activator.position - base.transform.position);
			}
			else
			{
				this.targetRotation = this.originRotation;
			}
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, this.targetRotation, Time.deltaTime);
		}
	}

	// Token: 0x04000ECC RID: 3788
	public Transform distanceActivator;

	// Token: 0x04000ECD RID: 3789
	public Transform lookAtActivator;

	// Token: 0x04000ECE RID: 3790
	public float distance;

	// Token: 0x04000ECF RID: 3791
	public Transform activator;

	// Token: 0x04000ED0 RID: 3792
	public bool activeState;

	// Token: 0x04000ED1 RID: 3793
	public CanvasGroup target;

	// Token: 0x04000ED2 RID: 3794
	public bool lookAtCamera = true;

	// Token: 0x04000ED3 RID: 3795
	public bool enableInfoPanel;

	// Token: 0x04000ED4 RID: 3796
	public GameObject infoIcon;

	// Token: 0x04000ED5 RID: 3797
	private float alpha;

	// Token: 0x04000ED6 RID: 3798
	public CanvasGroup infoPanel;

	// Token: 0x04000ED7 RID: 3799
	private Quaternion originRotation;

	// Token: 0x04000ED8 RID: 3800
	private Quaternion targetRotation;
}
