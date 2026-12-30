using System;
using FishNet;
using UnityEngine;

// Token: 0x0200009B RID: 155
public class BumpBullet : MonoBehaviour
{
	// Token: 0x060006B6 RID: 1718 RVA: 0x0002B641 File Offset: 0x00029841
	private void Awake()
	{
		this.audio = base.GetComponent<AudioSource>();
		this._gravity = this.gravityStart;
	}

	// Token: 0x060006B7 RID: 1719 RVA: 0x0002B65B File Offset: 0x0002985B
	public void Initialize(Vector3 direction, float force, float passedTime, GameObject rootObject, GameObject gun)
	{
		this._direction = direction;
		this._passedTime = passedTime;
		this._rootObject = rootObject;
		this._force = force;
		this._gun = gun;
	}

	// Token: 0x060006B8 RID: 1720 RVA: 0x0002B682 File Offset: 0x00029882
	private void Update()
	{
		this.Move();
		this.HandleCollision();
	}

	// Token: 0x060006B9 RID: 1721 RVA: 0x0002B690 File Offset: 0x00029890
	private void Move()
	{
		float deltaTime = Time.deltaTime;
		float num = 0f;
		if (this._passedTime > 0f)
		{
			float num2 = this._passedTime * 0.08f;
			this._passedTime -= num2;
			if (this._passedTime <= deltaTime / 2f)
			{
				num2 += this._passedTime;
				this._passedTime = 0f;
			}
			num = num2;
		}
		if (this.useGravity)
		{
			this._gravity += this.gravity * Time.deltaTime;
		}
		if (this.usePhysics)
		{
			this._force -= this.friction * Time.deltaTime;
		}
		base.transform.position += this._direction * ((this.usePhysics ? this._force : this.MOVE_RATE) * (deltaTime + num));
		if (this.useGravity)
		{
			base.transform.position -= Vector3.up * (this._gravity * (deltaTime + num));
		}
	}

	// Token: 0x060006BA RID: 1722 RVA: 0x0002B7A8 File Offset: 0x000299A8
	private void HandleCollision()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.radius, this.playerLayer);
		if (array.Length != 0)
		{
			bool flag = false;
			for (int i = 0; i < array.Length; i++)
			{
				flag = (array[i].gameObject == this._gun);
			}
			bool flag2 = false;
			for (int j = 0; j < array.Length; j++)
			{
				flag2 = (array[j].gameObject == this._rootObject);
			}
			if (InstanceFinder.IsClient && !flag && !flag2)
			{
				SoundManager.Instance.PlaySound(this.hitClip);
				UnityEngine.Object.Instantiate<GameObject>(this.hitVfx, base.transform.position, Quaternion.identity);
			}
			if (InstanceFinder.IsServer && !flag && !flag2)
			{
				PlayerHealth componentInParent = array[0].GetComponentInParent<PlayerHealth>();
				if (componentInParent != null && componentInParent.gameObject != this._rootObject)
				{
					componentInParent.AddForce(componentInParent.transform.position - base.transform.position + Vector3.up, this.bumpForce);
				}
				Collider[] array2 = Physics.OverlapSphere(base.transform.position, this.explosionRadius, this.playerLayer);
				if (array2.Length != 0)
				{
					this.ph2 = new PlayerHealth[array2.Length];
					for (int k = 0; k < array2.Length; k++)
					{
						if (array2[k].GetComponentInParent<PlayerHealth>())
						{
							this.ph2[k] = array2[k].GetComponentInParent<PlayerHealth>();
						}
					}
					for (int l = 0; l < this.ph2.Length; l++)
					{
						if (this.ph2[l] != null)
						{
							this.ph2[l].AddForce(this.ph2[l].transform.position - base.transform.position + Vector3.up, this.bumpForce);
						}
					}
				}
			}
			if (!flag && !flag2)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x04000624 RID: 1572
	private Vector3 _direction;

	// Token: 0x04000625 RID: 1573
	private float _passedTime;

	// Token: 0x04000626 RID: 1574
	[SerializeField]
	private float MOVE_RATE = 5f;

	// Token: 0x04000627 RID: 1575
	[SerializeField]
	private float radius = 0.2f;

	// Token: 0x04000628 RID: 1576
	[SerializeField]
	private float explosionRadius = 1f;

	// Token: 0x04000629 RID: 1577
	[SerializeField]
	private float bumpForce = 1f;

	// Token: 0x0400062A RID: 1578
	[SerializeField]
	private float bumpDecel = 6f;

	// Token: 0x0400062B RID: 1579
	[SerializeField]
	private LayerMask playerLayer;

	// Token: 0x0400062C RID: 1580
	[SerializeField]
	private AudioClip hitClip;

	// Token: 0x0400062D RID: 1581
	[SerializeField]
	private GameObject hitVfx;

	// Token: 0x0400062E RID: 1582
	private GameObject _rootObject;

	// Token: 0x0400062F RID: 1583
	private AudioSource audio;

	// Token: 0x04000630 RID: 1584
	[SerializeField]
	private bool useGravity;

	// Token: 0x04000631 RID: 1585
	[SerializeField]
	private float gravityStart;

	// Token: 0x04000632 RID: 1586
	[SerializeField]
	private float gravity;

	// Token: 0x04000633 RID: 1587
	private float _gravity;

	// Token: 0x04000634 RID: 1588
	[SerializeField]
	private bool usePhysics;

	// Token: 0x04000635 RID: 1589
	[SerializeField]
	private float friction;

	// Token: 0x04000636 RID: 1590
	private float _force;

	// Token: 0x04000637 RID: 1591
	private GameObject _gun;

	// Token: 0x04000638 RID: 1592
	private PlayerHealth[] ph2;
}
