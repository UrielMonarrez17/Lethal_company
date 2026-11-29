using UnityEngine;

public class BrackenRetreatState : EnemyState<BrackenController>
{
    private float retreatTimer;

    public BrackenRetreatState(BrackenController _controller) : base(_controller)
    {
        name = STATE.RETREAT;
    }

    public override void Enter()
    {
        retreatTimer = controller.retreatCooldown;
        controller.RetreatCooldownTimer = controller.retreatCooldown;
        SetAnimBool("IsEnraged", false);
        SetAnimTrigger("Spotted");

        if (IsAgentReady())
        {
            agent.speed = controller.retreatSpeed;
            agent.isStopped = false;
            agent.SetDestination(controller.BrackenRoomPosition);
        }
        base.Enter();
    }

    public override void Update()
    {
        SyncAgentSpeedToAnimator();
        retreatTimer -= Time.deltaTime;

        // If the player stubbornly chases & keeps staring at the retreating Bracken, it snaps into Enraged!
        if (controller.IsPlayerLookingAtMe())
        {
            controller.AngerTimer += Time.deltaTime * 1.15f;
            if (controller.AngerTimer >= controller.enrageStareDuration)
            {
                controller.PlayClip(controller.enragedClip);
                TransitionTo(new BrackenEnragedState(controller));
                return;
            }
        }
        else
        {
            controller.AngerTimer = Mathf.Max(0f, controller.AngerTimer - controller.angerDecayPerSecond * Time.deltaTime);
        }

        bool reachedRoom = IsAgentReady() && !agent.pathPending && agent.remainingDistance <= 1.8f;
        if (retreatTimer <= 0f || reachedRoom)
        {
            TransitionTo(new BrackenPatrolState(controller));
        }
    }
}

// EOF
