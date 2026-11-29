using UnityEngine;

public class BrackenKillDragState : EnemyState<BrackenController>
{
    private float dragTimer;

    public BrackenKillDragState(BrackenController _controller) : base(_controller)
    {
        name = STATE.KILL_DRAG;
    }

    public override void Enter()
    {
        dragTimer = controller.dragDuration;
        controller.AngerTimer = 0f;
        controller.RetreatCooldownTimer = controller.retreatCooldown;

        SetAnimTrigger("Kill");
        SetAnimBool("IsCarrying", true);
        controller.PlayClip(controller.neckSnapClip);

        if (controller.PlayerHealth != null)
        {
            controller.PlayerHealth.BeginBrackenNeckSnapAndDrag(controller.dragAnchor, controller.dragDuration);
        }

        if (IsAgentReady())
        {
            agent.speed = controller.dragSpeed;
            agent.isStopped = false;
            agent.SetDestination(controller.BrackenRoomPosition);
        }

        base.Enter();
    }

    public override void Update()
    {
        SyncAgentSpeedToAnimator();
        dragTimer -= Time.deltaTime;

        bool arrived = IsAgentReady() && !agent.pathPending && agent.remainingDistance <= 1.8f;
        if (dragTimer <= 0f || arrived)
        {
            TransitionTo(new BrackenPatrolState(controller));
        }
    }

    public override void Exit()
    {
        SetAnimBool("IsCarrying", false);
        controller.PlayerHealth?.EndBrackenDrag();
        base.Exit();
    }
}

// EOF
