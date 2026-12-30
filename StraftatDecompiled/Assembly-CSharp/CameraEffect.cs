using System;
using UnityEngine;

// Token: 0x0200002C RID: 44
[RequireComponent(typeof(Camera))]
public class CameraEffect : MonoBehaviour
{
	// Token: 0x0600014A RID: 330 RVA: 0x00007F96 File Offset: 0x00006196
	private void Awake()
	{
		this.material.SetFloat(CameraEffect.DamageID, 0f);
		this.material.SetFloat(CameraEffect.SuppressionID, 0f);
	}

	// Token: 0x0600014B RID: 331 RVA: 0x00007FC4 File Offset: 0x000061C4
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.material == null)
		{
			Graphics.Blit(source, destination);
			return;
		}
		this.material.SetFloat(CameraEffect.DamageID, this.material.GetFloat(CameraEffect.DamageID) - Time.deltaTime * this.speed);
		this.material.SetFloat(CameraEffect.DamageID, Mathf.Clamp(this.material.GetFloat(CameraEffect.DamageID), 0f, this.start * CameraEffect.Intensity));
		this.material.SetFloat(CameraEffect.SuppressionID, this.material.GetFloat(CameraEffect.SuppressionID) - Time.deltaTime * this.suppSpeed);
		this.material.SetFloat(CameraEffect.SuppressionID, Mathf.Clamp(this.material.GetFloat(CameraEffect.SuppressionID), 0f, this.suppStart * CameraEffect.Intensity));
		Graphics.Blit(source, destination, this.material);
	}

	// Token: 0x0600014C RID: 332 RVA: 0x000080BC File Offset: 0x000062BC
	[ContextMenu("TakeHit")]
	public void TakeHit()
	{
		CameraEffect.Intensity = Settings.Instance.damageIntensity;
		this.material.SetFloat(CameraEffect.DamageID, this.start * CameraEffect.Intensity);
		SoundManager.Instance.PlaySoundWithPitch(this.selfBodyHitClips[Mathf.RoundToInt((float)UnityEngine.Random.Range(0, this.selfBodyHitClips.Length))], UnityEngine.Random.Range(0.95f, 1.05f));
	}

	// Token: 0x0600014D RID: 333 RVA: 0x00008128 File Offset: 0x00006328
	[ContextMenu("supp")]
	public void TrigSup()
	{
		this.material.SetFloat(CameraEffect.SuppressionID, this.suppStart * CameraEffect.Intensity);
	}

	// Token: 0x04000109 RID: 265
	private static readonly int DamageID = Shader.PropertyToID("_Damage");

	// Token: 0x0400010A RID: 266
	private static readonly int SuppressionID = Shader.PropertyToID("_Suppression");

	// Token: 0x0400010B RID: 267
	public static float Intensity = 1f;

	// Token: 0x0400010C RID: 268
	public Material material;

	// Token: 0x0400010D RID: 269
	private float dmg;

	// Token: 0x0400010E RID: 270
	[SerializeField]
	private float speed = 5f;

	// Token: 0x0400010F RID: 271
	[SerializeField]
	private float suppSpeed = 10f;

	// Token: 0x04000110 RID: 272
	[SerializeField]
	private float start = 1f;

	// Token: 0x04000111 RID: 273
	[SerializeField]
	private float suppStart = 3f;

	// Token: 0x04000112 RID: 274
	[Space]
	[SerializeField]
	private AudioClip[] selfBodyHitClips;
}
