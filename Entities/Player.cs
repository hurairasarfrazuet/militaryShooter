using System;
using System.Drawing;
using MilitaryShooter.Core;

namespace MilitaryShooter.Entities
{
    public class Player : GameObject,IDamageable
    {
        public int MaxHealth { get; } = 100;
        public int Health { get; set; }
        public float MapWidth { get; set; } = 2000f;
        public float MapHeight { get; set; } = 2000f;

        private float _speed = 180f;
        private float _angle = 0f;
        private float _velX, _velY;
        // Add map boundary tracking

        private bool _isShooting;
        private float _fireRate = 0.15f; // Seconds between shots (lower is faster)
        private float _fireCooldown = 0f;

        // Cache the soldier image resource directly
        private Image _sprite;
        public float Angle { get; private set; }

        public void UpdateRotation(float mouseX, float mouseY, Core.Camera camera)
        {
            // Translate the player's center world coordinate into screen position
            PointF screenPos = camera.WorldToScreen(X + Width / 2f, Y + Height / 2f);

            // Calculate the distance vector between the mouse pointer and the player's screen position
            float dx = mouseX - screenPos.X;
            float dy = mouseY - screenPos.Y;

            // Calculate the precise radian angle looking at the mouse crosshair
            Angle = (float)Math.Atan2(dy, dx);
        }

        public Player(float x, float y) : base(x, y, 49, 41) // Updated dimensions to match your original sprite layout
        {
            Health = MaxHealth;
            _sprite = Properties.Resources.soldier;
        }

        public void SetInput(bool up, bool left, bool down, bool right, bool isShooting, Point mouseScreen, Camera camera)
        {
            _isShooting = isShooting;

            // 1. Calculate rotation angle
            PointF screenCenter = camera.WorldToScreen(Center.X, Center.Y);
            float dx = mouseScreen.X - screenCenter.X;
            float dy = mouseScreen.Y - screenCenter.Y;
            _angle = (float)Math.Atan2(dy, dx);

            // 2. Clear movement vectors
            _velX = 0;
            _velY = 0;

            float forwardX = (float)Math.Cos(_angle);
            float forwardY = (float)Math.Sin(_angle);
            float rightX = -forwardY;
            float rightY = forwardX;

            if (up) { _velX += forwardX; _velY += forwardY; }
            if (down) { _velX -= forwardX; _velY -= forwardY; }
            if (right) { _velX += rightX; _velY += rightY; }
            if (left) { _velX -= rightX; _velY -= rightY; }

            if (_velX != 0 || _velY != 0)
            {
                float len = (float)Math.Sqrt(_velX * _velX + _velY * _velY);
                _velX /= len;
                _velY /= len;
            }
        }

        public override void Update(float deltaTime)
        {
            // Calculate where the player WANTS to move
            float nextX = X + _velX * _speed * deltaTime;
            float nextY = Y + _velY * _speed * deltaTime;

            // Clamp X so the player cannot walk past the left (0) or right edge of the map
            if (nextX < 0) nextX = 0;
            if (nextX + Width > MapWidth) nextX = MapWidth - Width;

            // Clamp Y so the player cannot walk past the top (0) or bottom edge of the map
            if (nextY < 0) nextY = 0;
            if (nextY + Height > MapHeight) nextY = MapHeight - Height;

            // Apply the strictly legal movement
            X = nextX;
            Y = nextY;

            // Handle Shooting Cooldown Timer
            if (_fireCooldown > 0)
            {
                _fireCooldown -= deltaTime;
            }

            // Inside Entities/Player.cs -> Update() method:
            if (_isShooting && _fireCooldown <= 0)
            {
                _fireCooldown = _fireRate;

                // FIX: Added 'true' flag at the end for player bullets
                Bullet newBullet = new Bullet(Center.X, Center.Y, _angle, true);
                GameManager.Instance.AddObject(newBullet);
            }
        }

        public override void Draw(Graphics g, Camera camera)
        {
            PointF screen = camera.WorldToScreen(X, Y);
            var state = g.Save();

            // Move coordinate axis system right to the center of your character
            g.TranslateTransform(screen.X + Width / 2f, screen.Y + Height / 2f);

            // Convert angle from Radians to Degrees
            float angleInDegrees = _angle * 180f / (float)Math.PI;

            // FIX: Changed from + 90f to - 90f to correct the rotation offset
            g.RotateTransform(angleInDegrees );

            if (_sprite != null)
            {
                // Draw the soldier image centered around our shifted origin (0,0)
                g.DrawImage(_sprite, -Width / 2f, -Height / 2f, Width, Height);
            }
            else
            {
                // Fallback placeholder graphic if resource is missing
                g.FillEllipse(Brushes.LimeGreen, -Width / 2f, -Height / 2f, Width, Height);
                g.FillRectangle(Brushes.DarkGreen, -4f, -Height / 2f - 10f, 8f, 14f);
            }

            g.Restore(state);
        }

        public void TakeDamage(int amount)
        {
            Health = Math.Max(0, Health - amount);
            if (Health <= 0) IsAlive = false;
        }

        public void Heal(int amount)
        {
            Health = Math.Min(MaxHealth, Health + amount);
        }
    }
}