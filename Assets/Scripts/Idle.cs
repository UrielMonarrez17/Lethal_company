using UnityEngine;
using UnityEngine.AI;

public class Idle : State
{
    public Idle(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.IDLE;
    }

    public override void Enter()
    {
        if (animator != null) animator.SetTrigger("isIdle");
        base.Enter();
    }

    public override void Update()
    {
        if (Random.Range(0f, 1000f) < 10)
        {
            TransitionTo(new Patrol(npc, agent, animator, player));
        }
    }

    public override void Exit()
    {
        if (animator != null) animator.ResetTrigger("isIdle");
        base.Exit();
    }
}
