using System;
using UnityEngine;

// Token: 0x02000007 RID: 7
public class PigItem : MonoBehaviour
{
	// Token: 0x0600002D RID: 45 RVA: 0x00002F55 File Offset: 0x00001155
	private void Awake()
	{
		this.visual = base.GetComponentInChildren<SkinnedMeshRenderer>();
		this.visual.enabled = false;
	}

	// Token: 0x0600002E RID: 46 RVA: 0x00002F70 File Offset: 0x00001170
	private void Start()
	{
		Physics.IgnoreCollision(this.pigReal.GetComponent<Collider>(), base.GetComponent<Collider>());
		this.anim = base.GetComponent<Animator>();
		this.hatMesh = this.hatHeld.GetComponent<MeshRenderer>();
		this.hatMesh.enabled = false;
		this.SetDropped();
		Debug.Log("caca");
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00002FCC File Offset: 0x000011CC
	private void SetHeld()
	{
		this.pigReal.SetActive(false);
		this.visual.enabled = true;
		base.transform.localRotation = Quaternion.Euler(3.1f, 30f, 0f);
		base.transform.localPosition = new Vector3(0.15f, -0.759f, 1.199f);
		this.angerTime = UnityEngine.Random.Range(this.angerTimeMin, this.angerTimeMax);
		if (this.hatHeld.activeSelf)
		{
			this.hatMesh.enabled = true;
		}
		this.held = true;
	}

	// Token: 0x06000030 RID: 48 RVA: 0x00003068 File Offset: 0x00001268
	private void SetDropped()
	{
		Rigidbody rigidbody;
		if (base.TryGetComponent<Rigidbody>(out rigidbody))
		{
			rigidbody.isKinematic = true;
		}
		this.visual.enabled = false;
		this.pigReal.transform.position = base.transform.position;
		this.pigReal.SetActive(true);
		if (this.hatHeld.activeSelf)
		{
			this.hatMesh.enabled = false;
		}
		this.held = false;
	}

	// Token: 0x06000031 RID: 49 RVA: 0x000030DC File Offset: 0x000012DC
	private void Update()
	{
		if (this.pigReal == null)
		{
			UnityEngine.Object.Destroy(this);
		}
		if (base.transform.root.CompareTag("Player"))
		{
			if (!this.held)
			{
				this.SetHeld();
				return;
			}
		}
		else if (this.held)
		{
			this.SetDropped();
		}
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00003134 File Offset: 0x00001334
	private void LateUpdate()
	{
		if (!this.held)
		{
			base.transform.position = this.pigReal.transform.position;
			return;
		}
		this.angerTimer += Time.deltaTime;
		if (this.angerTimer > this.angerTime)
		{
			this.Anger();
			this.angerTimer = 0f;
		}
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00003196 File Offset: 0x00001396
	private void Anger()
	{
		this.anim.SetTrigger("HeldAngry");
	}

	// Token: 0x0400003E RID: 62
	private SkinnedMeshRenderer visual;

	// Token: 0x0400003F RID: 63
	private Animator anim;

	// Token: 0x04000040 RID: 64
	public GameObject pigReal;

	// Token: 0x04000041 RID: 65
	public GameObject hatHeld;

	// Token: 0x04000042 RID: 66
	private MeshRenderer hatMesh;

	// Token: 0x04000043 RID: 67
	private float angerTimeMin = 3f;

	// Token: 0x04000044 RID: 68
	private float angerTimeMax = 5f;

	// Token: 0x04000045 RID: 69
	private float angerTime;

	// Token: 0x04000046 RID: 70
	private float angerTimer;

	// Token: 0x04000047 RID: 71
	private bool held;
}
