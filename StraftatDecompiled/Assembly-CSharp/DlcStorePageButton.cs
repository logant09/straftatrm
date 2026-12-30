using System;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x0200014F RID: 335
public class DlcStorePageButton : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	// Token: 0x06000F72 RID: 3954 RVA: 0x00065B67 File Offset: 0x00063D67
	private void Update()
	{
		if (this.Dlc0Owned != SteamLobby.ownDlc0)
		{
			this.UpdateUI();
		}
		if (this.Dlc1Owned != SteamLobby.ownDlc1)
		{
			this.UpdateUI();
		}
	}

	// Token: 0x06000F73 RID: 3955 RVA: 0x00065B90 File Offset: 0x00063D90
	private void UpdateUI()
	{
		this.Dlc0Owned = SteamLobby.ownDlc0;
		this.Dlc1Owned = SteamLobby.ownDlc1;
		GameObject[] array;
		if (!this.Dlc0Owned)
		{
			this.notOwnedImage.SetActive(true);
			this.ownedImage.SetActive(false);
			this.ownedImage1.SetActive(false);
			this.UpdateMaterial(this.notOwnedMat);
			array = this.notOwnedObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(true);
			}
			return;
		}
		if (this.Dlc1Owned)
		{
			this.notOwnedImage.SetActive(false);
			this.ownedImage.SetActive(false);
			this.ownedImage1.SetActive(true);
			this.UpdateMaterial(this.owned1Mat);
			array = this.notOwnedObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(false);
			}
			return;
		}
		this.notOwnedImage.SetActive(false);
		this.ownedImage.SetActive(true);
		this.ownedImage1.SetActive(false);
		this.UpdateMaterial(this.ownedMat);
		array = this.notOwnedObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(false);
		}
	}

	// Token: 0x06000F74 RID: 3956 RVA: 0x00065CB0 File Offset: 0x00063EB0
	private void UpdateMaterial(Material mat)
	{
		Material[] materials = this.screen.materials;
		materials[1] = mat;
		this.screen.materials = materials;
	}

	// Token: 0x06000F75 RID: 3957 RVA: 0x00065CD9 File Offset: 0x00063ED9
	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!SteamLobby.ownDlc0)
		{
			FloatingName.Instance.nameToShow = "Get the DLC !";
			return;
		}
		if (SteamLobby.ownDlc1)
		{
			FloatingName.Instance.nameToShow = "Open the Supporter Edition Files";
			return;
		}
		FloatingName.Instance.nameToShow = "DLC Owned";
	}

	// Token: 0x06000F76 RID: 3958 RVA: 0x0001C60A File Offset: 0x0001A80A
	public void OnPointerExit(PointerEventData eventData)
	{
		FloatingName.Instance.nameToShow = "";
	}

	// Token: 0x06000F77 RID: 3959 RVA: 0x00065D18 File Offset: 0x00063F18
	public void OnClick()
	{
		if (!SteamLobby.ownDlc0)
		{
			SteamLobby.Instance.OpenDLCStorePage();
			return;
		}
		if (SteamLobby.ownDlc1)
		{
			string folderPath = Path.Combine(Path.GetFullPath(Path.Combine(Path.GetFullPath(Application.dataPath), "..")), "Straftat_SupporterEdition");
			this.OpenSpecificFolder(folderPath);
			return;
		}
		SteamLobby.Instance.OpenSupporterDLCStorePage();
	}

	// Token: 0x06000F78 RID: 3960 RVA: 0x00065D74 File Offset: 0x00063F74
	private void OpenSpecificFolder(string folderPath)
	{
		if (Directory.Exists(folderPath))
		{
			Process.Start(folderPath);
			return;
		}
		PauseManager.Instance.ShowInfoPopup("Could not find the folder:\n" + folderPath);
	}

	// Token: 0x04000DC0 RID: 3520
	[SerializeField]
	private GameObject notOwnedImage;

	// Token: 0x04000DC1 RID: 3521
	[SerializeField]
	private GameObject[] notOwnedObjects;

	// Token: 0x04000DC2 RID: 3522
	[SerializeField]
	private GameObject ownedImage;

	// Token: 0x04000DC3 RID: 3523
	[SerializeField]
	private GameObject ownedImage1;

	// Token: 0x04000DC4 RID: 3524
	[SerializeField]
	private MeshRenderer screen;

	// Token: 0x04000DC5 RID: 3525
	[SerializeField]
	private Material notOwnedMat;

	// Token: 0x04000DC6 RID: 3526
	[SerializeField]
	private Material ownedMat;

	// Token: 0x04000DC7 RID: 3527
	[SerializeField]
	private Material owned1Mat;

	// Token: 0x04000DC8 RID: 3528
	private bool Dlc0Owned;

	// Token: 0x04000DC9 RID: 3529
	private bool Dlc1Owned;
}
