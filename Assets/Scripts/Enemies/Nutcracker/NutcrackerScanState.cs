using UnityEngine;

public class NutcrackerScanState : EnemyState<NutcrackerController>
{
    private float scanTimer;
    private float rotationPerSecond;

    public NutcrackerScanState(NutcrackerController _controller) : base(_controller)
    {
        name = STATE.SCAN;
    }

    public override void Enter()
    {
        scanTimer = controller.scanDuration;
        rotationPerSecond = 360f / Mathf.Max(0.5f, controller.scanDuration);

        SetAnimBool("IsScanning", true);
        SetAnimBool("IsAiming", false);
        SetAnimFloat("Speed", 0f);
        controller.PlayClip(controller.scanOpenClip);

        if (IsAgentReady())
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }
        base.Enter();
    }

    public override void Update()
    {
        npc.transform.Rotate(Vector3.up, rotationPerSecond * Time.deltaTime);

        // Signature Nutcracker mechanic: ONLY spots players who are actively moving!
        if (controller.CanSeeMovingPlayer())
        {
            controller.LastKnownPlayerPos = controller.Player.position;
            controller.PlayClip(controller.spotTargetClip);
            TransitionTo(new NutcrackerAimFireState(controller));
            return;
        }

        scanTimer -= Time.deltaTime;
        if (scanTimer <= 0f)
        {
            TransitionTo(new NutcrackerPatrolState(controller));
        }
    }

    public override void Exit()
    {
        SetAnimBool("IsScanning", false);
        base.Exit();
    }
}
