using UnityEngine;
using UnityEngine.AI;

public class EyelessDogLungeState : EnemyState<EyelessDogController>
{
    private float telegraphTimer;
    private float lungeTimer;
    private bool hasLaunched;
    private Vector3 lungeTarget;

    public EyelessDogLungeState(EyelessDogController _controller) : base(_controller)
    {
        name = STATE.LUNGE;
    }

    public override void Enter()
    {
        telegraphTimer = controller.lungeTelegraphDuration;
        lungeTimer = controller.lungeMaxDuration;
        hasLaunched = false;
        lungeTarget = controller.LastHeardPosition;
        controller.HasNewNoise = false;

        SetAnimBool("IsLunging", true);
        SetAnimTrigger("Roar");
        controller.PlayClip(controller.roarClip);

        if (IsAgentReady())
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }

        base.Enter();
    }

    public override void Update()
    {
        SyncAgentSpeedToAnimator();

        // Update lunge aim if a fresh noise happens during telegraph or charge.
        if (controller.HasNewNoise)
        {
            controller.HasNewNoise = false;
            lungeTarget = controller.LastHeardPosition;
            if (hasLaunched && IsAgentReady())
            {
                SetOvershotDestination(lungeTarget);
            }
        }

        if (!hasLaunched)
        {
            controller.FacePosition(lungeTarget, 480f);
            telegraphTimer -= Time.deltaTime;
            if (telegraphTimer <= 0f)
            {
                hasLaunched = true;
                if (IsAgentReady())
                {
                    agent.speed = controller.lungeSpeed;
                    agent.acceleration = 40f;
                    agent.isStopped = false;
                    SetOvershotDestination(lungeTarget);
                }
            }
            return;
        }

        // Lethal maul check along the lunge path (blindly bites whatever is in front!).
        if (controller.IsPlayerAlive())
        {
            float distToPlayer = Vector3.Distance(npc.transform.position, controller.Player.position);
            if (distToPlayer <= controller.biteRange)
            {
                SetAnimTrigger("Bite");
                controller.PlayClip(controller.biteClip);
                controller.PlayerHealth?.InstantKill();
                TransitionTo(new EyelessDogRecoverState(controller));
                return;
            }
        }

        lungeTimer -= Time.deltaTime;
        bool reachedEnd = IsAgentReady() && !agent.pathPending && agent.remainingDistance <= 1.2f;
        if (lungeTimer <= 0f || reachedEnd)
        {
            TransitionTo(new EyelessDogRecoverState(controller));
        }
    }

    private void SetOvershotDestination(Vector3 target)
    {
        Vector3 dir = target - npc.transform.position;
        dir.y = 0f;
        Vector3 destination = target;
        if (dir.sqrMagnitude > 0.25f)
        {
            Vector3 overshoot = target + dir.normalized * 2.5f;
            if (NavMesh.SamplePosition(overshoot, out NavMeshHit hit, 3f, NavMesh.AllAreas))
            {
                destination = hit.position;
            }
        }
        agent.SetDestination(destination);
    }

    public override void Exit()
    {
        SetAnimBool("IsLunging", false);
        if (agent != null) agent.acceleration = 14f;
        base.Exit();
    }
}
