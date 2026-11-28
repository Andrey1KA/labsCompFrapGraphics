using System;
using System.Drawing;
using System.Windows.Forms;

namespace KompGraficks1
{
    public partial class Form1 : Form
    {
        Graphics g;
        MyLine ln;
        MyEllipse el;
        MyPolygon pg;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnEnable_Click(object sender, EventArgs e)
        {
            if (g != null) return;
            g = panel1.CreateGraphics();
            btnEnable.Enabled = false;
            labelMsg.Text = "Графика включена";
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            if (g == null)
            {
                labelMsg.Text = "Сначала включите графику";
                return;
            }

            ln = new MyLine();
            ln.Start = new PointF(20, 20);
            ln.End = new PointF(300, 150);
            ln.Thickness = 3;
            ln.LineColor = Color.Black;
            ln.BackColor = panel1.BackColor;
            ln.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            ln.EndCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor;
            ln.Draw(g);

            el = new MyEllipse();
            el.Center = new PointF(150, 250);
            el.Rx = 80;
            el.Ry = 50;
            el.LineColor = Color.Green;
            el.FillColor = Color.LightBlue;
            el.BackColor = panel1.BackColor;
            el.Label = "Эллипс";
            el.LabelFont = new Font("Arial", 12);
            el.LabelColor = Color.Red;
            el.Draw(g);

            pg = new MyPolygon();
            pg.Center = new PointF(450, 250);
            pg.Sides = 5;
            pg.Radius = 60;
            pg.LineColor = Color.Black;
            pg.FillColor = Color.Yellow;
            pg.BackColor = panel1.BackColor;
            pg.Draw(g);

            labelMsg.Text = "Нарисовано";
        }

        private void btnErase_Click(object sender, EventArgs e)
        {
            if (g == null) return;
            if (ln != null) ln.Erase(g);
            if (el != null) el.Erase(g);
            if (pg != null) pg.Erase(g);
            labelMsg.Text = "Стёрто";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (g == null) return;
            using (SolidBrush brush = new SolidBrush(panel1.BackColor))
                g.FillRectangle(brush, 0, 0, panel1.Width, panel1.Height);
            labelMsg.Text = "Очищено";
        }

        private PointF[] ReadPointsFromListBox()
        {
            int n = listBoxPoints.Items.Count;
            PointF[] pts = new PointF[n];
            for (int i = 0; i < n; i++)
            {
                string s = listBoxPoints.Items[i].ToString();
                string[] a = s.Split(' ');
                pts[i] = new PointF(Convert.ToInt16(a[0]), Convert.ToInt16(a[1]));
            }
            return pts;
        }

        private void btnAddPoint_Click(object sender, EventArgs e)
        {
            if (txtX.Text != "" && txtY.Text != "")
            {
                int x = Convert.ToInt16(txtX.Text);
                int y = Convert.ToInt16(txtY.Text);
                listBoxPoints.Items.Add(x + " " + y);
                labelMsg.Text = "Точек: " + listBoxPoints.Items.Count;
            }
        }

        private void btnDrawCustom_Click(object sender, EventArgs e)
        {
            if (g == null) return;
            if (listBoxPoints.Items.Count < 3)
            {
                labelMsg.Text = "Нужно ≥3 точки";
                return;
            }

            pg = new MyPolygon();
            pg.Points = ReadPointsFromListBox();
            pg.LineColor = Color.Black;
            pg.FillColor = Color.Orange;
            pg.BackColor = panel1.BackColor;
            pg.Draw(g);
        }
    }
}
