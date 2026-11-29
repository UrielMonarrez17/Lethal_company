using UnityEngine;

public class NutcrackerPatrolState : EnemyState<NutcrackerController>
{
    private float scanCountdown;
    private Vector3 destination;

    public NutcrackerPatrolState(NutcrackerController _controller) : base(_controller)
    {
        name = STATE.PATROL;
    }

    public override void Enter()
    {
        scanCountdown = controller.scanInterval;
        SetAnimBool("IsScanning", false);
        SetAnimBool("IsAiming", false);
        SetAnimBool("IsReloading", false);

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
        scanCountdown -= Time.deltaTime;

        if (scanCountdown <= 0f)
        {
            TransitionTo(new NutcrackerScanState(controller));
            return;
        }

        if (IsAgentReady() && !agent.pathPending && agent.remainingDistance <= 1.25f)
        {
            // Pause and scan upon reaching each patrol checkpoint!
            TransitionTo(new NutcrackerScanState(controller));
        }
    }
}
