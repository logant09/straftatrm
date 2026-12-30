using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x0200010D RID: 269
public class PlaylistInstance : MonoBehaviour
{
	// Token: 0x06000D46 RID: 3398 RVA: 0x0005A53D File Offset: 0x0005873D
	private void Start()
	{
		this.text.text = this.name;
		this.nameInputField = base.GetComponentInChildren<TMP_InputField>();
	}

	// Token: 0x06000D47 RID: 3399 RVA: 0x0005A55C File Offset: 0x0005875C
	public void DeletePlaylist()
	{
		UnityEngine.Object.Destroy(base.gameObject);
		MapsManager.Instance.RemovePlaylist(this.index);
	}

	// Token: 0x06000D48 RID: 3400 RVA: 0x0005A579 File Offset: 0x00058779
	public void OpenPlaylist()
	{
		MapsManager.Instance.PopulateMapsFromPlayList(this.index);
		MapsManager.Instance.currentPlaylistText.text = this.name;
		MapsManager.Instance.selectedPlaylistIndex = this.index;
	}

	// Token: 0x06000D49 RID: 3401 RVA: 0x0005A5B0 File Offset: 0x000587B0
	public void DuplicatePlaylist()
	{
		MapsManager.Instance.DupePlaylist(this.index);
	}

	// Token: 0x06000D4A RID: 3402 RVA: 0x0005A5C2 File Offset: 0x000587C2
	public void RenamePlaylist()
	{
		if (EventSystem.current.currentSelectedGameObject == this.nameInputField)
		{
			EventSystem.current.SetSelectedGameObject(null);
			return;
		}
		this.nameInputField.Select();
	}

	// Token: 0x06000D4B RID: 3403 RVA: 0x0005A5F2 File Offset: 0x000587F2
	public void UpdateName(TMP_InputField field)
	{
		if (field.text != "")
		{
			this.name = field.text;
			MapsManager.Instance.Playlists[this.index].Name = this.name;
		}
	}

	// Token: 0x06000D4C RID: 3404 RVA: 0x0005A632 File Offset: 0x00058832
	public void OnSelect(TMP_InputField input)
	{
		this.temptext = this.name;
		this.text.text = "";
	}

	// Token: 0x06000D4D RID: 3405 RVA: 0x0005A650 File Offset: 0x00058850
	public void OnDeselect(TMP_InputField input)
	{
		this.text.text = this.temptext;
	}

	// Token: 0x04000B52 RID: 2898
	public new string name;

	// Token: 0x04000B53 RID: 2899
	public int index;

	// Token: 0x04000B54 RID: 2900
	[SerializeField]
	private TextMeshProUGUI text;

	// Token: 0x04000B55 RID: 2901
	[SerializeField]
	private Color selectedColor;

	// Token: 0x04000B56 RID: 2902
	[SerializeField]
	private Color deselectedColor;

	// Token: 0x04000B57 RID: 2903
	[SerializeField]
	private TMP_InputField nameInputField;

	// Token: 0x04000B58 RID: 2904
	public Button button;

	// Token: 0x04000B59 RID: 2905
	private string temptext;
}
