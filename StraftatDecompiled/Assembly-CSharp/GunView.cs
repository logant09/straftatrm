using System;
using UnityEngine;

// Token: 0x020001AE RID: 430
public class GunView : MonoBehaviour
{
	// Token: 0x0600115A RID: 4442 RVA: 0x0006F21F File Offset: 0x0006D41F
	private void OnEnable()
	{
		base.transform.localScale = this.baseScale;
		if (SystemInfo.deviceType == DeviceType.Handheld)
		{
			this.isPhone = true;
		}
		this.isFirst = true;
	}

	// Token: 0x0600115B RID: 4443 RVA: 0x0006F248 File Offset: 0x0006D448
	private void Update()
	{
		if (this.isPhone)
		{
			if (Input.touchCount > 0)
			{
				if (this.isFirst)
				{
					this.isFirst = false;
					this.startPos = Input.GetTouch(0).position;
					return;
				}
				this.zRot += (Input.GetTouch(0).position.y - this.startPos.y) * 0.09f;
				this.zRot = Mathf.Clamp(this.zRot, -55f, 55f);
				this.yRot += (Input.GetTouch(0).position.x - this.startPos.x) * 0.25f;
				this.startPos = Input.GetTouch(0).position;
				this.ScaleUp();
			}
			else
			{
				this.isFirst = true;
				this.zRot = Mathf.Lerp(this.zRot, 0f, 0.08f);
				this.yRot = Mathf.Lerp(this.yRot, 0f, 0.08f);
				this.ScaleDown();
			}
			base.transform.eulerAngles = new Vector3(0f, 90f + this.yRot, this.zRot);
			return;
		}
		if (Input.GetMouseButton(0))
		{
			if (this.isFirst)
			{
				this.isFirst = false;
				this.startPos = Input.mousePosition;
				return;
			}
			this.zRot += (Input.mousePosition.y - this.startPos.y) * 0.1f;
			this.zRot = Mathf.Clamp(this.zRot, -55f, 55f);
			this.yRot += (Input.mousePosition.x - this.startPos.x) * 0.3f;
			this.startPos = Input.mousePosition;
			this.ScaleUp();
		}
		else
		{
			this.isFirst = true;
			this.zRot = Mathf.Lerp(this.zRot, 0f, 0.2f);
			this.yRot = Mathf.Lerp(this.yRot, 0f, 0.2f);
			this.ScaleDown();
		}
		base.transform.eulerAngles = new Vector3(0f, 90f + this.yRot, this.zRot);
	}

	// Token: 0x0600115C RID: 4444 RVA: 0x0006F4AF File Offset: 0x0006D6AF
	private void ScaleUp()
	{
		base.transform.localScale = Vector3.Lerp(base.transform.localScale, Vector3.one, 0.075f);
	}

	// Token: 0x0600115D RID: 4445 RVA: 0x0006F4D6 File Offset: 0x0006D6D6
	private void ScaleDown()
	{
		base.transform.localScale = Vector3.Lerp(base.transform.localScale, this.baseScale, 0.075f);
	}

	// Token: 0x04000FA4 RID: 4004
	private Vector3 baseScale = new Vector3(0.7f, 0.7f, 0.7f);

	// Token: 0x04000FA5 RID: 4005
	private bool isPhone;

	// Token: 0x04000FA6 RID: 4006
	private bool isFirst = true;

	// Token: 0x04000FA7 RID: 4007
	private float zRot;

	// Token: 0x04000FA8 RID: 4008
	private float yRot;

	// Token: 0x04000FA9 RID: 4009
	private Vector3 startPos;
}
