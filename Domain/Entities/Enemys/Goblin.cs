using IdleRpg.Domain.Entities.Interfaces;

namespace IdleRpg.Domain.Entities.Enemys;

public class Goblin() : IEntity
{
    public string Name { get; set; } = "Goblin";
    public int Exp { get; set; } = 15;
    public int Gold { get; set; } = 3;
    public int Mana { get; set; } = 100;
    public int Health { get; set; } = 100;
    public int BaseDamage { get; set; } = 5;
    public int BaseArmor { get; set; } = 10;
}