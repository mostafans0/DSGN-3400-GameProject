using UnityEngine;
// The base class for every enemy state.
// Each state has two jobs: Enter (runs once when the state starts) and Tick (runs every physics frame).
public abstract class EnemyState
{
    protected EnemyController enemy;   // The controller, so a state can use its settings and tools

    public EnemyState(EnemyController enemy)
    {
        this.enemy = enemy;
    }

    // Runs once when the enemy switches into this state.
    public virtual void Enter() { }

    // Runs every FixedUpdate while this state is active. Each state must implement it.
    public abstract void Tick();
}
