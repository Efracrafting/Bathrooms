using UnityEngine;
using UnityEngine.AI;

public class BacteriaScript : MonoBehaviour
{
    [SerializeField] private float velocidadBusqueda = 0.5f;

    private NavMeshAgent agent;
    private Transform jugadorCercano;

    private float siguienteBusqueda;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (Time.time >= siguienteBusqueda)
        {
            BuscarJugador();
            siguienteBusqueda = Time.time + velocidadBusqueda;
        }

        if (jugadorCercano != null && agent.isOnNavMesh)
        {
            agent.SetDestination(jugadorCercano.position);
        }
    }

    void BuscarJugador()
    {
        GameObject[] jugadores =
            GameObject.FindGameObjectsWithTag("Player");

        float distanciaMinima = Mathf.Infinity;
        jugadorCercano = null;

        foreach (GameObject jugador in jugadores)
        {
            float distancia =
                (jugador.transform.position - transform.position).sqrMagnitude;

            if (distancia < distanciaMinima)
            {
                distanciaMinima = distancia;
                jugadorCercano = jugador.transform;
            }
        }
    }
}
