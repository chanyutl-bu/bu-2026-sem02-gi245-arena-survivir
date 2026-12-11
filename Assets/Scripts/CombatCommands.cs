public interface ICombatCommand
{
    void Execute(PlayerShooter receiver);
}

public sealed class PrimaryFireCommand : ICombatCommand
{
    public void Execute(PlayerShooter receiver) => receiver.TryPrimaryFire();
}

public sealed class CastAoeCommand : ICombatCommand
{
    public void Execute(PlayerShooter receiver) => receiver.TryCastAoe();
}
