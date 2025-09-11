using UnityEngine;
using UnityEngine.AI;
using Adventure.Utils;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private State startingState;
    [SerializeField] private float roamingDistanceMax = 7f;
    [SerializeField] private float roamingDistanceMin = 3f;
    [SerializeField] private float roamingTimerMax = 2f;

    private NavMeshAgent navMeshAgengt;
    private State state;
    private float roamingTime;
    private Vector3 romPosition;
    private Vector3 startingPosition;

    private enum State
    {
        Roaming
    }

    /*private void Start()
    {
        startingPosition = transform.position;
    }*/

    private void Awake()
    {
        navMeshAgengt = GetComponent<NavMeshAgent>();
        navMeshAgengt.updateRotation = false;
        navMeshAgengt.updateUpAxis = false;
        state = startingState;
    }

    private void Update()
    {
        switch (state)
        {
            default:
            case State.Roaming:
                roamingTime -= Time.deltaTime; //גנולÿ לוזהף פנוילאלט
                if (roamingTime < 0)
                {
                    Roaming();
                    roamingTime = roamingTimerMax;
                }
                break;
        }
    }

    private void Roaming()
    {
        startingPosition = transform.position; 
        romPosition = GetRoamingPosition();
        ChangeFacingDirection(startingPosition, romPosition);
        navMeshAgengt.SetDestination(romPosition);
    }

    private Vector3 GetRoamingPosition() => startingPosition + AdUtils.GetRandomDir() * UnityEngine.Random.Range(roamingDistanceMin, roamingDistanceMax);

    private void ChangeFacingDirection(Vector3 sourcePosition, Vector3 targetPosition)
    {
        if (sourcePosition.x > targetPosition.x)
        {
            transform.rotation = Quaternion.Euler(0, -180, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }
}
