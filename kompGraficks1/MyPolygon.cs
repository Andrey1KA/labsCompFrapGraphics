using System;
using System.Drawing;

namespace KompGraficks1
{
    public class MyPolygon
    {
        public PointF Center { get; set; }
        public int Sides { get; set; }
        public float Radius { get; set; }
        public PointF[] Points { get; set; }
        public Color LineColor { get; set; }
        public Color FillColor { get; set; }
        public Color BackColor { get; set; }
        public float Thickness { get; set; }

        public MyPolygon()
        {
            Sides = 5;
            Radius = 50f;
            Thickness = 2f;
            LineColor = Color.Black;
            FillColor = Color.Blue;
            BackColor = Color.White;
        }

        private PointF[] BuildRegular(int cx, int cy)
        {
            double baseAngle = 2 * Math.PI / Sides;
            PointF[] pts = new PointF[Sides];

            for (int i = 0; i < Sides; i++)
            {
                double angle = baseAngle * i - Math.PI / 2;
                pts[i] = new PointF(
                    cx + (float)(Radius * Math.Cos(angle)),
                    cy + (float)(Radius * Math.Sin(angle)));
            }

            return pts;
        }

        public void Draw(Graphics g)
        {
            PointF[] pts = Points ?? BuildRegular((int)Center.X, (int)Center.Y);

            using (SolidBrush fill = new SolidBrush(FillColor))
            {
                g.FillPolygon(fill, pts);
            }

            using (Pen pen = new Pen(LineColor, Thickness))
            {
                g.DrawPolygon(pen, pts);
            }
        }

        public void Erase(Graphics g)
        {
            PointF[] pts = Points ?? BuildRegular((int)Center.X, (int)Center.Y);

            using (SolidBrush brush = new SolidBrush(BackColor))
            {
                g.FillPolygon(brush, pts);
            }

            using (Pen pen = new Pen(BackColor, Thickness))
            {
                g.DrawPolygon(pen, pts);
            }
        }
    }
}
