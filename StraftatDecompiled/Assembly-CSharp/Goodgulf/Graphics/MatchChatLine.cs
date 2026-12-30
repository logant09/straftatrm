using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Goodgulf.Graphics
{
	// Token: 0x020001C4 RID: 452
	public class MatchChatLine : MonoBehaviour
	{
		// Token: 0x060011B8 RID: 4536 RVA: 0x000714B4 File Offset: 0x0006F6B4
		private void Awake()
		{
			this.EnsureInitialized();
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x000714BC File Offset: 0x0006F6BC
		private void Start()
		{
			this.EnsureInitialized();
			if (this.deleteMe)
			{
				this.StartDuration();
			}
			if (this.chatMsg)
			{
				SoundManager.Instance.PlaySound(PauseManager.Instance.matchChatClip);
			}
			base.transform.DOPunchScale(new Vector3(this.tweenSize, this.tweenSize, this.tweenSize), 0.3f, 10, 1f).SetEase(this.easeType);
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x00071534 File Offset: 0x0006F734
		private void EnsureInitialized()
		{
			if (this.initialized)
			{
				return;
			}
			if (this._canvasGroup != null)
			{
				this.ialpha = this._canvasGroup.alpha;
			}
			else if (this.matchImg != null)
			{
				this.ialpha = this.matchImg.color.a;
			}
			else
			{
				this.ialpha = 1f;
			}
			this.alpha = this.ialpha;
			this.initialized = true;
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x000715AF File Offset: 0x0006F7AF
		public void StartDuration()
		{
			this.startCounting = true;
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x000715B8 File Offset: 0x0006F7B8
		private void Update()
		{
			if (this.stop)
			{
				return;
			}
			if (!this.startCounting)
			{
				return;
			}
			this.currentTime += Time.deltaTime;
			if (this.currentTime > this.duration)
			{
				this.startFading = true;
			}
			if (this.startFading)
			{
				if (this.currentFadeTime < this.fadeDuration)
				{
					this.alpha = Mathf.Lerp(this.ialpha, 0f, this.currentFadeTime / this.fadeDuration);
					this._canvasGroup.alpha = this.alpha;
					this.currentFadeTime += Time.deltaTime;
				}
				else
				{
					this.deleteMe = true;
				}
			}
			if (this.currentTime > this.duration + this.fadeDuration)
			{
				if (this.destroyWhenDone)
				{
					UnityEngine.Object.Destroy(base.gameObject);
				}
				base.gameObject.SetActive(false);
			}
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x00071697 File Offset: 0x0006F897
		public void ForceShow()
		{
			this.EnsureInitialized();
			this.stop = true;
			if (this._canvasGroup != null)
			{
				this._canvasGroup.alpha = this.ialpha;
			}
			base.gameObject.SetActive(true);
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x000716D1 File Offset: 0x0006F8D1
		public void DisableForceShow()
		{
			this.EnsureInitialized();
			this.stop = false;
			if (this._canvasGroup != null)
			{
				this._canvasGroup.alpha = this.alpha;
			}
		}

		// Token: 0x04001020 RID: 4128
		public float duration;

		// Token: 0x04001021 RID: 4129
		public float fadeDuration;

		// Token: 0x04001022 RID: 4130
		public bool deleteMe;

		// Token: 0x04001023 RID: 4131
		public bool chatMsg;

		// Token: 0x04001024 RID: 4132
		public bool destroyWhenDone;

		// Token: 0x04001025 RID: 4133
		private bool startCounting;

		// Token: 0x04001026 RID: 4134
		private bool startFading;

		// Token: 0x04001027 RID: 4135
		private float currentTime;

		// Token: 0x04001028 RID: 4136
		private float currentFadeTime;

		// Token: 0x04001029 RID: 4137
		private float alpha;

		// Token: 0x0400102A RID: 4138
		private float ialpha;

		// Token: 0x0400102B RID: 4139
		private bool initialized;

		// Token: 0x0400102C RID: 4140
		public float tweenSize = 1.01f;

		// Token: 0x0400102D RID: 4141
		public Ease easeType;

		// Token: 0x0400102E RID: 4142
		[SerializeField]
		private TMP_Text matchLine;

		// Token: 0x0400102F RID: 4143
		[SerializeField]
		private TMP_Text nameLine;

		// Token: 0x04001030 RID: 4144
		[SerializeField]
		private RawImage matchImg;

		// Token: 0x04001031 RID: 4145
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x04001032 RID: 4146
		private bool stop;
	}
}
