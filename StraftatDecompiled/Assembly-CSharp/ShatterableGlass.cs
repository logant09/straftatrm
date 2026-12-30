using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200017C RID: 380
public class ShatterableGlass : MonoBehaviour
{
	// Token: 0x06001088 RID: 4232 RVA: 0x00069F34 File Offset: 0x00068134
	private void Awake()
	{
		this.source = SoundManager.Instance._effectsSource;
	}

	// Token: 0x06001089 RID: 4233 RVA: 0x00069F48 File Offset: 0x00068148
	private void Update()
	{
		if (this.SoundEmitter.volume != this.source.volume)
		{
			this.SoundEmitter.volume = this.source.volume;
		}
		if (this.canBreak)
		{
			this.canBreak = false;
			this.Shatter3DLocal(this.TempHitPoint, this.TempDirection);
		}
	}

	// Token: 0x0600108A RID: 4234 RVA: 0x00069FA4 File Offset: 0x000681A4
	private void Start()
	{
		this.col = base.GetComponent<BoxCollider>();
		float num = Mathf.Abs(this.col.size.x / 2f);
		float num2 = Mathf.Abs(this.col.size.y / 2f);
		this.Area = num * num2;
		this.Bounds[0] = new Vector2(num, num2);
		this.Bounds[1] = new Vector2(-num, num2);
		this.Bounds[2] = new Vector2(-num, -num2);
		this.Bounds[3] = new Vector2(num, -num2);
		this.SoundEmitter = base.GetComponent<AudioSource>();
		if (base.GetComponent<Renderer>() == null || base.GetComponent<MeshFilter>() == null)
		{
			Debug.LogError(base.gameObject.name + ": No Renderer and/or MeshFilter components!");
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		this.GlassMaterial = base.GetComponent<Renderer>().material;
		if (this.GlassSides && this.GlassSidesMaterial == null)
		{
			Debug.LogError(base.gameObject.name + ": GlassSide material must be assigned! Glass will be destroyed.");
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x0600108B RID: 4235 RVA: 0x0006A0E8 File Offset: 0x000682E8
	public void Shatter2D(Vector2 HitPoint)
	{
		this.Shatter(HitPoint, base.transform.forward);
	}

	// Token: 0x0600108C RID: 4236 RVA: 0x0006A0FC File Offset: 0x000682FC
	public void Shatter3D(Vector3 hitPoint, Vector3 direction)
	{
		this.canBreak = true;
		this.TempHitPoint = hitPoint;
		this.TempDirection = direction;
	}

	// Token: 0x0600108D RID: 4237 RVA: 0x0006A114 File Offset: 0x00068314
	public void Shatter3DLocal(Vector3 hitPoint, Vector3 direction)
	{
		ShatterableGlass.ShatterableGlassInfo shatterableGlassInfo = new ShatterableGlass.ShatterableGlassInfo(hitPoint, direction);
		Transform parent = base.gameObject.transform.parent;
		bool flag = true;
		while (parent != null)
		{
			if (parent.localScale.x != 1f || parent.localScale.y != 1f || parent.localScale.y != 1f)
			{
				flag = false;
			}
			parent = parent.parent;
		}
		if (!flag)
		{
			Debug.LogWarning(base.gameObject.name + ": scale of all parents in hierarchy recommended to be {1, 1, 1}. Glass may shatter weirdly.");
		}
		Vector3 b = base.transform.TransformPoint(new Vector3(-1f, -1f));
		Vector3 vector = base.transform.TransformPoint(new Vector3(1f, -1f));
		float num = Vector3.Distance(shatterableGlassInfo.HitPoint, b);
		float num2 = Vector3.Distance(vector, b);
		float num3 = Vector3.Distance(shatterableGlassInfo.HitPoint, vector);
		float num4 = (num3 + num + num2) / 2f;
		float num5 = Mathf.Sqrt(num4 * (num4 - num3) * (num4 - num) * (num4 - num2));
		float num6 = 2f / num2 * num5;
		float num7 = Mathf.Sqrt(num * num - num6 * num6);
		num6 -= Mathf.Abs(this.col.size.y / 2f);
		num7 -= Mathf.Abs(this.col.size.x / 2f);
		this.Shatter(new Vector2(num7 * Mathf.Sign(this.col.size.x), num6 * Mathf.Sign(this.col.size.y)), shatterableGlassInfo.HitDirrection);
	}

	// Token: 0x0600108E RID: 4238 RVA: 0x0006A2D0 File Offset: 0x000684D0
	public void Shatter(Vector2 HitPoint, Vector3 ForceDirrection)
	{
		int num = 4 + (this.Sectors - 1) * 4;
		ShatterableGlass.BaseLine[] array = new ShatterableGlass.BaseLine[num];
		for (int i = 0; i < 4; i++)
		{
			array[i * this.Sectors] = new ShatterableGlass.BaseLine(HitPoint, this.Bounds[i], this.DetailsPerSector);
			float num2 = 1f / (float)this.Sectors;
			float num3 = num2;
			for (int j = 1; j < this.Sectors; j++)
			{
				array[i * this.Sectors + j] = new ShatterableGlass.BaseLine(HitPoint, Vector2.Lerp(this.Bounds[i], this.Bounds[(i + 1) % 4], num3), this.DetailsPerSector);
				num3 += num2;
			}
		}
		List<ShatterableGlass.Figure> list = new List<ShatterableGlass.Figure>();
		for (int k = 0; k < num; k++)
		{
			int num4 = (k + 1) % num;
			float num5 = Vector2.Distance(HitPoint, array[k].Points[this.DetailsPerSector]);
			float num6 = Vector2.Distance(HitPoint, array[num4].Points[this.DetailsPerSector]);
			float num7 = Vector2.Distance(array[k].Points[this.DetailsPerSector], array[num4].Points[this.DetailsPerSector]);
			float num8 = (num5 + num6 + num7) * 0.5f;
			if (Mathf.Sqrt(num8 * (num8 - num5) * (num8 - num6) * (num8 - num7)) < this.Area * this.SimplifyThreshold)
			{
				list.Add(new ShatterableGlass.Figure(new Vector2[]
				{
					array[k].Points[this.DetailsPerSector],
					array[num4].Points[this.DetailsPerSector],
					HitPoint
				}, this.DetailsPerSector / 2));
			}
			else
			{
				list.Add(new ShatterableGlass.Figure(new Vector2[]
				{
					array[k].Points[1],
					array[num4].Points[1],
					HitPoint
				}, 1));
				for (int l = 1; l < this.DetailsPerSector; l++)
				{
					list.Add(new ShatterableGlass.Figure(new Vector2[]
					{
						array[k].Points[l],
						array[(k + 1) % num].Points[l],
						array[k].Points[l + 1],
						array[(k + 1) % num].Points[l + 1]
					}, k + 1));
				}
			}
		}
		foreach (ShatterableGlass.Figure figure in list)
		{
			GameObject gameObject = new GameObject("GlassGib");
			gameObject.transform.rotation = base.transform.rotation;
			gameObject.transform.position = base.transform.position;
			if (this.AdoptFragments)
			{
				gameObject.transform.parent = base.transform.parent;
			}
			MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			if (this.GlassSides)
			{
				meshRenderer.materials = new Material[]
				{
					this.GlassMaterial,
					this.GlassSidesMaterial
				};
			}
			else
			{
				meshRenderer.material = this.GlassMaterial;
			}
			Mesh sharedMesh = figure.GenerateMesh(this.GlassSides, this.GlassThickness / 2f, new Vector2(this.col.size.x, this.col.size.y));
			meshFilter.sharedMesh = sharedMesh;
			if (!this.ShatterButNotBreak)
			{
				figure.GenerateCollider(this.GlassThickness, gameObject);
				Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
				rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
				rigidbody.AddForce(ForceDirrection * UnityEngine.Random.Range(this.Force, this.Force * 1.5f) / (float)figure.ForceScale);
				if (this.GibsOnSeparateLayer)
				{
					gameObject.layer = this.GibsLayer;
				}
				if (this.DestroyGibs)
				{
					float num9 = this.AfterSeconds * 0.1f;
					UnityEngine.Object.Destroy(gameObject, UnityEngine.Random.Range(this.AfterSeconds - num9, this.AfterSeconds + num9));
				}
			}
			else if (this.SlightlyRotateGibs)
			{
				gameObject.transform.Rotate(new Vector3(UnityEngine.Random.Range(-0.5f, 0.5f), UnityEngine.Random.Range(-0.5f, 0.5f), UnityEngine.Random.Range(-0.5f, 0.5f)));
			}
		}
		if (this.SoundEmitter)
		{
			this.SoundEmitter.Play();
		}
		UnityEngine.Object.Destroy(base.GetComponent<Renderer>());
		UnityEngine.Object.Destroy(base.GetComponent<MeshFilter>());
		UnityEngine.Object.Destroy(base.GetComponent<ShatterableGlass>());
		if (this.ShatterButNotBreak)
		{
			base.gameObject.tag = "Untagged";
			return;
		}
		if (base.GetComponent<MeshCollider>())
		{
			UnityEngine.Object.Destroy(base.GetComponent<MeshCollider>());
		}
		if (base.GetComponent<BoxCollider>())
		{
			UnityEngine.Object.Destroy(base.GetComponent<BoxCollider>());
		}
		if (!this.SoundEmitter)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (this.SoundEmitter.clip)
		{
			UnityEngine.Object.Destroy(base.gameObject, this.SoundEmitter.clip.length);
			return;
		}
		Debug.Log(base.gameObject.name + ": AudioSource component is present, but SoundClip is not set.");
	}

	// Token: 0x04000E9B RID: 3739
	private bool canBreak;

	// Token: 0x04000E9C RID: 3740
	private Vector3 TempHitPoint;

	// Token: 0x04000E9D RID: 3741
	private Vector3 TempDirection;

	// Token: 0x04000E9E RID: 3742
	public int Sectors = 3;

	// Token: 0x04000E9F RID: 3743
	public int DetailsPerSector = 3;

	// Token: 0x04000EA0 RID: 3744
	public float SimplifyThreshold = 0.05f;

	// Token: 0x04000EA1 RID: 3745
	public bool GlassSides = true;

	// Token: 0x04000EA2 RID: 3746
	public Material GlassSidesMaterial;

	// Token: 0x04000EA3 RID: 3747
	public float GlassThickness = 0.01f;

	// Token: 0x04000EA4 RID: 3748
	public bool ShatterButNotBreak;

	// Token: 0x04000EA5 RID: 3749
	public bool SlightlyRotateGibs = true;

	// Token: 0x04000EA6 RID: 3750
	public bool DestroyGibs = true;

	// Token: 0x04000EA7 RID: 3751
	public float AfterSeconds = 5f;

	// Token: 0x04000EA8 RID: 3752
	public bool GibsOnSeparateLayer;

	// Token: 0x04000EA9 RID: 3753
	public int GibsLayer;

	// Token: 0x04000EAA RID: 3754
	public float Force = 500f;

	// Token: 0x04000EAB RID: 3755
	public bool AdoptFragments;

	// Token: 0x04000EAC RID: 3756
	private Vector2[] Bounds = new Vector2[4];

	// Token: 0x04000EAD RID: 3757
	private float Area = 1f;

	// Token: 0x04000EAE RID: 3758
	private Material GlassMaterial;

	// Token: 0x04000EAF RID: 3759
	private AudioSource SoundEmitter;

	// Token: 0x04000EB0 RID: 3760
	private BoxCollider col;

	// Token: 0x04000EB1 RID: 3761
	private AudioSource source;

	// Token: 0x0200017D RID: 381
	private struct ShatterableGlassInfo
	{
		// Token: 0x06001090 RID: 4240 RVA: 0x0006A911 File Offset: 0x00068B11
		public ShatterableGlassInfo(Vector3 HitPoint, Vector3 HitDirrection)
		{
			this.HitPoint = HitPoint;
			this.HitDirrection = HitDirrection;
		}

		// Token: 0x04000EB2 RID: 3762
		public Vector3 HitPoint;

		// Token: 0x04000EB3 RID: 3763
		public Vector3 HitDirrection;
	}

	// Token: 0x0200017E RID: 382
	private class Figure
	{
		// Token: 0x06001091 RID: 4241 RVA: 0x0006A921 File Offset: 0x00068B21
		public Figure(Vector2[] Points, int ForceScale)
		{
			this.Points = Points;
			this.ForceScale = ForceScale;
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x0006A938 File Offset: 0x00068B38
		public void GenerateCollider(float GlassThickness, GameObject Obj)
		{
			BoxCollider boxCollider = Obj.AddComponent<BoxCollider>();
			float num = Vector2.Distance(this.Points[2], this.Points[0]);
			float num2 = Vector2.Distance(this.Points[2], this.Points[1]);
			float num3 = Vector2.Distance(this.Points[1], this.Points[0]);
			float num4 = num + num2 + num3;
			float x = (num * this.Points[0].x + num2 * this.Points[1].x + num3 * this.Points[2].x) / num4;
			float y = (num * this.Points[0].y + num2 * this.Points[1].y + num3 * this.Points[2].y) / num4;
			num4 /= 2f;
			float num5 = Mathf.Sqrt((num4 - num) * (num4 - num2) * (num4 - num3) / num4);
			num5 *= Mathf.Sqrt(2f);
			boxCollider.center = new Vector3(x, y, 0f);
			boxCollider.size = new Vector3(num5, num5, GlassThickness);
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x0006AA78 File Offset: 0x00068C78
		public Mesh GenerateMesh(bool GenerateGlassSides, float GlassHalfThickness, Vector2 UVScale)
		{
			Mesh mesh = new Mesh();
			mesh.name = "GlassGib";
			if (GenerateGlassSides)
			{
				mesh.subMeshCount = 2;
			}
			bool flag = this.Points.Length == 3;
			Vector3[] array = new Vector3[flag ? (GenerateGlassSides ? 9 : 3) : (GenerateGlassSides ? 12 : 4)];
			Vector2[] array2 = new Vector2[array.Length];
			for (int i = 0; i < this.Points.Length; i++)
			{
				array[i] = this.Points[i];
				array2[i] = new Vector2(this.Points[i].x / UVScale.x, this.Points[i].y / UVScale.y) + new Vector2(0.5f, 0.5f);
			}
			int[] triangles;
			if (flag)
			{
				int[] array3 = new int[3];
				array3[0] = 2;
				array3[1] = 1;
				triangles = array3;
			}
			else
			{
				triangles = new int[]
				{
					0,
					1,
					2,
					3,
					2,
					1
				};
			}
			if (GenerateGlassSides)
			{
				int[] triangles2;
				if (flag)
				{
					for (int j = 0; j < 3; j++)
					{
						this.GlassSideVertex(this.Points[j], ref array[j * 2 + 3], ref array[j * 2 + 4], GlassHalfThickness);
					}
					triangles2 = new int[]
					{
						3,
						4,
						5,
						4,
						6,
						5,
						3,
						4,
						7,
						7,
						8,
						4,
						5,
						6,
						8,
						8,
						7,
						5
					};
				}
				else
				{
					for (int k = 0; k < 4; k++)
					{
						this.GlassSideVertex(this.Points[k], ref array[k * 2 + 4], ref array[k * 2 + 5], GlassHalfThickness);
					}
					triangles2 = new int[]
					{
						7,
						5,
						4,
						6,
						7,
						4,
						11,
						7,
						6,
						10,
						11,
						6,
						10,
						11,
						9,
						9,
						8,
						10,
						8,
						9,
						5,
						8,
						4,
						5
					};
				}
				mesh.vertices = array;
				mesh.SetTriangles(triangles, 0);
				mesh.SetTriangles(triangles2, 1);
			}
			else
			{
				mesh.vertices = array;
				mesh.triangles = triangles;
			}
			mesh.uv = array2;
			return mesh;
		}

		// Token: 0x06001094 RID: 4244 RVA: 0x0006AC59 File Offset: 0x00068E59
		private void GlassSideVertex(Vector2 Ref, ref Vector3 A, ref Vector3 B, float GlassHalfThickness)
		{
			A = new Vector3(Ref.x, Ref.y, GlassHalfThickness);
			B = new Vector3(Ref.x, Ref.y, -GlassHalfThickness);
		}

		// Token: 0x04000EB4 RID: 3764
		public Vector2[] Points;

		// Token: 0x04000EB5 RID: 3765
		public int ForceScale;
	}

	// Token: 0x0200017F RID: 383
	private class BaseLine
	{
		// Token: 0x06001095 RID: 4245 RVA: 0x0006AC90 File Offset: 0x00068E90
		public BaseLine(Vector2 HitPoint, Vector2 End, int Count)
		{
			this.Points = new Vector2[Count + 1];
			this.Points[0] = HitPoint;
			this.Points[Count] = End;
			float num = 1f / (float)Count;
			float num2 = num;
			float num3 = Mathf.Atan2(Mathf.Max(HitPoint.y, End.y) - Mathf.Min(HitPoint.y, End.y), Mathf.Max(End.x, HitPoint.x) - Mathf.Min(HitPoint.x, End.x));
			float num4 = 0.7853982f;
			float num5 = 1.5707964f;
			if (num3 > num4)
			{
				num3 = num5 - num3;
			}
			float t = num3 / num4;
			for (int i = 0; i < Count - 1; i++)
			{
				this.Points[i + 1] = Vector2.Lerp(HitPoint, End, num2 * Mathf.Lerp(1f, Mathf.Sqrt(2f) / 2f, t));
				num2 += num;
			}
		}

		// Token: 0x04000EB6 RID: 3766
		public Vector2[] Points;
	}
}
