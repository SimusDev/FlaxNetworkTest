using System;
using System.Collections.Generic;
using FlaxEngine;
using FlaxEngine.Networking;

namespace Character;

public class Movement : Script
{
    [ShowInEditor, Serialize] private CharacterController _character;

    [NetworkReplicated] public bool isLocal = false;

    public override void OnStart()
    {
        if (isLocal)
        {
            NetworkReplicator.SetObjectOwnership(this, NetworkManager.LocalClientId);
        }


    }

    public override void OnEnable()
    {
        NetworkReplicator.AddObject(this);
    }

    public override void OnDisable()
    {
        NetworkReplicator.RemoveObject(this);
    }

    public override void OnUpdate()
    {
    }
}

