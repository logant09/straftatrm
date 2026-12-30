using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Steamworks;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020000DA RID: 218
public static class CompetitiveScore
{
	// Token: 0x06000BC4 RID: 3012 RVA: 0x00052C9C File Offset: 0x00050E9C
	public static CompetitiveScore.Match BeginMatch(CompetitiveScore.MatchSetup setup)
	{
		return CompetitiveScore.CreateEligibleMatch(setup);
	}

	// Token: 0x06000BC5 RID: 3013 RVA: 0x00052CA4 File Offset: 0x00050EA4
	public static IEnumerator LoadBlacklist()
	{
		if (CompetitiveScore.blacklistLoadState != CompetitiveScore.BlacklistLoadState.NotLoaded)
		{
			yield break;
		}
		CompetitiveScore.blacklistLoadState = CompetitiveScore.BlacklistLoadState.Loading;
		using (UnityWebRequest request = UnityWebRequest.Get("https://raw.githubusercontent.com/C0mputery/StraftatCompScoreBlacklist/main/blacklist"))
		{
			yield return request.SendWebRequest();
			if (request.result != UnityWebRequest.Result.Success)
			{
				CompetitiveScore.blacklistLoadState = CompetitiveScore.BlacklistLoadState.Failed;
				Debug.LogWarning("Competitive score: could not load the player blacklist: " + request.error);
				yield break;
			}
			string[] array = request.downloadHandler.text.Split(new char[]
			{
				'\r',
				'\n'
			}, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				ulong item;
				if (ulong.TryParse(array[i].Trim(), out item))
				{
					CompetitiveScore.blacklistedPlayers.Add(item);
				}
			}
			CompetitiveScore.blacklistLoadState = CompetitiveScore.BlacklistLoadState.Loaded;
			Debug.Log(string.Format("Competitive score: loaded {0} blacklisted player(s).", CompetitiveScore.blacklistedPlayers.Count));
		}
		UnityWebRequest request = null;
		yield break;
		yield break;
	}

	// Token: 0x06000BC6 RID: 3014 RVA: 0x00052CAC File Offset: 0x00050EAC
	public static void EndMatch(CompetitiveScore.Match match, int winningTeamId)
	{
		if (match == null)
		{
			Debug.Log("Competitive score: match end ignored because the match was not tracked at start.");
			return;
		}
		if (match.State.Ended)
		{
			Debug.Log("Competitive score: match end ignored because this match was already completed.");
			return;
		}
		match.State.Ended = true;
		if (!SteamManager.Initialized)
		{
			Debug.LogWarning("Competitive score: match not submitted because Steam is not initialized.");
			return;
		}
		CompetitiveScore.MatchState state = match.State;
		HashSet<int> hashSet = state.TeamByPlayerId.Values.ToHashSet<int>();
		if (hashSet.Count != 2 || !hashSet.Contains(winningTeamId))
		{
			Debug.LogWarning(string.Format("Competitive score: match not submitted because winning team {0} is not one of the two tracked teams ({1}).", winningTeamId, string.Join<int>(", ", hashSet)));
			return;
		}
		CompetitiveScore.activeSubmission = new CompetitiveScore.Submission
		{
			Match = state,
			WinningTeamId = winningTeamId,
			LosingTeamId = hashSet.First((int teamId) => teamId != winningTeamId),
			BoardName = ((state.Type == CompetitiveScore.MatchType.OneVsOne) ? "CompScore1v1" : "CompScore2v2")
		};
		CompetitiveScore.FindBoard(CompetitiveScore.activeSubmission);
	}

	// Token: 0x06000BC7 RID: 3015 RVA: 0x00052DB8 File Offset: 0x00050FB8
	public static int GetMatchWinner(IDictionary<int, int> pointsByTeamId, int requiredPoints)
	{
		List<KeyValuePair<int, int>> list = (from points in pointsByTeamId
		orderby points.Value descending
		select points).ToList<KeyValuePair<int, int>>();
		if (list.Count == 0 || list[0].Value < requiredPoints)
		{
			return -1;
		}
		if (list.Count > 1 && list[1].Value == list[0].Value)
		{
			return -1;
		}
		return list[0].Key;
	}

	// Token: 0x06000BC8 RID: 3016 RVA: 0x00052E48 File Offset: 0x00051048
	private static int GetRatingChangeForWinner(double winnerRating, double loserRating)
	{
		double num = 1.0 / (1.0 + Math.Pow(10.0, (loserRating - winnerRating) / 400.0));
		return (int)Math.Round(30.0 * (1.0 - num), MidpointRounding.AwayFromZero);
	}

	// Token: 0x06000BC9 RID: 3017 RVA: 0x00052EA4 File Offset: 0x000510A4
	private static CompetitiveScore.Match CreateEligibleMatch(CompetitiveScore.MatchSetup setup)
	{
		CompetitiveScore.PlayerInfo[] players = setup.Players;
		if (players == null || players.Length == 0)
		{
			return null;
		}
		int num = players.Count((CompetitiveScore.PlayerInfo player) => player.SteamId == 0UL);
		if (num > 0)
		{
			Debug.LogWarning(string.Format("Competitive score: match not tracked because {0} player(s) have no valid Steam ID.", num));
			return null;
		}
		HashSet<ulong> hashSet = (from player in players
		select player.SteamId).ToHashSet<ulong>();
		if (hashSet.Count != players.Length)
		{
			Debug.LogWarning("Competitive score: match not tracked because multiple players share a Steam ID.");
			return null;
		}
		int num2 = hashSet.Count((ulong steamId) => CompetitiveScore.blacklistedPlayers.Contains(steamId));
		if (num2 > 0)
		{
			Debug.LogWarning(string.Format("Competitive score: match not tracked because {0} player(s) are blacklisted.", num2));
			return null;
		}
		Dictionary<int, int> dictionary = (from player in players
		group player by player.TeamId).ToDictionary((IGrouping<int, CompetitiveScore.PlayerInfo> group) => group.Key, (IGrouping<int, CompetitiveScore.PlayerInfo> group) => group.Count<CompetitiveScore.PlayerInfo>());
		bool flag = players.Length == 2 && dictionary.Count == 2;
		bool flag2;
		if (setup.IsTeamsMode && players.Length == 4 && dictionary.Count == 2)
		{
			flag2 = dictionary.Values.All((int count) => count == 2);
		}
		else
		{
			flag2 = false;
		}
		bool flag3 = flag2;
		if (!flag && !flag3)
		{
			Debug.Log(string.Format("Competitive score: match not tracked because {0} players in {1} team(s) is not a rated 1v1 or 2v2.", players.Length, dictionary.Count));
			return null;
		}
		CompetitiveScore.MatchState matchState = new CompetitiveScore.MatchState();
		matchState.Type = (flag ? CompetitiveScore.MatchType.OneVsOne : CompetitiveScore.MatchType.TwoVsTwo);
		matchState.TeamByPlayerId = players.ToDictionary((CompetitiveScore.PlayerInfo player) => player.SteamId, (CompetitiveScore.PlayerInfo player) => player.TeamId);
		return new CompetitiveScore.Match(matchState);
	}

	// Token: 0x06000BCA RID: 3018 RVA: 0x000530DC File Offset: 0x000512DC
	private static void FindBoard(CompetitiveScore.Submission submission)
	{
		SteamAPICall_t hAPICall = SteamUserStats.FindOrCreateLeaderboard(submission.BoardName, ELeaderboardSortMethod.k_ELeaderboardSortMethodDescending, ELeaderboardDisplayType.k_ELeaderboardDisplayTypeNumeric);
		CompetitiveScore.findBoardResult.Set(hAPICall, delegate(LeaderboardFindResult_t result, bool ioError)
		{
			CompetitiveScore.OnBoardFound(submission, result, ioError);
		});
	}

	// Token: 0x06000BCB RID: 3019 RVA: 0x00053120 File Offset: 0x00051320
	private static void OnBoardFound(CompetitiveScore.Submission submission, LeaderboardFindResult_t result, bool ioError)
	{
		if (!CompetitiveScore.IsActive(submission) || ioError || result.m_bLeaderboardFound == 0)
		{
			CompetitiveScore.Complete(submission, false, "find leaderboard");
			return;
		}
		CSteamID[] array = (from steamId in submission.Match.TeamByPlayerId.Keys
		select new CSteamID(steamId)).ToArray<CSteamID>();
		SteamAPICall_t hAPICall = SteamUserStats.DownloadLeaderboardEntriesForUsers(result.m_hSteamLeaderboard, array, array.Length);
		CompetitiveScore.downloadScoresResult.Set(hAPICall, delegate(LeaderboardScoresDownloaded_t downloaded, bool downloadError)
		{
			CompetitiveScore.OnScoresDownloaded(submission, downloaded, downloadError);
		});
	}

	// Token: 0x06000BCC RID: 3020 RVA: 0x000531CC File Offset: 0x000513CC
	private static void OnScoresDownloaded(CompetitiveScore.Submission submission, LeaderboardScoresDownloaded_t result, bool ioError)
	{
		if (!CompetitiveScore.IsActive(submission) || ioError)
		{
			CompetitiveScore.Complete(submission, false, "download ratings");
			return;
		}
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
		for (int i = 0; i < result.m_cEntryCount; i++)
		{
			LeaderboardEntry_t leaderboardEntry_t;
			if (SteamUserStats.GetDownloadedLeaderboardEntry(result.m_hSteamLeaderboardEntries, i, out leaderboardEntry_t, null, 0))
			{
				dictionary[leaderboardEntry_t.m_steamIDUser.m_SteamID] = leaderboardEntry_t.m_nScore;
			}
		}
		ulong steamID = SteamUser.GetSteamID().m_SteamID;
		int num;
		if (!submission.Match.TeamByPlayerId.TryGetValue(steamID, out num))
		{
			CompetitiveScore.Complete(submission, false, "get local team");
			return;
		}
		double averageTeamRating = CompetitiveScore.GetAverageTeamRating(submission.Match, submission.WinningTeamId, dictionary);
		double averageTeamRating2 = CompetitiveScore.GetAverageTeamRating(submission.Match, submission.LosingTeamId, dictionary);
		int ratingChangeForWinner = CompetitiveScore.GetRatingChangeForWinner(averageTeamRating, averageTeamRating2);
		int num2 = -ratingChangeForWinner;
		int valueOrDefault = dictionary.GetValueOrDefault(steamID, 0);
		int num3 = (num == submission.WinningTeamId) ? ratingChangeForWinner : num2;
		int num4 = CompetitiveScore.ClampRating((long)valueOrDefault + (long)num3);
		Debug.Log(string.Format("Competitive score: submitting {0} update, local rating {1} -> {2} ({3}{4}).", new object[]
		{
			submission.BoardName,
			valueOrDefault,
			num4,
			(num3 >= 0) ? "+" : "",
			num3
		}));
		SteamAPICall_t hAPICall = SteamUserStats.UploadLeaderboardScore(result.m_hSteamLeaderboard, ELeaderboardUploadScoreMethod.k_ELeaderboardUploadScoreMethodForceUpdate, num4, null, 0);
		CompetitiveScore.uploadScoreResult.Set(hAPICall, delegate(LeaderboardScoreUploaded_t uploaded, bool uploadError)
		{
			CompetitiveScore.OnScoreUploaded(submission, uploaded, uploadError);
		});
	}

	// Token: 0x06000BCD RID: 3021 RVA: 0x0005337D File Offset: 0x0005157D
	private static void OnScoreUploaded(CompetitiveScore.Submission submission, LeaderboardScoreUploaded_t result, bool ioError)
	{
		CompetitiveScore.Complete(submission, !ioError && result.m_bSuccess > 0, "upload rating");
	}

	// Token: 0x06000BCE RID: 3022 RVA: 0x0005339C File Offset: 0x0005159C
	private static double GetAverageTeamRating(CompetitiveScore.MatchState match, int teamId, Dictionary<ulong, int> ratings)
	{
		return (from player in match.TeamByPlayerId
		where player.Value == teamId
		select player).Average((KeyValuePair<ulong, int> player) => ratings.GetValueOrDefault(player.Key, 0));
	}

	// Token: 0x06000BCF RID: 3023 RVA: 0x000533E5 File Offset: 0x000515E5
	private static bool IsActive(CompetitiveScore.Submission submission)
	{
		return CompetitiveScore.activeSubmission == submission;
	}

	// Token: 0x06000BD0 RID: 3024 RVA: 0x000533EF File Offset: 0x000515EF
	private static void Complete(CompetitiveScore.Submission submission, bool succeeded, string operation)
	{
		if (!CompetitiveScore.IsActive(submission))
		{
			return;
		}
		CompetitiveScore.activeSubmission = null;
		if (!succeeded)
		{
			Debug.LogWarning("Competitive score could not " + operation + ".");
		}
	}

	// Token: 0x06000BD1 RID: 3025 RVA: 0x00053418 File Offset: 0x00051618
	private static int ClampRating(long rating)
	{
		return (int)Math.Clamp(rating, -2147483648L, 2147483647L);
	}

	// Token: 0x040009C7 RID: 2503
	private const int K = 30;

	// Token: 0x040009C8 RID: 2504
	private const int D = 400;

	// Token: 0x040009C9 RID: 2505
	private const string OneVsOneBoardName = "CompScore1v1";

	// Token: 0x040009CA RID: 2506
	private const string TwoVsTwoBoardName = "CompScore2v2";

	// Token: 0x040009CB RID: 2507
	private const string CompetitiveBlacklistUrl = "https://raw.githubusercontent.com/C0mputery/StraftatCompScoreBlacklist/main/blacklist";

	// Token: 0x040009CC RID: 2508
	private static CompetitiveScore.Submission activeSubmission;

	// Token: 0x040009CD RID: 2509
	private static readonly HashSet<ulong> blacklistedPlayers = new HashSet<ulong>();

	// Token: 0x040009CE RID: 2510
	private static CompetitiveScore.BlacklistLoadState blacklistLoadState = CompetitiveScore.BlacklistLoadState.NotLoaded;

	// Token: 0x040009CF RID: 2511
	private static readonly CallResult<LeaderboardFindResult_t> findBoardResult = CallResult<LeaderboardFindResult_t>.Create(null);

	// Token: 0x040009D0 RID: 2512
	private static readonly CallResult<LeaderboardScoresDownloaded_t> downloadScoresResult = CallResult<LeaderboardScoresDownloaded_t>.Create(null);

	// Token: 0x040009D1 RID: 2513
	private static readonly CallResult<LeaderboardScoreUploaded_t> uploadScoreResult = CallResult<LeaderboardScoreUploaded_t>.Create(null);

	// Token: 0x020000DB RID: 219
	private enum BlacklistLoadState
	{
		// Token: 0x040009D3 RID: 2515
		NotLoaded,
		// Token: 0x040009D4 RID: 2516
		Loading,
		// Token: 0x040009D5 RID: 2517
		Loaded,
		// Token: 0x040009D6 RID: 2518
		Failed
	}

	// Token: 0x020000DC RID: 220
	internal enum MatchType
	{
		// Token: 0x040009D8 RID: 2520
		OneVsOne,
		// Token: 0x040009D9 RID: 2521
		TwoVsTwo
	}

	// Token: 0x020000DD RID: 221
	public struct PlayerInfo
	{
		// Token: 0x06000BD3 RID: 3027 RVA: 0x00053460 File Offset: 0x00051660
		public PlayerInfo(ulong steamId, int teamId)
		{
			this.SteamId = steamId;
			this.TeamId = teamId;
		}

		// Token: 0x040009DA RID: 2522
		public ulong SteamId;

		// Token: 0x040009DB RID: 2523
		public int TeamId;
	}

	// Token: 0x020000DE RID: 222
	public readonly struct MatchSetup
	{
		// Token: 0x06000BD4 RID: 3028 RVA: 0x00053470 File Offset: 0x00051670
		public MatchSetup(bool isTeamsMode, CompetitiveScore.PlayerInfo[] players)
		{
			this.IsTeamsMode = isTeamsMode;
			this.Players = players;
		}

		// Token: 0x040009DC RID: 2524
		public readonly bool IsTeamsMode;

		// Token: 0x040009DD RID: 2525
		public readonly CompetitiveScore.PlayerInfo[] Players;
	}

	// Token: 0x020000DF RID: 223
	public sealed class Match
	{
		// Token: 0x06000BD5 RID: 3029 RVA: 0x00053480 File Offset: 0x00051680
		internal Match(CompetitiveScore.MatchState state)
		{
			this.State = state;
		}

		// Token: 0x040009DE RID: 2526
		internal readonly CompetitiveScore.MatchState State;
	}

	// Token: 0x020000E0 RID: 224
	internal sealed class MatchState
	{
		// Token: 0x040009DF RID: 2527
		public CompetitiveScore.MatchType Type;

		// Token: 0x040009E0 RID: 2528
		public Dictionary<ulong, int> TeamByPlayerId = new Dictionary<ulong, int>();

		// Token: 0x040009E1 RID: 2529
		public bool Ended;
	}

	// Token: 0x020000E1 RID: 225
	private sealed class Submission
	{
		// Token: 0x040009E2 RID: 2530
		public CompetitiveScore.MatchState Match;

		// Token: 0x040009E3 RID: 2531
		public int WinningTeamId;

		// Token: 0x040009E4 RID: 2532
		public int LosingTeamId;

		// Token: 0x040009E5 RID: 2533
		public string BoardName;
	}
}
