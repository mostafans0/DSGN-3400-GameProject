// Walk back to the spot where the patrol was interrupted, then patrol again.
// The player can still be spotted on the way back.
public class ReturnState : EnemyState
{
    public ReturnState(EnemyController enemy) : base(enemy) { }

    public override void Enter()
    {
        enemy.SetColor(enemy.patrolColor);
    }

    public override void Tick()
    {
        if (enemy.CanSeePlayer())
        {
            enemy.ChangeState(enemy.Chase);
            return;
        }

        // MoveToward returns true once the enemy has arrived
        if (enemy.MoveToward(enemy.ReturnPos, enemy.speed))
        {
            enemy.ChangeState(enemy.Patrol);
        }
    }
}