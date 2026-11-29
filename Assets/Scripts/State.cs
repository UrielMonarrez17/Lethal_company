using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Base OOP Finite State Machine state class.
/// Plain C# class (not MonoBehaviour) so concrete states can be cleanly instantiated with 'new'.
/// Follows the ENTER -> UPDATE -> EXIT lifecycle driven by Process().
/// </summary>
public class State
{
    public enum STATE
    {
        IDLE,
        PATROL,
        PURSUE,
        ATTACK,
        SLEEP,
        WAKEUP,
        STALK,
        RETREAT,
        ENRAGED,
        KILL_DRAG,
        FROZEN,
        INVESTIGATE,
        LUNGE,
        RECOVER,
        SCAN,
        AIM_FIRE,
        KICK,
        RELOAD,
        CHARGE,
        DEAD
    }

    public enum EVENT
    {
        ENTER,
        UPDATE,
        EXIT
    }

    public STATE name;
    protected EVENT stage;
    protected GameObject npc;
    protected Animator animator;
    protected Transform player;
    protected State nextState;
    protected NavMeshAgent agent;

    protected float visualDistance = 10.0f;
    protected float visualAngle = 30.0f;
    protected float shootingDistance = 7.0f;

    public State(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
    {
        npc = _npc;
        agent = _agent;
        animator = _animator;
        player = _player;
        stage = EVENT.ENTER;
    }

    public virtual void Enter()
    {
        stage = EVENT.UPDATE;
    }

    public virtual void Update()
    {
        stage = EVENT.UPDATE;
    }

    public virtual void Exit()
    {
        stage = EVENT.EXIT;
    }

    public virtual State Process()
    {
        if (stage == EVENT.ENTER) Enter();
        if (stage == EVENT.UPDATE) Update();
        if (stage == EVENT.EXIT)
        {
            Exit();
            return nextState ?? this;
        }
        return this;
    }

    public virtual bool CanSeePlayer()
    {
        if (player == null || npc == null) return false;
        Vector3 direction = player.position - npc.transform.position;
        float angle = Vector3.Angle(npc.transform.forward, direction);
        return direction.magnitude < visualDistance && angle <= visualAngle;
    }

    public virtual bool CanAttackPlayer()
    {
        if (player == null || npc == null) return false;
        Vector3 direction = player.position - npc.transform.position;
        return direction.magnitude < shootingDistance;
    }

    protected void TransitionTo(State targetState)
    {
        nextState = targetState;
        stage = EVENT.EXIT;
    }
}
