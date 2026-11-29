using UnityEngine;

public class ThumperAttackState : EnemyState<ThumperController>
{
    private float cooldownTimer;
    private bool hitApplied;

    public ThumperAttackState(ThumperController _controller) : base(_controller)
    {
        name = STATE.ATTACK;
    }

    public override void Enter()
    {
        cooldownTimer = controller.biteCooldown;
        hitApplied = false;
        SetAnimSpeed(1.2f);
        SetAnimTrigger("Bite");
        controller.PlayClip(controller.biteClip);

        // Slow momentum slightly after chomping
        controller.CurrentChargeSpeed = Mathf.Max(controller.minChargeSpeed, controller.CurrentChargeSpeed * 0.55f);
        if (IsAgentReady())
        {
            agent.speed = controller.minChargeSpeed * 0.5f;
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

        controller.FacePosition(controller.Player.position, 320f);

        if (!hitApplied)
        {
            hitApplied = true;
            float dist = Vector3.Distance(npc.transform.position, controller.Player.position);
            if (dist <= controller.biteRange + 0.55f)
            {
                Vector3 hitDir = (controller.Player.position - npc.transform.position).normalized;
                controller.PlayerHealth?.TakeDamage(controller.biteDamage, hitDir);
            }
        }

        cooldownTimer -= Time.deltaTime;
        if (cooldownTimer <= 0f)
        {
            TransitionTo(new ThumperChargeState(controller));
        }
    }

    public override void Exit()
    {
        SetAnimSpeed(1f);
        base.Exit();
    }
}
