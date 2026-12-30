using System;
using System.Collections.Generic;
using System.Linq;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Serializing.Generated;
using FishNet.Transporting;
using HeathenEngineering.PhysKit;
using UnityEngine;

// Token: 0x02000017 RID: 23
[RequireComponent(typeof(BallisticPathFollow))]
public class BallisticPathFollowSyncer : NetworkBehaviour
{
	// Token: 0x0600008B RID: 139 RVA: 0x00004C65 File Offset: 0x00002E65
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.Awake___UserLogic();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600008C RID: 140 RVA: 0x00004C79 File Offset: 0x00002E79
	private void Start()
	{
		base.gameObject.SetActive(true);
	}

	// Token: 0x0600008D RID: 141 RVA: 0x00004C88 File Offset: 0x00002E88
	[ObserversRpc(ExcludeOwner = true)]
	public void ReconcileTheThing(Vector3 position, Quaternion rotation, BallisticPathFollowSyncData data)
	{
		this.RpcWriter___Observers_ReconcileTheThing_3122646897(position, rotation, data);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x00004CA7 File Offset: 0x00002EA7
	[ServerRpc]
	public void ReconcileTheThingServer(Vector3 position, Quaternion rotation, BallisticPathFollowSyncData data)
	{
		this.RpcWriter___Server_ReconcileTheThingServer_3122646897(position, rotation, data);
	}

	// Token: 0x0600008F RID: 143 RVA: 0x00004CBC File Offset: 0x00002EBC
	private void FixedUpdate()
	{
		if (!base.IsOwner)
		{
			return;
		}
		this._fixedUpdateCount += 1U;
		if (this._fixedUpdateCount % 15U != 0U)
		{
			return;
		}
		BallisticPath[] array = this.pathFollow.path.Skip(this.previousLength).ToArray<BallisticPath>();
		if (array.Length == 0)
		{
			return;
		}
		BallisticPathFollowSyncData data = new BallisticPathFollowSyncData
		{
			time = this.pathFollow.time,
			previous = this.pathFollow.previous,
			playing = this.pathFollow.playing,
			path = array,
			isAppending = true
		};
		this.previousLength = this.pathFollow.path.Count;
		this.ReconcileTheThingServer(base.transform.position, base.transform.rotation, data);
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00004D90 File Offset: 0x00002F90
	[ObserversRpc(RunLocally = true)]
	public void Shoot(trickShotData data, int id)
	{
		this.RpcWriter___Observers_Shoot_170526399(data, id);
		this.RpcLogic___Shoot_170526399(data, id);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00004DBC File Offset: 0x00002FBC
	public void ShootNonRPC(trickShotData data, int id)
	{
		BallisticPathFollowSyncer.idToSyncer[id] = this;
		base.gameObject.SetActive(true);
		this.pathFollow.projectile = new BallisticsData
		{
			velocity = data.forward * data.speed,
			radius = data.radius
		};
		this.pathFollow.path = data.prediction.ToList<BallisticPath>();
	}

	// Token: 0x06000094 RID: 148 RVA: 0x00004E44 File Offset: 0x00003044
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_BallisticPathFollowSyncer_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_BallisticPathFollowSyncer_Assembly-CSharp.dll = true;
		base.RegisterObserversRpc(0U, new ClientRpcDelegate(this.RpcReader___Observers_ReconcileTheThing_3122646897));
		base.RegisterServerRpc(1U, new ServerRpcDelegate(this.RpcReader___Server_ReconcileTheThingServer_3122646897));
		base.RegisterObserversRpc(2U, new ClientRpcDelegate(this.RpcReader___Observers_Shoot_170526399));
	}

	// Token: 0x06000095 RID: 149 RVA: 0x00004EA7 File Offset: 0x000030A7
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_BallisticPathFollowSyncer_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_BallisticPathFollowSyncer_Assembly-CSharp.dll = true;
	}

	// Token: 0x06000096 RID: 150 RVA: 0x00004EBA File Offset: 0x000030BA
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000097 RID: 151 RVA: 0x00004EC8 File Offset: 0x000030C8
	private void RpcWriter___Observers_ReconcileTheThing_3122646897(Vector3 position, Quaternion rotation, BallisticPathFollowSyncData data)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteVector3(position);
		writer.WriteQuaternion(rotation, AutoPackType.Packed);
		writer.Write___BallisticPathFollowSyncDataFishNet.Serializing.Generated(data);
		base.SendObserversRpc(0U, writer, channel, DataOrderType.Default, false, false, true);
		writer.Store();
	}

	// Token: 0x06000098 RID: 152 RVA: 0x00004FA0 File Offset: 0x000031A0
	public void RpcLogic___ReconcileTheThing_3122646897(Vector3 position, Quaternion rotation, BallisticPathFollowSyncData data)
	{
		this.pathFollow.previous = data.previous;
		this.pathFollow.playing = data.playing;
		if (!data.isAppending)
		{
			this.pathFollow.path = data.path.ToList<BallisticPath>();
			this.previousLength = data.path.Length;
		}
		else
		{
			this.pathFollow.path = this.pathFollow.path.Take(this.previousLength).ToList<BallisticPath>();
			this.pathFollow.path.AddRange(data.path);
			this.previousLength += data.path.Length;
		}
		if (Vector3.Distance(base.transform.position, position) < 5f)
		{
			this.pathFollow.time = data.time;
			base.transform.SetPositionAndRotation(position, rotation);
		}
	}

	// Token: 0x06000099 RID: 153 RVA: 0x00005084 File Offset: 0x00003284
	private void RpcReader___Observers_ReconcileTheThing_3122646897(PooledReader PooledReader0, Channel channel)
	{
		Vector3 position = PooledReader0.ReadVector3();
		Quaternion rotation = PooledReader0.ReadQuaternion(AutoPackType.Packed);
		BallisticPathFollowSyncData data = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___BallisticPathFollowSyncDataFishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___ReconcileTheThing_3122646897(position, rotation, data);
	}

	// Token: 0x0600009A RID: 154 RVA: 0x000050DC File Offset: 0x000032DC
	private void RpcWriter___Server_ReconcileTheThingServer_3122646897(Vector3 position, Quaternion rotation, BallisticPathFollowSyncData data)
	{
		if (!base.IsClient)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because client is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off.");
			}
			return;
		}
		if (!base.IsOwner)
		{
			NetworkManager networkManager2 = base.NetworkManager;
			if (networkManager2 == null)
			{
				networkManager2 = InstanceFinder.NetworkManager;
			}
			if (networkManager2 != null)
			{
				networkManager2.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because you are not the owner of this object. .");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteVector3(position);
		writer.WriteQuaternion(rotation, AutoPackType.Packed);
		writer.Write___BallisticPathFollowSyncDataFishNet.Serializing.Generated(data);
		base.SendServerRpc(1U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x0600009B RID: 155 RVA: 0x000051FC File Offset: 0x000033FC
	public void RpcLogic___ReconcileTheThingServer_3122646897(Vector3 position, Quaternion rotation, BallisticPathFollowSyncData data)
	{
		this.ReconcileTheThing(position, rotation, data);
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00005208 File Offset: 0x00003408
	private void RpcReader___Server_ReconcileTheThingServer_3122646897(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		Vector3 position = PooledReader0.ReadVector3();
		Quaternion rotation = PooledReader0.ReadQuaternion(AutoPackType.Packed);
		BallisticPathFollowSyncData data = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___BallisticPathFollowSyncDataFishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___ReconcileTheThingServer_3122646897(position, rotation, data);
	}

	// Token: 0x0600009D RID: 157 RVA: 0x00005274 File Offset: 0x00003474
	private void RpcWriter___Observers_Shoot_170526399(trickShotData data, int id)
	{
		if (!base.IsServer)
		{
			NetworkManager networkManager = base.NetworkManager;
			if (networkManager == null)
			{
				networkManager = InstanceFinder.NetworkManager;
			}
			if (networkManager != null)
			{
				networkManager.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			else
			{
				Debug.LogWarning("Cannot complete action because server is not active. This may also occur if the object is not yet initialized or if it does not contain a NetworkObject component. This message may be disabled by setting the Logging field in your attribute to LoggingType.Off");
			}
			return;
		}
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.Write___trickShotDataFishNet.Serializing.Generated(data);
		writer.WriteInt32(id, AutoPackType.Packed);
		base.SendObserversRpc(2U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x0600009E RID: 158 RVA: 0x0000533C File Offset: 0x0000353C
	public void RpcLogic___Shoot_170526399(trickShotData data, int id)
	{
		this.pathFollow.projectile = new BallisticsData
		{
			velocity = data.forward * data.speed,
			radius = data.radius
		};
		this.pathFollow.path = data.prediction.ToList<BallisticPath>();
		if (base.IsOwner)
		{
			BallisticPathFollowSyncer ballisticPathFollowSyncer;
			if (!BallisticPathFollowSyncer.idToSyncer.TryGetValue(id, out ballisticPathFollowSyncer))
			{
				return;
			}
			this.pathFollow.time = ballisticPathFollowSyncer.pathFollow.time;
			this.pathFollow.previous = ballisticPathFollowSyncer.pathFollow.previous;
			this.pathFollow.playing = ballisticPathFollowSyncer.pathFollow.playing;
			this.pathFollow.path = ballisticPathFollowSyncer.pathFollow.path;
			base.transform.SetPositionAndRotation(ballisticPathFollowSyncer.transform.position, ballisticPathFollowSyncer.transform.rotation);
			BallisticPathFollowSyncData data2 = new BallisticPathFollowSyncData
			{
				previous = this.pathFollow.previous,
				playing = this.pathFollow.playing,
				path = this.pathFollow.path.ToArray(),
				isAppending = false
			};
			this.previousLength = this.pathFollow.path.Count;
			this.ReconcileTheThingServer(base.transform.position, base.transform.rotation, data2);
			UnityEngine.Object.Destroy(ballisticPathFollowSyncer.gameObject);
		}
	}

	// Token: 0x0600009F RID: 159 RVA: 0x000054B8 File Offset: 0x000036B8
	private void RpcReader___Observers_Shoot_170526399(PooledReader PooledReader0, Channel channel)
	{
		trickShotData data = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___trickShotDataFishNet.Serializing.Generateds(PooledReader0);
		int id = PooledReader0.ReadInt32(AutoPackType.Packed);
		if (!base.IsClient)
		{
			return;
		}
		if (base.IsHost)
		{
			return;
		}
		this.RpcLogic___Shoot_170526399(data, id);
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00005509 File Offset: 0x00003709
	public virtual void Awake___UserLogic()
	{
		this.pathFollow = base.GetComponent<BallisticPathFollow>();
		base.gameObject.SetActive(true);
	}

	// Token: 0x04000098 RID: 152
	private BallisticPathFollow pathFollow;

	// Token: 0x04000099 RID: 153
	private int previousLength;

	// Token: 0x0400009A RID: 154
	private uint _fixedUpdateCount;

	// Token: 0x0400009B RID: 155
	public static Dictionary<int, BallisticPathFollowSyncer> idToSyncer = new Dictionary<int, BallisticPathFollowSyncer>();

	// Token: 0x0400009C RID: 156
	private bool dll;

	// Token: 0x0400009D RID: 157
	private bool dll;
}
