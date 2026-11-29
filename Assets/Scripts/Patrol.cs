using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class Patrol : State
{
    private List<GameObject> allCheckpoints;
    private int currentCheckpointIndex = 0;

    private static List<GameObject> GetCheckpoints()
    {
        List<GameObject> checkpoints = new List<GameObject>();
        try
        {
            checkpoints.AddRange(GameObject.FindGameObjectsWithTag("Checkpoint"));
            checkpoints = checkpoints.OrderBy(waypoint => waypoint.name).ToList();
        }
        catch (UnityException)
        {
            // Checkpoint tag may not be defined in TagManager yet.
        }
        return checkpoints;
    }

    public Patrol(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.PATROL;
        allCheckpoints = GetCheckpoints();
        if (agent != null)
        {
            agent.speed = 2f;
            agent.isStopped = false;
        }
    }

    public override void Enter()
    {
        if (animator != null) animator.SetTrigger("isWalking");
        if (agent != null && allCheckpoints.Count > 0)
        {
            agent.SetDestination(allCheckpoints[currentCheckpointIndex].transform.position);
        }
        base.Enter();
    }

    public override void Update()
    {
        if (agent != null && allCheckpoints.Count > 0 && !agent.pathPending && agent.remainingDistance < 1f)
        {
            if (currentCheckpointIndex == allCheckpoints.Count - 1)
            {
                currentCheckpointIndex = 0;
                agent.isStopped = true;
                TransitionTo(new Idle(npc, agent, animator, player));
                return;
            }
            else
            {
                currentCheckpointIndex++;
            }
            agent.SetDestination(allCheckpoints[currentCheckpointIndex].transform.position);
        }

        if (CanSeePlayer())
        {
            TransitionTo(new Pursue(npc, agent, animator, player));
        }
    }

    public override void Exit()
    {
        if (animator != null) animator.ResetTrigger("isWalking");
        base.Exit();
    }
}
