using UnityEngine;
using UnityEngine.AI;

public class Attack : State
{
    private float rotationSpeed = 2.0f;
    private AudioSource shoot;

    public Attack(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.ATTACK;
        shoot = npc != null ? npc.GetComponent<AudioSource>() : null;
    }

    public override void Enter()
    {
        if (animator != null) animator.SetTrigger("isShooting");
        if (agent != null) agent.isStopped = true;
        if (shoot != null && shoot.clip != null) shoot.Play();
        base.Enter();
    }

    public override void Update()
    {
        if (player == null || npc == null) return;
        Vector3 direction = player.position - npc.transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
        {
            npc.transform.rotation = Quaternion.Slerp(
                npc.transform.rotation,
                Quaternion.LookRotation(direction),
                Time.deltaTime * rotationSpeed);
        }

        if (!CanAttackPlayer())
        {
            TransitionTo(new Patrol(npc, agent, animator, player));
        }
    }

    public override void Exit()
    {
        if (animator != null) animator.ResetTrigger("isShooting");
        if (shoot != null && shoot.isPlaying) shoot.Stop();
        base.Exit();
    }
}
