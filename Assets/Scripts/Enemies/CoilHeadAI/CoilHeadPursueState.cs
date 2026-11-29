using UnityEngine;

public class CoilHeadPursueState : EnemyState<CoilHeadController>
{
    private float repathTimer;

    public CoilHeadPursueState(CoilHeadController _controller) : base(_controller)
    {
        name = STATE.PURSUE;
    }

    public override void Enter()
    {
        SetAnimSpeed(1f);
        SetAnimBool("IsFrozen", false);
        SetAnimBool("IsChasing", true);
        if (IsAgentReady())
        {
            agent.speed = controller.pursueSpeed;
            agent.isStopped = false;
        }
        base.Enter();
    }

    public override void Update()
    {
        // Rule #1: Looking directly at a Coil-Head freezes it on the spot.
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

        SyncAgentSpeedToAnimator();

        float dist = Vector3.Distance(npc.transform.position, controller.Player.position);
        if (dist <= controller.attackRange)
        {
            TransitionTo(new CoilHeadAttackState(controller));
            return;
        }

        if (dist > controller.detectionRange * 1.6f)
        {
            TransitionTo(new CoilHeadPatrolState(controller));
            return;
        }

        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f && IsAgentReady())
        {
            repathTimer = 0.08f;
            agent.SetDestination(controller.Player.position);
        }
    }

    public override void Exit()
    {
        SetAnimBool("IsChasing", false);
        base.Exit();
    }
}

// EOF
