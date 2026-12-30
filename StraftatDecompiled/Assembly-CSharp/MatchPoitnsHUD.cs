using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

// Token: 0x0200006D RID: 109
public class MatchPoitnsHUD : MonoBehaviour
{
	// Token: 0x06000496 RID: 1174 RVA: 0x0001FA10 File Offset: 0x0001DC10
	public void Start()
	{
		this.UpdateVisuals(-1, ScoreManager.Instance.GetRoundScoreDictionary());
	}

	// Token: 0x06000497 RID: 1175 RVA: 0x0001FA24 File Offset: 0x0001DC24
	public void UpdateVisuals(int winnerTeamId, Dictionary<int, int> roundScores)
	{
		if (ClientInstance.playerInstances.Count <= 1)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int num in ScoreManager.Instance.TeamIdToPlayerIds.Keys)
		{
			foreach (int key in ScoreManager.Instance.TeamIdToPlayerIds[num])
			{
				if (ClientInstance.playerInstances.ContainsKey(key))
				{
					list.Add(num);
					break;
				}
			}
		}
		int num2 = list.Count - 2;
		for (int i = 0; i < num2; i++)
		{
			this.secondaryPointObjects[i].gameObject.SetActive(true);
		}
		int num3 = this.secondaryPointObjects.Length - num2;
		for (int j = this.secondaryPointObjects.Length - 1; j >= this.secondaryPointObjects.Length - num3; j--)
		{
			if (j >= 0)
			{
				this.secondaryPointObjects[j].gameObject.SetActive(false);
			}
		}
		TMP_Text[] array = this.pointsTexts;
		for (int k = 0; k < array.Length; k++)
		{
			array[k].text = "";
		}
		Material[] materials = this.primaryPointMesh.materials;
		for (int l = 0; l < ScoreManager.Instance.TeamIdToPlayerIds.Count; l++)
		{
			int num4 = ScoreManager.Instance.TeamIdToPlayerIds.Keys.ElementAt(l);
			int valueOrDefault = roundScores.GetValueOrDefault(num4, 0);
			this.UpdateVisuals(l, valueOrDefault, num4 == winnerTeamId, materials);
		}
		this.primaryPointMesh.materials = materials;
	}

	// Token: 0x06000498 RID: 1176 RVA: 0x0001FBF8 File Offset: 0x0001DDF8
	public void UpdateVisuals(int teamNumber, int roundScore, bool isWinner, Material[] primaryPointMeshMaterials)
	{
		Material material = (roundScore > 0) ? this.activeMaterials[teamNumber] : this.inactiveMaterial;
		if (teamNumber < 2)
		{
			int num = (teamNumber == 0) ? 1 : 3;
			primaryPointMeshMaterials[num] = material;
		}
		else
		{
			int num2 = teamNumber - 2;
			Material[] materials = this.secondaryPointObjects[num2].materials;
			materials[1] = material;
			this.secondaryPointObjects[num2].materials = materials;
		}
		if ((roundScore == 2 && !isWinner) || roundScore > 2)
		{
			this.pointsTexts[teamNumber].text = roundScore.ToString();
		}
		if (isWinner)
		{
			primaryPointMeshMaterials[2] = material;
		}
	}

	// Token: 0x040004BF RID: 1215
	[SerializeField]
	private Material inactiveMaterial;

	// Token: 0x040004C0 RID: 1216
	[SerializeField]
	private Material[] activeMaterials;

	// Token: 0x040004C1 RID: 1217
	[SerializeField]
	private MeshRenderer primaryPointMesh;

	// Token: 0x040004C2 RID: 1218
	[SerializeField]
	private MeshRenderer[] secondaryPointObjects;

	// Token: 0x040004C3 RID: 1219
	[SerializeField]
	private TMP_Text[] pointsTexts;
}
