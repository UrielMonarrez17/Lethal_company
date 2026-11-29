using UnityEngine;

public class CoilHeadAttackState : EnemyState<CoilHeadController>
{
    private float attackTimer;

    public CoilHeadAttackState(CoilHeadController _controller) : base(_controller)
    {
        name = STATE.ATTACK;
    }

    public override void Enter()
    {
        attackTimer = 0.05f;
        SetAnimSpeed(1f);
        if (IsAgentReady())
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }
        base.Enter();
    }

    public override void Update()
    {
        if (controller.IsObservedByPlayer())
        {
            TransitionTo(new CoilHeadFrozenState(controller, returnToPursue: true));
            return;
        }

        if (!controller.IsPlayerAlive())
        {
            TransitionTo(new CoilHeadPatrolState(controller));
            return;
        }

        float dist = Vector3.Distance(npc.transform.position, controller.Player.position);
        if (dist > controller.attackRange * 1.25f)
        {
            TransitionTo(new CoilHeadPursueState(controller));
            return;
        }

        controller.FacePosition(controller.Player.position, 540f);
        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            attackTimer = controller.attackInterval;
            SetAnimTrigger("Attack");
            controller.PlayClip(controller.attackClip);
            Vector3 hitDir = (controller.Player.position - npc.transform.position).normalized;
            controller.PlayerHealth?.TakeDamage(controller.attackDamage, hitDir);
        }
    }
}

// EOF
