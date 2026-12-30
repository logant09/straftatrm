using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x0200015E RID: 350
public class TabScreen : MonoBehaviour
{
	// Token: 0x06000FB8 RID: 4024 RVA: 0x00066980 File Offset: 0x00064B80
	private void Awake()
	{
		if (TabScreen.Instance == null)
		{
			TabScreen.Instance = this;
		}
	}

	// Token: 0x06000FB9 RID: 4025 RVA: 0x00066995 File Offset: 0x00064B95
	private void Start()
	{
		this.pauseManager = PauseManager.Instance;
		this.manager = SteamLobby.Instance;
	}

	// Token: 0x06000FBA RID: 4026 RVA: 0x000669B0 File Offset: 0x00064BB0
	private void Update()
	{
		if (this.pauseManager.inMainMenu)
		{
			return;
		}
		this.roundText.text = string.Concat(new string[]
		{
			"round ",
			SceneMotor.Instance.sceneIndex.ToString(),
			"   First to ",
			SceneMotor.Instance.roundAmount.ToString(),
			" wins"
		});
		this.mapText.text = "current map :  " + SceneManager.GetActiveScene().name;
		this.scoreOne.text = ScoreManager.Instance.GetPoints(ScoreManager.Instance.GetTeamId(0)).ToString();
		this.scoreTwo.text = ScoreManager.Instance.GetPoints(ScoreManager.Instance.GetTeamId(1)).ToString();
		this.scoreThree.text = ScoreManager.Instance.GetPoints(ScoreManager.Instance.GetTeamId(2)).ToString();
		this.scoreFour.text = ScoreManager.Instance.GetPoints(ScoreManager.Instance.GetTeamId(3)).ToString();
	}

	// Token: 0x04000E06 RID: 3590
	[SerializeField]
	private TextMeshProUGUI roundText;

	// Token: 0x04000E07 RID: 3591
	[SerializeField]
	private TextMeshProUGUI scoreOne;

	// Token: 0x04000E08 RID: 3592
	[SerializeField]
	private TextMeshProUGUI scoreTwo;

	// Token: 0x04000E09 RID: 3593
	[SerializeField]
	private TextMeshProUGUI scoreThree;

	// Token: 0x04000E0A RID: 3594
	[SerializeField]
	private TextMeshProUGUI scoreFour;

	// Token: 0x04000E0B RID: 3595
	[SerializeField]
	private TextMeshProUGUI mapText;

	// Token: 0x04000E0C RID: 3596
	private PauseManager pauseManager;

	// Token: 0x04000E0D RID: 3597
	private SteamLobby manager;

	// Token: 0x04000E0E RID: 3598
	public static TabScreen Instance;
}
