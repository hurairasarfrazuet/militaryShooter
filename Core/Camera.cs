using System.Drawing;

namespace MilitaryShooter.Core
{
    public class Camera
    {
        public float X { get; private set; }
        public float Y { get; private set; }
        public int ViewWidth { get; set; }
        public int ViewHeight { get; set; }
        public float MapWidth { get; set; }
        public float MapHeight { get; set; }

        public Camera(int viewWidth, int viewHeight)
        {
            ViewWidth = viewWidth;
            ViewHeight = viewHeight;
        }

        public void Follow(float targetX, float targetY)
        {
            // Standard centering
            X = targetX - ViewWidth / 2f;
            Y = targetY - ViewHeight / 2f;

            // Prevent the camera from showing the black void outside the map
            if (MapWidth > 0 && MapHeight > 0)
            {
                if (X < 0) X = 0; // Lock left edge
                if (Y < 0) Y = 0; // Lock top edge

                if (X + ViewWidth > MapWidth) X = MapWidth - ViewWidth;   // Lock right edge
                if (Y + ViewHeight > MapHeight) Y = MapHeight - ViewHeight; // Lock bottom edge
            }
        }

        public PointF WorldToScreen(float worldX, float worldY)
        {
            return new PointF(worldX - X, worldY - Y);
        }

        public bool IsVisible(float worldX, float worldY, float width, float height)
        {
            return worldX + width > X &&
                   worldX < X + ViewWidth &&
                   worldY + height > Y &&
                   worldY < Y + ViewHeight;
        }
    }
}