using UnityEngine;
using PurrNet;
using System;
public class PapuSpawner : NetworkIdentity
{
    [SerializeField] private NetworkIdentity _networkIdentity;
    protected override void OnSpawned()
    {
        base.OnSpawned();

        
        Instantiate(_networkIdentity,Vector3.zero, Quaternion.identity);
    }   

}
