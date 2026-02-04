using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using FlaxEngine;
using FlaxEngine.Networking;

namespace Game;

public class PlayerSpawner : Script
{

    [ShowInEditor, Serialize] private Prefab _prefab;

    private Dictionary<uint, Actor> _players = new();


    public override void OnStart()
    {
        if (NetworkManager.IsServer || NetworkManager.IsHost)
        {
            foreach(NetworkClient client in NetworkManager.Clients)
            {
                OnClientConnected(client.ClientId);   
            }

            if (NetworkManager.IsHost)
            {
                OnClientConnected(NetworkManager.ServerClientId);
            }

            //NetworkManager.ClientConnected += OnClientConnected;
            //NetworkManager.ClientDisconnected += OnClientDisconnected;
        }



    }

    private void OnClientConnected(uint clientId)
    {
        Actor actor = PrefabManager.SpawnPrefab(_prefab);
        actor.Position = Actor.Position;
        _players[clientId] = actor;
        actor.GetScript<Character.Movement>().isLocal = true;
        NetworkReplicator.SpawnObject(actor);

    }


    private void OnClientDisconnected(uint clientId)
    {
        Actor actor = _players[clientId];
        NetworkReplicator.DespawnObject(actor);
        Destroy(actor);
    }

}
