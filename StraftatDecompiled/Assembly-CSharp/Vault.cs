using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000048 RID: 72
public class Vault : MonoBehaviour
{
	// Token: 0x06000371 RID: 881 RVA: 0x0001B268 File Offset: 0x00019468
	private void Start()
	{
		this.controller = base.GetComponent<CharacterController>();
	}

	// Token: 0x06000372 RID: 882 RVA: 0x0001B276 File Offset: 0x00019476
	private void Update()
	{
		this.Vaulting();
	}

	// Token: 0x06000373 RID: 883 RVA: 0x0001B280 File Offset: 0x00019480
	private void Vaulting()
	{
		if (this.controller.isGrounded)
		{
			return;
		}
		RaycastHit raycastHit;
		if (Physics.Raycast(base.transform.position + Vector3.up, base.transform.forward, out raycastHit, 2f, this.vaultLayer) && Input.GetAxisRaw("Vertical") > 0f)
		{
			if (Vector3.Angle(raycastHit.normal, Vector3.up) < 87f || Vector3.Angle(raycastHit.normal, Vector3.up) > 93f)
			{
				return;
			}
			MonoBehaviour.print("vaultable in front");
			RaycastHit raycastHit2;
			if (Physics.Raycast(raycastHit.point + base.transform.forward + Vector3.up * this.vaultHeight, Vector3.down, out raycastHit2, this.playerHeight))
			{
				MonoBehaviour.print("found place to land");
				base.StartCoroutine(this.LerpVault(raycastHit2.point, this.lerpTime));
			}
		}
	}

	// Token: 0x06000374 RID: 884 RVA: 0x0001B38A File Offset: 0x0001958A
	private IEnumerator LerpVault(Vector3 targetPosition, float duration)
	{
		float time = 0f;
		Vector3 startPosition = base.transform.position;
		this.vaulting = true;
		while (time < duration - 0.1f)
		{
			base.transform.position = Vector3.Lerp(startPosition, targetPosition, time / duration);
			time += Time.deltaTime;
			if (base.GetComponent<CharacterController>().velocity.magnitude == 0f)
			{
				break;
			}
			yield return null;
		}
		this.vaulting = false;
		yield break;
	}

	// Token: 0x06000375 RID: 885 RVA: 0x0001B3A8 File Offset: 0x000195A8
	private Vector3 Caca(Vector3 vector3, int decimalPlaces)
	{
		float num = 1f;
		for (int i = 0; i < decimalPlaces; i++)
		{
			num *= 10f;
		}
		return new Vector3(Mathf.Round(vector3.x * num) / num, Mathf.Round(vector3.y * num) / num, Mathf.Round(vector3.z * num) / num);
	}

	// Token: 0x040003CD RID: 973
	[SerializeField]
	private float lerpTime = 0.4f;

	// Token: 0x040003CE RID: 974
	[SerializeField]
	private float vaultHeight = 1f;

	// Token: 0x040003CF RID: 975
	[SerializeField]
	private LayerMask vaultLayer;

	// Token: 0x040003D0 RID: 976
	public bool vaulting;

	// Token: 0x040003D1 RID: 977
	public Transform cam;

	// Token: 0x040003D2 RID: 978
	private float playerHeight = 4f;

	// Token: 0x040003D3 RID: 979
	private float playerRadius = 0.5f;

	// Token: 0x040003D4 RID: 980
	private CharacterController controller;
}
