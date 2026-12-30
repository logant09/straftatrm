using System;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Serializing.Generated;
using FishNet.Transporting;
using UnityEngine;

// Token: 0x02000041 RID: 65
public class PlayerSpawnObject : NetworkBehaviour
{
	// Token: 0x06000334 RID: 820 RVA: 0x00019E6C File Offset: 0x0001806C
	public override void OnStartClient()
	{
		base.OnStartClient();
		if (!base.IsOwner)
		{
			base.gameObject.GetComponent<PlayerSpawnObject>().enabled = false;
		}
	}

	// Token: 0x06000335 RID: 821 RVA: 0x00019E90 File Offset: 0x00018090
	private void Update()
	{
		if (this.spawnedObject == null && Input.GetKeyDown(KeyCode.Alpha1))
		{
			this.SpawnObject(this.objToSpawn, base.transform, this);
		}
		if (this.spawnedObject != null && Input.GetKeyDown(KeyCode.Alpha2))
		{
			this.DespawnObject(this.spawnedObject);
		}
	}

	// Token: 0x06000336 RID: 822 RVA: 0x00019EEC File Offset: 0x000180EC
	[ServerRpc]
	public void SpawnObject(GameObject obj, Transform player, PlayerSpawnObject script)
	{
		this.RpcWriter___Server_SpawnObject_1585589339(obj, player, script);
	}

	// Token: 0x06000337 RID: 823 RVA: 0x00019F0B File Offset: 0x0001810B
	[ObserversRpc]
	public void SetSpawnedObject(GameObject spawned, PlayerSpawnObject script)
	{
		this.RpcWriter___Observers_SetSpawnedObject_1450126728(spawned, script);
	}

	// Token: 0x06000338 RID: 824 RVA: 0x00019F1C File Offset: 0x0001811C
	[ServerRpc(RequireOwnership = false)]
	public void DespawnObject(GameObject obj)
	{
		this.RpcWriter___Server_DespawnObject_1934289915(obj);
	}

	// Token: 0x0600033A RID: 826 RVA: 0x00019F34 File Offset: 0x00018134
	public virtual void NetworkInitialize___Early()
	{
		if (this.NetworkInitializeEarly_PlayerSpawnObject_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeEarly_PlayerSpawnObject_Assembly-CSharp.dll = true;
		base.RegisterServerRpc(0U, new ServerRpcDelegate(this.RpcReader___Server_SpawnObject_1585589339));
		base.RegisterObserversRpc(1U, new ClientRpcDelegate(this.RpcReader___Observers_SetSpawnedObject_1450126728));
		base.RegisterServerRpc(2U, new ServerRpcDelegate(this.RpcReader___Server_DespawnObject_1934289915));
	}

	// Token: 0x0600033B RID: 827 RVA: 0x00019F97 File Offset: 0x00018197
	public virtual void NetworkInitialize__Late()
	{
		if (this.NetworkInitializeLate_PlayerSpawnObject_Assembly-CSharp.dll)
		{
			return;
		}
		this.NetworkInitializeLate_PlayerSpawnObject_Assembly-CSharp.dll = true;
	}

	// Token: 0x0600033C RID: 828 RVA: 0x00019FAA File Offset: 0x000181AA
	public override void NetworkInitializeIfDisabled()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x0600033D RID: 829 RVA: 0x00019FB8 File Offset: 0x000181B8
	private void RpcWriter___Server_SpawnObject_1585589339(GameObject obj, Transform player, PlayerSpawnObject script)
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
		writer.WriteGameObject(obj);
		writer.WriteTransform(player);
		writer.Write___PlayerSpawnObjectFishNet.Serializing.Generated(script);
		base.SendServerRpc(0U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x0600033E RID: 830 RVA: 0x0001A0D4 File Offset: 0x000182D4
	public void RpcLogic___SpawnObject_1585589339(GameObject obj, Transform player, PlayerSpawnObject script)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(obj, player.position + player.forward, Quaternion.identity);
		base.ServerManager.Spawn(gameObject, null);
		this.SetSpawnedObject(gameObject, script);
	}

	// Token: 0x0600033F RID: 831 RVA: 0x0001A114 File Offset: 0x00018314
	private void RpcReader___Server_SpawnObject_1585589339(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		Transform player = PooledReader0.ReadTransform();
		PlayerSpawnObject script = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___PlayerSpawnObjectFishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsServer)
		{
			return;
		}
		if (!base.OwnerMatches(conn))
		{
			return;
		}
		this.RpcLogic___SpawnObject_1585589339(obj, player, script);
	}

	// Token: 0x06000340 RID: 832 RVA: 0x0001A178 File Offset: 0x00018378
	private void RpcWriter___Observers_SetSpawnedObject_1450126728(GameObject spawned, PlayerSpawnObject script)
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
		writer.WriteGameObject(spawned);
		writer.Write___PlayerSpawnObjectFishNet.Serializing.Generated(script);
		base.SendObserversRpc(1U, writer, channel, DataOrderType.Default, false, false, false);
		writer.Store();
	}

	// Token: 0x06000341 RID: 833 RVA: 0x0001A23B File Offset: 0x0001843B
	public void RpcLogic___SetSpawnedObject_1450126728(GameObject spawned, PlayerSpawnObject script)
	{
		script.spawnedObject = spawned;
	}

	// Token: 0x06000342 RID: 834 RVA: 0x0001A244 File Offset: 0x00018444
	private void RpcReader___Observers_SetSpawnedObject_1450126728(PooledReader PooledReader0, Channel channel)
	{
		GameObject spawned = PooledReader0.ReadGameObject();
		PlayerSpawnObject script = FishNet.Serializing.Generated.GeneratedReaders___Internal.Read___PlayerSpawnObjectFishNet.Serializing.Generateds(PooledReader0);
		if (!base.IsClient)
		{
			return;
		}
		this.RpcLogic___SetSpawnedObject_1450126728(spawned, script);
	}

	// Token: 0x06000343 RID: 835 RVA: 0x0001A288 File Offset: 0x00018488
	private void RpcWriter___Server_DespawnObject_1934289915(GameObject obj)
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
		Channel channel = Channel.Reliable;
		PooledWriter writer = WriterPool.GetWriter();
		writer.WriteGameObject(obj);
		base.SendServerRpc(2U, writer, channel, DataOrderType.Default);
		writer.Store();
	}

	// Token: 0x06000344 RID: 836 RVA: 0x0001A330 File Offset: 0x00018530
	public void RpcLogic___DespawnObject_1934289915(GameObject obj)
	{
		base.ServerManager.Despawn(obj, null);
	}

	// Token: 0x06000345 RID: 837 RVA: 0x0001A354 File Offset: 0x00018554
	private void RpcReader___Server_DespawnObject_1934289915(PooledReader PooledReader0, Channel channel, NetworkConnection conn)
	{
		GameObject obj = PooledReader0.ReadGameObject();
		if (!base.IsServer)
		{
			return;
		}
		this.RpcLogic___DespawnObject_1934289915(obj);
	}

	// Token: 0x06000346 RID: 838 RVA: 0x00019FAA File Offset: 0x000181AA
	public virtual void Awake()
	{
		this.NetworkInitialize___Early();
		this.NetworkInitialize__Late();
	}

	// Token: 0x06000347 RID: 839 RVA: 0x000023BA File Offset: 0x000005BA
	public virtual void Awake___UserLogic()
	{
	}

	// Token: 0x04000367 RID: 871
	public GameObject objToSpawn;

	// Token: 0x04000368 RID: 872
	public GameObject spawnedObject;

	// Token: 0x04000369 RID: 873
	private bool dll;

	// Token: 0x0400036A RID: 874
	private bool dll;
}
