using UnityEngine;

public class CoilHeadPatrolState : EnemyState<CoilHeadController>
{
    private Vector3 destination;

    public CoilHeadPatrolState(CoilHeadController _controller) : base(_controller)
    {
        name = STATE.PATROL;
    }

    public override void Enter()
    {
        SetAnimSpeed(1f);
        SetAnimBool("IsFrozen", false);
        if (IsAgentReady())
        {
            agent.speed = controller.patrolSpeed;
            agent.isStopped = false;
            destination = controller.GetNextPatrolDestination();
            agent.SetDestination(destination);
        }
        base.Enter();
    }

    public override void Update()
    {
        if (controller.IsObservedByPlayer())
        {
            TransitionTo(new CoilHeadFrozenState(controller, returnToPursue: false));
            return;
        }

        SyncAgentSpeedToAnimator();

        if (controller.IsPlayerAlive())
        {
            float dist = Vector3.Distance(npc.transform.position, controller.Player.position);
            if (dist <= controller.detectionRange)
            {
                TransitionTo(new CoilHeadPursueState(controller));
                return;
            }
        }

        if (IsAgentReady() && !agent.pathPending && agent.remainingDistance <= 1.2f)
        {
            destination = controller.GetNextPatrolDestination();
            agent.SetDestination(destination);
        }
    }
}

// EOF
