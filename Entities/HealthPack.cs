using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using MilitaryShooter.Core;

namespace MilitaryShooter.Entities
{
    public class HealthPack : GameObject
    {
        public int HealAmount { get; } = 25;

        // Chain to the base GameObject constructor with coordinates and a standard item dimensions box
        public HealthPack(float x, float y) : base(x, y, 24f, 24f)
        {
            // IsAlive is automatically inherited and defaulted to true here!
        }

        public override void Update(float deltaTime)
        {
            // Ground pickup items do not need active motion updates
        }

        public override void Draw(Graphics g, Camera camera)
        {
            if (!IsAlive) return;

            // Translate world positioning vectors to active viewport screen space coordinates
            PointF screenPos = camera.WorldToScreen(X, Y);

            using (Brush bgBrush = new SolidBrush(Color.DarkRed))
            using (Brush crossBrush = new SolidBrush(Color.White))
            using (Pen outlinePen = new Pen(Color.White, 1.5f))
            {
                // Draw Medical Container box using the inherited base Width and Height
                g.FillRectangle(bgBrush, screenPos.X, screenPos.Y, Width, Height);
                g.DrawRectangle(outlinePen, screenPos.X, screenPos.Y, Width, Height);

                // Draw Cross Symbol lines perfectly scaled to the 24x24 asset box size
                g.FillRectangle(crossBrush, screenPos.X + 10, screenPos.Y + 4, 4, 16);  // Vertical component
                g.FillRectangle(crossBrush, screenPos.X + 4, screenPos.Y + 10, 16, 4); // Horizontal component
            }
        }
    }
}