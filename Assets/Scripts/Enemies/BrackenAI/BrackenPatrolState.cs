using UnityEngine;

public class BrackenPatrolState : EnemyState<BrackenController>
{
    private Vector3 destination;

    public BrackenPatrolState(BrackenController _controller) : base(_controller)
    {
        name = STATE.PATROL;
    }

    public override void Enter()
    {
        SetAnimBool("IsEnraged", false);
        SetAnimBool("IsCarrying", false);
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
        controller.AngerTimer = Mathf.Max(0f, controller.AngerTimer - controller.angerDecayPerSecond * Time.deltaTime);
        SyncAgentSpeedToAnimator();

        if (IsAgentReady() && !agent.pathPending && agent.remainingDistance <= 1.2f)
        {
            destination = controller.GetNextPatrolDestination();
            agent.SetDestination(destination);
        }

        if (controller.IsPlayerAlive() && controller.RetreatCooldownTimer <= 0f)
        {
            float dist = Vector3.Distance(npc.transform.position, controller.Player.position);
            if (dist <= controller.stalkDetectionRange)
            {
                TransitionTo(new BrackenStalkState(controller));
            }
        }
    }
}

// EOF
