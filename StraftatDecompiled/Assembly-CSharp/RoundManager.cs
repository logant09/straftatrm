using System;
using System.Collections;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using TMPro;
using UnityEngine;

// Token: 0x0200011E RID: 286
public class RoundManager : NetworkBehaviour
{
	// Token: 0x06000DAD RID: 3501 RVA: 0x0005BE1C File Offset: 0x0005A01C
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000DAE RID: 3502 RVA: 0x0005BE3B File Offset: 0x0005A03B
	private void Start()
	{
		this.container.transform.localScale = Vector3.zero;
		this.background.transform.localScale = Vector3.zero;
	}

	// Token: 0x06000DAF RID: 3503 RVA: 0x0005BE68 File Offset: 0x0005A068
	public void StopCoroutine()
	{
		if (this.InterfaceSetupCoroutine != null)
		{
			base.StopCoroutine(this.InterfaceSetupCoroutine);
			this.selfPlusOne.transform.localScale = Vector3.zero;
			this.enemyPlusOne[0].transform.localScale = Vector3.zero;
			this.enemyPlusOne[1].transform.localScale = Vector3.zero;
			this.enemyPlusOne[2].transform.localScale = Vector3.zero;
			this.nextRoundImageOne.DOMove(this.nextRoundImageOneRestPos.position, 0f, false).SetEase(Ease.OutSine);
			this.nextRoundImageTwo.DOMove(this.nextRoundImageTwoRestPos.position, 0f, false).SetEase(Ease.OutSine);
			this.nextRoundImageThree.DOMove(this.nextRoundImageThreeRestPos.position, 0f, false).SetEase(Ease.OutSine);
			this.nextRoundImageFour.DOMove(this.nextRoundImageFourRestPos.position, 0f, false).SetEase(Ease.OutSine);
			this.nextRoundImageFive.DOMove(this.nextRoundImageFourRestPos.position, 0f, false).SetEase(Ease.OutSine);
			this.nextRoundImageSix.DOMove(this.nextRoundImageFourRestPos.position, 0f, false).SetEase(Ease.OutSine);
			this.container.transform.localScale = Vector3.zero;
			this.background.transform.localScale = Vector3.zero;
			this.InterfaceSetupCoroutine = null;
		}
	}

	// Token: 0x06000DB0 RID: 3504 RVA: 0x0005BFE9 File Offset: 0x0005A1E9
	[ServerRpc(RequireOwnership = false)]
	public void CmdEndRound(int winningTeamId)
	{
		this.RpcWriter___Server_CmdEndRound_3316948804(winningTeamId);
	}

	// Token: 0x06000DB1 RID: 3505 RVA: 0x0005BFF5 File Offset: 0x0005A1F5
	[ObserversRpc]
	public void EndRoundObservers(int winningTeamId)
	{
		this.RpcWriter___Observers_EndRoundObservers_3316948804(winningTeamId);
	}

	// Token: 0x06000DB2 RID: 3506 RVA: 0x0005C004 File Offset: 0x0005A204
	public void NextRoundCall(int playerId, bool won, int winningTeamId)
	{
		this.names = new string[4];
		this.scores = new int[4];
		this.players = new ClientInstance[SteamLobby.Instance.players.Count];
		Settings.Instance.RecordAchievementMap(won);
		if (won)
		{
			Settings.Instance.IncreaseRoundsWon();
		}
		else
		{
			Settings.Instance.IncreaseRoundsLost();
		}
		for (int i = 0; i < this.players.Length; i++)
		{
			this.players[i] = SteamLobby.Instance.players[i].GetComponent<ClientInstance>();
		}
		for (int j = 0; j < this.names.Length; j++)
		{
			ClientInstance clientInstance;
			if (ClientInstance.playerInstances.TryGetValue(j, out clientInstance))
			{
				this.names[j] = clientInstance.PlayerName;
			}
			else
			{
				this.names[j] = "";
			}
		}
		for (int k = 0; k < this.scores.Length; k++)
		{
			this.scores[k] = ScoreManager.Instance.GetPoints(ScoreManager.Instance.GetTeamId(k));
		}
		this.InterfaceSetupCoroutine = this.InterfaceSetup(playerId, won, winningTeamId);
		base.StartCoroutine(this.InterfaceSetupCoroutine);
	}

	// Token: 0x06000DB3 RID: 3507 RVA: 0x0005C122 File Offset: 0x0005A322
	private IEnumerator InterfaceSetup(int playerId, bool won, int winningTeamId)
	{
		PauseManager.Instance.onEndRoundScreen = true;
		yield return new WaitForSeconds(0f);
		this.DynamicLoading(playerId);
		this.selfPlusOne.transform.localScale = Vector3.zero;
		this.enemyPlusOne[0].transform.localScale = Vector3.zero;
		this.enemyPlusOne[1].transform.localScale = Vector3.zero;
		this.enemyPlusOne[2].transform.localScale = Vector3.zero;
		SoundManager.Instance.PlaySound(won ? this.winClip : this.loseClip);
		this.container.transform.localScale = Vector3.one;
		this.background.transform.localScale = Vector3.one;
		this.playerName.text = this.names[playerId].ToLower();
		this.playerScore.text = ((won && this.scores[playerId] - 1 >= 0) ? (this.scores[playerId] - 1) : this.scores[playerId]).ToString();
		if (this.names.Length >= 2)
		{
			for (int i = 0; i < 4; i++)
			{
				if (ClientInstance.playerInstances.ContainsKey(i) && playerId != i)
				{
					this.enemyName[(playerId < i) ? (i - 1) : i].text = this.names[i];
				}
			}
		}
		if (this.scores.Length >= 2)
		{
			for (int j = 0; j < 4; j++)
			{
				if (ClientInstance.playerInstances.ContainsKey(j) && playerId != j)
				{
					bool flag = ScoreManager.Instance.GetTeamId(j) == winningTeamId;
					this.enemyScore[(playerId < j) ? (j - 1) : j].text = (flag ? (this.scores[j] - 1) : this.scores[j]).ToString();
				}
			}
		}
		this.winText.color = (won ? this.winColor : this.loseColor);
		this.winText.text = (won ? "victory" : "defeat");
		this.roundText.text = "";
		SoundManager.Instance.PlaySound(this.swooshClip[0]);
		this.nextRoundImageOne.DOMove(this.nextRoundImageOneActivePos.position, this.tweenTime, false).SetEase(Ease.OutSine);
		this.nextRoundImageTwo.DOMove(this.nextRoundImageTwoActivePos.position, this.tweenTime, false).SetEase(Ease.OutSine);
		this.nextRoundImageThree.DOMove(this.nextRoundImageThreeActivePos.position, this.tweenTime, false).SetEase(Ease.OutSine);
		this.nextRoundImageFour.DOMove(this.nextRoundImageFourActivePos.position, this.tweenTime, false).SetEase(Ease.OutSine);
		this.nextRoundImageFive.DOMove(this.nextRoundImageFiveActivePos.position, this.tweenTime, false).SetEase(Ease.OutSine);
		this.nextRoundImageSix.DOMove(this.nextRoundImageSixActivePos.position, this.tweenTime, false).SetEase(Ease.OutSine);
		yield return new WaitForSeconds(0.75f);
		SoundManager.Instance.PlaySound(this.plusOneClip);
		if (won)
		{
			this.selfPlusOne.transform.localScale = Vector3.one;
		}
		for (int k = 0; k < 4; k++)
		{
			if (ClientInstance.playerInstances.ContainsKey(k) && playerId != k && ScoreManager.Instance.GetTeamId(k) == winningTeamId)
			{
				this.enemyPlusOne[(playerId < k) ? (k - 1) : k].transform.localScale = Vector3.one;
			}
		}
		yield return new WaitForSeconds(0.8f);
		if (won)
		{
			this.selfPlusOne.transform.DOScale(Vector3.zero, 0.2f);
		}
		for (int l = 0; l < 4; l++)
		{
			if (ClientInstance.playerInstances.ContainsKey(l) && playerId != l && ScoreManager.Instance.GetTeamId(l) == winningTeamId)
			{
				this.enemyPlusOne[(playerId < l) ? (l - 1) : l].transform.DOScale(Vector3.zero, 0.2f);
			}
		}
		yield return new WaitForSeconds(0.2f);
		this.playerScore.text = this.scores[playerId].ToString();
		if (this.scores.Length >= 2)
		{
			for (int m = 0; m < 4; m++)
			{
				if (ClientInstance.playerInstances.ContainsKey(m) && playerId != m)
				{
					this.enemyScore[(playerId < m) ? (m - 1) : m].text = this.scores[m].ToString();
				}
			}
		}
		this.selfPlusOne.transform.localScale = Vector3.zero;
		this.enemyPlusOne[0].transform.localScale = Vector3.zero;
		this.enemyPlusOne[1].transform.localScale = Vector3.zero;
		this.enemyPlusOne[2].transform.localScale = Vector3.zero;
		yield return new WaitForSeconds(1.25f);
		SoundManager.Instance.PlaySound(this.swooshClip[1]);
		this.nextRoundImageOne.DOMove(this.nextRoundImageOneRestPos.position, this.tweenTime, false).SetEase(Ease.OutSine);
		this.nextRoundImageTwo.DOMove(this.nextRoundImageTwoRestPos.position, this.tweenTime, false).SetEase(Ease.OutSine);
		this.nextRoundImageThree.DOMove(this.nextRoundImageThreeRestPos.position, this.tweenTime, false).SetEase(Ease.OutSine);
		this.nextRoundImageFour.DOMove(this.nextRoundImageFourRestPos.position, this.tweenTime, false).SetEase(Ease.OutSine);
		this.nextRoundImageFive.DOMove(this.nextRoundImageFiveRestPos.position, this.tweenTime, false).SetEase(Ease.OutSine);
		this.nextRoundImageSix.DOMove(this.nextRoundImageSixRestPos.position, this.tweenTime, false).SetEase(Ease.OutSine);
		yield return new WaitForSeconds(1f);
		this.container.transform.localScale = Vector3.zero;
		this.background.transform.localScale = Vector3.zero;
		SceneMotor.Instance.ShowLoadingScreen();
		PauseManager.Instance.onEndRoundScreen = false;
		yield break;
	}

	// Token: 0x06000DB4 RID: 3508 RVA: 0x0005C148 File Offset: 0x0005A348
	private void DynamicLoading(int playerId)
	{
		switch (playerId)
		{
		case 0:
			if (!ClientInstance.playerInstances.ContainsKey(1))
			{
				this.nextRoundImageFour.transform.localScale = Vector3.zero;
			}
			if (!ClientInstance.playerInstances.ContainsKey(2))
			{
				this.nextRoundImageFive.transform.localScale = Vector3.zero;
			}
			if (!ClientInstance.playerInstances.ContainsKey(3))
			{
				this.nextRoundImageSix.transform.localScale = Vector3.zero;
			}
			if (ClientInstance.playerInstances.ContainsKey(1))
			{
				this.nextRoundImageFour.transform.localScale = Vector3.one;
			}
			if (ClientInstance.playerInstances.ContainsKey(2))
			{
				this.nextRoundImageFive.transform.localScale = Vector3.one;
			}
			if (ClientInstance.playerInstances.ContainsKey(3))
			{
				this.nextRoundImageSix.transform.localScale = Vector3.one;
				return;
			}
			break;
		case 1:
			if (!ClientInstance.playerInstances.ContainsKey(0))
			{
				this.nextRoundImageFour.transform.localScale = Vector3.zero;
			}
			if (!ClientInstance.playerInstances.ContainsKey(2))
			{
				this.nextRoundImageFive.transform.localScale = Vector3.zero;
			}
			if (!ClientInstance.playerInstances.ContainsKey(3))
			{
				this.nextRoundImageSix.transform.localScale = Vector3.zero;
			}
			if (ClientInstance.playerInstances.ContainsKey(0))
			{
				this.nextRoundImageFour.transform.localScale = Vector3.one;
			}
			if (ClientInstance.playerInstances.ContainsKey(2))
			{
				this.nextRoundImageFive.transform.localScale = Vector3.one;
			}
			if (ClientInstance.playerInstances.ContainsKey(3))
			{
				this.nextRoundImageSix.transform.localScale = Vector3.one;
				return;
			}
			break;
		case 2:
			if (!ClientInstance.playerInstances.ContainsKey(0))
			{
				this.nextRoundImageFour.transform.localScale = Vector3.zero;
			}
			if (!ClientInstance.playerInstances.ContainsKey(1))
			{
				this.nextRoundImageFive.transform.localScale = Vector3.zero;
			}
			if (!ClientInstance.playerInstances.ContainsKey(3))
			{
				this.nextRoundImageSix.transform.localScale = Vector3.zero;
			}
			if (ClientInstance.playerInstances.ContainsKey(0))
			{
				this.nextRoundImageFour.transform.localScale = Vector3.one;
			}
			if (ClientInstance.playerInstances.ContainsKey(1))
			{
				this.nextRoundImageFive.transform.localScale = Vector3.one;
			}
			if (ClientInstance.playerInstances.ContainsKey(3))
			{
				this.nextRoundImageSix.transform.localScale = Vector3.one;
				return;
			}
			break;
		case 3:
			if (!ClientInstance.playerInstances.ContainsKey(0))
			{
				this.nextRoundImageFour.transform.localScale = Vector3.zero;
			}
			if (!ClientInstance.playerInstances.ContainsKey(1))
			{
				this.nextRoundImageFive.transform.localScale = Vector3.zero;
			}
			if (!ClientInstance.playerInstances.ContainsKey(2))
			{
				this.nextRoundImageSix.transform.localScale = Vector3.zero;
			}
			if (ClientInstance.playerInstances.ContainsKey(0))
			{
				this.nextRoundImageFour.transform.localScale = Vector3.one;
			}
			if (ClientInstance.playerInstances.ContainsKey(1))
			{
				this.nextRoundImageFive.transform.localScale = Vector3.one;
			}
			if (ClientInstance.playerInstances.ContainsKey(2))
			{
				this.nextRoundImageSix.transform.localScale = Vector3.one;
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x06000DB6 RID: 3510 RVA: 0x0005C4E0 File Offset: 0x0005A6E0
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_RoundManager_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_RoundManager_Assembly-CSharp.dll = true;
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_CmdEndRound_3316948804));
		base.RegisterObserversRpc(1U, new ClientRpcDelegate(this.RpcReader___Observers_EndRoundObservers_3316948804));
	}

	// Token: 0x06000DB7 RID: 3511 RVA: 0x0005C52C File Offset: 0x0005A72C
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_RoundManager_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_RoundManager_Assembly-CSharp.dll = true;
	}

	// Token: 0x06000DB8 RID: 3512 RVA: 0x0005C53F File Offset: 0x0005A73F
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000DB9 RID: 3513 RVA: 0x0005C550 File Offset: 0x0005A750
	private void RpcWriter___Server_CmdEndRound_3316948804(int winningTeamId)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteInt32(winningTeamId, AutoPackType.Packed);
		base.SendServerRpc(0U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000DBA RID: 3514 RVA: 0x0005C5FC File Offset: 0x0005A7FC
	public void RpcLogic___CmdEndRound_3316948804(int winningTeamId)
	{
		this.EndRoundObservers(winningTeamId);
	}

	// Token: 0x06000DBB RID: 3515 RVA: 0x0005C608 File Offset: 0x0005A808
	private void RpcReader___Server_CmdEndRound_3316948804(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		int winningTeamId = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___CmdEndRound_3316948804(winningTeamId);
	}

	// Token: 0x06000DBC RID: 3516 RVA: 0x0005C640 File Offset: 0x0005A840
	private void RpcWriter___Observers_EndRoundObservers_3316948804(int winningTeamId)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteInt32(winningTeamId, AutoPackType.Packed);
		base.SendObserversRpc(1U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000DBD RID: 3517 RVA: 0x0005C6FB File Offset: 0x0005A8FB
	public void RpcLogic___EndRoundObservers_3316948804(int winningTeamId)
	{
		this.NextRoundCall(LobbyController.Instance.LocalPlayerController.PlayerId, ScoreManager.Instance.GetTeamId(LobbyController.Instance.LocalPlayerController.PlayerId) == winningTeamId, winningTeamId);
	}

	// Token: 0x06000DBE RID: 3518 RVA: 0x0005C730 File Offset: 0x0005A930
	private void RpcReader___Observers_EndRoundObservers_3316948804(PooledReader PooledReader0, Channel channel)
	{
		int winningTeamId = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___EndRoundObservers_3316948804(winningTeamId);
	}

	// Token: 0x06000DBF RID: 3519 RVA: 0x0005C768 File Offset: 0x0005A968
	public virtual void Awake___UserLogic()
	{
		RoundManager.Instance = this;
		this.selfPlusOne = GameObject.Find("SelfPlusOne");
		this.enemyPlusOne[0] = GameObject.Find("Enemy1PlusOne");
		this.enemyPlusOne[1] = GameObject.Find("Enemy2PlusOne");
		this.enemyPlusOne[2] = GameObject.Find("Enemy3PlusOne");
		this.container = GameObject.Find("--END ROUND SCREEN--");
		this.background = GameObject.Find("RoundBg");
		this.nextRoundImageOne = GameObject.Find("Score_One").transform;
		this.nextRoundImageTwo = GameObject.Find("Score_Two").transform;
		this.nextRoundImageThree = GameObject.Find("Score_Three").transform;
		this.nextRoundImageFour = GameObject.Find("Score_Four").transform;
		this.nextRoundImageFive = GameObject.Find("Score_Five").transform;
		this.nextRoundImageSix = GameObject.Find("Score_Six").transform;
		this.nextRoundImageOneRestPos = GameObject.Find("PosOneRest").transform;
		this.nextRoundImageTwoRestPos = GameObject.Find("PosTwoRest").transform;
		this.nextRoundImageThreeRestPos = GameObject.Find("PosThreeRest").transform;
		this.nextRoundImageFourRestPos = GameObject.Find("PosFourRest").transform;
		this.nextRoundImageFiveRestPos = GameObject.Find("PosFiveRest").transform;
		this.nextRoundImageSixRestPos = GameObject.Find("PosSixRest").transform;
		this.nextRoundImageOneActivePos = GameObject.Find("PosOneActive").transform;
		this.nextRoundImageTwoActivePos = GameObject.Find("PosTwoActive").transform;
		this.nextRoundImageThreeActivePos = GameObject.Find("PosThreeActive").transform;
		this.nextRoundImageFourActivePos = GameObject.Find("PosFourActive").transform;
		this.nextRoundImageFiveActivePos = GameObject.Find("PosFiveActive").transform;
		this.nextRoundImageSixActivePos = GameObject.Find("PosSixActive").transform;
		this.playerName = this.nextRoundImageThree.GetChild(0).GetComponent<TextMeshProUGUI>();
		this.enemyName[0] = this.nextRoundImageFour.GetChild(0).GetComponent<TextMeshProUGUI>();
		this.enemyName[1] = this.nextRoundImageFive.GetChild(0).GetComponent<TextMeshProUGUI>();
		this.enemyName[2] = this.nextRoundImageSix.GetChild(0).GetComponent<TextMeshProUGUI>();
		this.playerScore = GameObject.Find("LocalPlayerScore").GetComponent<TextMeshProUGUI>();
		this.enemyScore[0] = GameObject.Find("Enemy1PlayerScore").GetComponent<TextMeshProUGUI>();
		this.enemyScore[1] = GameObject.Find("Enemy2PlayerScore").GetComponent<TextMeshProUGUI>();
		this.enemyScore[2] = GameObject.Find("Enemy3PlayerScore").GetComponent<TextMeshProUGUI>();
		this.winText = this.nextRoundImageOne.GetChild(0).GetComponent<TextMeshProUGUI>();
		this.roundText = this.nextRoundImageTwo.GetChild(0).GetComponent<TextMeshProUGUI>();
	}

	// Token: 0x04000BB1 RID: 2993
	public static RoundManager Instance;

	// Token: 0x04000BB2 RID: 2994
	public string[] names;

	// Token: 0x04000BB3 RID: 2995
	public int[] scores;

	// Token: 0x04000BB4 RID: 2996
	public ClientInstance[] players;

	// Token: 0x04000BB5 RID: 2997
	[SerializeField]
	private float tweenTime = 0.75f;

	// Token: 0x04000BB6 RID: 2998
	[SerializeField]
	public AudioClip[] swooshClip;

	// Token: 0x04000BB7 RID: 2999
	[SerializeField]
	private AudioClip winClip;

	// Token: 0x04000BB8 RID: 3000
	[SerializeField]
	private AudioClip loseClip;

	// Token: 0x04000BB9 RID: 3001
	[SerializeField]
	private AudioClip plusOneClip;

	// Token: 0x04000BBA RID: 3002
	[SerializeField]
	private Color winColor;

	// Token: 0x04000BBB RID: 3003
	[SerializeField]
	private Color loseColor;

	// Token: 0x04000BBC RID: 3004
	private GameObject container;

	// Token: 0x04000BBD RID: 3005
	private GameObject background;

	// Token: 0x04000BBE RID: 3006
	private GameObject selfPlusOne;

	// Token: 0x04000BBF RID: 3007
	private GameObject[] enemyPlusOne = new GameObject[3];

	// Token: 0x04000BC0 RID: 3008
	private TextMeshProUGUI playerName;

	// Token: 0x04000BC1 RID: 3009
	private TextMeshProUGUI[] enemyName = new TextMeshProUGUI[3];

	// Token: 0x04000BC2 RID: 3010
	private TextMeshProUGUI playerScore;

	// Token: 0x04000BC3 RID: 3011
	private TextMeshProUGUI[] enemyScore = new TextMeshProUGUI[3];

	// Token: 0x04000BC4 RID: 3012
	private TextMeshProUGUI winText;

	// Token: 0x04000BC5 RID: 3013
	private TextMeshProUGUI roundText;

	// Token: 0x04000BC6 RID: 3014
	private Transform nextRoundImageOne;

	// Token: 0x04000BC7 RID: 3015
	private Transform nextRoundImageTwo;

	// Token: 0x04000BC8 RID: 3016
	private Transform nextRoundImageThree;

	// Token: 0x04000BC9 RID: 3017
	private Transform nextRoundImageFour;

	// Token: 0x04000BCA RID: 3018
	private Transform nextRoundImageFive;

	// Token: 0x04000BCB RID: 3019
	private Transform nextRoundImageSix;

	// Token: 0x04000BCC RID: 3020
	private Transform nextRoundImageOneRestPos;

	// Token: 0x04000BCD RID: 3021
	private Transform nextRoundImageOneActivePos;

	// Token: 0x04000BCE RID: 3022
	private Transform nextRoundImageTwoRestPos;

	// Token: 0x04000BCF RID: 3023
	private Transform nextRoundImageTwoActivePos;

	// Token: 0x04000BD0 RID: 3024
	private Transform nextRoundImageThreeRestPos;

	// Token: 0x04000BD1 RID: 3025
	private Transform nextRoundImageThreeActivePos;

	// Token: 0x04000BD2 RID: 3026
	private Transform nextRoundImageFourRestPos;

	// Token: 0x04000BD3 RID: 3027
	private Transform nextRoundImageFourActivePos;

	// Token: 0x04000BD4 RID: 3028
	private Transform nextRoundImageFiveRestPos;

	// Token: 0x04000BD5 RID: 3029
	private Transform nextRoundImageFiveActivePos;

	// Token: 0x04000BD6 RID: 3030
	private Transform nextRoundImageSixRestPos;

	// Token: 0x04000BD7 RID: 3031
	private Transform nextRoundImageSixActivePos;

	// Token: 0x04000BD8 RID: 3032
	public IEnumerator InterfaceSetupCoroutine;

	// Token: 0x04000BD9 RID: 3033
	private bool dll;

	// Token: 0x04000BDA RID: 3034
	private bool dll;
}
