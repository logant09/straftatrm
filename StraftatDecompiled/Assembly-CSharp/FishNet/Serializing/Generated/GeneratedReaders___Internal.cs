using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HeathenEngineering.PhysKit;
using UnityEngine;

namespace FishNet.Serializing.Generated
{
	// Token: 0x020001F1 RID: 497
	[StructLayout(LayoutKind.Auto, CharSet = CharSet.Auto)]
	public static class GeneratedReaders___Internal
	{
		// Token: 0x06001305 RID: 4869 RVA: 0x00077598 File Offset: 0x00075798
		[RuntimeInitializeOnLoadMethod]
		private static void InitializeOnce()
		{
			GenericReader<ChatBroadcast.Message>.Read = new Func<Reader, ChatBroadcast.Message>(GeneratedReaders___Internal.Read___ChatBroadcast/MessageFishNet.Serializing.Generateds);
			GenericReader<BallisticPathFollowSyncData>.Read = new Func<Reader, BallisticPathFollowSyncData>(GeneratedReaders___Internal.Read___BallisticPathFollowSyncDataFishNet.Serializing.Generateds);
			GenericReader<BallisticPath>.Read = new Func<Reader, BallisticPath>(GeneratedReaders___Internal.Read___HeathenEngineering.PhysKit.BallisticPathFishNet.Serializing.Generateds);
			GenericReader<Step>.Read = new Func<Reader, Step>(GeneratedReaders___Internal.Read___HeathenEngineering.PhysKit.StepFishNet.Serializing.Generateds);
			GenericReader<Step[]>.Read = new Func<Reader, Step[]>(GeneratedReaders___Internal.Read___HeathenEngineering.PhysKit.Step[]FishNet.Serializing.Generateds);
			GenericReader<RaycastHit>.Read = new Func<Reader, RaycastHit>(GeneratedReaders___Internal.Read___UnityEngine.RaycastHitFishNet.Serializing.Generateds);
			GenericReader<RaycastHit?>.Read = new Func<Reader, RaycastHit?>(GeneratedReaders___Internal.Read___System.Nullable`1<UnityEngine.RaycastHit>FishNet.Serializing.Generateds);
			GenericReader<BallisticPath[]>.Read = new Func<Reader, BallisticPath[]>(GeneratedReaders___Internal.Read___HeathenEngineering.PhysKit.BallisticPath[]FishNet.Serializing.Generateds);
			GenericReader<trickShotData>.Read = new Func<Reader, trickShotData>(GeneratedReaders___Internal.Read___trickShotDataFishNet.Serializing.Generateds);
			GenericReader<PlayerHealth>.Read = new Func<Reader, PlayerHealth>(GeneratedReaders___Internal.Read___PlayerHealthFishNet.Serializing.Generateds);
			GenericReader<PlayerValues>.Read = new Func<Reader, PlayerValues>(GeneratedReaders___Internal.Read___PlayerValuesFishNet.Serializing.Generateds);
			GenericReader<PlayerSpawnObject>.Read = new Func<Reader, PlayerSpawnObject>(GeneratedReaders___Internal.Read___PlayerSpawnObjectFishNet.Serializing.Generateds);
			GenericReader<FirstPersonController>.Read = new Func<Reader, FirstPersonController>(GeneratedReaders___Internal.Read___FirstPersonControllerFishNet.Serializing.Generateds);
			GenericReader<ClientInstance>.Read = new Func<Reader, ClientInstance>(GeneratedReaders___Internal.Read___ClientInstanceFishNet.Serializing.Generateds);
			GenericReader<List<int>>.Read = new Func<Reader, List<int>>(GeneratedReaders___Internal.Read___System.Collections.Generic.List`1<System.Int32>FishNet.Serializing.Generateds);
			GenericReader<VictoryMenu.WeaponPresetMode>.Read = new Func<Reader, VictoryMenu.WeaponPresetMode>(GeneratedReaders___Internal.Read___VictoryMenu/WeaponPresetModeFishNet.Serializing.Generateds);
			GenericReader<string[]>.Read = new Func<Reader, string[]>(GeneratedReaders___Internal.Read___System.String[]FishNet.Serializing.Generateds);
			GenericReader<Weapon>.Read = new Func<Reader, Weapon>(GeneratedReaders___Internal.Read___WeaponFishNet.Serializing.Generateds);
			GenericReader<CompetitiveScore.PlayerInfo>.Read = new Func<Reader, CompetitiveScore.PlayerInfo>(GeneratedReaders___Internal.Read___CompetitiveScore/PlayerInfoFishNet.Serializing.Generateds);
			GenericReader<CompetitiveScore.PlayerInfo[]>.Read = new Func<Reader, CompetitiveScore.PlayerInfo[]>(GeneratedReaders___Internal.Read___CompetitiveScore/PlayerInfo[]FishNet.Serializing.Generateds);
			GenericReader<Dictionary<int, int>>.Read = new Func<Reader, Dictionary<int, int>>(GeneratedReaders___Internal.Read___System.Collections.Generic.Dictionary`2<System.Int32,System.Int32>FishNet.Serializing.Generateds);
			GenericReader<int[]>.Read = new Func<Reader, int[]>(GeneratedReaders___Internal.Read___System.Int32[]FishNet.Serializing.Generateds);
			GenericReader<Dictionary<string, string>>.Read = new Func<Reader, Dictionary<string, string>>(GeneratedReaders___Internal.Read___System.Collections.Generic.Dictionary`2<System.String,System.String>FishNet.Serializing.Generateds);
			GenericReader<WeaponData>.Read = new Func<Reader, WeaponData>(GeneratedReaders___Internal.Read___WeaponDataFishNet.Serializing.Generateds);
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x00077740 File Offset: 0x00075940
		public static ChatBroadcast.Message Generateds(Reader reader)
		{
			return new ChatBroadcast.Message
			{
				username = reader.ReadString(),
				message = reader.ReadString()
			};
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x00077780 File Offset: 0x00075980
		public static BallisticPathFollowSyncData Generateds(Reader reader)
		{
			return new BallisticPathFollowSyncData
			{
				time = reader.ReadSingle(AutoPackType.Unpacked),
				previous = reader.ReadInt32(AutoPackType.Packed),
				playing = reader.ReadBoolean(),
				path = GeneratedReaders___Internal.Read___HeathenEngineering.PhysKit.BallisticPath[]FishNet.Serializing.Generateds(reader),
				isAppending = reader.ReadBoolean()
			};
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x00077800 File Offset: 0x00075A00
		public static BallisticPath Generateds(Reader reader)
		{
			return new BallisticPath
			{
				steps = GeneratedReaders___Internal.Read___HeathenEngineering.PhysKit.Step[]FishNet.Serializing.Generateds(reader),
				flightDistance = reader.ReadSingle(AutoPackType.Unpacked),
				flightTime = reader.ReadSingle(AutoPackType.Unpacked),
				impact = GeneratedReaders___Internal.Read___System.Nullable`1<UnityEngine.RaycastHit>FishNet.Serializing.Generateds(reader)
			};
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x00077870 File Offset: 0x00075A70
		public static Step Generateds(Reader reader)
		{
			return new Step
			{
				position = reader.ReadVector3(),
				velocity = reader.ReadVector3(),
				time = reader.ReadSingle(AutoPackType.Unpacked)
			};
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x000778C8 File Offset: 0x00075AC8
		public static Step[] Generateds(Reader reader)
		{
			return reader.ReadArrayAllocated<Step>();
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x000778E0 File Offset: 0x00075AE0
		public static RaycastHit Generateds(Reader reader)
		{
			return default(RaycastHit);
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x000778FC File Offset: 0x00075AFC
		public static RaycastHit? Nullable(Reader reader)
		{
			bool flag = reader.ReadBoolean();
			if (flag)
			{
				return null;
			}
			return new RaycastHit?(GeneratedReaders___Internal.Read___UnityEngine.RaycastHitFishNet.Serializing.Generateds(reader));
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x00077940 File Offset: 0x00075B40
		public static BallisticPath[] Generateds(Reader reader)
		{
			return reader.ReadArrayAllocated<BallisticPath>();
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x00077958 File Offset: 0x00075B58
		public static trickShotData Generateds(Reader reader)
		{
			return new trickShotData
			{
				forward = reader.ReadVector3(),
				speed = reader.ReadSingle(AutoPackType.Unpacked),
				radius = reader.ReadSingle(AutoPackType.Unpacked),
				prediction = GeneratedReaders___Internal.Read___HeathenEngineering.PhysKit.BallisticPath[]FishNet.Serializing.Generateds(reader)
			};
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x000779C8 File Offset: 0x00075BC8
		public static PlayerHealth Generateds(Reader reader)
		{
			return (PlayerHealth)reader.ReadNetworkBehaviour();
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x000779E0 File Offset: 0x00075BE0
		public static PlayerValues Generateds(Reader reader)
		{
			return (PlayerValues)reader.ReadNetworkBehaviour();
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x000779F8 File Offset: 0x00075BF8
		public static PlayerSpawnObject Generateds(Reader reader)
		{
			return (PlayerSpawnObject)reader.ReadNetworkBehaviour();
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x00077A10 File Offset: 0x00075C10
		public static FirstPersonController Generateds(Reader reader)
		{
			return (FirstPersonController)reader.ReadNetworkBehaviour();
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x00077A28 File Offset: 0x00075C28
		public static ClientInstance Generateds(Reader reader)
		{
			return (ClientInstance)reader.ReadNetworkBehaviour();
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x00077A40 File Offset: 0x00075C40
		public static List<int> List(Reader reader)
		{
			return reader.ReadListAllocated<int>();
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x00077A58 File Offset: 0x00075C58
		public static VictoryMenu.WeaponPresetMode Generateds(Reader reader)
		{
			return (VictoryMenu.WeaponPresetMode)reader.ReadInt32(AutoPackType.Packed);
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x00077A74 File Offset: 0x00075C74
		public static string[] Generateds(Reader reader)
		{
			return reader.ReadArrayAllocated<string>();
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x00077A8C File Offset: 0x00075C8C
		public static Weapon Generateds(Reader reader)
		{
			return (Weapon)reader.ReadNetworkBehaviour();
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x00077AA4 File Offset: 0x00075CA4
		public static CompetitiveScore.PlayerInfo Generateds(Reader reader)
		{
			return new CompetitiveScore.PlayerInfo
			{
				SteamId = reader.ReadUInt64(AutoPackType.Packed),
				TeamId = reader.ReadInt32(AutoPackType.Packed)
			};
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x00077AF0 File Offset: 0x00075CF0
		public static CompetitiveScore.PlayerInfo[] Generateds(Reader reader)
		{
			return reader.ReadArrayAllocated<CompetitiveScore.PlayerInfo>();
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x00077B08 File Offset: 0x00075D08
		public static Dictionary<int, int> Dictionary(Reader reader)
		{
			return reader.ReadDictionary<int, int>();
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x00077B20 File Offset: 0x00075D20
		public static int[] Generateds(Reader reader)
		{
			return reader.ReadArrayAllocated<int>();
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x00077B38 File Offset: 0x00075D38
		public static Dictionary<string, string> Dictionary(Reader reader)
		{
			return reader.ReadDictionary<string, string>();
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x00077B50 File Offset: 0x00075D50
		public static WeaponData Generateds(Reader reader)
		{
			return new WeaponData
			{
				WeaponName = reader.ReadString(),
				SpawnChance = reader.ReadUInt32(AutoPackType.Packed),
				IsSpawnable = reader.ReadBoolean()
			};
		}
	}
}
