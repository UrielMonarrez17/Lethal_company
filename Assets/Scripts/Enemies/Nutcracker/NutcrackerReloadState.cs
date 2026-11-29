using UnityEngine;

public class NutcrackerReloadState : EnemyState<NutcrackerController>
{
    private float reloadTimer;

    public NutcrackerReloadState(NutcrackerController _controller) : base(_controller)
    {
        name = STATE.RELOAD;
    }

    public override void Enter()
    {
        reloadTimer = controller.reloadDuration;
        SetAnimBool("IsReloading", true);
        SetAnimBool("IsAiming", false);
        SetAnimFloat("Speed", 0f);
        controller.PlayClip(controller.reloadClip);

        if (IsAgentReady())
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }
        base.Enter();
    }

    public override void Update()
    {
        reloadTimer -= Time.deltaTime;
        if (reloadTimer <= 0f)
        {
            controller.ShellsLoaded = controller.maxShells;
            if (controller.CanSeePlayerAny())
            {
                TransitionTo(new NutcrackerAimFireState(controller));
            }
            else
            {
                TransitionTo(new NutcrackerScanState(controller));
            }
        }
    }

    public override void Exit()
    {
        SetAnimBool("IsReloading", false);
        base.Exit();
    }
}
