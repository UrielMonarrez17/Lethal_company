using UnityEngine;

public class NutcrackerAimFireState : EnemyState<NutcrackerController>
{
    private float aimTimer;
    private float cooldownTimer;
    private float lostSightTimer;

    public NutcrackerAimFireState(NutcrackerController _controller) : base(_controller)
    {
        name = STATE.AIM_FIRE;
    }

    public override void Enter()
    {
        aimTimer = controller.aimWindupDuration;
        cooldownTimer = 0f;
        lostSightTimer = 0f;
        SetAnimBool("IsAiming", true);
        SetAnimBool("IsScanning", false);

        if (controller.ShellsLoaded <= 0)
        {
            TransitionTo(new NutcrackerReloadState(controller));
            return;
        }

        if (IsAgentReady())
        {
            agent.speed = controller.chaseSpeed;
            agent.isStopped = false;
        }
        base.Enter();
    }

    public override void Update()
    {
        if (!controller.IsPlayerAlive())
        {
            TransitionTo(new NutcrackerPatrolState(controller));
            return;
        }

        if (controller.ShellsLoaded <= 0)
        {
            TransitionTo(new NutcrackerReloadState(controller));
            return;
        }

        SyncAgentSpeedToAnimator();

        float dist = Vector3.Distance(npc.transform.position, controller.Player.position);

        // Point-blank melee kick if player charges right into the Nutcracker!
        if (dist <= controller.kickRange)
        {
            TransitionTo(new NutcrackerKickState(controller));
            return;
        }

        bool hasLOS = controller.HasDirectLineOfSightToPlayer();
        if (hasLOS)
        {
            lostSightTimer = 0f;
            controller.LastKnownPlayerPos = controller.Player.position;
        }
        else
        {
            lostSightTimer += Time.deltaTime;
            if (lostSightTimer >= controller.loseTargetTimeout)
            {
                TransitionTo(new NutcrackerScanState(controller));
                return;
            }
        }

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
            controller.FacePosition(controller.LastKnownPlayerPos, 320f);
            return;
        }

        if (hasLOS && dist <= controller.fireRange)
        {
            // Plant feet, aim clearly at player, then blast!
            if (IsAgentReady())
            {
                agent.isStopped = true;
                agent.velocity = Vector3.zero;
            }

            controller.FacePosition(controller.Player.position, 360f);
            aimTimer -= Time.deltaTime;

            if (aimTimer <= 0f)
            {
                SetAnimTrigger("Fire");
                controller.FireShotgunAtPlayer();
                aimTimer = controller.aimWindupDuration;
                cooldownTimer = controller.postShotCooldown;

                if (controller.ShellsLoaded <= 0)
                {
                    TransitionTo(new NutcrackerReloadState(controller));
                    return;
                }
            }
        }
        else
        {
            // Player took cover behind a pillar or moved out of range -> advance to last known spot.
            aimTimer = Mathf.Min(controller.aimWindupDuration, aimTimer + Time.deltaTime * 0.5f);
            if (IsAgentReady())
            {
                agent.isStopped = false;
                agent.SetDestination(controller.LastKnownPlayerPos);
            }
        }
    }

    public override void Exit()
    {
        SetAnimBool("IsAiming", false);
        base.Exit();
    }
}
