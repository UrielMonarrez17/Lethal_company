using UnityEngine;
using UnityEngine.AI;

public class WakeUp : State
{
    private float timer = 0f;
    private float wakeUpDuration = 2.0f;

    public WakeUp(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player, float _wakeUpDuration = 2.0f)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.WAKEUP;
        wakeUpDuration = _wakeUpDuration;
    }

    public override void Enter()
    {
        if (animator != null) animator.SetTrigger("isWaking");
        if (agent != null) agent.isStopped = true;
        timer = 0f;
        base.Enter();
    }

    public override void Update()
    {
        timer += Time.deltaTime;
        if (timer >= wakeUpDuration)
        {
            TransitionTo(new Idle(npc, agent, animator, player));
        }
    }

    public override void Exit()
    {
        if (animator != null) animator.ResetTrigger("isWaking");
        base.Exit();
    }
}
