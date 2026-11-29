using UnityEngine;

public class BrackenEnragedState : EnemyState<BrackenController>
{
    private float chaseTimeout = 14f;
    private float repathTimer;

    public BrackenEnragedState(BrackenController _controller) : base(_controller)
    {
        name = STATE.ENRAGED;
    }

    public override void Enter()
    {
        SetAnimBool("IsEnraged", true);
        SetAnimTrigger("Enrage");
        if (IsAgentReady())
        {
            agent.speed = controller.enragedSpeed;
            agent.isStopped = false;
        }
        base.Enter();
    }

    public override void Update()
    {
        if (!controller.IsPlayerAlive())
        {
            controller.AngerTimer = 0f;
            TransitionTo(new BrackenPatrolState(controller));
            return;
        }

        SyncAgentSpeedToAnimator();
        chaseTimeout -= Time.deltaTime;

        float dist = Vector3.Distance(npc.transform.position, controller.Player.position);
        if (dist <= controller.killRange)
        {
            TransitionTo(new BrackenKillDragState(controller));
            return;
        }

        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f && IsAgentReady())
        {
            repathTimer = 0.12f;
            agent.SetDestination(controller.Player.position);
        }

        if (chaseTimeout <= 0f && dist > controller.stalkDetectionRange)
        {
            controller.AngerTimer = 0f;
            TransitionTo(new BrackenPatrolState(controller));
        }
    }

    public override void Exit()
    {
        SetAnimBool("IsEnraged", false);
        base.Exit();
    }
}

// EOF
