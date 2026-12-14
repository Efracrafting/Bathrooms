using UnityEngine;
using PurrNet;
using System;
public class PapuSpawner : NetworkIdentity
{
    [SerializeField] private NetworkIdentity _networkIdentity;
    [SerializeField] private Vector3 spawnPosition = new Vector3(0f, 0f, 0f);

    protected override void OnSpawned()
    {
        base.OnSpawned();
        spawnPosition = new Vector3(UnityEngine.Random.Range(-5f, 5f), 0f, UnityEngine.Random.Range(-5f, 5f));
        Instantiate(_networkIdentity, spawnPosition, Quaternion.identity);
    }   

}
