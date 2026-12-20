using UnityEngine;

// Walk back and forth along a line and turn around every changeTime seconds.
// Switches to Chase as soon as the enemy sees the player.
public class PatrolState : EnemyState
{
    int direction = 1;   // 1 = forward (right/up), -1 = backward (left/down)
    float timer;         // Counts down to the next turn-around

    public PatrolState(EnemyController enemy) : base(enemy) { }

    public override void Enter()
    {
        // Only reset the timer when starting a fresh patrol (not when unfreezing)
        if (enemy.LastState != enemy.Frozen)
        {
            timer = enemy.changeTime;
        }

        enemy.Facing = PatrolDirection();
        enemy.SetColor(enemy.patrolColor);
    }

    public override void Tick()
    {
        // Turn around when the timer runs out
        timer -= Time.fixedDeltaTime;
        if (timer < 0)
        {
            direction = -direction;
            timer = enemy.changeTime;
        }

        // If the player is in view, remember this spot (to come back to) and start chasing
        if (enemy.CanSeePlayer())
        {
            enemy.ReturnPos = enemy.Body.position;
            enemy.ChangeState(enemy.Chase);
            return;
        }

        Move();
    }

    // Moves one step along the patrol line (horizontal or vertical).
    void Move()
    {
        Vector2 position = enemy.Body.position;

        if (enemy.vertical)
        {
            position.y = position.y + enemy.speed * direction * Time.fixedDeltaTime;
        }
        else
        {
            position.x = position.x + enemy.speed * direction * Time.fixedDeltaTime;
        }

        enemy.Facing = PatrolDirection();
        enemy.Body.MovePosition(position);   // Moves through physics so walls block the enemy
    }

    // The patrol direction as a vector, e.g. (1, 0) = right, (0, -1) = down.
    Vector2 PatrolDirection()
    {
        return enemy.vertical ? new Vector2(0f, direction) : new Vector2(direction, 0f);
    }
}