using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using UnityEngine;

// Token: 0x020000D1 RID: 209
public class PresetSharing : MonoBehaviour
{
	// Token: 0x06000B2F RID: 2863 RVA: 0x0004FDF8 File Offset: 0x0004DFF8
	public static string EncodePreset(string json)
	{
		return Convert.ToBase64String(PresetSharing.Compress(Encoding.UTF8.GetBytes(json))).Replace('+', '-').Replace('/', '_').TrimEnd('=');
	}

	// Token: 0x06000B30 RID: 2864 RVA: 0x0004FE28 File Offset: 0x0004E028
	public static string DecodePreset(string encoded)
	{
		string text = encoded.Replace('-', '+').Replace('_', '/');
		while (text.Length % 4 != 0)
		{
			text += "=";
		}
		byte[] bytes = PresetSharing.Decompress(Convert.FromBase64String(text));
		return JsonUtility.ToJson(Encoding.UTF8.GetString(bytes));
	}

	// Token: 0x06000B31 RID: 2865 RVA: 0x0004FE80 File Offset: 0x0004E080
	private static byte[] Compress(byte[] data)
	{
		byte[] result;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Compress))
			{
				gzipStream.Write(data, 0, data.Length);
			}
			result = memoryStream.ToArray();
		}
		return result;
	}

	// Token: 0x06000B32 RID: 2866 RVA: 0x0004FEE4 File Offset: 0x0004E0E4
	private static byte[] Decompress(byte[] data)
	{
		byte[] result;
		using (MemoryStream memoryStream = new MemoryStream(data))
		{
			using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Decompress))
			{
				using (MemoryStream memoryStream2 = new MemoryStream())
				{
					gzipStream.CopyTo(memoryStream2);
					result = memoryStream2.ToArray();
				}
			}
		}
		return result;
	}
}
