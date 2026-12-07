// Stands still while the flashlight beam is on the enemy.
// When the beam leaves, the enemy goes back to what it was doing before (patrol, chase, search or return).
public class FrozenState : EnemyState
{
    // The state the enemy was in when it got frozen. The controller sets this before switching.
    public EnemyState PreviousState { get; set; }

    public FrozenState(EnemyController enemy) : base(enemy) { }

    public override void Enter()
    {
        enemy.SetColor(enemy.frozenColor);   // Tint the enemy so it looks like a statue
    }

    public override void Tick()
    {
        // No movement while frozen. Only check if the beam has left.
        if (!enemy.IsLitByFlashlight())
        {
            enemy.ChangeState(PreviousState);   // Resume what it was doing
        }
    }
}