using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HeathenEngineering.PhysKit;
using UnityEngine;

namespace FishNet.Serializing.Generated
{
	// Token: 0x020001F0 RID: 496
	[StructLayout(LayoutKind.Auto, CharSet = CharSet.Auto)]
	public static class GeneratedWriters___Internal
	{
		// Token: 0x060012EC RID: 4844 RVA: 0x00076F44 File Offset: 0x00075144
		[RuntimeInitializeOnLoadMethod]
		private static void InitializeOnce()
		{
			GenericWriter<ChatBroadcast.Message>.Write = new Action<Writer, ChatBroadcast.Message>(GeneratedWriters___Internal.Write___ChatBroadcast/MessageFishNet.Serializing.Generated);
			GenericWriter<BallisticPathFollowSyncData>.Write = new Action<Writer, BallisticPathFollowSyncData>(GeneratedWriters___Internal.Write___BallisticPathFollowSyncDataFishNet.Serializing.Generated);
			GenericWriter<BallisticPath>.Write = new Action<Writer, BallisticPath>(GeneratedWriters___Internal.Write___HeathenEngineering.PhysKit.BallisticPathFishNet.Serializing.Generated);
			GenericWriter<Step>.Write = new Action<Writer, Step>(GeneratedWriters___Internal.Write___HeathenEngineering.PhysKit.StepFishNet.Serializing.Generated);
			GenericWriter<Step[]>.Write = new Action<Writer, Step[]>(GeneratedWriters___Internal.Write___HeathenEngineering.PhysKit.Step[]FishNet.Serializing.Generated);
			GenericWriter<RaycastHit>.Write = new Action<Writer, RaycastHit>(GeneratedWriters___Internal.Write___UnityEngine.RaycastHitFishNet.Serializing.Generated);
			GenericWriter<RaycastHit?>.Write = new Action<Writer, RaycastHit?>(GeneratedWriters___Internal.Write___System.Nullable`1<UnityEngine.RaycastHit>FishNet.Serializing.Generated);
			GenericWriter<BallisticPath[]>.Write = new Action<Writer, BallisticPath[]>(GeneratedWriters___Internal.Write___HeathenEngineering.PhysKit.BallisticPath[]FishNet.Serializing.Generated);
			GenericWriter<trickShotData>.Write = new Action<Writer, trickShotData>(GeneratedWriters___Internal.Write___trickShotDataFishNet.Serializing.Generated);
			GenericWriter<PlayerHealth>.Write = new Action<Writer, PlayerHealth>(GeneratedWriters___Internal.Write___PlayerHealthFishNet.Serializing.Generated);
			GenericWriter<PlayerValues>.Write = new Action<Writer, PlayerValues>(GeneratedWriters___Internal.Write___PlayerValuesFishNet.Serializing.Generated);
			GenericWriter<PlayerSpawnObject>.Write = new Action<Writer, PlayerSpawnObject>(GeneratedWriters___Internal.Write___PlayerSpawnObjectFishNet.Serializing.Generated);
			GenericWriter<FirstPersonController>.Write = new Action<Writer, FirstPersonController>(GeneratedWriters___Internal.Write___FirstPersonControllerFishNet.Serializing.Generated);
			GenericWriter<ClientInstance>.Write = new Action<Writer, ClientInstance>(GeneratedWriters___Internal.Write___ClientInstanceFishNet.Serializing.Generated);
			GenericWriter<List<int>>.Write = new Action<Writer, List<int>>(GeneratedWriters___Internal.Write___System.Collections.Generic.List`1<System.Int32>FishNet.Serializing.Generated);
			GenericWriter<VictoryMenu.WeaponPresetMode>.Write = new Action<Writer, VictoryMenu.WeaponPresetMode>(GeneratedWriters___Internal.Write___VictoryMenu/WeaponPresetModeFishNet.Serializing.Generated);
			GenericWriter<string[]>.Write = new Action<Writer, string[]>(GeneratedWriters___Internal.Write___System.String[]FishNet.Serializing.Generated);
			GenericWriter<Weapon>.Write = new Action<Writer, Weapon>(GeneratedWriters___Internal.Write___WeaponFishNet.Serializing.Generated);
			GenericWriter<CompetitiveScore.PlayerInfo>.Write = new Action<Writer, CompetitiveScore.PlayerInfo>(GeneratedWriters___Internal.Write___CompetitiveScore/PlayerInfoFishNet.Serializing.Generated);
			GenericWriter<CompetitiveScore.PlayerInfo[]>.Write = new Action<Writer, CompetitiveScore.PlayerInfo[]>(GeneratedWriters___Internal.Write___CompetitiveScore/PlayerInfo[]FishNet.Serializing.Generated);
			GenericWriter<Dictionary<int, int>>.Write = new Action<Writer, Dictionary<int, int>>(GeneratedWriters___Internal.Write___System.Collections.Generic.Dictionary`2<System.Int32,System.Int32>FishNet.Serializing.Generated);
			GenericWriter<int[]>.Write = new Action<Writer, int[]>(GeneratedWriters___Internal.Write___System.Int32[]FishNet.Serializing.Generated);
			GenericWriter<Dictionary<string, string>>.Write = new Action<Writer, Dictionary<string, string>>(GeneratedWriters___Internal.Write___System.Collections.Generic.Dictionary`2<System.String,System.String>FishNet.Serializing.Generated);
			GenericWriter<WeaponData>.Write = new Action<Writer, WeaponData>(GeneratedWriters___Internal.Write___WeaponDataFishNet.Serializing.Generated);
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x000770EC File Offset: 0x000752EC
		public static void Generated(this Writer writer, ChatBroadcast.Message value)
		{
			writer.WriteString(value.username);
			writer.WriteString(value.message);
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x00077120 File Offset: 0x00075320
		public static void Generated(this Writer writer, BallisticPathFollowSyncData value)
		{
			writer.WriteSingle(value.time, AutoPackType.Unpacked);
			writer.WriteInt32(value.previous, AutoPackType.Packed);
			writer.WriteBoolean(value.playing);
			writer.Write___HeathenEngineering.PhysKit.BallisticPath[]FishNet.Serializing.Generated(value.path);
			writer.WriteBoolean(value.isAppending);
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x00077194 File Offset: 0x00075394
		public static void Generated(this Writer writer, BallisticPath value)
		{
			writer.Write___HeathenEngineering.PhysKit.Step[]FishNet.Serializing.Generated(value.steps);
			writer.WriteSingle(value.flightDistance, AutoPackType.Unpacked);
			writer.WriteSingle(value.flightTime, AutoPackType.Unpacked);
			writer.Write___System.Nullable`1<UnityEngine.RaycastHit>FishNet.Serializing.Generated(value.impact);
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x000771F4 File Offset: 0x000753F4
		public static void Generated(this Writer writer, Step value)
		{
			writer.WriteVector3(value.position);
			writer.WriteVector3(value.velocity);
			writer.WriteSingle(value.time, AutoPackType.Unpacked);
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0007723C File Offset: 0x0007543C
		public static void Generated(this Writer writer, Step[] value)
		{
			writer.WriteArray<Step>(value);
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x00077258 File Offset: 0x00075458
		public static void Generated(this Writer writer, RaycastHit value)
		{
			writer.WriteVector3(value.m_Point);
			writer.WriteVector3(value.m_Normal);
			writer.WriteUInt32(value.m_FaceID, AutoPackType.Packed);
			writer.WriteSingle(value.m_Distance, AutoPackType.Unpacked);
			writer.WriteVector2(value.m_UV);
			writer.WriteInt32(value.m_Collider, AutoPackType.Packed);
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x000772E0 File Offset: 0x000754E0
		public static void Nullable(this Writer writer, RaycastHit? value)
		{
			if (value == null)
			{
				writer.WriteBoolean(true);
				return;
			}
			writer.WriteBoolean(false);
			writer.Write___UnityEngine.RaycastHitFishNet.Serializing.Generated(value.Value);
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x00077328 File Offset: 0x00075528
		public static void Generated(this Writer writer, BallisticPath[] value)
		{
			writer.WriteArray<BallisticPath>(value);
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x00077344 File Offset: 0x00075544
		public static void Generated(this Writer writer, trickShotData value)
		{
			writer.WriteVector3(value.forward);
			writer.WriteSingle(value.speed, AutoPackType.Unpacked);
			writer.WriteSingle(value.radius, AutoPackType.Unpacked);
			writer.Write___HeathenEngineering.PhysKit.BallisticPath[]FishNet.Serializing.Generated(value.prediction);
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x000773A4 File Offset: 0x000755A4
		public static void Generated(this Writer writer, PlayerHealth value)
		{
			writer.WriteNetworkBehaviour(value);
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x000773C0 File Offset: 0x000755C0
		public static void Generated(this Writer writer, PlayerValues value)
		{
			writer.WriteNetworkBehaviour(value);
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x000773DC File Offset: 0x000755DC
		public static void Generated(this Writer writer, PlayerSpawnObject value)
		{
			writer.WriteNetworkBehaviour(value);
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x000773F8 File Offset: 0x000755F8
		public static void Generated(this Writer writer, FirstPersonController value)
		{
			writer.WriteNetworkBehaviour(value);
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x00077414 File Offset: 0x00075614
		public static void Generated(this Writer writer, ClientInstance value)
		{
			writer.WriteNetworkBehaviour(value);
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x00077430 File Offset: 0x00075630
		public static void List(this Writer writer, List<int> value)
		{
			writer.WriteList<int>(value);
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x0007744C File Offset: 0x0007564C
		public static void Generated(this Writer writer, VictoryMenu.WeaponPresetMode value)
		{
			writer.WriteInt32((int)value, AutoPackType.Packed);
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x0007746C File Offset: 0x0007566C
		public static void Generated(this Writer writer, string[] value)
		{
			writer.WriteArray<string>(value);
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x00077488 File Offset: 0x00075688
		public static void Generated(this Writer writer, Weapon value)
		{
			writer.WriteNetworkBehaviour(value);
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x000774A4 File Offset: 0x000756A4
		public static void Generated(this Writer writer, CompetitiveScore.PlayerInfo value)
		{
			writer.WriteUInt64(value.SteamId, AutoPackType.Packed);
			writer.WriteInt32(value.TeamId, AutoPackType.Packed);
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x000774E0 File Offset: 0x000756E0
		public static void Generated(this Writer writer, CompetitiveScore.PlayerInfo[] value)
		{
			writer.WriteArray<CompetitiveScore.PlayerInfo>(value);
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x000774FC File Offset: 0x000756FC
		public static void Dictionary(this Writer writer, Dictionary<int, int> value)
		{
			writer.WriteDictionary<int, int>(value);
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x00077518 File Offset: 0x00075718
		public static void Generated(this Writer writer, int[] value)
		{
			writer.WriteArray<int>(value);
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x00077534 File Offset: 0x00075734
		public static void Dictionary(this Writer writer, Dictionary<string, string> value)
		{
			writer.WriteDictionary<string, string>(value);
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x00077550 File Offset: 0x00075750
		public static void Generated(this Writer writer, WeaponData value)
		{
			writer.WriteString(value.WeaponName);
			writer.WriteUInt32(value.SpawnChance, AutoPackType.Packed);
			writer.WriteBoolean(value.IsSpawnable);
		}
	}
}
