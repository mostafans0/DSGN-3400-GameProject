// Run straight at the player. Switches to Search when the player can no longer be followed
// (hidden in a shadow, too far away, or behind a wall).
public class ChaseState : EnemyState
{
    public ChaseState(EnemyController enemy) : base(enemy) { }

    public override void Enter()
    {
        enemy.SetColor(enemy.chaseColor);

        // Play the chase sound each time a chase starts, but not when the enemy just unfreezes
        if (enemy.Audio != null && enemy.LastState != enemy.Frozen)
        {
            enemy.Audio.PlayChase();
        }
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