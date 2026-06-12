using System.Drawing;

namespace MilitaryShooter.Core
{
    public abstract class GameObject
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Width { get; protected set; }
        public float Height { get; protected set; }
        public bool IsAlive { get; set; } = true;

        protected GameObject(float x, float y, float width, float height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public abstract void Update(float deltaTime);
        public abstract void Draw(Graphics g, Camera camera);

        public bool CollidesWith(GameObject other)
        {
            return X < other.X + other.Width &&
                   X + Width > other.X &&
                   Y < other.Y + other.Height &&
                   Y + Height > other.Y;
        }

        public PointF Center => new PointF(X + Width / 2f, Y + Height / 2f);
    }
}