using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using MilitaryShooter.Core;

namespace MilitaryShooter.Entities
{
    public abstract class Enemy : GameObject, IDamageable
    {
        // Encapsulated properties required by the IDamageable interface contract
        public int Health { get; protected set; }
        public int MaxHealth { get; protected set; }

        protected float Speed { get; set; }
        protected float Angle { get; set; }

        protected Enemy(float x, float y, float width, float height, int maxHealth, float speed)
            : base(x, y, width, height)
        {
            MaxHealth = maxHealth;
            Health = maxHealth;
            Speed = speed;
        }

        // Virtual method implementation for taking damage
        // Virtual method implementation for taking damage
        public virtual void TakeDamage(int amount)
        {
            if (!IsAlive) return; // Prevent multiple bullet impacts on the same frame from double-spawning

            Health = Math.Max(0, Health - amount);
            if (Health <= 0)
            {
                IsAlive = false; // Triggers automatic cleanup by the GameManager loop
                SoundManager.PlayExplosion();
                // SPAWN HEALTH PACK AT THE EXACT POSITION OF DEATH
                // This math aligns the center of the 24x24 health pack with the enemy center
                float spawnX = X + (Width - 24f) / 2f;
                float spawnY = Y + (Height - 24f) / 2f;

                // Force a 100% spawn rate for testing
                GameManager.Instance.AddObject(new HealthPack(spawnX, spawnY));
            }
        }
    }
}
