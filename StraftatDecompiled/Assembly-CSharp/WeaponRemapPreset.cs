using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

// Token: 0x020001A2 RID: 418
[Serializable]
public class WeaponRemapPreset
{
	// Token: 0x06001127 RID: 4391 RVA: 0x0006E04C File Offset: 0x0006C24C
	public Dictionary<string, string> WeaponMap(string mapName)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		int i = this.Maps.Count - 1;
		while (i >= 0)
		{
			WeaponRemapMap weaponRemapMap = this.Maps[i];
			try
			{
				string pattern = WeaponRemapPreset.WildCardToRegular(weaponRemapMap.MapString);
				if (!Regex.IsMatch(mapName, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
				{
					goto IL_89;
				}
			}
			catch
			{
				goto IL_89;
			}
			goto IL_44;
			IL_89:
			i--;
			continue;
			IL_44:
			foreach (WeaponRemap weaponRemap in weaponRemapMap.WeaponRemaps)
			{
				dictionary[weaponRemap.Precursor] = weaponRemap.Result;
			}
			goto IL_89;
		}
		return dictionary;
	}

	// Token: 0x06001128 RID: 4392 RVA: 0x0006E108 File Offset: 0x0006C308
	private static string WildCardToRegular(string value)
	{
		return "^" + Regex.Escape(value).Replace("\\?", ".").Replace("\\*", ".*") + "$";
	}

	// Token: 0x04000F6F RID: 3951
	public string Name = "";

	// Token: 0x04000F70 RID: 3952
	public List<WeaponRemapMap> Maps = new List<WeaponRemapMap>();
}
