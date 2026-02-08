using System;
using FlaxEngine;
using FlaxEngine.Networking;

namespace Entity;

public class Health : Script
{
    public Action OnValueChanged;
    public Action OnValueMaxChanged;
    public Action OnDeath;

    [NetworkReplicated] private float Value
    {
        set
        {
            _value = value;
            _OnValueChanged();
            OnValueChanged?.Invoke();   
        }

        get
        {
            return _value;
        }
    }
    
    [NetworkReplicated] private float ValueMax
    {
        set
        {
            _valueMax = value;
            _OnValueMaxChanged();
            OnValueMaxChanged?.Invoke();   
        }

        get
        {
            return _valueMax;
        }
    }

    [Serialize, ShowInEditor] private float _value = 100f;
    [Serialize, ShowInEditor] private float _valueMax = 100f;

    
    private void _OnValueChanged()
    {
        
    }

    private void _OnValueMaxChanged()
    {
        
    }

    public override void OnStart()
    {
        
    }

}
