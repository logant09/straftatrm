using System;
using UnityEngine;

// Token: 0x02000095 RID: 149
public class MeleeChildCollision : MonoBehaviour
{
	// Token: 0x06000615 RID: 1557 RVA: 0x000268D1 File Offset: 0x00024AD1
	private void Update()
	{
		if (base.gameObject.layer != 21)
		{
			base.gameObject.layer = 21;
		}
		if (this.trailObject != null)
		{
			this.trailObject.SetActive(this.canHit);
		}
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x00026910 File Offset: 0x00024B10
	private void OnCollisionEnter(Collision collision)
	{
		if (this.weaponScript.gameObject.layer == 7)
		{
			return;
		}
		if (this.behaviour.rootObject != null && collision.transform.root == this.behaviour.rootObject.transform)
		{
			return;
		}
		if (collision.transform.tag == "ShatterableGlass" && this.canHitEnvi)
		{
			this.weaponScript.BounceHolder();
			this.weaponScript.BreakGlassServer(collision.contacts[0].point, -collision.contacts[0].normal, collision.transform.gameObject);
			UnityEngine.Object.Instantiate<GameObject>(this.hitVFX, collision.contacts[0].point, Quaternion.LookRotation(collision.contacts[0].normal));
			base.GetComponentInParent<AudioSource>().PlayOneShot(this.hitSFX);
		}
		this.hitsCounter++;
		if (this.canHit)
		{
			if (collision.transform.GetComponentInParent<PlayerHealth>() != null)
			{
				this.weaponScript.HitServer(collision.transform.GetComponentInParent<PlayerHealth>(), collision.contacts[0].point, collision.contacts[0].normal, collision.transform.gameObject.name);
				if (this.hitsCounter >= this.weaponScript.hitsAmount)
				{
					this.canHit = false;
				}
			}
			if (collision.transform.gameObject.layer == LayerMask.NameToLayer("Ragdoll"))
			{
				Rigidbody[] componentsInChildren = collision.transform.root.GetComponentsInChildren<Rigidbody>();
				UnityEngine.Object.Instantiate<GameObject>(this.weaponScript.bodyImpact, collision.contacts[0].point, Quaternion.LookRotation(collision.contacts[0].normal));
				UnityEngine.Object.Instantiate<GameObject>(this.weaponScript.bloodSplatter, collision.contacts[0].point, Quaternion.LookRotation(collision.contacts[0].normal));
				Rigidbody[] array = componentsInChildren;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].AddExplosionForce(this.weaponScript.ragdollEjectForce, collision.contacts[0].point - this.weaponScript.rootObject.transform.forward, 100f, 1f, ForceMode.Impulse);
				}
			}
		}
		if ((collision.transform.gameObject.layer == LayerMask.NameToLayer("Default") || collision.transform.gameObject.layer == LayerMask.NameToLayer("ShootThrough") || collision.transform.gameObject.layer == LayerMask.NameToLayer("InteractEnvironment")) && this.canHitEnvi)
		{
			this.weaponScript.BounceHolder();
			this.canHitEnvi = false;
			UnityEngine.Object.Instantiate<GameObject>(this.hitVFX, collision.contacts[0].point, Quaternion.LookRotation(collision.contacts[0].normal));
			base.GetComponentInParent<AudioSource>().PlayOneShot(this.hitSFX);
		}
	}

	// Token: 0x040005DF RID: 1503
	[SerializeField]
	private MeleeWeapon weaponScript;

	// Token: 0x040005E0 RID: 1504
	[SerializeField]
	private ItemBehaviour behaviour;

	// Token: 0x040005E1 RID: 1505
	[SerializeField]
	private GameObject graphicalObject;

	// Token: 0x040005E2 RID: 1506
	[SerializeField]
	private GameObject hitVFX;

	// Token: 0x040005E3 RID: 1507
	[SerializeField]
	private GameObject trailObject;

	// Token: 0x040005E4 RID: 1508
	[SerializeField]
	private AudioClip hitSFX;

	// Token: 0x040005E5 RID: 1509
	public bool canHit;

	// Token: 0x040005E6 RID: 1510
	public bool canHitEnvi;

	// Token: 0x040005E7 RID: 1511
	private int hitsCounter;
}
