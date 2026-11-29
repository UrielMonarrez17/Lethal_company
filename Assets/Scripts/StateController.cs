using UnityEngine;
using UnityEngine.AI;

public class StateController : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;
    public Transform player;
    protected State currentState;

    [Header("Configuracion Inicial")]
    public bool startSleeping = false;
    public float wakeUpDistance = 6.0f;

    protected virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        if (startSleeping)
        {
            currentState = new Sleep(this.gameObject, agent, animator, player);
        }
        else
        {
            currentState = new Idle(this.gameObject, agent, animator, player);
        }
    }

    protected virtual void Update()
    {
        if (currentState != null)
        {
            currentState = currentState.Process();
        }
    }
}
