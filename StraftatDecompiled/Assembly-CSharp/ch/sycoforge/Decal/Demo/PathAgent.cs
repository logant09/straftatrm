using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace ch.sycoforge.Decal.Demo
{
	// Token: 0x020001C0 RID: 448
	[RequireComponent(typeof(NavMeshAgent))]
	[RequireComponent(typeof(LineRenderer))]
	public class PathAgent : MonoBehaviour
	{
		// Token: 0x060011AC RID: 4524 RVA: 0x000710D0 File Offset: 0x0006F2D0
		private void Start()
		{
			this.TargetAimDecal.gameObject.SetActive(false);
			this.agent = base.GetComponent<NavMeshAgent>();
			this.lineRenderer = base.GetComponent<LineRenderer>();
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x000710FC File Offset: 0x0006F2FC
		private void Update()
		{
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			this.CreatePath(ray);
			this.SetTarget(ray);
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x00071128 File Offset: 0x0006F328
		private void SetTarget(Ray mouseRay)
		{
			RaycastHit raycastHit;
			if (Input.GetMouseButtonUp(0) && Physics.Raycast(mouseRay, out raycastHit, 50f))
			{
				this.agent.SetDestination(raycastHit.point);
				EasyDecal.ProjectAt(this.TargetPointDecalPrefab, raycastHit.collider.gameObject, raycastHit.point + this.decalOffset, Quaternion.identity, true);
			}
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x00071190 File Offset: 0x0006F390
		private void CreatePath(Ray mouseRay)
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(mouseRay, out raycastHit, 50f))
			{
				Vector3 position = base.transform.position;
				Vector3 point = raycastHit.point;
				this.path.Clear();
				NavMeshPath navMeshPath = new NavMeshPath();
				if (NavMesh.CalculatePath(position, point, -1, navMeshPath) && navMeshPath.status == NavMeshPathStatus.PathComplete)
				{
					int num = navMeshPath.corners.Length;
					Vector3 a = base.transform.up;
					for (int i = 0; i < num; i++)
					{
						RaycastHit raycastHit2;
						if (i > 0 && this.NormalPathOffset > 0f && Physics.Raycast(navMeshPath.corners[i], Vector3.down, out raycastHit2, this.NormalPathOffset * 10f))
						{
							a = raycastHit.normal;
						}
						Vector3 item = navMeshPath.corners[i] + a * this.NormalPathOffset;
						this.path.Add(item);
					}
					Vector3[] array = BezierUtil.InterpolatePath(this.path, 10, this.Radius, this.AngleThreshold).ToArray();
					this.lineRenderer.SetVertexCount(array.Length);
					this.lineRenderer.SetPositions(array);
					this.TargetAimDecal.gameObject.SetActive(true);
					this.TargetAimDecal.gameObject.transform.position = navMeshPath.corners[num - 1] + this.decalOffset;
					return;
				}
			}
			this.TargetAimDecal.gameObject.SetActive(false);
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x00071310 File Offset: 0x0006F510
		private void OnDrawGizmos()
		{
			if (this.DrawGizmos)
			{
				Gizmos.color = Color.red;
				foreach (Vector3 center in this.path)
				{
					Gizmos.DrawSphere(center, 0.05f);
				}
			}
		}

		// Token: 0x0400100E RID: 4110
		public float PathThickness = 1f;

		// Token: 0x0400100F RID: 4111
		[Tooltip("Distance from the ground.")]
		public float NormalPathOffset;

		// Token: 0x04001010 RID: 4112
		[Tooltip("Max radius between segments.")]
		[Range(0.001f, 0.5f)]
		public float Radius = 0.25f;

		// Token: 0x04001011 RID: 4113
		[Tooltip("Discard segments when their angle is smaller than this value.")]
		public float AngleThreshold = 5f;

		// Token: 0x04001012 RID: 4114
		public bool DrawGizmos;

		// Token: 0x04001013 RID: 4115
		public EasyDecal TargetAimDecal;

		// Token: 0x04001014 RID: 4116
		public GameObject TargetPointDecalPrefab;

		// Token: 0x04001015 RID: 4117
		private List<Vector3> path = new List<Vector3>();

		// Token: 0x04001016 RID: 4118
		private NavMeshAgent agent;

		// Token: 0x04001017 RID: 4119
		private LineRenderer lineRenderer;

		// Token: 0x04001018 RID: 4120
		private Vector3 decalOffset = Vector3.up * 0.5f;

		// Token: 0x04001019 RID: 4121
		private const int MAXDISTANCE = 50;
	}
}
