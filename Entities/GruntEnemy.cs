using System;
using System.Drawing;
using MilitaryShooter.Core;

namespace MilitaryShooter.Entities
{
    public class GruntEnemy : Enemy
    {
        private Image _sprite;

        // Tactical Combat AI Variables
        private float _stoppingDistance = 250f; // Stops 250 pixels away from player
        private float _fireRate = 1.2f;         // Fires once every 1.2 seconds
        private float _fireCooldown = 0f;

        public GruntEnemy(float x, float y) : base(x, y, 45, 45, 50, 95f)
        {
            _sprite = Properties.Resources.enemy;

            // Randomize individual initial cooldowns so spawned enemies don't fire perfectly in unison
            Random rand = new Random();
            _fireCooldown = (float)rand.NextDouble() * _fireRate;
        }

        public override void Update(float deltaTime)
        {
            Player player = GameManager.Instance.Player;
            if (player == null || !player.IsAlive) return;

            float dx = player.Center.X - Center.X;
            float dy = player.Center.Y - Center.Y;

            Angle = (float)Math.Atan2(dy, dx);
            float distance = (float)Math.Sqrt(dx * dx + dy * dy);

            // 1. POSITIONING LOGIC: Only close in if outside our tactical stopping threshold
            if (distance > _stoppingDistance)
            {
                X += (dx / distance) * Speed * deltaTime;
                Y += (dy / distance) * Speed * deltaTime;
            }

            // 2. FIRING LOGIC
            if (_fireCooldown > 0)
            {
                _fireCooldown -= deltaTime;
            }

            // Shoot if the player is in sight and weapon cooldown is clear
            if (distance <= 450f && _fireCooldown <= 0)
            {
                _fireCooldown = _fireRate;

                // Spawns an ENEMY bullet (notated by the 'false' parameter flag)
                Bullet enemyBullet = new Bullet(Center.X, Center.Y, Angle, false);
                GameManager.Instance.AddObject(enemyBullet);
            }
        }

        public override void Draw(Graphics g, Camera camera)
        {
            if (!camera.IsVisible(X, Y, Width, Height)) return;

            PointF screen = camera.WorldToScreen(X, Y);
            var state = g.Save();

            g.TranslateTransform(screen.X + Width / 2f, screen.Y + Height / 2f);
            g.RotateTransform(Angle * 180f / (float)Math.PI);

            if (_sprite != null)
            {
                g.DrawImage(_sprite, -Width / 2f, -Height / 2f, Width, Height);
            }
            else
            {
                g.FillEllipse(Brushes.Crimson, -Width / 2f, -Height / 2f, Width, Height);
                g.FillRectangle(Brushes.DarkRed, -4f, -Height / 2f - 8f, 8f, 12f);
            }

            g.Restore(state);
        }
    }
}