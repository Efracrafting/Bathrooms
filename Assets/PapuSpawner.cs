using UnityEngine;
using PurrNet;

public class PapuSpawner : NetworkIdentity
{
    [SerializeField] private NetworkIdentity _networkIdentity;
    [SerializeField] private Vector3 spawnPosition = new Vector3(0f, 0f, 0f);

    protected override void OnSpawned()
    {
        base.OnSpawned();

        networkManager.onPlayerLoadedScene += OnPlayerLoadedScene;
    }

    private void OnPlayerLoadedScene(PlayerID player, SceneID scene, bool asServer)
    {
        // Solo el servidor spawnea
        if (!asServer)
            return;

        spawnPosition = new Vector3(
            Random.Range(-5f, 5f),
            0f,
            Random.Range(-5f, 5f)
        );

        NetworkIdentity papu = Instantiate(
            _networkIdentity,
            spawnPosition,
            Quaternion.identity
        );

        papu.GiveOwnership(player);
    }

    protected override void OnDespawned()
    {
        networkManager.onPlayerLoadedScene -= OnPlayerLoadedScene;

        base.OnDespawned();
    }
}