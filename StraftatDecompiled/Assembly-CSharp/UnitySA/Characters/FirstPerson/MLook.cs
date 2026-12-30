using System;
using UnityEngine;

namespace UnitySA.Characters.FirstPerson
{
	// Token: 0x020001B4 RID: 436
	[Serializable]
	public class MLook
	{
		// Token: 0x06001179 RID: 4473 RVA: 0x000701F7 File Offset: 0x0006E3F7
		public void Init(Transform character, Transform camera)
		{
			this.m_CharacterTargetRot = character.localRotation;
			this.m_CameraTargetRot = camera.localRotation;
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x00070214 File Offset: 0x0006E414
		public void LookRotation(Transform character, Transform camera)
		{
			float y = Input.GetAxis("Mouse X") * this.XSensitivity;
			float num = Input.GetAxis("Mouse Y") * this.YSensitivity;
			this.m_CharacterTargetRot *= Quaternion.Euler(0f, y, 0f);
			this.m_CameraTargetRot *= Quaternion.Euler(-num, 0f, 0f);
			if (this.clampVerticalRotation)
			{
				this.m_CameraTargetRot = this.ClampRotationAroundXAxis(this.m_CameraTargetRot);
			}
			if (this.smooth)
			{
				character.localRotation = Quaternion.Slerp(character.localRotation, this.m_CharacterTargetRot, this.smoothTime * Time.deltaTime);
				camera.localRotation = Quaternion.Slerp(camera.localRotation, this.m_CameraTargetRot, this.smoothTime * Time.deltaTime);
			}
			else
			{
				character.localRotation = this.m_CharacterTargetRot;
				camera.localRotation = this.m_CameraTargetRot;
			}
			this.UpdateCursorLock();
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x00070310 File Offset: 0x0006E510
		public void SetCursorLock(bool value)
		{
			this.lockCursor = value;
			if (!this.lockCursor)
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
			}
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x0007032D File Offset: 0x0006E52D
		public void UpdateCursorLock()
		{
			if (this.lockCursor)
			{
				this.InternalLockUpdate();
			}
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x00070340 File Offset: 0x0006E540
		private void InternalLockUpdate()
		{
			if (Input.GetKeyUp(KeyCode.Escape))
			{
				this.m_cursorIsLocked = false;
			}
			else if (Input.GetMouseButtonUp(0))
			{
				this.m_cursorIsLocked = true;
			}
			if (this.m_cursorIsLocked)
			{
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				return;
			}
			if (!this.m_cursorIsLocked)
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
			}
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x00070398 File Offset: 0x0006E598
		private Quaternion ClampRotationAroundXAxis(Quaternion q)
		{
			q.x /= q.w;
			q.y /= q.w;
			q.z /= q.w;
			q.w = 1f;
			float num = 114.59156f * Mathf.Atan(q.x);
			num = Mathf.Clamp(num, this.MinimumX, this.MaximumX);
			q.x = Mathf.Tan(0.008726646f * num);
			return q;
		}

		// Token: 0x04000FDA RID: 4058
		public float XSensitivity = 2f;

		// Token: 0x04000FDB RID: 4059
		public float YSensitivity = 2f;

		// Token: 0x04000FDC RID: 4060
		public bool clampVerticalRotation = true;

		// Token: 0x04000FDD RID: 4061
		public float MinimumX = -90f;

		// Token: 0x04000FDE RID: 4062
		public float MaximumX = 90f;

		// Token: 0x04000FDF RID: 4063
		public bool smooth;

		// Token: 0x04000FE0 RID: 4064
		public float smoothTime = 5f;

		// Token: 0x04000FE1 RID: 4065
		public bool lockCursor = true;

		// Token: 0x04000FE2 RID: 4066
		private Quaternion m_CharacterTargetRot;

		// Token: 0x04000FE3 RID: 4067
		private Quaternion m_CameraTargetRot;

		// Token: 0x04000FE4 RID: 4068
		private bool m_cursorIsLocked = true;
	}
}
