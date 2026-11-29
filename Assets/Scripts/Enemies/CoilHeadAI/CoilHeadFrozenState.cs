using UnityEngine;

public class CoilHeadFrozenState : EnemyState<CoilHeadController>
{
    private readonly bool returnToPursue;
    private float unobservedTimer;

    public CoilHeadFrozenState(CoilHeadController _controller, bool returnToPursue) : base(_controller)
    {
        name = STATE.FROZEN;
        this.returnToPursue = returnToPursue;
    }

    public override void Enter()
    {
        unobservedTimer = 0f;
        if (IsAgentReady())
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            agent.ResetPath();
        }
        SetAnimBool("IsFrozen", true);
        SetAnimSpeed(0f); // Freeze mid-stride like a mannequin!
        controller.PlayClip(controller.freezeSpringClip, 0.85f);
        base.Enter();
    }

    public override void Update()
    {
        if (IsAgentReady())
        {
            agent.velocity = Vector3.zero;
        }

        if (controller.IsObservedByPlayer())
        {
            unobservedTimer = 0f;
            return;
        }

        unobservedTimer += Time.deltaTime;
        if (unobservedTimer >= controller.unfreezeDelay)
        {
            if (controller.IsPlayerAlive())
            {
                float dist = Vector3.Distance(npc.transform.position, controller.Player.position);
                if (returnToPursue || dist <= controller.detectionRange)
                {
                    TransitionTo(new CoilHeadPursueState(controller));
                    return;
                }
            }
            TransitionTo(new CoilHeadPatrolState(controller));
        }
    }

    public override void Exit()
    {
        SetAnimSpeed(1f);
        SetAnimBool("IsFrozen", false);
        base.Exit();
    }
}

// EOF
