using UnityEngine;

public class EyelessDogPatrolState : EnemyState<EyelessDogController>
{
    private Vector3 destination;

    public EyelessDogPatrolState(EyelessDogController _controller) : base(_controller)
    {
        name = STATE.PATROL;
    }

    public override void Enter()
    {
        SetAnimBool("IsSuspicious", false);
        SetAnimBool("IsLunging", false);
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
        SyncAgentSpeedToAnimator();
        controller.Suspicion = Mathf.Max(0f, controller.Suspicion - controller.suspicionDecayPerSecond * Time.deltaTime);

        // Blind, so only physical touch or NoiseSystem events provoke it.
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
            if (controller.Suspicion >= controller.lungeSuspicionThreshold)
            {
                TransitionTo(new EyelessDogLungeState(controller));
                return;
            }
            TransitionTo(new EyelessDogInvestigateState(controller));
            return;
        }

        if (IsAgentReady() && !agent.pathPending && agent.remainingDistance <= 1.4f)
        {
            destination = controller.GetNextPatrolDestination();
            agent.SetDestination(destination);
        }
    }
}
