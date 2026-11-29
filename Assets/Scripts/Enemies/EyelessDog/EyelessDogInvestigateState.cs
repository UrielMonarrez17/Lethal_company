using UnityEngine;

public class EyelessDogInvestigateState : EnemyState<EyelessDogController>
{
    private float lingerTimer;

    public EyelessDogInvestigateState(EyelessDogController _controller) : base(_controller)
    {
        name = STATE.INVESTIGATE;
    }

    public override void Enter()
    {
        lingerTimer = 2.5f;
        SetAnimBool("IsSuspicious", true);
        SetAnimBool("IsLunging", false);
        controller.PlayClip(controller.growlClip);

        if (IsAgentReady())
        {
            agent.speed = controller.investigateSpeed;
            agent.isStopped = false;
            agent.SetDestination(controller.LastHeardPosition);
        }
        base.Enter();
    }

    public override void Update()
    {
        SyncAgentSpeedToAnimator();

        if (controller.IsPlayerTouchingBody())
        {
            controller.LastHeardPosition = controller.Player.position;
            controller.Suspicion = controller.lungeSuspicionThreshold;
            TransitionTo(new EyelessDogLungeState(controller));
            return;
        }

        if (controller.HasNewNoise)
        {
            controller.HasNewNoise = false;
            lingerTimer = 2.5f;

            if (controller.Suspicion >= controller.lungeSuspicionThreshold)
            {
                TransitionTo(new EyelessDogLungeState(controller));
                return;
            }

            if (IsAgentReady())
            {
                agent.SetDestination(controller.LastHeardPosition);
            }
        }

        if (IsAgentReady() && !agent.pathPending && agent.remainingDistance <= 1.6f)
        {
            lingerTimer -= Time.deltaTime;
            controller.Suspicion = Mathf.Max(0f, controller.Suspicion - controller.suspicionDecayPerSecond * 1.5f * Time.deltaTime);
            if (lingerTimer <= 0f)
            {
                TransitionTo(new EyelessDogPatrolState(controller));
            }
        }
    }

    public override void Exit()
    {
        SetAnimBool("IsSuspicious", false);
        base.Exit();
    }
}
