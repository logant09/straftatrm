using System;
using System.Collections;
using DG.Tweening;
using FishNet.Object;
using UnityEngine;

// Token: 0x0200004C RID: 76
public class AboubiPreviewLobby : MonoBehaviour
{
	// Token: 0x06000384 RID: 900 RVA: 0x0001B7B2 File Offset: 0x000199B2
	private void Start()
	{
		this.steamLobbyScript = SteamLobby.Instance;
		this.initialPosition = base.transform.position;
		this.initialDirection = base.transform.forward;
	}

	// Token: 0x06000385 RID: 901 RVA: 0x0001B7E4 File Offset: 0x000199E4
	public void ChangeDress(GameObject hat, Material mat, GameObject cig)
	{
		if (hat != null)
		{
			if (this.currentHat != null)
			{
				UnityEngine.Object.Destroy(this.currentHat);
			}
			this.currentHat = UnityEngine.Object.Instantiate<GameObject>(hat, this.hatToWearPosition.position, this.hatToWearPosition.rotation, this.hatToWearPosition);
			this.currentHat.AddComponent<HatPosition>();
			this.currentHat.GetComponent<HatPosition>().reference = this.hatToWearPosition;
			this.currentHat.transform.localPosition = Vector3.zero;
			UnityEngine.Object.Destroy(this.currentHat.GetComponent<NetworkObject>());
			this.currentHat.SetActive(true);
			this.SetGameLayerRecursive(this.currentHat, 23);
		}
		if (cig != null)
		{
			if (this.currentCig != null)
			{
				UnityEngine.Object.Destroy(this.currentCig);
			}
			this.currentCig = UnityEngine.Object.Instantiate<GameObject>(cig, this.hatToWearPosition.position, this.hatToWearPosition.rotation, this.hatToWearPosition);
			this.currentCig.AddComponent<HatPosition>();
			this.currentCig.GetComponent<HatPosition>().reference = this.hatToWearPosition;
			this.currentCig.transform.localPosition = Vector3.zero;
			UnityEngine.Object.Destroy(this.currentCig.GetComponent<NetworkObject>());
			this.currentCig.SetActive(true);
			this.SetGameLayerRecursive(this.currentCig, 23);
		}
		if (mat != null)
		{
			GameObject[] array = this.meshesToChange;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].GetComponent<SkinnedMeshRenderer>().material = mat;
			}
		}
	}

	// Token: 0x06000386 RID: 902 RVA: 0x0001B97C File Offset: 0x00019B7C
	private void SetGameLayerRecursive(GameObject _go, int _layer)
	{
		_go.layer = _layer;
		foreach (object obj in _go.transform)
		{
			Transform transform = (Transform)obj;
			transform.gameObject.layer = _layer;
			if (transform.GetComponentInChildren<Transform>() != null)
			{
				this.SetGameLayerRecursive(transform.gameObject, _layer);
			}
		}
	}

	// Token: 0x06000387 RID: 903 RVA: 0x0001B9FC File Offset: 0x00019BFC
	private void Update()
	{
		if (this.isRunning)
		{
			base.transform.forward = -Vector3.forward;
		}
		else
		{
			base.transform.Rotate(0f, this.rotateSpeed * Time.deltaTime, 0f);
		}
		if (this.parentObj == null && this.previewObject.activeSelf)
		{
			this.previewObject.SetActive(false);
		}
		if (!this.meshesToChange[0].GetComponent<SkinnedMeshRenderer>().enabled)
		{
			GameObject[] array = this.meshesToChange;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].GetComponent<SkinnedMeshRenderer>().enabled = true;
			}
		}
	}

	// Token: 0x06000388 RID: 904 RVA: 0x0001BAA7 File Offset: 0x00019CA7
	public IEnumerator RunIntoLobby()
	{
		this.isRunning = true;
		base.transform.position = this.initialPosition + Vector3.forward * 6f;
		base.transform.DOMove(this.initialPosition, 1f, false);
		yield return new WaitForSeconds(1f);
		this.isRunning = false;
		yield break;
	}

	// Token: 0x040003E4 RID: 996
	[SerializeField]
	private float rotateSpeed = 20f;

	// Token: 0x040003E5 RID: 997
	[SerializeField]
	public GameObject previewObject;

	// Token: 0x040003E6 RID: 998
	[SerializeField]
	private GameObject[] meshesToChange;

	// Token: 0x040003E7 RID: 999
	[SerializeField]
	private Transform hatToWearPosition;

	// Token: 0x040003E8 RID: 1000
	private GameObject currentHat;

	// Token: 0x040003E9 RID: 1001
	private GameObject currentCig;

	// Token: 0x040003EA RID: 1002
	private SteamLobby steamLobbyScript;

	// Token: 0x040003EB RID: 1003
	public GameObject parentObj;

	// Token: 0x040003EC RID: 1004
	private Vector3 initialPosition;

	// Token: 0x040003ED RID: 1005
	private Vector3 initialDirection;

	// Token: 0x040003EE RID: 1006
	private bool isRunning;
}
