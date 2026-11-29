using UnityEngine;

public interface IDamageable
{
    bool IsDead { get; }
    void TakeDamage(int amount, Vector3 hitDirection);
}
