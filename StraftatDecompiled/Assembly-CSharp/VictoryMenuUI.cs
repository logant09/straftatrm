using System;
using System.Collections.Generic;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000164 RID: 356
public class VictoryMenuUI : MonoBehaviour
{
	// Token: 0x06000FCC RID: 4044 RVA: 0x00066D90 File Offset: 0x00064F90
	private void Start()
	{
		List<int> list = new List<int>(ScoreManager.Instance.TeamIdToPlayerIds.Keys);
		list.Sort(delegate(int a, int b)
		{
			int points2 = ScoreManager.Instance.GetPoints(a);
			return ScoreManager.Instance.GetPoints(b).CompareTo(points2);
		});
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			int teamId = list[i];
			int points = ScoreManager.Instance.GetPoints(teamId);
			foreach (int key in ScoreManager.Instance.GetPlayerIdsForTeam(teamId))
			{
				ClientInstance clientInstance;
				if (ClientInstance.playerInstances.TryGetValue(key, out clientInstance))
				{
					GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.positionCell, this.cellParent.transform);
					gameObject.SetActive(true);
					gameObject.transform.localPosition = new Vector3(0f, (float)(num * -3), 0f);
					num++;
					bool active = i == 0;
					gameObject.transform.GetChild(0).gameObject.SetActive(active);
					gameObject.transform.GetChild(1).GetComponent<TMP_Text>().text = VictoryMenuUI.ToOrdinal(num);
					gameObject.transform.GetChild(2).GetComponent<TMP_Text>().text = clientInstance.PlayerName;
					gameObject.transform.GetChild(3).GetComponent<TMP_Text>().text = "Won " + points.ToString() + " rounds!";
					int largeFriendAvatar = SteamFriends.GetLargeFriendAvatar((CSteamID)clientInstance.PlayerSteamID);
					gameObject.transform.GetChild(4).GetChild(0).GetComponent<RawImage>().texture = this.GetSteamImageAsTexture(largeFriendAvatar);
				}
			}
		}
		Settings.Instance.CompleteAchievementGame();
		Settings.Instance.IncreaseGamesPlayed();
		int num2 = list[0];
		if (ScoreManager.Instance.GetTeamId(LobbyController.Instance.LocalPlayerController.PlayerId) == num2)
		{
			Settings.Instance.IncreaseGamesWon();
			this.victoryDefeatText.color = this.victoryColor;
			this.victoryDefeatText.text = "Victory";
			return;
		}
		Settings.Instance.IncreaseGamesLost();
		this.victoryDefeatText.color = this.defeatColor;
		this.victoryDefeatText.text = "Defeat";
	}

	// Token: 0x06000FCD RID: 4045 RVA: 0x00066FFC File Offset: 0x000651FC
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
		return texture2D;
	}

	// Token: 0x06000FCE RID: 4046 RVA: 0x0006704C File Offset: 0x0006524C
	public static string ToOrdinal(int n)
	{
		return n.ToString() + ((n % 100 >= 11 && n % 100 <= 13) ? "th" : ((n % 10 == 1) ? "st" : ((n % 10 == 2) ? "nd" : ((n % 10 == 3) ? "rd" : "th"))));
	}

	// Token: 0x04000E1B RID: 3611
	[SerializeField]
	private GameObject positionCell;

	// Token: 0x04000E1C RID: 3612
	[SerializeField]
	private GameObject cellParent;

	// Token: 0x04000E1D RID: 3613
	[Space]
	[SerializeField]
	private TMP_Text victoryDefeatText;

	// Token: 0x04000E1E RID: 3614
	[SerializeField]
	private Color victoryColor;

	// Token: 0x04000E1F RID: 3615
	[SerializeField]
	private Color defeatColor;
}
