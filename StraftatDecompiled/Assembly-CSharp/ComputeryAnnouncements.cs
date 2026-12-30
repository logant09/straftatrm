using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x0200000B RID: 11
public class ComputeryAnnouncements : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	// Token: 0x06000043 RID: 67 RVA: 0x000033E3 File Offset: 0x000015E3
	private void Start()
	{
		this.displayTextComponent.text = "fetching announcement...";
		base.StartCoroutine(this.FetchTextFromGitHub());
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00003402 File Offset: 0x00001602
	private IEnumerator FetchTextFromGitHub()
	{
		ComputeryAnnouncements.<FetchTextFromGitHub>d__4 <FetchTextFromGitHub>d__ = new ComputeryAnnouncements.<FetchTextFromGitHub>d__4(0);
		<FetchTextFromGitHub>d__.<>4__this = this;
		return <FetchTextFromGitHub>d__;
	}

	// Token: 0x06000045 RID: 69 RVA: 0x00003414 File Offset: 0x00001614
	public void OnPointerClick(PointerEventData pointerEventData)
	{
		if (this.displayTextComponent == null)
		{
			return;
		}
		int num = TMP_TextUtilities.FindIntersectingLink(this.displayTextComponent, Input.mousePosition, this.parentCanvas.worldCamera);
		if (num == -1)
		{
			return;
		}
		TMP_LinkInfo tmp_LinkInfo = this.displayTextComponent.textInfo.linkInfo[num];
		Uri uri;
		if (!Uri.TryCreate(tmp_LinkInfo.GetLinkID(), UriKind.Absolute, out uri) || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(uri.Host) || !string.IsNullOrEmpty(uri.UserInfo) || !uri.IsWellFormedOriginalString())
		{
			Debug.LogWarning("Blocked an invalid or non-HTTPS announcement link.");
			return;
		}
		Debug.Log("Opening Link: " + uri.AbsoluteUri);
		Application.OpenURL(uri.AbsoluteUri);
	}

	// Token: 0x0400004E RID: 78
	[Header("Configuration")]
	[Tooltip("The raw URL of the text file on GitHub")]
	public string targetUrl = "https://raw.githubusercontent.com/C0mputery/StraftatLeaderboardWhitelist/refs/heads/main/ComputeryAnnouncements.txt";

	// Token: 0x0400004F RID: 79
	[Header("UI References")]
	[Tooltip("The TextMeshPro UI component to display the text")]
	public TextMeshProUGUI displayTextComponent;

	// Token: 0x04000050 RID: 80
	[Header("Canvas Reference")]
	[Tooltip("Ttrsvegrhbdrtnjyhjnyt)")]
	public Canvas parentCanvas;
}
