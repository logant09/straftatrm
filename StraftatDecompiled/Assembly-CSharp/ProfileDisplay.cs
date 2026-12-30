using System;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200010F RID: 271
public class ProfileDisplay : MonoBehaviour
{
	// Token: 0x06000D50 RID: 3408 RVA: 0x0005A66B File Offset: 0x0005886B
	private void Start()
	{
		this.PlayerSteamID = (ulong)SteamUser.GetSteamID();
		this.PlayerName = PlayerNameGradientManager.Instance.GetPersonaName();
		this.ImageLoaded = Callback<AvatarImageLoaded_t>.Create(new Callback<AvatarImageLoaded_t>.DispatchDelegate(this.OnImageLoaded));
		this.SetPlayerValues();
	}

	// Token: 0x06000D51 RID: 3409 RVA: 0x0005A6AC File Offset: 0x000588AC
	private void GetPlayerIcon()
	{
		int largeFriendAvatar = SteamFriends.GetLargeFriendAvatar((CSteamID)this.PlayerSteamID);
		if (largeFriendAvatar == -1)
		{
			return;
		}
		this.PlayerIcon.texture = this.GetSteamImageAsTexture(largeFriendAvatar);
	}

	// Token: 0x06000D52 RID: 3410 RVA: 0x0005A6E1 File Offset: 0x000588E1
	public void SetPlayerValues()
	{
		this.PlayerNameText.text = this.PlayerName;
		if (!this.AvatarReceived)
		{
			this.GetPlayerIcon();
		}
	}

	// Token: 0x06000D53 RID: 3411 RVA: 0x0005A702 File Offset: 0x00058902
	private void OnImageLoaded(AvatarImageLoaded_t callback)
	{
		if (callback.m_steamID.m_SteamID == this.PlayerSteamID)
		{
			this.PlayerIcon.texture = this.GetSteamImageAsTexture(callback.m_iImage);
			return;
		}
	}

	// Token: 0x06000D54 RID: 3412 RVA: 0x0005A730 File Offset: 0x00058930
	private Texture2D GetSteamImageAsTexture(int iImage)
	{
		Texture2D texture2D = null;
		uint num;
		uint num2;
		if (SteamUtils.GetImageSize(iImage, out num, out num2))
		{
			byte[] array = new byte[num * num2 * 4U];
			if (SteamUtils.GetImageRGBA(iImage, array, (int)(num * num2 * 4U)))
			{
				texture2D = new Texture2D((int)num, (int)num2, TextureFormat.RGBA32, false, true);
				texture2D.LoadRawTextureData(array);
				texture2D.Apply();
			}
		}
		this.AvatarReceived = true;
		return texture2D;
	}

	// Token: 0x04000B5D RID: 2909
	public string PlayerName;

	// Token: 0x04000B5E RID: 2910
	public ulong PlayerSteamID;

	// Token: 0x04000B5F RID: 2911
	public bool AvatarReceived;

	// Token: 0x04000B60 RID: 2912
	public TextMeshProUGUI PlayerNameText;

	// Token: 0x04000B61 RID: 2913
	public RawImage PlayerIcon;

	// Token: 0x04000B62 RID: 2914
	protected Callback<AvatarImageLoaded_t> ImageLoaded;
}
