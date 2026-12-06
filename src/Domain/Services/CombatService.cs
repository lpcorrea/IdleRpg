using IdleRpg.Domain.Entities.Enemys;
using IdleRpg.Domain.Entities.Hero;
using IdleRpg.Domain.Entities.Interfaces;
using IdleRpg.Domain.Services.Interfaces;

namespace IdleRpg.Domain.Services;

public class CombatService
{
    private IDiceService _dice;

    public CombatService(IDiceService dice)
    {
        _dice = dice;
    }
    

    public bool Combater(IEntity hero, IEntity enemy)
    {
        while (hero.Health > 0 && enemy.Health > 0)
        {
            var heroDamage = CalculateDamage(hero, enemy);
            enemy.TakeDamage(heroDamage);
            if (!enemy.IsAlive()) return true;

            var enemyDamage = CalculateDamage(enemy, hero);
            hero.TakeDamage(enemyDamage);
            if (!hero.IsAlive()) return false;
        }

        return false;
    }
    
    public int CalculateDamage(IEntity attacker, IEntity defender)
    {
        int diceDamage = _dice.RollD20();
        return attacker.BaseDamage + diceDamage - defender.BaseArmor;
    }

    public bool TryFlee(IEntity hero, IEntity enemy)
    {
        throw new NotImplementedException();
    }
}