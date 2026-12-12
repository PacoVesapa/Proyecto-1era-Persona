using UnityEngine;
using UnityEngine.AI;

public class EnemyNavigation : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform target;
    public bool isAlive = true;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        target = GameObject.FindGameObjectWithTag("Player").transform;

    }

    // Update is called once per frame
    void Update()
    {
        if (!isAlive)
        {
            return;
        }
        InvokeRepeating("UpdateTarget", 0f, 0.5f);
   
    }
    private void UpdateTarget()
    {
        if (!isAlive)
        {
            return;
        }
        agent.destination = target.position;

    }
}
