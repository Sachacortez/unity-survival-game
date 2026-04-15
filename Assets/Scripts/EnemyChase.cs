using UnityEngine;
using UnityEngine.AI;

public class EnemyChase : MonoBehaviour
{
    public Transform player;          
    public float chaseSpeed = 4f;
    public float catchDistance = 1.2f;

    private NavMeshAgent agent;
    private bool isActive = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = chaseSpeed;
        Invoke(nameof(ActivateChase), 2f);
    }

    void ActivateChase()
    {
        isActive = true;
    }

    void Update()
    {
        if (!isActive || player == null) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive()) 
        {
            agent.isStopped = true;
            return;
        }

        agent.SetDestination(player.position);

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist < catchDistance)
        {
            GameManager.Instance.TriggerLose("The enemy caught you!");
        }
        if (agent.pathStatus == UnityEngine.AI.NavMeshPathStatus.PathPartial ||
            agent.remainingDistance < 0.5f)
        {
            agent.ResetPath();
        }
    }

    public void SetSpeed(float speed)
    {
        agent.speed = speed;
        chaseSpeed = speed;
    }
}