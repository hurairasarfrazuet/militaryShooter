using System;
using System.Drawing;
using MilitaryShooter.Core;

namespace MilitaryShooter.Entities
{
    public class Bullet : GameObject
    {
        private float _velX, _velY;
        private float _speed = 800f;
        private float _lifetime = 2f;
        private bool _isPlayerBullet; // Captures which faction owns this projectile

        public Bullet(float startX, float startY, float angle, bool isPlayerBullet) : base(startX, startY, 6, 6)
        {
            _isPlayerBullet = isPlayerBullet;
            _velX = (float)Math.Cos(angle);
            _velY = (float)Math.Sin(angle);

            SoundManager.PlayShoot();   
        }

        public override void Update(float deltaTime)
        {
            X += _velX * _speed * deltaTime;
            Y += _velY * _speed * deltaTime;

            var allActiveObjects = GameManager.Instance.GetAll<GameObject>();
            foreach (var obj in allActiveObjects)
            {
                if (obj is IDamageable target)
                {
                    // OOP Conditional Rule: 
                    // Player bullets hit enemies (not Player). Enemy bullets hit the Player.
                    bool canHit = (_isPlayerBullet && !(obj is Player)) || (!_isPlayerBullet && obj is Player);

                    if (canHit && this.CollidesWith(obj))
                    {
                        target.TakeDamage(10); // Deals 10 damage on impact
                        this.IsAlive = false;  // Destroys the bullet
                        break;
                    }
                }
            }

            _lifetime -= deltaTime;
            if (_lifetime <= 0) IsAlive = false;
        }

        public override void Draw(Graphics g, Camera camera)
        {
            if (camera.IsVisible(X, Y, Width, Height))
            {
                PointF screen = camera.WorldToScreen(X, Y);

                // Color code bullets: Player = Yellow, Enemy = Red/Orange
                Brush bulletBrush = _isPlayerBullet ? Brushes.Yellow : Brushes.OrangeRed;
                g.FillEllipse(bulletBrush, screen.X, screen.Y, Width, Height);
            }
        }
    }
}