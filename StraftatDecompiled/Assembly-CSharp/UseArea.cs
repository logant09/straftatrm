using System;
using UnityEngine;

// Token: 0x0200017B RID: 379
public class UseArea : MonoBehaviour
{
	// Token: 0x06001084 RID: 4228 RVA: 0x00069EC7 File Offset: 0x000680C7
	private void OnTriggerEnter(Collider Intruder)
	{
		if (Intruder.tag == "Player")
		{
			this.PlayerIsHere = true;
		}
	}

	// Token: 0x06001085 RID: 4229 RVA: 0x00069EE2 File Offset: 0x000680E2
	private void OnTriggerExit(Collider Intruder)
	{
		if (Intruder.tag == "Player")
		{
			this.PlayerIsHere = false;
		}
	}

	// Token: 0x06001086 RID: 4230 RVA: 0x00069EFD File Offset: 0x000680FD
	public void Use()
	{
		if (this.Glass && this.PlayerIsHere)
		{
			this.Glass.Shatter(Vector2.zero, this.Glass.transform.forward);
		}
	}

	// Token: 0x04000E99 RID: 3737
	private bool PlayerIsHere;

	// Token: 0x04000E9A RID: 3738
	public ShatterableGlass Glass;
}
