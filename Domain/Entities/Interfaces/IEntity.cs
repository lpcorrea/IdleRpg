namespace IdleRpg.Domain.Entities.Interfaces;

public interface IEntity
{
    string Name { get; }
    int Health { get; set; }
    int Mana { get; set; }
    int Exp { get; set; }
    int Gold { get; set; }
    int BaseDamage { get; set; }
    int BaseArmor { get; set; }
}