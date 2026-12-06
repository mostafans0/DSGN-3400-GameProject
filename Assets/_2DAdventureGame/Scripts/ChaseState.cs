// Run straight at the player. Switches to Search when the player can no longer be followed
// (hidden in a shadow, too far away, or behind a wall).
public class ChaseState : EnemyState
{
    public ChaseState(EnemyController enemy) : base(enemy) { }

    public override void Enter()
    {
        enemy.SetColor(enemy.chaseColor);
    }

    public override void Tick()
    {
        if (!enemy.CanKeepChasing())
        {
            enemy.ChangeState(enemy.Search);
            return;
        }

        // Update the last known position every frame, then run toward it
        enemy.LastKnownPos = enemy.Player.transform.position;
        enemy.MoveToward(enemy.LastKnownPos, enemy.chaseSpeed);
    }
}