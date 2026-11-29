using UnityEngine;

public class NutcrackerKickState : EnemyState<NutcrackerController>
{
    private float timer;
    private bool kickDelivered;

    public NutcrackerKickState(NutcrackerController _controller) : base(_controller)
    {
        name = STATE.KICK;
    }

    public override void Enter()
    {
        timer = controller.kickDuration;
        kickDelivered = false;
        SetAnimTrigger("Kick");
        controller.PlayClip(controller.kickClip);

        if (IsAgentReady())
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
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

        controller.FacePosition(controller.Player.position, 420f);

        if (!kickDelivered && timer <= controller.kickDuration * 0.72f)
        {
            kickDelivered = true;
            float dist = Vector3.Distance(npc.transform.position, controller.Player.position);
            if (dist <= controller.kickRange + 0.6f)
            {
                Vector3 pushDir = (controller.Player.position - npc.transform.position);
                pushDir.y = 0f;
                pushDir = pushDir.sqrMagnitude > 0.01f ? pushDir.normalized : npc.transform.forward;

                controller.PlayerHealth?.TakeDamage(controller.kickDamage, pushDir);
                controller.PlayerController?.AddKnockback(pushDir * controller.kickKnockback);
            }
        }

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            if (controller.ShellsLoaded <= 0)
            {
                TransitionTo(new NutcrackerReloadState(controller));
            }
            else
            {
                TransitionTo(new NutcrackerAimFireState(controller));
            }
        }
    }
}
