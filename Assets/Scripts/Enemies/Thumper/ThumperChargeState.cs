using UnityEngine;

public class ThumperChargeState : EnemyState<ThumperController>
{
    private float timeSinceSeen;
    private float repathTimer;
    private Vector3 lastKnownPlayerPos;

    public ThumperChargeState(ThumperController _controller) : base(_controller)
    {
        name = STATE.CHARGE;
    }

    public override void Enter()
    {
        timeSinceSeen = 0f;
        repathTimer = 0f;
        if (controller.Player != null) lastKnownPlayerPos = controller.Player.position;

        controller.CurrentChargeSpeed = Mathf.Max(controller.minChargeSpeed, controller.CurrentChargeSpeed);
        SetAnimBool("IsCharging", true);
        SetAnimTrigger("Roar");

        if (IsAgentReady())
        {
            agent.isStopped = false;
            agent.angularSpeed = controller.chargeAngularSpeed; // Slow turning -> struggles around sharp corners!
            agent.acceleration = 28f;
            agent.speed = controller.CurrentChargeSpeed;
            agent.SetDestination(lastKnownPlayerPos);
        }
        base.Enter();
    }

    public override void Update()
    {
        if (!controller.IsPlayerAlive())
        {
            TransitionTo(new ThumperPatrolState(controller));
            return;
        }

        bool seesPlayer = controller.CanSeePlayerThumper();
        if (seesPlayer)
        {
            timeSinceSeen = 0f;
            lastKnownPlayerPos = controller.Player.position;
        }
        else
        {
            timeSinceSeen += Time.deltaTime;
            if (timeSinceSeen >= controller.loseSightTimeout)
            {
                TransitionTo(new ThumperPatrolState(controller));
                return;
            }
        }

        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f && IsAgentReady())
        {
            repathTimer = 0.14f;
            agent.SetDestination(lastKnownPlayerPos);
        }

        // Momentum mechanics: accelerate down straight corridors, lose speed on sharp turns!
        if (IsAgentReady())
        {
            Vector3 desired = agent.steeringTarget - npc.transform.position;
            desired.y = 0f;
            if (desired.sqrMagnitude > 0.04f)
            {
                Vector3 flatForward = new Vector3(npc.transform.forward.x, 0f, npc.transform.forward.z).normalized;
                float alignment = Vector3.Dot(flatForward, desired.normalized);

                if (alignment > 0.88f)
                {
                    controller.CurrentChargeSpeed = Mathf.MoveTowards(
                        controller.CurrentChargeSpeed,
                        controller.maxChargeSpeed,
                        controller.straightAcceleration * Time.deltaTime);
                }
                else
                {
                    float sharpness = Mathf.Clamp01((0.9f - alignment) * 1.4f);
                    controller.CurrentChargeSpeed = Mathf.MoveTowards(
                        controller.CurrentChargeSpeed,
                        controller.minChargeSpeed,
                        controller.turnDeceleration * sharpness * Time.deltaTime);
                }
            }

            agent.speed = controller.CurrentChargeSpeed;
        }

        SyncAgentSpeedToAnimator();
        // Speed-driven crawl animation pace (authentic Lethal Company Thumper!)
        float animScale = Mathf.Lerp(0.85f, 2.2f, Mathf.InverseLerp(controller.patrolSpeed, controller.maxChargeSpeed, controller.CurrentChargeSpeed));
        SetAnimSpeed(animScale);

        float dist = Vector3.Distance(npc.transform.position, controller.Player.position);
        if (dist <= controller.biteRange)
        {
            TransitionTo(new ThumperAttackState(controller));
        }
    }

    public override void Exit()
    {
        SetAnimBool("IsCharging", false);
        SetAnimSpeed(1f);
        base.Exit();
    }
}
