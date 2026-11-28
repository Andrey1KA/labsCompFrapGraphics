using System;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using NCalc;

namespace KompGraficks3
{
    public partial class Form1 : Form
    {
        private double a, b, h;
        private double x, y;

        public Form1()
        {
            InitializeComponent();
            this.chart.Series[0].MarkerStyle = MarkerStyle.Square;
            this.chart.Series[0].MarkerSize = 7;
            this.chart.Series[0].BorderWidth = 2;
            this.chart.Series[1].MarkerStyle = MarkerStyle.Circle;
            this.chart.Series[1].MarkerSize = 7;
            this.chart.Series[1].BorderWidth = 2;
            this.chart.ChartAreas[0].AxisX.Title = "x";
            this.chart.ChartAreas[0].AxisY.Title = "y";
        }

        private void построитьГрафикToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (checkBox_cos.Checked == false && checkBox_sin.Checked == false)
            {
                MessageBox.Show("Выберите хотя бы один график", "Внимание!");
                return;
            }

            if (textBox_a.Text == "" || textBox_b.Text == "" || textBox_h.Text == "")
            {
                MessageBox.Show("Параметры по умолчанию!", "Внимание!");
                DefaultParams();
            }
            else
            {
                try
                {
                    a = double.Parse(textBox_a.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
                    b = double.Parse(textBox_b.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
                    h = double.Parse(textBox_h.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
                }
                catch (Exception)
                {
                    MessageBox.Show("Неверные параметры a, b, h", "Внимание!");
                    return;
                }
            }

            if (double.IsNaN(a) || double.IsInfinity(a) || double.IsNaN(b) || double.IsInfinity(b) || double.IsNaN(h) || double.IsInfinity(h))
            {
                MessageBox.Show("Неверные параметры a, b, h", "Внимание!");
                return;
            }

            if (h <= 0)
            {
                MessageBox.Show("Шаг h должен быть больше нуля", "Внимание!");
                return;
            }

            if ((b - a) / h > 5000)
            {
                MessageBox.Show("Слишком маленький шаг h", "Внимание!");
                return;
            }

            if (checkBox_cos.Checked)
            {
                if (!DrawFormula(0, textBox_f1.Text))
                {
                    return;
                }
            }

            if (checkBox_sin.Checked)
            {
                DrawFormula(1, textBox_f2.Text);
            }
        }

        private void очиститьГрафикToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (checkBox_cos.Checked == false && checkBox_sin.Checked == false)
            {
                MessageBox.Show("Выберите хотя бы один график", "Внимание!");
                return;
            }

            if (checkBox_cos.Checked)
            {
                this.chart.Series[0].Points.Clear();
            }

            if (checkBox_sin.Checked)
            {
                this.chart.Series[1].Points.Clear();
            }
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Выйти?", "Внимание!", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void DefaultParams()
        {
            a = -10;
            b = 10;
            h = 0.1;
        }

        bool DrawFormula(int seriesIndex, string formula)
        {
            if (formula == "")
            {
                MessageBox.Show("Введите формулу", "Внимание!");
                return false;
            }

            Series series = this.chart.Series[seriesIndex];
            series.Points.Clear();
            series.ChartType = SelectedChartType();
            series.Name = formula;

            Expression expression = new Expression(formula);
            if (expression.HasErrors())
            {
                MessageBox.Show(expression.Error, "Внимание!");
                return false;
            }

            x = a;
            int finite = 0;
            try
            {
                while (x <= b)
                {
                    expression.Parameters["x"] = x;
                    y = Convert.ToDouble(expression.Evaluate());
                    if (double.IsNaN(y) || double.IsInfinity(y))
                    {
                        int index = series.Points.AddXY(x, 0.0);
                        series.Points[index].IsEmpty = true;
                    }
                    else
                    {
                        series.Points.AddXY(x, y);
                        finite++;
                    }
                    x += h;
                }
            }
            catch (Exception)
            {
                series.Points.Clear();
                MessageBox.Show("Ошибка в формуле", "Внимание!");
                return false;
            }

            if (finite == 0)
            {
                series.Points.Clear();
                MessageBox.Show("Формула не даёт числовых значений", "Внимание!");
                return false;
            }

            return true;
        }

        SeriesChartType SelectedChartType()
        {
            switch (comboBoxType.SelectedIndex)
            {
                case 1:
                    return SeriesChartType.Spline;
                case 2:
                    return SeriesChartType.Point;
                case 3:
                    return SeriesChartType.Column;
                case 4:
                    return SeriesChartType.Area;
                default:
                    return SeriesChartType.Line;
            }
        }
    }
}
