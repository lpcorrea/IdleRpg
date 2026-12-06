using IdleRpg.Domain.Entities.Interfaces;

namespace IdleRpg.Domain.Entities.Enemys;

public class Goblin : Entity
{
    public static Goblin StartDefaultGoblin()
    {
        return new Goblin()
        {
            Name = "Goblin",
            Exp = 15,
            Gold = 3,
            Health = 100,
            BaseDamage = 5,
            BaseArmor = 10
        };
    }
}