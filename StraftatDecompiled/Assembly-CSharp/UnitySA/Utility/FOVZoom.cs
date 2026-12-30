using System;
using System.Collections;
using UnityEngine;

namespace UnitySA.Utility
{
	// Token: 0x020001B6 RID: 438
	[Serializable]
	public class FOVZoom
	{
		// Token: 0x06001183 RID: 4483 RVA: 0x0007065F File Offset: 0x0006E85F
		public void Setup(Camera camera)
		{
			this.CheckStatus(camera);
			this.Camera = camera;
			this.originalFov = camera.fieldOfView;
		}

		// Token: 0x06001184 RID: 4484 RVA: 0x0007067B File Offset: 0x0006E87B
		private void CheckStatus(Camera camera)
		{
			if (camera == null)
			{
				throw new Exception("FOVKick camera is null, please supply the camera to the constructor");
			}
			if (this.IncreaseCurve == null)
			{
				throw new Exception("FOVKick Increase curve is null, please define the curve for the field of view kicks");
			}
		}

		// Token: 0x06001185 RID: 4485 RVA: 0x000706A4 File Offset: 0x0006E8A4
		public void ChangeCamera(Camera camera)
		{
			this.Camera = camera;
		}

		// Token: 0x06001186 RID: 4486 RVA: 0x000706AD File Offset: 0x0006E8AD
		public IEnumerator FOVKickUp()
		{
			float t = Mathf.Abs((this.Camera.fieldOfView - this.originalFov) / this.FOVIncrease);
			while (t < this.TimeToIncrease)
			{
				this.Camera.fieldOfView = this.originalFov + this.IncreaseCurve.Evaluate(t / this.TimeToIncrease) * this.FOVIncrease;
				t += Time.deltaTime;
				yield return new WaitForEndOfFrame();
			}
			yield break;
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x000706BC File Offset: 0x0006E8BC
		public IEnumerator FOVKickDown()
		{
			float t = Mathf.Abs((this.Camera.fieldOfView - this.originalFov) / this.FOVIncrease);
			while (t > 0f)
			{
				this.Camera.fieldOfView = this.originalFov + this.IncreaseCurve.Evaluate(t / this.TimeToDecrease) * this.FOVIncrease;
				t -= Time.deltaTime;
				yield return new WaitForEndOfFrame();
			}
			this.Camera.fieldOfView = this.originalFov;
			yield break;
		}

		// Token: 0x04000FEE RID: 4078
		public Camera Camera;

		// Token: 0x04000FEF RID: 4079
		[HideInInspector]
		public float originalFov;

		// Token: 0x04000FF0 RID: 4080
		public float FOVIncrease = 3f;

		// Token: 0x04000FF1 RID: 4081
		public float TimeToIncrease = 1f;

		// Token: 0x04000FF2 RID: 4082
		public float TimeToDecrease = 1f;

		// Token: 0x04000FF3 RID: 4083
		public AnimationCurve IncreaseCurve;
	}
}
