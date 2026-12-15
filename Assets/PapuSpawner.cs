using UnityEngine;
using PurrNet;

public class PapuSpawner : NetworkIdentity
{
    [SerializeField] private NetworkIdentity _networkIdentity;
    [SerializeField] private float Radius = 2f;
    private Vector3 spawnPosition = new Vector3(0f, 0f, 0f);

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

        spawnPosition = new Vector3(this.transform.position.x + Random.Range(-1f * Radius, Radius), this.transform.position.y, this.transform.position.z + Random.Range(-5f, 5f));

        NetworkIdentity papu = Instantiate(_networkIdentity, spawnPosition, Quaternion.identity);

        papu.GiveOwnership(player);
    }

    protected override void OnDespawned()
    {
        networkManager.onPlayerLoadedScene -= OnPlayerLoadedScene;

        base.OnDespawned();
    }
}