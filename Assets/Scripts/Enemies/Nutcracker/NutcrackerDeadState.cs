using UnityEngine;

public class NutcrackerDeadState : EnemyState<NutcrackerController>
{
    public NutcrackerDeadState(NutcrackerController _controller) : base(_controller)
    {
        name = STATE.DEAD;
    }

    public override void Enter()
    {
        SetAnimBool("IsDead", true);
        SetAnimTrigger("Die");
        if (agent != null)
        {
            if (agent.isOnNavMesh) agent.isStopped = true;
            agent.enabled = false;
        }
        Collider col = npc.GetComponent<Collider>();
        if (col != null) col.enabled = false;
        base.Enter();
    }
}
