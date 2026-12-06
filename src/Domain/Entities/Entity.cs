using IdleRpg.Domain.Entities.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace IdleRpg.Domain.Entities
{
    public abstract class Entity : IEntity
    {
        public string Name { get; protected set; }
        public int Health { get; protected set; }
        public int Exp { get; protected set; }
        public int Gold { get; protected set; }
        public int BaseDamage { get; protected set; }
        public int BaseArmor { get; protected set; }
        
        public void Heal(int ammount) => Health += ammount;
        public void TakeDamage(int damage) => Health -= damage;
        public bool IsAlive() => Health > 0;
    }
}
