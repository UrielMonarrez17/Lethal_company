using UnityEngine;

public class ThumperPatrolState : EnemyState<ThumperController>
{
    private Vector3 destination;

    public ThumperPatrolState(ThumperController _controller) : base(_controller)
    {
        name = STATE.PATROL;
    }

    public override void Enter()
    {
        SetAnimBool("IsCharging", false);
        SetAnimSpeed(1f);
        controller.CurrentChargeSpeed = controller.patrolSpeed;

        if (IsAgentReady())
        {
            agent.speed = controller.patrolSpeed;
            agent.angularSpeed = controller.patrolAngularSpeed;
            agent.acceleration = 14f;
            agent.isStopped = false;
            destination = controller.GetNextPatrolDestination();
            agent.SetDestination(destination);
        }
        base.Enter();
    }

    public override void Update()
    {
        SyncAgentSpeedToAnimator();

        // Completely deaf: only wide sight triggers the charge!
        if (controller.CanSeePlayerThumper())
        {
            controller.PlayClip(controller.roarClip);
            TransitionTo(new ThumperChargeState(controller));
            return;
        }

        if (IsAgentReady() && !agent.pathPending && agent.remainingDistance <= 1.3f)
        {
            destination = controller.GetNextPatrolDestination();
            agent.SetDestination(destination);
        }
    }
}
