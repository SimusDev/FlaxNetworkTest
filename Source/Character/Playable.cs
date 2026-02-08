using System;
using System.Collections.Generic;
using FlaxEngine;
using FlaxEngine.Networking;

namespace Character;

public class Playable : Script
{

    private static Playable _local = null;

    public override void OnEnable()
    {
        NetworkReplicator.AddObject(this);
        
        if (IsLocal())
        {
            _local = this;
        }

    }

    public override void OnDisable()
    {
        NetworkReplicator.RemoveObject(this);
    }


    public bool IsLocal()
    {
        return NetworkReplicator.IsObjectOwned(this) || NetworkReplicator.IsObjectOwned(Actor);
    }

    public static Playable GetLocal()
    {
        return _local;
    } 
}
