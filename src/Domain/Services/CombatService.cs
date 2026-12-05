using IdleRpg.Domain.Entities.Interfaces;
using IdleRpg.Domain.Services.Interfaces;

namespace IdleRpg.Domain.Services;

public class CombatService : ICombatService
{
    private IDiceService _dice; 
    
    public int CalculateDamage(IEntity attacker, IEntity defender)
    {
        int diceDamage = _dice.RollD20();
        return attacker.BaseDamage + diceDamage - defender.BaseDamage;
    }
}