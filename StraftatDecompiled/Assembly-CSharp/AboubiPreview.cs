using System;
using FishNet.Object;
using UnityEngine;

// Token: 0x0200004B RID: 75
public class AboubiPreview : MonoBehaviour
{
	// Token: 0x0600037F RID: 895 RVA: 0x0001B54C File Offset: 0x0001974C
	private void Awake()
	{
		if (AboubiPreview.Instance == null)
		{
			AboubiPreview.Instance = this;
		}
	}

	// Token: 0x06000380 RID: 896 RVA: 0x0001B564 File Offset: 0x00019764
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

	// Token: 0x06000381 RID: 897 RVA: 0x0001B6FC File Offset: 0x000198FC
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

	// Token: 0x06000382 RID: 898 RVA: 0x0001B77C File Offset: 0x0001997C
	private void Update()
	{
		base.transform.Rotate(0f, this.rotateSpeed * Time.deltaTime, 0f);
	}

	// Token: 0x040003DE RID: 990
	public static AboubiPreview Instance;

	// Token: 0x040003DF RID: 991
	[SerializeField]
	private float rotateSpeed = 20f;

	// Token: 0x040003E0 RID: 992
	[SerializeField]
	private GameObject[] meshesToChange;

	// Token: 0x040003E1 RID: 993
	[SerializeField]
	private Transform hatToWearPosition;

	// Token: 0x040003E2 RID: 994
	private GameObject currentHat;

	// Token: 0x040003E3 RID: 995
	private GameObject currentCig;
}
