using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000009 RID: 9
public class CloudflareWarpDetector : MonoBehaviour
{
	// Token: 0x06000038 RID: 56 RVA: 0x000031E8 File Offset: 0x000013E8
	private void Start()
	{
		base.StartCoroutine(this.CheckForCloudflareWarp());
	}

	// Token: 0x06000039 RID: 57 RVA: 0x000031F7 File Offset: 0x000013F7
	private IEnumerator CheckForCloudflareWarp()
	{
		using (UnityWebRequest webRequest = UnityWebRequest.Get("https://cloudflare.com/cdn-cgi/trace"))
		{
			yield return webRequest.SendWebRequest();
			UnityWebRequest.Result result = webRequest.result;
			if (result == UnityWebRequest.Result.ConnectionError || result == UnityWebRequest.Result.ProtocolError)
			{
				Debug.LogError("Error checking Cloudflare trace endpoint: " + webRequest.error);
				yield break;
			}
			using (StringReader stringReader = new StringReader(webRequest.downloadHandler.text))
			{
				bool flag = false;
				string text;
				do
				{
					text = stringReader.ReadLine();
					if (text == null)
					{
						goto IL_D8;
					}
				}
				while (!text.StartsWith("warp="));
				flag = (text != "warp=off");
				IL_D8:
				if (flag)
				{
					Debug.Log("Cloudflare WARP connection detected.");
					this.WarnPlayer();
				}
				else
				{
					Debug.Log("Standard connection detected. No WARP found.");
				}
				yield break;
			}
		}
		yield break;
		yield break;
	}

	// Token: 0x0600003A RID: 58 RVA: 0x00003206 File Offset: 0x00001406
	private void WarnPlayer()
	{
		PauseManager.Instance.ShowInfoPopup("Cloudflare WARP Detected! Cloudflare WARP seemingly breaks steams relayed connections, which causes multiplayer to not work at all. If you are using WARP, please disable it while playing the game. You can re-enable it after you are done playing.");
	}

	// Token: 0x04000049 RID: 73
	private const string TraceUrl = "https://cloudflare.com/cdn-cgi/trace";
}
