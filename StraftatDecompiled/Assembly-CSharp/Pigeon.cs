using System;
using System.Collections;
using FishNet.Object;
using UnityEngine;

// Token: 0x02000075 RID: 117
public class Pigeon : NetworkBehaviour
{
	// Token: 0x060004E3 RID: 1251 RVA: 0x000211BC File Offset: 0x0001F3BC
	private void Start()
	{
		this.jumpTimer = UnityEngine.Random.Range(1f, 2f);
		if (this.randomRot)
		{
			base.transform.rotation = Quaternion.Euler(0f, (float)UnityEngine.Random.Range(0, 360), 0f);
		}
		this.initPos = base.transform.position;
		base.StartCoroutine(this.UpdatePlayer());
	}

	// Token: 0x060004E4 RID: 1252 RVA: 0x0002122A File Offset: 0x0001F42A
	private IEnumerator UpdatePlayer()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("Player"))
		{
			if (gameObject.GetComponent<FirstPersonController>().IsOwner)
			{
				this.player = gameObject;
			}
		}
		yield return new WaitForSeconds(2f);
		base.StartCoroutine(this.UpdatePlayer());
		yield break;
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x00021239 File Offset: 0x0001F439
	public void Die()
	{
		UnityEngine.Object.Instantiate<GameObject>(this.dieVfx, base.transform.position, Quaternion.identity);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x00021264 File Offset: 0x0001F464
	private void Update()
	{
		if (this.player == null)
		{
			return;
		}
		this.distanceFromPlayer = Vector3.Distance(base.transform.position, this.player.transform.position);
		this.flyTimer -= Time.deltaTime;
		this.walkTimer = Mathf.Sin(Time.time) * (float)UnityEngine.Random.Range(1, 1);
		this.anim.SetBool("fly", this.fly);
		if (this.distanceFromPlayer < this.maxDistance && !this.fly)
		{
			SoundManager.Instance.PlaySound(this.flyClip);
			this.flyDir = -(this.player.transform.position - base.transform.position).normalized;
			base.transform.rotation = Quaternion.LookRotation(this.flyDir);
			this.fly = true;
			this.flyTimer = this.flyTime;
		}
		if (this.fly)
		{
			base.transform.position += new Vector3(this.flyDir.x * Time.deltaTime * this.flySpeed, this.verticalMovement * Time.deltaTime, this.flyDir.z * Time.deltaTime * this.flySpeed);
		}
		else if (this.animate)
		{
			this.jumpTimer -= Time.deltaTime;
			if (this.jumpTimer < 0.1f && this.jumpTimer > 0f)
			{
				this.value = (float)UnityEngine.Random.Range(-1, 1);
				this.jumpTimer = 0f;
			}
			if (this.jumpTimer < 0f)
			{
				base.transform.Rotate(0f, (this.value > 0f) ? (290f * Time.deltaTime) : (-290f * Time.deltaTime), 0f);
				if (this.jumpTimer > -0.2f)
				{
					base.transform.position += new Vector3(0f, 2f * Time.deltaTime, 0f);
				}
				else if (this.jumpTimer > -0.35f)
				{
					base.transform.position -= new Vector3(0f, 2f * Time.deltaTime, 0f);
				}
				else
				{
					this.jumpTimer = UnityEngine.Random.Range(2f, 8f);
				}
			}
		}
		if (this.flyTimer < 0f && Vector3.Distance(this.initPos, this.player.transform.position) > 20f)
		{
			this.fly = false;
			base.transform.position = this.initPos;
		}
	}

	// Token: 0x060004E8 RID: 1256 RVA: 0x0002159C File Offset: 0x0001F79C
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_Pigeon_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_Pigeon_Assembly-CSharp.dll = true;
	}

	// Token: 0x060004E9 RID: 1257 RVA: 0x000215AF File Offset: 0x0001F7AF
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_Pigeon_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_Pigeon_Assembly-CSharp.dll = true;
	}

	// Token: 0x060004EA RID: 1258 RVA: 0x000215C2 File Offset: 0x0001F7C2
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060004EB RID: 1259 RVA: 0x000215C2 File Offset: 0x0001F7C2
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x060004EC RID: 1260 RVA: 0x000023BA File Offset: 0x000005BA
	public virtual void Awake___UserLogic()
	{
	}

	// Token: 0x040004EF RID: 1263
	[SerializeField]
	private GameObject dieVfx;

	// Token: 0x040004F0 RID: 1264
	[SerializeField]
	private float distanceFromPlayer;

	// Token: 0x040004F1 RID: 1265
	[SerializeField]
	private float maxDistance = 5f;

	// Token: 0x040004F2 RID: 1266
	[SerializeField]
	private float flyTime = 20f;

	// Token: 0x040004F3 RID: 1267
	[SerializeField]
	private float flySpeed = 2f;

	// Token: 0x040004F4 RID: 1268
	[SerializeField]
	private float verticalMovement = 1f;

	// Token: 0x040004F5 RID: 1269
	[SerializeField]
	private float flyTimer;

	// Token: 0x040004F6 RID: 1270
	[SerializeField]
	private bool randomRot = true;

	// Token: 0x040004F7 RID: 1271
	[SerializeField]
	private bool animate = true;

	// Token: 0x040004F8 RID: 1272
	[SerializeField]
	private Animator anim;

	// Token: 0x040004F9 RID: 1273
	private GameManager gameManager;

	// Token: 0x040004FA RID: 1274
	private float walkTimer;

	// Token: 0x040004FB RID: 1275
	private bool fly;

	// Token: 0x040004FC RID: 1276
	private bool walk;

	// Token: 0x040004FD RID: 1277
	private Vector3 initPos;

	// Token: 0x040004FE RID: 1278
	private Vector3 flyDir;

	// Token: 0x040004FF RID: 1279
	private Vector3 rotation;

	// Token: 0x04000500 RID: 1280
	private GameObject player;

	// Token: 0x04000501 RID: 1281
	[SerializeField]
	private float jumpTimer = 3f;

	// Token: 0x04000502 RID: 1282
	private float value;

	// Token: 0x04000503 RID: 1283
	[SerializeField]
	private AudioClip flyClip;

	// Token: 0x04000504 RID: 1284
	private bool dll;

	// Token: 0x04000505 RID: 1285
	private bool dll;
}
