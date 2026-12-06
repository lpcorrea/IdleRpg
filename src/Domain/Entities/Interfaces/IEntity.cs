namespace IdleRpg.Domain.Entities.Interfaces;

public interface IEntity
{
    string Name { get; }
    int Health { get; }
    int Exp { get; }
    int Gold { get; }
    int BaseDamage { get; }
    int BaseArmor { get; }

    void TakeDamage(int damage);
    void Heal(int ammount);
    bool IsAlive();
}