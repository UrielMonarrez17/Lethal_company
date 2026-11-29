using UnityEngine;

public class BrackenStalkState : EnemyState<BrackenController>
{
    private float currentGlanceTime;
    private float repathTimer;

    public BrackenStalkState(BrackenController _controller) : base(_controller)
    {
        name = STATE.STALK;
    }

    public override void Enter()
    {
        SetAnimBool("IsEnraged", false);
        SetAnimBool("IsCarrying", false);
        currentGlanceTime = 0f;
        repathTimer = 0f;
        if (IsAgentReady())
        {
            agent.speed = controller.stalkSpeed;
            agent.isStopped = false;
        }
        base.Enter();
    }

    public override void Update()
    {
        if (!controller.IsPlayerAlive())
        {
            TransitionTo(new BrackenPatrolState(controller));
            return;
        }

        SyncAgentSpeedToAnimator();

        float distToPlayer = Vector3.Distance(npc.transform.position, controller.Player.position);
        if (distToPlayer > controller.stalkDetectionRange * 1.4f)
        {
            TransitionTo(new BrackenPatrolState(controller));
            return;
        }

        // Lethal silent grab when closing in behind / near the player.
        if (distToPlayer <= controller.killRange)
        {
            TransitionTo(new BrackenKillDragState(controller));
            return;
        }

        // Check if player has spotted or is staring directly at the Bracken.
        bool staredAt = controller.IsPlayerLookingAtMe();
        if (staredAt)
        {
            currentGlanceTime += Time.deltaTime;
            controller.AngerTimer += Time.deltaTime;

            if (controller.AngerTimer >= controller.enrageStareDuration)
            {
                controller.PlayClip(controller.enragedClip);
                TransitionTo(new BrackenEnragedState(controller));
                return;
            }

            if (currentGlanceTime >= controller.briefGlanceThreshold)
            {
                controller.PlayClip(controller.spottedClip);
                TransitionTo(new BrackenRetreatState(controller));
                return;
            }
        }
        else
        {
            currentGlanceTime = Mathf.Max(0f, currentGlanceTime - Time.deltaTime);
            controller.AngerTimer = Mathf.Max(0f, controller.AngerTimer - controller.angerDecayPerSecond * 0.5f * Time.deltaTime);
        }

        // Approach from behind the player's camera direction when at medium range.
        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f && IsAgentReady())
        {
            repathTimer = 0.25f;
            Vector3 targetPos = controller.Player.position;
            if (distToPlayer > 4.0f)
            {
                Vector3 behindDir = -controller.Player.forward;
                behindDir.y = 0f;
                Vector3 sneakPoint = controller.Player.position + behindDir.normalized * 2.2f;
                if (UnityEngine.AI.NavMesh.SamplePosition(sneakPoint, out UnityEngine.AI.NavMeshHit hit, 2.5f, UnityEngine.AI.NavMesh.AllAreas))
                {
                    targetPos = hit.position;
                }
            }
            agent.SetDestination(targetPos);
        }
    }
}

// EOF
