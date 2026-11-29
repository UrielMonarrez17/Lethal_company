using UnityEngine;
using UnityEngine.AI;

public class Sleep : State
{
    private float wakeUpDistance = 5.0f;

    public Sleep(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.SLEEP;
    }

    public override void Enter()
    {
        if (animator != null) animator.SetTrigger("isSleeping");
        if (agent != null) agent.isStopped = true;
        base.Enter();
    }

    public override void Update()
    {
        if (player == null || npc == null) return;
        float distanceToPlayer = Vector3.Distance(npc.transform.position, player.position);
        if (distanceToPlayer <= wakeUpDistance)
        {
            TransitionTo(new WakeUp(npc, agent, animator, player));
        }
    }

    public override void Exit()
    {
        if (animator != null) animator.ResetTrigger("isSleeping");
        base.Exit();
    }
}
