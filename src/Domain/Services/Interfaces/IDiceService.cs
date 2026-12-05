namespace IdleRpg.Domain.Services.Interfaces;

public interface IDiceService
{
    int RollD10();
    int RollD20();
    int Roll(int sides);
}