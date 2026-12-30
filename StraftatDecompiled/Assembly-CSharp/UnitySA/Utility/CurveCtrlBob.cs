using System;
using UnityEngine;

namespace UnitySA.Utility
{
	// Token: 0x020001B5 RID: 437
	[Serializable]
	public class CurveCtrlBob
	{
		// Token: 0x06001180 RID: 4480 RVA: 0x00070480 File Offset: 0x0006E680
		public void Setup(Camera camera, float bobBaseInterval)
		{
			this.m_BobBaseInterval = bobBaseInterval;
			this.m_OriginalCameraPosition = camera.transform.localPosition;
			this.m_Time = this.Bobcurve[this.Bobcurve.length - 1].time;
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x000704CC File Offset: 0x0006E6CC
		public Vector3 DoHeadBob(float speed)
		{
			float x = this.m_OriginalCameraPosition.x + this.Bobcurve.Evaluate(this.m_CyclePositionX) * this.HorizontalBobRange;
			float y = this.m_OriginalCameraPosition.y + this.Bobcurve.Evaluate(this.m_CyclePositionY) * this.VerticalBobRange;
			this.m_CyclePositionX += speed * Time.deltaTime / this.m_BobBaseInterval;
			this.m_CyclePositionY += speed * Time.deltaTime / this.m_BobBaseInterval * this.VerticaltoHorizontalRatio;
			if (this.m_CyclePositionX > this.m_Time)
			{
				this.m_CyclePositionX -= this.m_Time;
			}
			if (this.m_CyclePositionY > this.m_Time)
			{
				this.m_CyclePositionY -= this.m_Time;
			}
			return new Vector3(x, y, 0f);
		}

		// Token: 0x04000FE5 RID: 4069
		public float HorizontalBobRange = 0.33f;

		// Token: 0x04000FE6 RID: 4070
		public float VerticalBobRange = 0.33f;

		// Token: 0x04000FE7 RID: 4071
		public AnimationCurve Bobcurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(0.5f, 1f),
			new Keyframe(1f, 0f),
			new Keyframe(1.5f, -1f),
			new Keyframe(2f, 0f)
		});

		// Token: 0x04000FE8 RID: 4072
		public float VerticaltoHorizontalRatio = 1f;

		// Token: 0x04000FE9 RID: 4073
		private float m_CyclePositionX;

		// Token: 0x04000FEA RID: 4074
		private float m_CyclePositionY;

		// Token: 0x04000FEB RID: 4075
		private float m_BobBaseInterval;

		// Token: 0x04000FEC RID: 4076
		private Vector3 m_OriginalCameraPosition;

		// Token: 0x04000FED RID: 4077
		private float m_Time;
	}
}
