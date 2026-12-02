using UnityEngine;

// Walk to the place where the player was last seen and wait there.
// If the player shows up again, chase again. If the time runs out, give up.
public class SearchState : EnemyState
{
    float searchTimer;   // Counts down while searching

    public SearchState(EnemyController enemy) : base(enemy) { }

    public override void Enter()
    {
        searchTimer = enemy.searchTime;
        enemy.SetColor(enemy.searchColor);
    }

    public override void Tick()
    {
        if (enemy.CanSeePlayer())
        {
            enemy.ChangeState(enemy.Chase);
            return;
        }

        // Walk (slower) to the last known position, then wait until the timer ends
        enemy.MoveToward(enemy.LastKnownPos, enemy.chaseSpeed * 0.6f);
        searchTimer -= Time.fixedDeltaTime;

        if (searchTimer <= 0f)
        {
            enemy.ChangeState(enemy.Return);   // Give up
        }
    }
}