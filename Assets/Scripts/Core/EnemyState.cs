using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Generic OOP state base class that extends State with a strongly typed EnemyController
/// and null-safe / parameter-validated Animator helper methods.
/// </summary>
public abstract class EnemyState<TController> : State where TController : EnemyController
{
    protected readonly TController controller;
    private readonly HashSet<string> validAnimParams;

    protected EnemyState(TController _controller)
        : base(_controller.gameObject, _controller.Agent, _controller.Animator, _controller.Player)
    {
        controller = _controller;
        validAnimParams = new HashSet<string>();

        if (animator != null && animator.runtimeAnimatorController != null)
        {
            foreach (AnimatorControllerParameter param in animator.parameters)
            {
                validAnimParams.Add(param.name);
            }
        }
    }

    protected void SetAnimFloat(string paramName, float value)
    {
        if (animator != null && validAnimParams.Contains(paramName))
        {
            animator.SetFloat(paramName, value);
        }
    }

    protected void SetAnimBool(string paramName, bool value)
    {
        if (animator != null && validAnimParams.Contains(paramName))
        {
            animator.SetBool(paramName, value);
        }
    }

    protected void SetAnimTrigger(string paramName)
    {
        if (animator != null && validAnimParams.Contains(paramName))
        {
            animator.SetTrigger(paramName);
        }
    }

    protected void ResetAnimTrigger(string paramName)
    {
        if (animator != null && validAnimParams.Contains(paramName))
        {
            animator.ResetTrigger(paramName);
        }
    }

    protected void SetAnimSpeed(float speed)
    {
        if (animator != null)
        {
            animator.speed = speed;
        }
    }

    protected void SyncAgentSpeedToAnimator(string speedParam = "Speed")
    {
        if (agent != null)
        {
            SetAnimFloat(speedParam, agent.velocity.magnitude);
        }
    }

    protected bool IsAgentReady()
    {
        return agent != null && agent.enabled && agent.isOnNavMesh;
    }
}
