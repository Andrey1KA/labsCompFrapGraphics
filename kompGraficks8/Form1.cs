using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace KompGraficks8
{
    public partial class Form1 : Form
    {
        PictureBox picture;
        TrackBar barKr;
        TrackBar barKt;
        TrackBar barN;
        TrackBar barFloor;
        TrackBar barDepth;
        Label labelKr;
        Label labelKt;
        Label labelN;
        Label labelFloor;
        Label labelDepth;
        Label labelStatus;
        Button button;
        bool busy;

        public Form1()
        {
            InitializeComponent();
            Text = "Лабораторная 8";
            ClientSize = new Size(1040, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(236, 236, 236);

            picture = new PictureBox();
            picture.Dock = DockStyle.Fill;
            picture.BackColor = Color.Black;
            picture.SizeMode = PictureBoxSizeMode.Zoom;
            Controls.Add(picture);

            Panel panel = new Panel();
            panel.Dock = DockStyle.Right;
            panel.Width = 280;
            panel.BackColor = Color.FromArgb(236, 236, 236);
            Controls.Add(panel);

            int y = 16;
            labelKr = AddCaption(panel, y);
            y += 22;
            barKr = AddBar(panel, y, 0, 100, 45);
            y += 48;
            labelKt = AddCaption(panel, y);
            y += 22;
            barKt = AddBar(panel, y, 0, 100, 82);
            y += 48;
            labelN = AddCaption(panel, y);
            y += 22;
            barN = AddBar(panel, y, 100, 220, 150);
            y += 48;
            labelFloor = AddCaption(panel, y);
            y += 22;
            barFloor = AddBar(panel, y, 0, 100, 32);
            y += 48;
            labelDepth = AddCaption(panel, y);
            y += 22;
            barDepth = AddBar(panel, y, 1, 6, 4);
            y += 56;

            button = new Button();
            button.Text = "Построить";
            button.SetBounds(16, y, 248, 36);
            button.Click += delegate { StartRender(); };
            panel.Controls.Add(button);

            labelStatus = new Label();
            labelStatus.SetBounds(16, y + 48, 248, 40);
            labelStatus.Text = "";
            panel.Controls.Add(labelStatus);

            barKr.ValueChanged += delegate { RefreshLabels(); };
            barKt.ValueChanged += delegate { RefreshLabels(); };
            barN.ValueChanged += delegate { RefreshLabels(); };
            barFloor.ValueChanged += delegate { RefreshLabels(); };
            barDepth.ValueChanged += delegate { RefreshLabels(); };
            RefreshLabels();
            Shown += delegate { StartRender(); };
        }

        static Label AddCaption(Panel panel, int y)
        {
            Label label = new Label();
            label.SetBounds(16, y, 248, 20);
            panel.Controls.Add(label);
            return label;
        }

        static TrackBar AddBar(Panel panel, int y, int min, int max, int value)
        {
            TrackBar bar = new TrackBar();
            bar.SetBounds(12, y, 252, 40);
            bar.Minimum = min;
            bar.Maximum = max;
            bar.Value = value;
            bar.TickFrequency = Math.Max(1, (max - min) / 10);
            panel.Controls.Add(bar);
            return bar;
        }

        void RefreshLabels()
        {
            labelKr.Text = "Отражение шара: " + (barKr.Value / 100.0).ToString("0.00");
            labelKt.Text = "Прозрачность стекла: " + (barKt.Value / 100.0).ToString("0.00");
            labelN.Text = "Преломление стекла: " + (barN.Value / 100.0).ToString("0.00");
            labelFloor.Text = "Отражение пола: " + (barFloor.Value / 100.0).ToString("0.00");
            labelDepth.Text = "Глубина трассировки: " + barDepth.Value.ToString();
        }

        void StartRender()
        {
            if (busy)
                return;
            busy = true;
            button.Enabled = false;
            labelStatus.Text = "Идёт расчёт...";
            double krSphere = barKr.Value / 100.0;
            double ktGlass = barKt.Value / 100.0;
            double nGlass = barN.Value / 100.0;
            double krFloor = barFloor.Value / 100.0;
            int depth = barDepth.Value;
            int width = 480;
            int height = 320;

            BackgroundWorker worker = new BackgroundWorker();
            worker.DoWork += delegate(object sender, DoWorkEventArgs e)
            {
                World world = World.Build(krSphere, ktGlass, nGlass, krFloor, depth);
                e.Result = world.Render(width, height);
            };
            worker.RunWorkerCompleted += delegate(object sender, RunWorkerCompletedEventArgs e)
            {
                busy = false;
                if (IsDisposed)
                    return;
                button.Enabled = true;
                if (e.Error != null)
                {
                    labelStatus.Text = "Ошибка расчёта";
                    MessageBox.Show(this, e.Error.Message, "Внимание!");
                    return;
                }
                ShowImage((int[])e.Result, width, height);
                labelStatus.Text = "Готово";
            };
            worker.RunWorkerAsync();
        }

        void ShowImage(int[] pix, int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            int stride = data.Stride;
            byte[] raw = new byte[stride * height];
            for (int y = 0; y < height; y++)
            {
                int row = y * stride;
                int src = y * width;
                for (int x = 0; x < width; x++)
                {
                    int c = pix[src + x];
                    int i = row + x * 3;
                    raw[i] = (byte)(c & 255);
                    raw[i + 1] = (byte)((c >> 8) & 255);
                    raw[i + 2] = (byte)((c >> 16) & 255);
                }
            }
            Marshal.Copy(raw, 0, data.Scan0, raw.Length);
            bmp.UnlockBits(data);
            Image old = picture.Image;
            picture.Image = bmp;
            if (old != null)
                old.Dispose();
        }
    }
}
