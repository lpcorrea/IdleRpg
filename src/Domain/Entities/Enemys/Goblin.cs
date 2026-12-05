using IdleRpg.Domain.Entities.Interfaces;

namespace IdleRpg.Domain.Entities.Enemys;

public class Goblin : IEntity
{
    public string Name { get; set; }
    public int Exp { get; set; }
    public int Gold { get; set; }
    public int Mana { get; set; }
    public int Health { get; set; }
    public int BaseDamage { get; set; }
    public int BaseArmor { get; set; }

    public static Goblin StartDefaultGoblin()
    {
        return new Goblin()
        {
            Name = "Goblin",
            Exp = 15,
            Gold = 3,
            Mana = 100,
            Health = 100,
            BaseDamage = 5,
            BaseArmor = 10
        };
    }
}