using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace KompGraficks5
{
    public partial class Form1 : Form
    {
        string fname;
        string startupFile;
        Bitmap source;

        public Form1()
        {
            InitializeComponent();
        }

        public void SetStartupFile(string path)
        {
            startupFile = path;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(startupFile))
            {
                OpenImage(startupFile);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            fname = openFileDialog1.FileName;
            label1.Text = fname;
            OpenImage(fname);
        }

        void OpenImage(string path)
        {
            try
            {
                pictureBox1.Load(path);
                source = new Bitmap(pictureBox1.Image);
                fname = path;
                label1.Text = fname;
                textBox_x1.Text = "0";
                textBox_y1.Text = "0";
                textBox_x2.Text = Math.Min(19, source.Width - 1).ToString(CultureInfo.InvariantCulture);
                textBox_y2.Text = Math.Min(19, source.Height - 1).ToString(CultureInfo.InvariantCulture);
                textBox_px.Text = "0";
                textBox_py.Text = "0";
                ShowRange();
                ApplyGray();
            }
            catch (Exception)
            {
                MessageBox.Show("Не удалось открыть изображение", "Внимание!");
            }
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            ShowRange();
        }

        private void buttonPixel_Click(object sender, EventArgs e)
        {
            if (source == null)
            {
                MessageBox.Show("Сначала откройте файл", "Внимание!");
                return;
            }
            int x;
            int y;
            if (!ReadInt(textBox_px.Text, out x) || !ReadInt(textBox_py.Text, out y))
            {
                MessageBox.Show("Неверные координаты пиксела", "Внимание!");
                return;
            }
            if (x < 0 || y < 0 || x >= source.Width || y >= source.Height)
            {
                MessageBox.Show("Координаты вне изображения", "Внимание!");
                return;
            }
            Color color = source.GetPixel(x, y);
            labelPixel.Text = x.ToString(CultureInfo.InvariantCulture) + ", " + y.ToString(CultureInfo.InvariantCulture) + ": " + ColorText(color);
        }

        private void buttonApply_Click(object sender, EventArgs e)
        {
            ApplyGray();
        }

        void ShowRange()
        {
            if (source == null)
            {
                MessageBox.Show("Сначала откройте файл", "Внимание!");
                return;
            }
            int x1;
            int x2;
            int y1;
            int y2;
            if (!ReadInt(textBox_x1.Text, out x1) || !ReadInt(textBox_x2.Text, out x2) || !ReadInt(textBox_y1.Text, out y1) || !ReadInt(textBox_y2.Text, out y2))
            {
                MessageBox.Show("Неверный диапазон", "Внимание!");
                return;
            }
            if (x1 > x2)
            {
                int t = x1;
                x1 = x2;
                x2 = t;
            }
            if (y1 > y2)
            {
                int t = y1;
                y1 = y2;
                y2 = t;
            }
            if (x1 < 0 || y1 < 0 || x2 >= source.Width || y2 >= source.Height)
            {
                MessageBox.Show("Координаты вне изображения", "Внимание!");
                return;
            }
            if ((x2 - x1 + 1) > 30 || (y2 - y1 + 1) > 30)
            {
                MessageBox.Show("Диапазон слишком большой. Не больше 30 пикселей по каждой оси", "Внимание!");
                return;
            }

            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
            listBox1.Items.Clear();

            for (int x = x1; x <= x2; x++)
            {
                dataGridView1.Columns.Add("c" + x.ToString(CultureInfo.InvariantCulture), x.ToString(CultureInfo.InvariantCulture));
            }
            for (int y = y1; y <= y2; y++)
            {
                int row = dataGridView1.Rows.Add();
                dataGridView1.Rows[row].HeaderCell.Value = y.ToString(CultureInfo.InvariantCulture);
                for (int x = x1; x <= x2; x++)
                {
                    Color color = source.GetPixel(x, y);
                    dataGridView1.Rows[row].Cells[x - x1].Value = color.R.ToString(CultureInfo.InvariantCulture) + "," + color.G.ToString(CultureInfo.InvariantCulture) + "," + color.B.ToString(CultureInfo.InvariantCulture);
                    listBox1.Items.Add(x.ToString(CultureInfo.InvariantCulture) + " " + y.ToString(CultureInfo.InvariantCulture) + ": " + ColorText(color));
                }
            }
        }

        void ApplyGray()
        {
            if (source == null)
            {
                MessageBox.Show("Сначала откройте файл", "Внимание!");
                return;
            }
            Bitmap b = new Bitmap(source);
            for (int y = 0; y < b.Height; y++)
            {
                for (int x = 0; x < b.Width; x++)
                {
                    Color color = b.GetPixel(x, y);
                    int bright = Brightness(color);
                    b.SetPixel(x, y, Color.FromArgb(color.A, bright, bright, bright));
                }
            }
            pictureBox2.Image = b;
        }

        static int Brightness(Color color)
        {
            return (int)(0.299 * color.R + 0.587 * color.G + 0.114 * color.B);
        }

        static string ColorText(Color color)
        {
            return color.ToString() + " яркость=" + Brightness(color).ToString(CultureInfo.InvariantCulture);
        }

        static bool ReadInt(string text, out int value)
        {
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }
    }
}
