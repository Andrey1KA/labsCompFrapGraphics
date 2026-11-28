using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace KompGraficks3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.построитьГрафикToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.очиститьГрафикToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBoxParams = new System.Windows.Forms.GroupBox();
            this.checkBox_cos = new System.Windows.Forms.CheckBox();
            this.checkBox_sin = new System.Windows.Forms.CheckBox();
            this.textBox_f1 = new System.Windows.Forms.TextBox();
            this.textBox_f2 = new System.Windows.Forms.TextBox();
            this.labelA = new System.Windows.Forms.Label();
            this.labelB = new System.Windows.Forms.Label();
            this.labelH = new System.Windows.Forms.Label();
            this.labelType = new System.Windows.Forms.Label();
            this.textBox_a = new System.Windows.Forms.TextBox();
            this.textBox_b = new System.Windows.Forms.TextBox();
            this.textBox_h = new System.Windows.Forms.TextBox();
            this.comboBoxType = new System.Windows.Forms.ComboBox();
            this.chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.menuStrip.SuspendLayout();
            this.groupBoxParams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).BeginInit();
            this.SuspendLayout();
            //
            // menuStrip
            //
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.построитьГрафикToolStripMenuItem,
                this.очиститьГрафикToolStripMenuItem,
                this.выходToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1000, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip";
            //
            // построитьГрафикToolStripMenuItem
            //
            this.построитьГрафикToolStripMenuItem.Name = "построитьГрафикToolStripMenuItem";
            this.построитьГрафикToolStripMenuItem.Size = new System.Drawing.Size(130, 20);
            this.построитьГрафикToolStripMenuItem.Text = "Построить график";
            this.построитьГрафикToolStripMenuItem.Click += new System.EventHandler(this.построитьГрафикToolStripMenuItem_Click);
            //
            // очиститьГрафикToolStripMenuItem
            //
            this.очиститьГрафикToolStripMenuItem.Name = "очиститьГрафикToolStripMenuItem";
            this.очиститьГрафикToolStripMenuItem.Size = new System.Drawing.Size(118, 20);
            this.очиститьГрафикToolStripMenuItem.Text = "Очистить график";
            this.очиститьГрафикToolStripMenuItem.Click += new System.EventHandler(this.очиститьГрафикToolStripMenuItem_Click);
            //
            // выходToolStripMenuItem
            //
            this.выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            this.выходToolStripMenuItem.Size = new System.Drawing.Size(54, 20);
            this.выходToolStripMenuItem.Text = "Выход";
            this.выходToolStripMenuItem.Click += new System.EventHandler(this.выходToolStripMenuItem_Click);
            //
            // groupBoxParams
            //
            this.groupBoxParams.Controls.Add(this.comboBoxType);
            this.groupBoxParams.Controls.Add(this.labelType);
            this.groupBoxParams.Controls.Add(this.textBox_h);
            this.groupBoxParams.Controls.Add(this.textBox_b);
            this.groupBoxParams.Controls.Add(this.textBox_a);
            this.groupBoxParams.Controls.Add(this.labelH);
            this.groupBoxParams.Controls.Add(this.labelB);
            this.groupBoxParams.Controls.Add(this.labelA);
            this.groupBoxParams.Controls.Add(this.textBox_f2);
            this.groupBoxParams.Controls.Add(this.textBox_f1);
            this.groupBoxParams.Controls.Add(this.checkBox_sin);
            this.groupBoxParams.Controls.Add(this.checkBox_cos);
            this.groupBoxParams.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxParams.Location = new System.Drawing.Point(0, 24);
            this.groupBoxParams.Name = "groupBoxParams";
            this.groupBoxParams.Size = new System.Drawing.Size(1000, 118);
            this.groupBoxParams.TabIndex = 1;
            this.groupBoxParams.Text = "Параметры";
            //
            // checkBox_cos
            //
            this.checkBox_cos.AutoSize = true;
            this.checkBox_cos.Location = new System.Drawing.Point(16, 32);
            this.checkBox_cos.Name = "checkBox_cos";
            this.checkBox_cos.Size = new System.Drawing.Size(60, 17);
            this.checkBox_cos.TabIndex = 0;
            this.checkBox_cos.Text = "cos(x)";
            //
            // checkBox_sin
            //
            this.checkBox_sin.AutoSize = true;
            this.checkBox_sin.Location = new System.Drawing.Point(16, 64);
            this.checkBox_sin.Name = "checkBox_sin";
            this.checkBox_sin.Size = new System.Drawing.Size(55, 17);
            this.checkBox_sin.TabIndex = 1;
            this.checkBox_sin.Text = "sin(x)";
            //
            // textBox_f1
            //
            this.textBox_f1.Location = new System.Drawing.Point(100, 29);
            this.textBox_f1.Name = "textBox_f1";
            this.textBox_f1.Size = new System.Drawing.Size(420, 20);
            this.textBox_f1.TabIndex = 2;
            this.textBox_f1.Text = "Cos(x)";
            //
            // textBox_f2
            //
            this.textBox_f2.Location = new System.Drawing.Point(100, 61);
            this.textBox_f2.Name = "textBox_f2";
            this.textBox_f2.Size = new System.Drawing.Size(420, 20);
            this.textBox_f2.TabIndex = 3;
            this.textBox_f2.Text = "Sin(x)";
            //
            // labelA
            //
            this.labelA.AutoSize = true;
            this.labelA.Location = new System.Drawing.Point(16, 94);
            this.labelA.Name = "labelA";
            this.labelA.Size = new System.Drawing.Size(13, 13);
            this.labelA.Text = "a";
            //
            // textBox_a
            //
            this.textBox_a.Location = new System.Drawing.Point(36, 90);
            this.textBox_a.Name = "textBox_a";
            this.textBox_a.Size = new System.Drawing.Size(70, 20);
            this.textBox_a.TabIndex = 4;
            //
            // labelB
            //
            this.labelB.AutoSize = true;
            this.labelB.Location = new System.Drawing.Point(120, 94);
            this.labelB.Name = "labelB";
            this.labelB.Size = new System.Drawing.Size(13, 13);
            this.labelB.Text = "b";
            //
            // textBox_b
            //
            this.textBox_b.Location = new System.Drawing.Point(140, 90);
            this.textBox_b.Name = "textBox_b";
            this.textBox_b.Size = new System.Drawing.Size(70, 20);
            this.textBox_b.TabIndex = 5;
            //
            // labelH
            //
            this.labelH.AutoSize = true;
            this.labelH.Location = new System.Drawing.Point(224, 94);
            this.labelH.Name = "labelH";
            this.labelH.Size = new System.Drawing.Size(13, 13);
            this.labelH.Text = "h";
            //
            // textBox_h
            //
            this.textBox_h.Location = new System.Drawing.Point(244, 90);
            this.textBox_h.Name = "textBox_h";
            this.textBox_h.Size = new System.Drawing.Size(70, 20);
            this.textBox_h.TabIndex = 6;
            //
            // labelType
            //
            this.labelType.AutoSize = true;
            this.labelType.Location = new System.Drawing.Point(560, 32);
            this.labelType.Name = "labelType";
            this.labelType.Size = new System.Drawing.Size(76, 13);
            this.labelType.Text = "Тип графика";
            //
            // comboBoxType
            //
            this.comboBoxType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxType.Items.AddRange(new object[] {
                "Линия",
                "Сплайн",
                "Точки",
                "Столбцы",
                "Область"});
            this.comboBoxType.Location = new System.Drawing.Point(660, 28);
            this.comboBoxType.Name = "comboBoxType";
            this.comboBoxType.Size = new System.Drawing.Size(160, 21);
            this.comboBoxType.TabIndex = 7;
            this.comboBoxType.SelectedIndex = 0;
            //
            // chart
            //
            this.chart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chart.Location = new System.Drawing.Point(0, 142);
            this.chart.Name = "chart";
            ChartArea chartArea = new ChartArea();
            chartArea.Name = "ChartArea1";
            chartArea.AxisX.MajorGrid.LineColor = Color.Gainsboro;
            chartArea.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            this.chart.ChartAreas.Add(chartArea);
            Legend legend = new Legend();
            legend.Name = "Legend1";
            this.chart.Legends.Add(legend);
            Series seriesCos = new Series();
            seriesCos.Name = "cos(x)";
            seriesCos.ChartType = SeriesChartType.Line;
            seriesCos.Color = Color.DodgerBlue;
            seriesCos.ChartArea = "ChartArea1";
            seriesCos.Legend = "Legend1";
            Series seriesSin = new Series();
            seriesSin.Name = "sin(x)";
            seriesSin.ChartType = SeriesChartType.Line;
            seriesSin.Color = Color.OrangeRed;
            seriesSin.ChartArea = "ChartArea1";
            seriesSin.Legend = "Legend1";
            this.chart.Series.Add(seriesCos);
            this.chart.Series.Add(seriesSin);
            this.chart.Size = new System.Drawing.Size(1000, 498);
            this.chart.TabIndex = 2;
            this.chart.Text = "chart";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.chart);
            this.Controls.Add(this.groupBoxParams);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(820, 520);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторная 3";
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.groupBoxParams.ResumeLayout(false);
            this.groupBoxParams.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private MenuStrip menuStrip;
        private ToolStripMenuItem построитьГрафикToolStripMenuItem;
        private ToolStripMenuItem очиститьГрафикToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItem;
        private GroupBox groupBoxParams;
        private CheckBox checkBox_cos;
        private CheckBox checkBox_sin;
        private TextBox textBox_f1;
        private TextBox textBox_f2;
        private Label labelA;
        private Label labelB;
        private Label labelH;
        private Label labelType;
        private TextBox textBox_a;
        private TextBox textBox_b;
        private TextBox textBox_h;
        private ComboBox comboBoxType;
        private Chart chart;
    }
}
