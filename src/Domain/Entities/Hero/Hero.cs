using IdleRpg.Domain.Entities.Interfaces;

namespace IdleRpg.Domain.Entities.Hero;

public class Hero : IEntity
{
    public string Name { get; set; }
    public int Exp { get; set; }
    public int Gold { get; set; }
    public int Health { get; set; }
    public int Mana { get; set; }
    public int BaseDamage { get; set; }
    public int BaseArmor { get; set; }

    public static Hero StartDefaultCharacter(string name)
    {
        return new Hero
        {
            Name = name,
            Exp = 0,
            Gold = 10,
            Health = 100,
            Mana = 50,
            BaseDamage = 10,
            BaseArmor = 5
        };
    }

    public void AddExperience(int experience) => Exp += experience;
    public void RemoveExperience(int experience) => Exp -= experience;

    public void AddGold(int gold) => Gold += gold;
    public void RemoveGold(int gold) => Gold -= gold;
}