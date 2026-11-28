using System.Drawing;

namespace KompGraficks1
{
    public class MyEllipse
    {
        public PointF Center { get; set; }
        public float Rx { get; set; }
        public float Ry { get; set; }
        public Color LineColor { get; set; }
        public Color FillColor { get; set; }
        public Color BackColor { get; set; }
        public float Thickness { get; set; }
        public string Label { get; set; }
        public Font LabelFont { get; set; }
        public Color LabelColor { get; set; }

        public MyEllipse()
        {
            Thickness = 2f;
            LineColor = Color.Black;
            FillColor = Color.Blue;
            BackColor = Color.White;
            Label = "";
            LabelFont = SystemFonts.DefaultFont;
            LabelColor = Color.Black;
        }

        public void Draw(Graphics g)
        {
            float x = Center.X - Rx;
            float y = Center.Y - Ry;
            float w = 2f * Rx;
            float h = 2f * Ry;

            using (SolidBrush fill = new SolidBrush(FillColor))
            {
                g.FillEllipse(fill, x, y, w, h);
            }

            using (Pen pen = new Pen(LineColor, Thickness))
            {
                g.DrawEllipse(pen, x, y, w, h);
            }

            if (!string.IsNullOrEmpty(Label))
            {
                using (SolidBrush text = new SolidBrush(LabelColor))
                {
                    g.DrawString(Label, LabelFont, text, Center.X, Center.Y);
                }
            }
        }

        public void Erase(Graphics g)
        {
            float x = Center.X - Rx;
            float y = Center.Y - Ry;
            float w = 2f * Rx;
            float h = 2f * Ry;

            using (SolidBrush brush = new SolidBrush(BackColor))
            {
                g.FillEllipse(brush, x, y, w, h);

                if (!string.IsNullOrEmpty(Label))
                {
                    g.DrawString(Label, LabelFont, brush, Center.X, Center.Y);
                }
            }

            using (Pen pen = new Pen(BackColor, Thickness))
            {
                g.DrawEllipse(pen, x, y, w, h);
            }
        }
    }
}
