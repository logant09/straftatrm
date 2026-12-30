using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000023 RID: 35
public class OutlineHandler : MonoBehaviour
{
	// Token: 0x06000129 RID: 297 RVA: 0x0000740F File Offset: 0x0000560F
	public void WidthMultiplierSlider(float value)
	{
		OutlineHandler.OutlineWidthMultiplier = value;
		PlayerPrefs.SetFloat("OutlineWidthMultiplier", OutlineHandler.OutlineWidthMultiplier);
		PlayerPrefs.Save();
	}

	// Token: 0x0600012A RID: 298 RVA: 0x0000742C File Offset: 0x0000562C
	public void SaveTeamOutline(Color color)
	{
		OutlineHandler.TeamColor = color;
		string value = ColorUtility.ToHtmlStringRGBA(OutlineHandler.TeamColor);
		PlayerPrefs.SetString("TeamOutlineColor", value);
		PlayerPrefs.Save();
	}

	// Token: 0x0600012B RID: 299 RVA: 0x0000745C File Offset: 0x0000565C
	public void SaveEnemyOutline(Color color)
	{
		OutlineHandler.EnemyColor = color;
		string value = ColorUtility.ToHtmlStringRGBA(OutlineHandler.EnemyColor);
		PlayerPrefs.SetString("EnemyOutlineColor", value);
		PlayerPrefs.Save();
	}

	// Token: 0x0600012C RID: 300 RVA: 0x0000748C File Offset: 0x0000568C
	public void Awake()
	{
		if (PlayerPrefs.HasKey("TeamOutlineColor"))
		{
			string @string = PlayerPrefs.GetString("TeamOutlineColor");
			Color teamColor;
			if (ColorUtility.TryParseHtmlString("#" + @string, out teamColor))
			{
				OutlineHandler.TeamColor = teamColor;
			}
		}
		if (PlayerPrefs.HasKey("EnemyOutlineColor"))
		{
			string string2 = PlayerPrefs.GetString("EnemyOutlineColor");
			Color enemyColor;
			if (ColorUtility.TryParseHtmlString("#" + string2, out enemyColor))
			{
				OutlineHandler.EnemyColor = enemyColor;
			}
		}
		if (PlayerPrefs.HasKey("OutlineWidthMultiplier"))
		{
			OutlineHandler.OutlineWidthMultiplier = Mathf.Clamp(PlayerPrefs.GetFloat("OutlineWidthMultiplier"), 0f, 1f);
		}
		this.teamOutline.color = OutlineHandler.TeamColor;
		this.enemyOutline.color = OutlineHandler.EnemyColor;
		this.widthMultiplierSlider.SetValueWithoutNotify(OutlineHandler.OutlineWidthMultiplier);
	}

	// Token: 0x040000DE RID: 222
	public static Color TeamColor = new Color(0.5803921f, 0.6666667f, 1f, 1f);

	// Token: 0x040000DF RID: 223
	public static Color EnemyColor = Color.red;

	// Token: 0x040000E0 RID: 224
	public static float OutlineWidthMultiplier = 1f;

	// Token: 0x040000E1 RID: 225
	[SerializeField]
	private Slider widthMultiplierSlider;

	// Token: 0x040000E2 RID: 226
	[SerializeField]
	private ColorInputSetting teamOutline;

	// Token: 0x040000E3 RID: 227
	[SerializeField]
	private ColorInputSetting enemyOutline;
}
