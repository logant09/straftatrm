using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000194 RID: 404
public class WFX_Demo_New : MonoBehaviour
{
	// Token: 0x060010DA RID: 4314 RVA: 0x0006C83C File Offset: 0x0006AA3C
	private void Awake()
	{
		List<GameObject> list = new List<GameObject>();
		int childCount = base.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = base.transform.GetChild(i).gameObject;
			list.Add(gameObject);
		}
		list.AddRange(this.AdditionalEffects);
		this.ParticleExamples = list.ToArray();
		this.defaultCamPosition = Camera.main.transform.position;
		this.defaultCamRotation = Camera.main.transform.rotation;
		base.StartCoroutine("CheckForDeletedParticles");
		this.UpdateUI();
	}

	// Token: 0x060010DB RID: 4315 RVA: 0x0006C8D4 File Offset: 0x0006AAD4
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.LeftArrow))
		{
			this.prevParticle();
		}
		else if (Input.GetKeyDown(KeyCode.RightArrow))
		{
			this.nextParticle();
		}
		else if (Input.GetKeyDown(KeyCode.Delete))
		{
			this.destroyParticles();
		}
		if (Input.GetMouseButtonDown(0))
		{
			RaycastHit raycastHit = default(RaycastHit);
			if (this.groundCollider.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out raycastHit, 9999f))
			{
				GameObject gameObject = this.spawnParticle();
				if (!gameObject.name.StartsWith("WFX_MF"))
				{
					gameObject.transform.position = raycastHit.point + gameObject.transform.position;
				}
			}
		}
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (axis != 0f)
		{
			Camera.main.transform.Translate(Vector3.forward * ((axis < 0f) ? -1f : 1f), Space.Self);
		}
		if (Input.GetMouseButtonDown(2))
		{
			Camera.main.transform.position = this.defaultCamPosition;
			Camera.main.transform.rotation = this.defaultCamRotation;
		}
	}

	// Token: 0x060010DC RID: 4316 RVA: 0x0006C9FC File Offset: 0x0006ABFC
	public void OnToggleGround()
	{
		Color white = Color.white;
		this.groundRenderer.enabled = !this.groundRenderer.enabled;
		white.a = (this.groundRenderer.enabled ? 1f : 0.33f);
		this.groundBtn.color = white;
		this.groundLabel.color = white;
	}

	// Token: 0x060010DD RID: 4317 RVA: 0x0006CA60 File Offset: 0x0006AC60
	public void OnToggleCamera()
	{
		Color white = Color.white;
		CFX_Demo_RotateCamera.rotating = !CFX_Demo_RotateCamera.rotating;
		white.a = (CFX_Demo_RotateCamera.rotating ? 1f : 0.33f);
		this.camRotBtn.color = white;
		this.camRotLabel.color = white;
	}

	// Token: 0x060010DE RID: 4318 RVA: 0x0006CAB4 File Offset: 0x0006ACB4
	public void OnToggleSlowMo()
	{
		Color white = Color.white;
		this.slowMo = !this.slowMo;
		if (this.slowMo)
		{
			Time.timeScale = 0.33f;
			white.a = 1f;
		}
		else
		{
			Time.timeScale = 1f;
			white.a = 0.33f;
		}
		this.slowMoBtn.color = white;
		this.slowMoLabel.color = white;
	}

	// Token: 0x060010DF RID: 4319 RVA: 0x0006CB24 File Offset: 0x0006AD24
	public void OnPreviousEffect()
	{
		this.prevParticle();
	}

	// Token: 0x060010E0 RID: 4320 RVA: 0x0006CB2C File Offset: 0x0006AD2C
	public void OnNextEffect()
	{
		this.nextParticle();
	}

	// Token: 0x060010E1 RID: 4321 RVA: 0x0006CB34 File Offset: 0x0006AD34
	private void UpdateUI()
	{
		this.EffectLabel.text = this.ParticleExamples[this.exampleIndex].name;
		this.EffectIndexLabel.text = string.Format("{0}/{1}", (this.exampleIndex + 1).ToString("00"), this.ParticleExamples.Length.ToString("00"));
	}

	// Token: 0x060010E2 RID: 4322 RVA: 0x0006CBA0 File Offset: 0x0006ADA0
	public GameObject spawnParticle()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.ParticleExamples[this.exampleIndex]);
		gameObject.transform.position = new Vector3(0f, gameObject.transform.position.y, 0f);
		gameObject.SetActive(true);
		if (gameObject.name.StartsWith("WFX_MF"))
		{
			gameObject.transform.parent = this.ParticleExamples[this.exampleIndex].transform.parent;
			gameObject.transform.localPosition = this.ParticleExamples[this.exampleIndex].transform.localPosition;
			gameObject.transform.localRotation = this.ParticleExamples[this.exampleIndex].transform.localRotation;
		}
		else if (gameObject.name.Contains("Hole"))
		{
			gameObject.transform.parent = this.bulletholes.transform;
		}
		ParticleSystem component = gameObject.GetComponent<ParticleSystem>();
		if (component != null && component.main.loop)
		{
			component.gameObject.AddComponent<CFX_AutoStopLoopedEffect>();
			component.gameObject.AddComponent<CFX_AutoDestructShuriken>();
		}
		this.onScreenParticles.Add(gameObject);
		return gameObject;
	}

	// Token: 0x060010E3 RID: 4323 RVA: 0x0006CCD8 File Offset: 0x0006AED8
	private IEnumerator CheckForDeletedParticles()
	{
		for (;;)
		{
			yield return new WaitForSeconds(5f);
			for (int i = this.onScreenParticles.Count - 1; i >= 0; i--)
			{
				if (this.onScreenParticles[i] == null)
				{
					this.onScreenParticles.RemoveAt(i);
				}
			}
		}
		yield break;
	}

	// Token: 0x060010E4 RID: 4324 RVA: 0x0006CCE7 File Offset: 0x0006AEE7
	private void prevParticle()
	{
		this.exampleIndex--;
		if (this.exampleIndex < 0)
		{
			this.exampleIndex = this.ParticleExamples.Length - 1;
		}
		this.UpdateUI();
		this.showHideStuff();
	}

	// Token: 0x060010E5 RID: 4325 RVA: 0x0006CD1C File Offset: 0x0006AF1C
	private void nextParticle()
	{
		this.exampleIndex++;
		if (this.exampleIndex >= this.ParticleExamples.Length)
		{
			this.exampleIndex = 0;
		}
		this.UpdateUI();
		this.showHideStuff();
	}

	// Token: 0x060010E6 RID: 4326 RVA: 0x0006CD50 File Offset: 0x0006AF50
	private void destroyParticles()
	{
		for (int i = this.onScreenParticles.Count - 1; i >= 0; i--)
		{
			if (this.onScreenParticles[i] != null)
			{
				UnityEngine.Object.Destroy(this.onScreenParticles[i]);
			}
			this.onScreenParticles.RemoveAt(i);
		}
	}

	// Token: 0x060010E7 RID: 4327 RVA: 0x0006CDA8 File Offset: 0x0006AFA8
	private void prevTexture()
	{
		int num = this.groundTextures.IndexOf(this.groundTextureStr);
		num--;
		if (num < 0)
		{
			num = this.groundTextures.Count - 1;
		}
		this.groundTextureStr = this.groundTextures[num];
		this.selectMaterial();
	}

	// Token: 0x060010E8 RID: 4328 RVA: 0x0006CDF8 File Offset: 0x0006AFF8
	private void nextTexture()
	{
		int num = this.groundTextures.IndexOf(this.groundTextureStr);
		num++;
		if (num >= this.groundTextures.Count)
		{
			num = 0;
		}
		this.groundTextureStr = this.groundTextures[num];
		this.selectMaterial();
	}

	// Token: 0x060010E9 RID: 4329 RVA: 0x0006CE44 File Offset: 0x0006B044
	private void selectMaterial()
	{
		string a = this.groundTextureStr;
		if (a == "Concrete")
		{
			this.ground.GetComponent<Renderer>().material = this.concrete;
			this.walls.transform.GetChild(0).GetComponent<Renderer>().material = this.concreteWall;
			this.walls.transform.GetChild(1).GetComponent<Renderer>().material = this.concreteWall;
			return;
		}
		if (a == "Wood")
		{
			this.ground.GetComponent<Renderer>().material = this.wood;
			this.walls.transform.GetChild(0).GetComponent<Renderer>().material = this.woodWall;
			this.walls.transform.GetChild(1).GetComponent<Renderer>().material = this.woodWall;
			return;
		}
		if (a == "Metal")
		{
			this.ground.GetComponent<Renderer>().material = this.metal;
			this.walls.transform.GetChild(0).GetComponent<Renderer>().material = this.metalWall;
			this.walls.transform.GetChild(1).GetComponent<Renderer>().material = this.metalWall;
			return;
		}
		if (!(a == "Checker"))
		{
			return;
		}
		this.ground.GetComponent<Renderer>().material = this.checker;
		this.walls.transform.GetChild(0).GetComponent<Renderer>().material = this.checkerWall;
		this.walls.transform.GetChild(1).GetComponent<Renderer>().material = this.checkerWall;
	}

	// Token: 0x060010EA RID: 4330 RVA: 0x0006CFF8 File Offset: 0x0006B1F8
	private void showHideStuff()
	{
		if (this.ParticleExamples[this.exampleIndex].name.StartsWith("WFX_MF Spr"))
		{
			this.m4.GetComponent<Renderer>().enabled = true;
			Camera.main.transform.position = new Vector3(-2.482457f, 3.263842f, -0.004924395f);
			Camera.main.transform.eulerAngles = new Vector3(20f, 90f, 0f);
		}
		else
		{
			this.m4.GetComponent<Renderer>().enabled = false;
		}
		if (this.ParticleExamples[this.exampleIndex].name.StartsWith("WFX_MF FPS"))
		{
			this.m4fps.GetComponent<Renderer>().enabled = true;
		}
		else
		{
			this.m4fps.GetComponent<Renderer>().enabled = false;
		}
		if (this.ParticleExamples[this.exampleIndex].name.StartsWith("WFX_BImpact"))
		{
			this.walls.SetActive(true);
			Renderer[] componentsInChildren = this.bulletholes.GetComponentsInChildren<Renderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = true;
			}
		}
		else
		{
			this.walls.SetActive(false);
			Renderer[] componentsInChildren = this.bulletholes.GetComponentsInChildren<Renderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = false;
			}
		}
		if (this.ParticleExamples[this.exampleIndex].name.Contains("Wood"))
		{
			this.groundTextureStr = "Wood";
			this.selectMaterial();
			return;
		}
		if (this.ParticleExamples[this.exampleIndex].name.Contains("Concrete"))
		{
			this.groundTextureStr = "Concrete";
			this.selectMaterial();
			return;
		}
		if (this.ParticleExamples[this.exampleIndex].name.Contains("Metal"))
		{
			this.groundTextureStr = "Metal";
			this.selectMaterial();
			return;
		}
		if (this.ParticleExamples[this.exampleIndex].name.Contains("Dirt") || this.ParticleExamples[this.exampleIndex].name.Contains("Sand") || this.ParticleExamples[this.exampleIndex].name.Contains("SoftBody"))
		{
			this.groundTextureStr = "Checker";
			this.selectMaterial();
			return;
		}
		if (this.ParticleExamples[this.exampleIndex].name == "WFX_Explosion")
		{
			this.groundTextureStr = "Checker";
			this.selectMaterial();
		}
	}

	// Token: 0x04000F1A RID: 3866
	public Renderer groundRenderer;

	// Token: 0x04000F1B RID: 3867
	public Collider groundCollider;

	// Token: 0x04000F1C RID: 3868
	[Space]
	[Space]
	public Image slowMoBtn;

	// Token: 0x04000F1D RID: 3869
	public Text slowMoLabel;

	// Token: 0x04000F1E RID: 3870
	public Image camRotBtn;

	// Token: 0x04000F1F RID: 3871
	public Text camRotLabel;

	// Token: 0x04000F20 RID: 3872
	public Image groundBtn;

	// Token: 0x04000F21 RID: 3873
	public Text groundLabel;

	// Token: 0x04000F22 RID: 3874
	[Space]
	public Text EffectLabel;

	// Token: 0x04000F23 RID: 3875
	public Text EffectIndexLabel;

	// Token: 0x04000F24 RID: 3876
	public GameObject[] AdditionalEffects;

	// Token: 0x04000F25 RID: 3877
	public GameObject ground;

	// Token: 0x04000F26 RID: 3878
	public GameObject walls;

	// Token: 0x04000F27 RID: 3879
	public GameObject bulletholes;

	// Token: 0x04000F28 RID: 3880
	public GameObject m4;

	// Token: 0x04000F29 RID: 3881
	public GameObject m4fps;

	// Token: 0x04000F2A RID: 3882
	public Material wood;

	// Token: 0x04000F2B RID: 3883
	public Material concrete;

	// Token: 0x04000F2C RID: 3884
	public Material metal;

	// Token: 0x04000F2D RID: 3885
	public Material checker;

	// Token: 0x04000F2E RID: 3886
	public Material woodWall;

	// Token: 0x04000F2F RID: 3887
	public Material concreteWall;

	// Token: 0x04000F30 RID: 3888
	public Material metalWall;

	// Token: 0x04000F31 RID: 3889
	public Material checkerWall;

	// Token: 0x04000F32 RID: 3890
	private string groundTextureStr = "Checker";

	// Token: 0x04000F33 RID: 3891
	private List<string> groundTextures = new List<string>(new string[]
	{
		"Concrete",
		"Wood",
		"Metal",
		"Checker"
	});

	// Token: 0x04000F34 RID: 3892
	private GameObject[] ParticleExamples;

	// Token: 0x04000F35 RID: 3893
	private int exampleIndex;

	// Token: 0x04000F36 RID: 3894
	private bool slowMo;

	// Token: 0x04000F37 RID: 3895
	private Vector3 defaultCamPosition;

	// Token: 0x04000F38 RID: 3896
	private Quaternion defaultCamRotation;

	// Token: 0x04000F39 RID: 3897
	private List<GameObject> onScreenParticles = new List<GameObject>();
}
