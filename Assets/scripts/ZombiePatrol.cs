using UnityEngine;
using UnityEngine.AI;

public class ZombiePatrol : MonoBehaviour
{
    
    public Transform[] patrolPoints;
    public Transform playerTarget;
    private NavMeshAgent monsterAgent;
    private int currentPointIndex = 0;
    void Start()
    {
        monsterAgent = GetComponent<NavMeshAgent>();
       
        if (playerTarget == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                playerTarget = playerObj.transform;
            }
        }
        if (patrolPoints.Length > 0)
        {
            GoToNextPoint();
        }
        else
        {
            Debug.LogError("Добавь точки патрулирования в массив patrolPoints!");
        }
    }
    void Update()
    {
        if (monsterAgent == null || patrolPoints.Length == 0) return;
        
        if (playerTarget != null)
        {
            
            float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);
          
            if (distanceToPlayer < 1.5f)
            {
                CatchPlayer();
                return; 
            }
        }

        if (!monsterAgent.pathPending && monsterAgent.remainingDistance < 0.5f)
        {
            GoToNextPoint();
        }
    }
    void GoToNextPoint()
    {
        monsterAgent.destination = patrolPoints[currentPointIndex].position;
        currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
    }
    void CatchPlayer()
    {
        Debug.Log("Монстр поймал игрока");
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}


