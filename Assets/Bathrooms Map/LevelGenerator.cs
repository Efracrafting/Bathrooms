using UnityEngine;
using System.Collections.Generic;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private int radius = 3;
    [SerializeField] private int seed = 12345;

    [SerializeField] private float roomSizeX = 20f;
    [SerializeField] private float roomSizeZ = 20f;

    private GameObject[] rooms;
    private Transform player;

    private Vector2Int lastPlayerRoom;

    private Dictionary<Vector2Int, GameObject> generatedRooms =
        new Dictionary<Vector2Int, GameObject>();

    void Start()
    {
        rooms = Resources.LoadAll<GameObject>("Level1 Rooms");

        if (rooms.Length == 0)
        {
            Debug.LogError("No se encontraron habitaciones");
            return;
        }

        // Generación inicial alrededor de (0,0)
        // No necesita que el Player exista todavía.
        lastPlayerRoom = Vector2Int.zero;

        UpdateRooms(lastPlayerRoom);
    }

    void Update()
    {
        // Buscar al Player si PurrNet todavía no lo había creado.
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;

                lastPlayerRoom = GetPlayerRoom();

                UpdateRooms(lastPlayerRoom);
            }

            return;
        }

        Vector2Int currentPlayerRoom = GetPlayerRoom();

        // Solo actualizamos cuando cambia de habitación.
        if (currentPlayerRoom != lastPlayerRoom)
        {
            lastPlayerRoom = currentPlayerRoom;

            UpdateRooms(currentPlayerRoom);
        }
    }

    Vector2Int GetPlayerRoom()
    {
        int x = Mathf.FloorToInt(
            player.position.x / roomSizeX
        );

        int z = Mathf.FloorToInt(
            player.position.z / roomSizeZ
        );

        return new Vector2Int(x, z);
    }

    void UpdateRooms(Vector2Int playerRoom)
    {
        // -----------------------------
        // GENERAR HABITACIONES
        // -----------------------------

        for (int x = -radius; x <= radius; x++)
        {
            for (int z = -radius; z <= radius; z++)
            {
                // Distancia Manhattan.
                // Esto produce el rombo.
                if (Mathf.Abs(x) + Mathf.Abs(z) > radius)
                    continue;

                Vector2Int gridPosition =
                    new Vector2Int(
                        playerRoom.x + x,
                        playerRoom.y + z
                    );

                if (!generatedRooms.ContainsKey(gridPosition))
                {
                    GenerateRoom(gridPosition);
                }
            }
        }

        // -----------------------------
        // ENCONTRAR HABITACIONES LEJANAS
        // -----------------------------

        List<Vector2Int> roomsToRemove =
            new List<Vector2Int>();

        foreach (Vector2Int position in generatedRooms.Keys)
        {
            int distanceX =
                Mathf.Abs(position.x - playerRoom.x);

            int distanceZ =
                Mathf.Abs(position.y - playerRoom.y);

            // Misma distancia Manhattan.
            if (distanceX + distanceZ > radius)
            {
                roomsToRemove.Add(position);
            }
        }

        // -----------------------------
        // ELIMINAR HABITACIONES LEJANAS
        // -----------------------------

        foreach (Vector2Int position in roomsToRemove)
        {
            Destroy(generatedRooms[position]);

            generatedRooms.Remove(position);
        }
    }

    void GenerateRoom(Vector2Int gridPosition)
    {
        // Seed único para esta posición.
        int roomSeed;

        unchecked
        {
            roomSeed = seed;
            roomSeed = roomSeed * 31 + gridPosition.x;
            roomSeed = roomSeed * 31 + gridPosition.y;
        }

        System.Random random =
            new System.Random(roomSeed);

        int roomIndex =
            random.Next(rooms.Length);

        GameObject prefab =
            rooms[roomIndex];

        Vector3 worldPosition =
            new Vector3(
                gridPosition.x * roomSizeX,
                0f,
                gridPosition.y * roomSizeZ
            );

        GameObject room =
            Instantiate(
                prefab,
                worldPosition,
                Quaternion.identity
            );

        room.name =
            prefab.name +
            " [" +
            gridPosition.x +
            ", " +
            gridPosition.y +
            "]";

        generatedRooms.Add(
            gridPosition,
            room
        );
    }
}