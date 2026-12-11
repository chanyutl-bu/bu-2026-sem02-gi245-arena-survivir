internal interface IEnemyState
{
    void Enter();
    void Tick(float deltaTime);
    void Exit();
}

internal sealed class ChaseState : IEnemyState
{
    private readonly DirtyEnemy owner;
    private readonly IEnemyState attackState;

    public ChaseState(DirtyEnemy owner, IEnemyState attackState)
    {
        this.owner = owner;
        this.attackState = attackState;
    }

    public void Enter() { }
    public void Exit() { }

    public void Tick(float deltaTime)
    {
        PlayerHealth target = owner.ResolveTarget();
        if (target == null) return;

        owner.FaceTarget(target);
        if (owner.DistanceTo(target) <= owner.AttackRange)
        {
            owner.ChangeState(attackState);
            return;
        }

        owner.MoveForward(deltaTime);
    }
}

internal sealed class WindupState : IEnemyState
{
    private readonly DirtyEnemy owner;
    private float remaining;

    public WindupState(DirtyEnemy owner)
    {
        this.owner = owner;
    }

    public void Enter() => remaining = owner.AttackWindup;
    public void Exit() => remaining = 0f;

    public void Tick(float deltaTime)
    {
        remaining -= deltaTime;
        if (remaining > 0f) return;

        PlayerHealth target = owner.ResolveTarget();
        bool canHit = target != null && owner.DistanceTo(target) <= owner.AttackRange + 0.6f;

        owner.ChangeState(owner.Chase);
        if (canHit) target.TakeDamage(owner.Damage);
    }
}

internal sealed class DeadState : IEnemyState
{
    public void Enter() { }
    public void Tick(float deltaTime) { }
    public void Exit() { }
}
