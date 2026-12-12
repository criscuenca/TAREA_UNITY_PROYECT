using UnityEngine;

public class EnemigoInteligente : MonoBehaviour
{ 
    // Estados del enemigo
    private enum EnemyState
    {
        Patrol,
        Chase,
        Return
    }

    private EnemyState currentState = EnemyState.Patrol;

    // Puntos de patrullaje
    public Transform posA;
    public Transform posB;

    // Referencia al jugador
    public Transform targetCharacter;

    // Configuracion de movimiento
    public float speed = 3f;
    public float minDistance = 2f;

    // Configuracion del campo visual
    public float visionAngle = 90f;
    public float visionDistance = 8f;

    // Distancia maxima desde donde inicio la persecucion
    public float maxChaseDistance = 6f;

    // Velocidad de rotacion
    public float rotationSpeed = 360f;

    // Destino actual de patrullaje
    private Vector3 target;

    // Posicion donde abandono la patrulla
    private Vector3 lastPatrolPosition;

    // Inicializa el destino
    void Start()
    {
        if (posA != null && posB != null)
        {
            target = posB.position;
        }
    }

    // Controla los estados del enemigo
    void Update()
    {
        switch (currentState)
        {
            case EnemyState.Patrol:

                // Comprueba si detecta al jugador
                if (Looking())
                {
                    // Guarda la ultima posicion de patrulla
                    lastPatrolPosition = transform.position;

                    // Inicia la persecucion
                    currentState = EnemyState.Chase;
                }
                else
                {
                    PingPong();
                }

                break;

            case EnemyState.Chase:

                // Comprueba si se alejo demasiado
                if (Vector3.Distance(
                    transform.position,
                    lastPatrolPosition) >= maxChaseDistance)
                {
                    // Comienza el regreso
                    currentState = EnemyState.Return;
                }
                else
                {
                    Follower();
                }

                break;

            case EnemyState.Return:

                // Regresa al punto donde abandono la patrulla
                ReturnToPatrol();

                break;
        }
    }

    // Mueve al enemigo entre el punto A y B
    private void PingPong()
    {
        if (posA == null || posB == null) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime
        );

        // Orienta al enemigo hacia su destino
        FaceTarget(target);

        // Comprueba si llego al destino
        Vector3 goals = target - transform.position;

        if (goals.sqrMagnitude < 0.001f)
        {
            // Cambia el destino de patrullaje
            target = (target == posB.position)
                ? posA.position
                : posB.position;
        }
    }

    // Persigue al jugador
    private void Follower()
    {
        if (targetCharacter == null) return;

        // Calcula la direccion hacia el jugador
        Vector3 direction =
            targetCharacter.position - transform.position;

        // Comprueba la distancia minima
        if (direction.sqrMagnitude >
            minDistance * minDistance)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetCharacter.position,
                speed * Time.deltaTime
            );

            // Orienta al enemigo hacia el jugador
            FaceTarget(targetCharacter.position);
        }
    }

    // Detecta al jugador mediante producto punto
    private bool Looking()
    {
        if (targetCharacter == null)
            return false;

        // Calcula la direccion hacia el jugador
        Vector3 direction =
            targetCharacter.position - transform.position;

        // Evita calcular una direccion cero
        if (direction.sqrMagnitude < 0.0001f)
            return false;

        // Comprueba la distancia de vision
        if (direction.sqrMagnitude >
            visionDistance * visionDistance)
            return false;

        direction.Normalize();

        // Calcula el producto punto
        float dot = Vector3.Dot(
            transform.forward,
            direction
        );

        // Calcula el limite del angulo visual
        float limit = Mathf.Cos(
            (visionAngle / 2f) * Mathf.Deg2Rad
        );

        // Comprueba si esta dentro del campo visual
        return dot >= limit;
    }

    // Regresa a la ultima posicion de patrulla
    private void ReturnToPatrol()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            lastPatrolPosition,
            speed * Time.deltaTime
        );

        // Orienta al enemigo hacia el punto de regreso
        FaceTarget(lastPatrolPosition);

        // Comprueba si llego al punto de patrulla
        if (Vector3.Distance(
            transform.position,
            lastPatrolPosition) < 0.05f)
        {
            // Reanuda el patrullaje
            currentState = EnemyState.Patrol;
        }
    }

    // Orienta al enemigo hacia la direccion de movimiento
    private void FaceTarget(Vector3 destination)
    {
        Vector3 direction = destination - transform.position;

        // Ignora la diferencia de altura
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion rotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            rotation,
            rotationSpeed * Time.deltaTime
        );
    }
}
