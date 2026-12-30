using System;
using UnityEngine;

// Token: 0x02000084 RID: 132
[RequireComponent(typeof(Collider))]
public abstract class StraftatTriggerZone : MonoBehaviour
{
	// Token: 0x06000576 RID: 1398 RVA: 0x00023B20 File Offset: 0x00021D20
	protected virtual void Awake()
	{
		this.Collider = base.GetComponent<Collider>();
		MeshCollider meshCollider = this.Collider as MeshCollider;
		if (meshCollider != null)
		{
			meshCollider.convex = true;
		}
		this.Collider.isTrigger = true;
	}

	// Token: 0x06000577 RID: 1399 RVA: 0x00023B5C File Offset: 0x00021D5C
	private void OnTriggerEnter(Collider other)
	{
		FirstPersonController component = other.GetComponent<FirstPersonController>();
		if (component != null)
		{
			this.OnPlayerEnter(component);
			return;
		}
		PhysicsProp component2 = other.GetComponent<PhysicsProp>();
		if (component2 != null)
		{
			this.OnPhysicsPropEnter(component2);
			return;
		}
	}

	// Token: 0x06000578 RID: 1400 RVA: 0x00023B9C File Offset: 0x00021D9C
	private void OnTriggerExit(Collider other)
	{
		FirstPersonController component = other.GetComponent<FirstPersonController>();
		if (component != null)
		{
			this.OnPlayerExit(component);
			return;
		}
		PhysicsProp component2 = other.GetComponent<PhysicsProp>();
		if (component2 != null)
		{
			this.OnPhysicsPropExit(component2);
			return;
		}
	}

	// Token: 0x06000579 RID: 1401 RVA: 0x00023BDC File Offset: 0x00021DDC
	private void OnTriggerStay(Collider other)
	{
		FirstPersonController component = other.GetComponent<FirstPersonController>();
		if (component != null)
		{
			this.OnPlayerStay(component);
			return;
		}
		PhysicsProp component2 = other.GetComponent<PhysicsProp>();
		if (component2 != null)
		{
			this.OnPhysicsPropStay(component2);
			return;
		}
	}

	// Token: 0x0600057A RID: 1402 RVA: 0x000023BA File Offset: 0x000005BA
	protected virtual void OnPlayerEnter(FirstPersonController player)
	{
	}

	// Token: 0x0600057B RID: 1403 RVA: 0x000023BA File Offset: 0x000005BA
	protected virtual void OnPlayerExit(FirstPersonController player)
	{
	}

	// Token: 0x0600057C RID: 1404 RVA: 0x000023BA File Offset: 0x000005BA
	protected virtual void OnPlayerStay(FirstPersonController player)
	{
	}

	// Token: 0x0600057D RID: 1405 RVA: 0x000023BA File Offset: 0x000005BA
	protected virtual void OnPhysicsPropEnter(PhysicsProp physicsProp)
	{
	}

	// Token: 0x0600057E RID: 1406 RVA: 0x000023BA File Offset: 0x000005BA
	protected virtual void OnPhysicsPropExit(PhysicsProp physicsProp)
	{
	}

	// Token: 0x0600057F RID: 1407 RVA: 0x000023BA File Offset: 0x000005BA
	protected virtual void OnPhysicsPropStay(PhysicsProp physicsProp)
	{
	}

	// Token: 0x04000547 RID: 1351
	private Collider Collider;
}
