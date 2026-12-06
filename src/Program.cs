using IdleRpg.Domain.Entities.Enemys;
using IdleRpg.Domain.Entities.Hero;
using IdleRpg.Domain.Services;
using IdleRpg.Domain.Services.Interfaces;

IDiceService dice = new DiceService();
CombatService combatService = new CombatService(dice);

Console.WriteLine("Qual seu nome?\n");
string name = Console.ReadLine();

Hero hero = Hero.StartDefaultCharacter(name);
Goblin goblin = Goblin.StartDefaultGoblin();

Console.Clear();

Console.WriteLine($"Bem-vindo {hero.Name}! \n" +
                  $"Você tem {hero.Exp} experiência e {hero.Gold} gold!");
Console.WriteLine("Andando pela floresta você encontra um Goblin!");
Console.WriteLine("O que quer fazer?\n" +
                  "[1] Atacar o Goblin\n" +
                  "[2] Fugir");
string escolha = Console.ReadLine();
Console.Clear();
bool result;
switch (escolha)
{
    case "1": result = combatService.Combater(goblin, hero); break;
    case "2": result = combatService.TryFlee(hero, goblin); break;
}