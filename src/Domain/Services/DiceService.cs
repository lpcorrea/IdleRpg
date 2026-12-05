using IdleRpg.Domain.Services.Interfaces;

namespace IdleRpg.Domain.Services;

public class DiceService : IDiceService
{
    public int RollD10() => Roll(10);
    public int RollD20() => Roll(20);

    public int Roll(int sides)
    {
        if (sides < 1)
            throw new ArgumentOutOfRangeException(nameof(sides), "Dice must have at least 1 side.");

        return Random.Shared.Next(1, sides + 1);
    }
}