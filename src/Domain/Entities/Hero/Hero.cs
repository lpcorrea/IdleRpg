using IdleRpg.Domain.Entities.Interfaces;

namespace IdleRpg.Domain.Entities.Hero;

public class Hero : Entity
{
    public static Hero StartDefaultCharacter(string name)
    {
        return new Hero
        {
            Name = name,
            Exp = 0,
            Gold = 10,
            Health = 100,
            BaseDamage = 10,
            BaseArmor = 5
        };
    }

    public void AddExperience(int experience) => Exp += experience;
    public void RemoveExperience(int experience) => Exp -= experience;

    public void AddGold(int gold) => Gold += gold;
    public void RemoveGold(int gold) => Gold -= gold;

}