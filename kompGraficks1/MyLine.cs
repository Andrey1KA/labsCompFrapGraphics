using System.Drawing;
using System.Drawing.Drawing2D;

namespace KompGraficks1
{
    public class MyLine
    {
        public PointF Start { get; set; }
        public PointF End { get; set; }
        public float Thickness { get; set; }
        public Color LineColor { get; set; }
        public Color BackColor { get; set; }
        public DashStyle DashStyle { get; set; }
        public LineCap StartCap { get; set; }
        public LineCap EndCap { get; set; }

        public MyLine()
        {
            Thickness = 2f;
            LineColor = Color.Black;
            BackColor = Color.White;
            DashStyle = DashStyle.Solid;
            StartCap = LineCap.Round;
            EndCap = LineCap.ArrowAnchor;
        }

        public void Draw(Graphics g)
        {
            DrawLine(g, LineColor);
        }

        public void Erase(Graphics g)
        {
            DrawLine(g, BackColor);
        }

        private void DrawLine(Graphics g, Color color)
        {
            using (Pen pen = new Pen(color, Thickness))
            {
                pen.DashStyle = DashStyle;
                pen.StartCap = StartCap;
                pen.EndCap = EndCap;
                g.DrawLine(pen, Start, End);
            }
        }
    }
}
