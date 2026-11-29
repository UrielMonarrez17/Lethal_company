using UnityEngine;
using UnityEngine.AI;

public class Pursue : State
{
    public Pursue(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.PURSUE;
        if (agent != null)
        {
            agent.speed = 5f;
            agent.isStopped = false;
        }
    }

    public override void Enter()
    {
        if (animator != null) animator.SetTrigger("isRunning");
        base.Enter();
    }

    public override void Update()
    {
        if (agent == null || player == null) return;
        agent.SetDestination(player.position);
        if (agent.hasPath)
        {
            if (CanAttackPlayer())
            {
                TransitionTo(new Attack(npc, agent, animator, player));
            }
            else if (!CanSeePlayer())
            {
                TransitionTo(new Patrol(npc, agent, animator, player));
            }
        }
    }

    public override void Exit()
    {
        if (animator != null) animator.ResetTrigger("isRunning");
        base.Exit();
    }
}
