using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x020000CB RID: 203
public class AudioPositionSlider : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	// Token: 0x06000B1A RID: 2842 RVA: 0x0004FA78 File Offset: 0x0004DC78
	private void Awake()
	{
		this.slider = base.GetComponent<Slider>();
	}

	// Token: 0x06000B1B RID: 2843 RVA: 0x0004FA88 File Offset: 0x0004DC88
	private void Update()
	{
		if (!this.musicController.audio.isPlaying || this.isDragging)
		{
			return;
		}
		this.slider.value = this.musicController.audio.time / this.musicController.audio.clip.length;
	}

	// Token: 0x06000B1C RID: 2844 RVA: 0x0004FAE1 File Offset: 0x0004DCE1
	public void OnPointerDown(PointerEventData eventData)
	{
		this.isDragging = true;
	}

	// Token: 0x06000B1D RID: 2845 RVA: 0x0004FAEA File Offset: 0x0004DCEA
	public void OnPointerUp(PointerEventData eventData)
	{
		this.musicController.SetAudioPosition(this.slider.value);
		this.isDragging = false;
	}

	// Token: 0x04000991 RID: 2449
	[SerializeField]
	private SetMenuMusicVolume musicController;

	// Token: 0x04000992 RID: 2450
	public Slider slider;

	// Token: 0x04000993 RID: 2451
	private bool isDragging;
}
