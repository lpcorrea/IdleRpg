using IdleRpg.Domain.Entities.Enemys;
using IdleRpg.Domain.Entities.Hero;
using IdleRpg.Domain.Services.Interfaces;

ICombatService combatService;

var name = "";



Hero hero = Hero.StartBasicCharacter(name);
Goblin goblin = new Goblin();

Console.Clear();

Console.WriteLine($"Bem-vindo {hero.Name}! \n" +
                  $"Você tem {hero.Exp} experiência e {hero.Gold} gold!");
Console.WriteLine("Andando pela floresta você encontra um Goblin!");
Console.WriteLine("O que quer fazer?\n" +
                  "[1] Atacar o Goblin\n" +
                  "[2] Fugir");
string escolha = Console.ReadLine();
Console.Clear();
switch (escolha)
{
    case "1": bool combatResult = combatService.Combater(hero,  goblin); break;
    case "2": combatService.TryFlee(hero, goblin); break;
}