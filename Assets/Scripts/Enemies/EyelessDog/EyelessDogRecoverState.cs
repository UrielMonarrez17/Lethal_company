using UnityEngine;

public class EyelessDogRecoverState : EnemyState<EyelessDogController>
{
    private float timer;

    public EyelessDogRecoverState(EyelessDogController _controller) : base(_controller)
    {
        name = STATE.RECOVER;
    }

    public override void Enter()
    {
        timer = controller.recoverDuration;
        controller.Suspicion *= 0.45f;
        if (IsAgentReady())
        {
            agent.isStopped = true;
        }
        base.Enter();
    }

    public override void Update()
    {
        SyncAgentSpeedToAnimator();
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            if (controller.HasNewNoise)
            {
                controller.HasNewNoise = false;
                if (controller.Suspicion >= controller.lungeSuspicionThreshold)
                {
                    TransitionTo(new EyelessDogLungeState(controller));
                }
                else
                {
                    TransitionTo(new EyelessDogInvestigateState(controller));
                }
                return;
            }

            TransitionTo(new EyelessDogPatrolState(controller));
        }
    }
}
