using System.Diagnostics;
using IdleRpg.Domain.Entities.Interfaces;

namespace IdleRpg.Domain.Services.Interfaces;

public interface ICombatService
{
    int CalculateDamage(IEntity attacker, IEntity defender);
}