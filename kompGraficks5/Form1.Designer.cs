namespace KompGraficks5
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
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.labelOrig = new System.Windows.Forms.Label();
            this.labelMod = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.buttonApply = new System.Windows.Forms.Button();
            this.labelAlgo = new System.Windows.Forms.Label();
            this.groupBoxRange = new System.Windows.Forms.GroupBox();
            this.buttonPixel = new System.Windows.Forms.Button();
            this.labelPixel = new System.Windows.Forms.Label();
            this.textBox_py = new System.Windows.Forms.TextBox();
            this.textBox_px = new System.Windows.Forms.TextBox();
            this.labelPy = new System.Windows.Forms.Label();
            this.labelPx = new System.Windows.Forms.Label();
            this.buttonShow = new System.Windows.Forms.Button();
            this.textBox_y2 = new System.Windows.Forms.TextBox();
            this.textBox_y1 = new System.Windows.Forms.TextBox();
            this.textBox_x2 = new System.Windows.Forms.TextBox();
            this.textBox_x1 = new System.Windows.Forms.TextBox();
            this.labelY2 = new System.Windows.Forms.Label();
            this.labelY1 = new System.Windows.Forms.Label();
            this.labelX2 = new System.Windows.Forms.Label();
            this.labelX1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.listBox1 = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.groupBoxRange.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            //
            // button1
            //
            this.button1.Location = new System.Drawing.Point(12, 8);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(120, 28);
            this.button1.TabIndex = 0;
            this.button1.Text = "Открыть";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            //
            // label1
            //
            this.label1.AutoEllipsis = true;
            this.label1.Location = new System.Drawing.Point(140, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(820, 18);
            this.label1.TabIndex = 1;
            this.label1.Text = "Файл не выбран";
            //
            // openFileDialog1
            //
            this.openFileDialog1.Filter = "Изображения|*.bmp;*.jpg;*.jpeg;*.png;*.gif|Все файлы|*.*";
            this.openFileDialog1.Title = "Открыть изображение";
            //
            // labelOrig
            //
            this.labelOrig.AutoSize = true;
            this.labelOrig.Location = new System.Drawing.Point(12, 44);
            this.labelOrig.Name = "labelOrig";
            this.labelOrig.Size = new System.Drawing.Size(130, 13);
            this.labelOrig.Text = "Исходное изображение";
            //
            // pictureBox1
            //
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(12, 62);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(500, 250);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            //
            // labelMod
            //
            this.labelMod.AutoSize = true;
            this.labelMod.Location = new System.Drawing.Point(530, 44);
            this.labelMod.Name = "labelMod";
            this.labelMod.Size = new System.Drawing.Size(145, 13);
            this.labelMod.Text = "Изменённое изображение";
            //
            // pictureBox2
            //
            this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox2.Location = new System.Drawing.Point(530, 62);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(500, 250);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            //
            // buttonApply
            //
            this.buttonApply.Location = new System.Drawing.Point(530, 318);
            this.buttonApply.Name = "buttonApply";
            this.buttonApply.Size = new System.Drawing.Size(160, 28);
            this.buttonApply.TabIndex = 4;
            this.buttonApply.Text = "Оттенки серого";
            this.buttonApply.Click += new System.EventHandler(this.buttonApply_Click);
            //
            // labelAlgo
            //
            this.labelAlgo.AutoSize = true;
            this.labelAlgo.Location = new System.Drawing.Point(700, 325);
            this.labelAlgo.Name = "labelAlgo";
            this.labelAlgo.Size = new System.Drawing.Size(280, 13);
            this.labelAlgo.Text = "Яркость записывается в R, G и B";
            //
            // groupBoxRange
            //
            this.groupBoxRange.Controls.Add(this.labelPixel);
            this.groupBoxRange.Controls.Add(this.buttonPixel);
            this.groupBoxRange.Controls.Add(this.textBox_py);
            this.groupBoxRange.Controls.Add(this.textBox_px);
            this.groupBoxRange.Controls.Add(this.labelPy);
            this.groupBoxRange.Controls.Add(this.labelPx);
            this.groupBoxRange.Controls.Add(this.buttonShow);
            this.groupBoxRange.Controls.Add(this.textBox_y2);
            this.groupBoxRange.Controls.Add(this.textBox_y1);
            this.groupBoxRange.Controls.Add(this.textBox_x2);
            this.groupBoxRange.Controls.Add(this.textBox_x1);
            this.groupBoxRange.Controls.Add(this.labelY2);
            this.groupBoxRange.Controls.Add(this.labelY1);
            this.groupBoxRange.Controls.Add(this.labelX2);
            this.groupBoxRange.Controls.Add(this.labelX1);
            this.groupBoxRange.Location = new System.Drawing.Point(12, 356);
            this.groupBoxRange.Name = "groupBoxRange";
            this.groupBoxRange.Size = new System.Drawing.Size(1018, 78);
            this.groupBoxRange.TabIndex = 5;
            this.groupBoxRange.Text = "Пиксели";
            //
            // labelX1
            //
            this.labelX1.AutoSize = true;
            this.labelX1.Location = new System.Drawing.Point(12, 28);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(32, 13);
            this.labelX1.Text = "X от";
            //
            // textBox_x1
            //
            this.textBox_x1.Location = new System.Drawing.Point(48, 24);
            this.textBox_x1.Name = "textBox_x1";
            this.textBox_x1.Size = new System.Drawing.Size(48, 20);
            this.textBox_x1.TabIndex = 0;
            //
            // labelX2
            //
            this.labelX2.AutoSize = true;
            this.labelX2.Location = new System.Drawing.Point(104, 28);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(19, 13);
            this.labelX2.Text = "до";
            //
            // textBox_x2
            //
            this.textBox_x2.Location = new System.Drawing.Point(128, 24);
            this.textBox_x2.Name = "textBox_x2";
            this.textBox_x2.Size = new System.Drawing.Size(48, 20);
            this.textBox_x2.TabIndex = 1;
            //
            // labelY1
            //
            this.labelY1.AutoSize = true;
            this.labelY1.Location = new System.Drawing.Point(188, 28);
            this.labelY1.Name = "labelY1";
            this.labelY1.Size = new System.Drawing.Size(32, 13);
            this.labelY1.Text = "Y от";
            //
            // textBox_y1
            //
            this.textBox_y1.Location = new System.Drawing.Point(224, 24);
            this.textBox_y1.Name = "textBox_y1";
            this.textBox_y1.Size = new System.Drawing.Size(48, 20);
            this.textBox_y1.TabIndex = 2;
            //
            // labelY2
            //
            this.labelY2.AutoSize = true;
            this.labelY2.Location = new System.Drawing.Point(280, 28);
            this.labelY2.Name = "labelY2";
            this.labelY2.Size = new System.Drawing.Size(19, 13);
            this.labelY2.Text = "до";
            //
            // textBox_y2
            //
            this.textBox_y2.Location = new System.Drawing.Point(304, 24);
            this.textBox_y2.Name = "textBox_y2";
            this.textBox_y2.Size = new System.Drawing.Size(48, 20);
            this.textBox_y2.TabIndex = 3;
            //
            // buttonShow
            //
            this.buttonShow.Location = new System.Drawing.Point(364, 22);
            this.buttonShow.Name = "buttonShow";
            this.buttonShow.Size = new System.Drawing.Size(170, 26);
            this.buttonShow.TabIndex = 4;
            this.buttonShow.Text = "В таблицу и список";
            this.buttonShow.Click += new System.EventHandler(this.buttonShow_Click);
            //
            // labelPx
            //
            this.labelPx.AutoSize = true;
            this.labelPx.Location = new System.Drawing.Point(560, 28);
            this.labelPx.Name = "labelPx";
            this.labelPx.Size = new System.Drawing.Size(14, 13);
            this.labelPx.Text = "X";
            //
            // textBox_px
            //
            this.textBox_px.Location = new System.Drawing.Point(578, 24);
            this.textBox_px.Name = "textBox_px";
            this.textBox_px.Size = new System.Drawing.Size(48, 20);
            this.textBox_px.TabIndex = 5;
            //
            // labelPy
            //
            this.labelPy.AutoSize = true;
            this.labelPy.Location = new System.Drawing.Point(632, 28);
            this.labelPy.Name = "labelPy";
            this.labelPy.Size = new System.Drawing.Size(14, 13);
            this.labelPy.Text = "Y";
            //
            // textBox_py
            //
            this.textBox_py.Location = new System.Drawing.Point(650, 24);
            this.textBox_py.Name = "textBox_py";
            this.textBox_py.Size = new System.Drawing.Size(48, 20);
            this.textBox_py.TabIndex = 6;
            //
            // buttonPixel
            //
            this.buttonPixel.Location = new System.Drawing.Point(708, 22);
            this.buttonPixel.Name = "buttonPixel";
            this.buttonPixel.Size = new System.Drawing.Size(120, 26);
            this.buttonPixel.TabIndex = 7;
            this.buttonPixel.Text = "Один пиксель";
            this.buttonPixel.Click += new System.EventHandler(this.buttonPixel_Click);
            //
            // labelPixel
            //
            this.labelPixel.AutoEllipsis = true;
            this.labelPixel.Location = new System.Drawing.Point(12, 52);
            this.labelPixel.Name = "labelPixel";
            this.labelPixel.Size = new System.Drawing.Size(990, 18);
            this.labelPixel.Text = "";
            //
            // dataGridView1
            //
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 444);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 50;
            this.dataGridView1.Size = new System.Drawing.Size(620, 230);
            this.dataGridView1.TabIndex = 6;
            //
            // listBox1
            //
            this.listBox1.FormattingEnabled = true;
            this.listBox1.HorizontalScrollbar = true;
            this.listBox1.Location = new System.Drawing.Point(644, 444);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(386, 225);
            this.listBox1.TabIndex = 7;
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1044, 686);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBoxRange);
            this.Controls.Add(this.labelAlgo);
            this.Controls.Add(this.buttonApply);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.labelMod);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.labelOrig);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.MinimumSize = new System.Drawing.Size(900, 640);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторная 5";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.groupBoxRange.ResumeLayout(false);
            this.groupBoxRange.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Label labelOrig;
        private System.Windows.Forms.Label labelMod;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button buttonApply;
        private System.Windows.Forms.Label labelAlgo;
        private System.Windows.Forms.GroupBox groupBoxRange;
        private System.Windows.Forms.Label labelX1;
        private System.Windows.Forms.TextBox textBox_x1;
        private System.Windows.Forms.Label labelX2;
        private System.Windows.Forms.TextBox textBox_x2;
        private System.Windows.Forms.Label labelY1;
        private System.Windows.Forms.TextBox textBox_y1;
        private System.Windows.Forms.Label labelY2;
        private System.Windows.Forms.TextBox textBox_y2;
        private System.Windows.Forms.Button buttonShow;
        private System.Windows.Forms.Label labelPx;
        private System.Windows.Forms.TextBox textBox_px;
        private System.Windows.Forms.Label labelPy;
        private System.Windows.Forms.TextBox textBox_py;
        private System.Windows.Forms.Button buttonPixel;
        private System.Windows.Forms.Label labelPixel;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ListBox listBox1;
    }
}
