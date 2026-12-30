using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000191 RID: 401
public class WFX_Demo : MonoBehaviour
{
	// Token: 0x060010C5 RID: 4293 RVA: 0x0006BB58 File Offset: 0x00069D58
	private void OnMouseDown()
	{
		RaycastHit raycastHit = default(RaycastHit);
		if (base.GetComponent<Collider>().Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out raycastHit, 9999f))
		{
			GameObject gameObject = this.spawnParticle();
			if (!gameObject.name.StartsWith("WFX_MF"))
			{
				gameObject.transform.position = raycastHit.point + gameObject.transform.position;
			}
		}
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x0006BBCC File Offset: 0x00069DCC
	public GameObject spawnParticle()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.ParticleExamples[this.exampleIndex]);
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
		this.SetActiveCrossVersions(gameObject, true);
		return gameObject;
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x0006BC98 File Offset: 0x00069E98
	private void SetActiveCrossVersions(GameObject obj, bool active)
	{
		obj.SetActive(active);
		for (int i = 0; i < obj.transform.childCount; i++)
		{
			obj.transform.GetChild(i).gameObject.SetActive(active);
		}
	}

	// Token: 0x060010C8 RID: 4296 RVA: 0x0006BCDC File Offset: 0x00069EDC
	private void OnGUI()
	{
		GUILayout.BeginArea(new Rect(5f, 20f, (float)(Screen.width - 10), 60f));
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Effect: " + this.ParticleExamples[this.exampleIndex].name, new GUILayoutOption[]
		{
			GUILayout.Width(280f)
		});
		if (GUILayout.Button("<", new GUILayoutOption[]
		{
			GUILayout.Width(30f)
		}))
		{
			this.prevParticle();
		}
		if (GUILayout.Button(">", new GUILayoutOption[]
		{
			GUILayout.Width(30f)
		}))
		{
			this.nextParticle();
		}
		GUILayout.FlexibleSpace();
		GUILayout.Label("Click on the ground to spawn the selected effect", Array.Empty<GUILayoutOption>());
		GUILayout.FlexibleSpace();
		if (GUILayout.Button(this.rotateCam ? "Pause Camera" : "Rotate Camera", new GUILayoutOption[]
		{
			GUILayout.Width(110f)
		}))
		{
			this.rotateCam = !this.rotateCam;
		}
		if (GUILayout.Button(base.GetComponent<Renderer>().enabled ? "Hide Ground" : "Show Ground", new GUILayoutOption[]
		{
			GUILayout.Width(90f)
		}))
		{
			base.GetComponent<Renderer>().enabled = !base.GetComponent<Renderer>().enabled;
		}
		if (GUILayout.Button(this.slowMo ? "Normal Speed" : "Slow Motion", new GUILayoutOption[]
		{
			GUILayout.Width(100f)
		}))
		{
			this.slowMo = !this.slowMo;
			if (this.slowMo)
			{
				Time.timeScale = 0.33f;
			}
			else
			{
				Time.timeScale = 1f;
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Ground texture: " + this.groundTextureStr, new GUILayoutOption[]
		{
			GUILayout.Width(160f)
		});
		if (GUILayout.Button("<", new GUILayoutOption[]
		{
			GUILayout.Width(30f)
		}))
		{
			this.prevTexture();
		}
		if (GUILayout.Button(">", new GUILayoutOption[]
		{
			GUILayout.Width(30f)
		}))
		{
			this.nextTexture();
		}
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
		if (this.m4.GetComponent<Renderer>().enabled)
		{
			GUILayout.BeginArea(new Rect(5f, (float)(Screen.height - 100), (float)(Screen.width - 10), 90f));
			this.rotate_m4 = GUILayout.Toggle(this.rotate_m4, "AutoRotate Weapon", new GUILayoutOption[]
			{
				GUILayout.Width(250f)
			});
			GUI.enabled = !this.rotate_m4;
			float num = this.m4.transform.localEulerAngles.x;
			num = ((num > 90f) ? (num - 180f) : num);
			float num2 = this.m4.transform.localEulerAngles.y;
			float num3 = this.m4.transform.localEulerAngles.z;
			num = GUILayout.HorizontalSlider(num, 0f, 179f, new GUILayoutOption[]
			{
				GUILayout.Width(256f)
			});
			num2 = GUILayout.HorizontalSlider(num2, 0f, 359f, new GUILayoutOption[]
			{
				GUILayout.Width(256f)
			});
			num3 = GUILayout.HorizontalSlider(num3, 0f, 359f, new GUILayoutOption[]
			{
				GUILayout.Width(256f)
			});
			if (GUI.changed)
			{
				if (num > 90f)
				{
					num += 180f;
				}
				this.m4.transform.localEulerAngles = new Vector3(num, num2, num3);
				Debug.Log(num);
			}
			GUILayout.EndArea();
		}
	}

	// Token: 0x060010C9 RID: 4297 RVA: 0x0006C08D File Offset: 0x0006A28D
	private IEnumerator RandomSpawnsCoroutine()
	{
		for (;;)
		{
			GameObject gameObject = this.spawnParticle();
			if (this.orderedSpawns)
			{
				gameObject.transform.position = base.transform.position + new Vector3(this.order, gameObject.transform.position.y, 0f);
				this.order -= this.step;
				if (this.order < -this.range)
				{
					this.order = this.range;
				}
			}
			else
			{
				gameObject.transform.position = base.transform.position + new Vector3(UnityEngine.Random.Range(-this.range, this.range), 0f, UnityEngine.Random.Range(-this.range, this.range)) + new Vector3(0f, gameObject.transform.position.y, 0f);
			}
			yield return new WaitForSeconds(float.Parse(this.randomSpawnsDelay));
		}
		yield break;
	}

	// Token: 0x060010CA RID: 4298 RVA: 0x0006C09C File Offset: 0x0006A29C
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
		if (this.rotateCam)
		{
			Camera.main.transform.RotateAround(Vector3.zero, Vector3.up, this.cameraSpeed * Time.deltaTime);
		}
		if (this.rotate_m4)
		{
			this.m4.transform.Rotate(new Vector3(0f, 40f, 0f) * Time.deltaTime, Space.World);
		}
	}

	// Token: 0x060010CB RID: 4299 RVA: 0x0006C134 File Offset: 0x0006A334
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

	// Token: 0x060010CC RID: 4300 RVA: 0x0006C184 File Offset: 0x0006A384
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

	// Token: 0x060010CD RID: 4301 RVA: 0x0006C1D0 File Offset: 0x0006A3D0
	private void selectMaterial()
	{
		string a = this.groundTextureStr;
		if (a == "Concrete")
		{
			base.GetComponent<Renderer>().material = this.concrete;
			this.walls.transform.GetChild(0).GetComponent<Renderer>().material = this.concreteWall;
			this.walls.transform.GetChild(1).GetComponent<Renderer>().material = this.concreteWall;
			return;
		}
		if (a == "Wood")
		{
			base.GetComponent<Renderer>().material = this.wood;
			this.walls.transform.GetChild(0).GetComponent<Renderer>().material = this.woodWall;
			this.walls.transform.GetChild(1).GetComponent<Renderer>().material = this.woodWall;
			return;
		}
		if (a == "Metal")
		{
			base.GetComponent<Renderer>().material = this.metal;
			this.walls.transform.GetChild(0).GetComponent<Renderer>().material = this.metalWall;
			this.walls.transform.GetChild(1).GetComponent<Renderer>().material = this.metalWall;
			return;
		}
		if (!(a == "Checker"))
		{
			return;
		}
		base.GetComponent<Renderer>().material = this.checker;
		this.walls.transform.GetChild(0).GetComponent<Renderer>().material = this.checkerWall;
		this.walls.transform.GetChild(1).GetComponent<Renderer>().material = this.checkerWall;
	}

	// Token: 0x060010CE RID: 4302 RVA: 0x0006C36E File Offset: 0x0006A56E
	private void prevParticle()
	{
		this.exampleIndex--;
		if (this.exampleIndex < 0)
		{
			this.exampleIndex = this.ParticleExamples.Length - 1;
		}
		this.showHideStuff();
	}

	// Token: 0x060010CF RID: 4303 RVA: 0x0006C39D File Offset: 0x0006A59D
	private void nextParticle()
	{
		this.exampleIndex++;
		if (this.exampleIndex >= this.ParticleExamples.Length)
		{
			this.exampleIndex = 0;
		}
		this.showHideStuff();
	}

	// Token: 0x060010D0 RID: 4304 RVA: 0x0006C3CC File Offset: 0x0006A5CC
	private void showHideStuff()
	{
		if (this.ParticleExamples[this.exampleIndex].name.StartsWith("WFX_MF Spr"))
		{
			this.m4.GetComponent<Renderer>().enabled = true;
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
			this.SetActiveCrossVersions(this.walls, true);
			Renderer[] componentsInChildren = this.bulletholes.GetComponentsInChildren<Renderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = true;
			}
		}
		else
		{
			this.SetActiveCrossVersions(this.walls, false);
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

	// Token: 0x04000EFC RID: 3836
	public float cameraSpeed = 10f;

	// Token: 0x04000EFD RID: 3837
	public bool orderedSpawns = true;

	// Token: 0x04000EFE RID: 3838
	public float step = 1f;

	// Token: 0x04000EFF RID: 3839
	public float range = 5f;

	// Token: 0x04000F00 RID: 3840
	private float order = -5f;

	// Token: 0x04000F01 RID: 3841
	public GameObject walls;

	// Token: 0x04000F02 RID: 3842
	public GameObject bulletholes;

	// Token: 0x04000F03 RID: 3843
	public GameObject[] ParticleExamples;

	// Token: 0x04000F04 RID: 3844
	private int exampleIndex;

	// Token: 0x04000F05 RID: 3845
	private string randomSpawnsDelay = "0.5";

	// Token: 0x04000F06 RID: 3846
	private bool randomSpawns;

	// Token: 0x04000F07 RID: 3847
	private bool slowMo;

	// Token: 0x04000F08 RID: 3848
	private bool rotateCam = true;

	// Token: 0x04000F09 RID: 3849
	public Material wood;

	// Token: 0x04000F0A RID: 3850
	public Material concrete;

	// Token: 0x04000F0B RID: 3851
	public Material metal;

	// Token: 0x04000F0C RID: 3852
	public Material checker;

	// Token: 0x04000F0D RID: 3853
	public Material woodWall;

	// Token: 0x04000F0E RID: 3854
	public Material concreteWall;

	// Token: 0x04000F0F RID: 3855
	public Material metalWall;

	// Token: 0x04000F10 RID: 3856
	public Material checkerWall;

	// Token: 0x04000F11 RID: 3857
	private string groundTextureStr = "Checker";

	// Token: 0x04000F12 RID: 3858
	private List<string> groundTextures = new List<string>(new string[]
	{
		"Concrete",
		"Wood",
		"Metal",
		"Checker"
	});

	// Token: 0x04000F13 RID: 3859
	public GameObject m4;

	// Token: 0x04000F14 RID: 3860
	public GameObject m4fps;

	// Token: 0x04000F15 RID: 3861
	private bool rotate_m4 = true;
}
