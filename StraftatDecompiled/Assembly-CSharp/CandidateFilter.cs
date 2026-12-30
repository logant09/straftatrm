using System;
using System.Collections.Generic;
using ch.sycoforge.Decal;
using ch.sycoforge.Decal.Projectors;
using UnityEngine;

// Token: 0x02000180 RID: 384
[RequireComponent(typeof(EasyDecal))]
public class CandidateFilter : MonoBehaviour
{
	// Token: 0x06001096 RID: 4246 RVA: 0x0006AD88 File Offset: 0x00068F88
	private void Start()
	{
		this.decal = base.GetComponent<EasyDecal>();
		ch.sycoforge.Decal.Projectors.Projector projector = this.decal.Projector;
		if (projector != null && projector is BoxProjector)
		{
			(projector as BoxProjector).OnCandidatesProcessed += this.bp_OnCandidatesProcessed;
		}
	}

	// Token: 0x06001097 RID: 4247 RVA: 0x0006ADD0 File Offset: 0x00068FD0
	private void bp_OnCandidatesProcessed(List<Collider> colliders)
	{
		List<Collider> list = new List<Collider>();
		foreach (Collider collider in colliders)
		{
			if (!collider.gameObject.Equals(this.ExclusiveReceiver))
			{
				list.Add(collider);
			}
		}
		foreach (Collider item in list)
		{
			colliders.Remove(item);
		}
	}

	// Token: 0x04000EB7 RID: 3767
	public GameObject ExclusiveReceiver;

	// Token: 0x04000EB8 RID: 3768
	private EasyDecal decal;
}
