using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x020001AF RID: 431
public class GunsMenu : MonoBehaviour
{
	// Token: 0x0600115F RID: 4447 RVA: 0x0006F527 File Offset: 0x0006D727
	private void Start()
	{
		this.Guns[0].SetActive(true);
	}

	// Token: 0x06001160 RID: 4448 RVA: 0x0006F538 File Offset: 0x0006D738
	public void NextGun()
	{
		this.Guns[this.currentGun].SetActive(false);
		this.currentGun++;
		if (this.currentGun >= this.Guns.Length)
		{
			this.currentGun = 0;
		}
		this.Guns[this.currentGun].SetActive(true);
	}

	// Token: 0x06001161 RID: 4449 RVA: 0x0006F590 File Offset: 0x0006D790
	public void PreviousGun()
	{
		this.Guns[this.currentGun].SetActive(false);
		this.currentGun--;
		if (this.currentGun < 0)
		{
			this.currentGun = this.Guns.Length - 1;
		}
		this.Guns[this.currentGun].SetActive(true);
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x0006F5EC File Offset: 0x0006D7EC
	private void Update()
	{
		if ((Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject()) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began && !EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId)))
		{
			this.Buttons.SetActive(false);
			return;
		}
		if (Input.touchCount == 0 && !Input.GetMouseButton(0))
		{
			this.Buttons.SetActive(true);
		}
	}

	// Token: 0x04000FAA RID: 4010
	public GameObject Buttons;

	// Token: 0x04000FAB RID: 4011
	public GameObject[] Guns;

	// Token: 0x04000FAC RID: 4012
	private int currentGun;
}
