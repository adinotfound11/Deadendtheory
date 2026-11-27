using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;

// The enemy that chases the player
public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public NavMeshAgent agent;
    public float attackRange = 2; // How close to hurt
    public float damage = 20; // Damage every second

    PlayerHealth playerHealth;

    void Start()
    {
        playerHealth = player.GetComponent<PlayerHealth>();

        // Make the NavMesh if not made yet
        NavMeshSurface floor = FindAnyObjectByType<NavMeshSurface>();
        if (floor.navMeshData == null)
        {
            floor.BuildNavMesh();
        }

        // Agent needs the NavMesh first
        agent.enabled = true;
    }

    // Chase the player every frame
    void Update()
    {
        agent.SetDestination(player.position);

        // Hurt the player if close
        if (Vector3.Distance(transform.position, player.position) < attackRange)
        {
            playerHealth.TakeDamage(damage * Time.deltaTime);
        }
    }
}
