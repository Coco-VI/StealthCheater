using UnityEngine;
using UnityEngine.AI;

public class ProfessorAI : MonoBehaviour
{
    [Header("Navigation")]
    public Transform[] patrolPoints;
    private int currentPatrolIndex = -1;
    private NavMeshAgent agent;

    private Vector3 finalTarget;
    private Vector3 intermediateTarget;
    private bool movingOnXFirst;
    private bool movingToIntermediate = false;

    [Header("Vision")]
    public float viewDistance = 10f;
    [Range(0, 180)]
    public float viewAngle = 60f;
    public LayerMask obstacleMask;
    public LayerMask playerMask;

    private Transform player;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player").transform;

        ChooseNewPatrolPoint();
    }

    void Update()
    {
        Patrol();
        DetectPlayer();
    }

    void Patrol()
    {
        if (patrolPoints.Length == 0) return;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            if (movingToIntermediate)
            {
                agent.SetDestination(finalTarget);
                movingToIntermediate = false;
            }
            else
            {
                ChooseNewPatrolPoint();
            }
        }
    }

    void ChooseNewPatrolPoint()
    {
        int newIndex;

        do
        {
            newIndex = Random.Range(0, patrolPoints.Length);
        }
        while (newIndex == currentPatrolIndex);

        currentPatrolIndex = newIndex;

        finalTarget = patrolPoints[currentPatrolIndex].position;

        movingOnXFirst = Random.value > 0.5f;

        Vector3 currentPos = transform.position;

        if (movingOnXFirst)
        {
            intermediateTarget = new Vector3(finalTarget.x, currentPos.y, currentPos.z);
        }
        else
        {
            intermediateTarget = new Vector3(currentPos.x, currentPos.y, finalTarget.z);
        }

        movingToIntermediate = true;
        agent.SetDestination(intermediateTarget);
    }

    void DetectPlayer()
    {
        Vector3 directionToPlayer = player.position - transform.position;
        float distanceToPlayer = directionToPlayer.magnitude;

        if (distanceToPlayer > viewDistance)
            return;

        float angle = Vector3.Angle(transform.forward, directionToPlayer);

        if (angle > viewAngle / 2f)
            return;

        if (!Physics.Raycast(
            transform.position + Vector3.up * 1.6f,
            directionToPlayer.normalized,
            distanceToPlayer,
            obstacleMask))
        {
            Debug.Log("Le professeur a vu le joueur !");
            GameOver();
        }
    }

    void GameOver()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameOver");
    }
}