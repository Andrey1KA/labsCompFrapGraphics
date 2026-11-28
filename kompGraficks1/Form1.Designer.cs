namespace KompGraficks1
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.groupBoxControl = new System.Windows.Forms.GroupBox();
            this.listBoxPoints = new System.Windows.Forms.ListBox();
            this.btnDrawCustom = new System.Windows.Forms.Button();
            this.btnAddPoint = new System.Windows.Forms.Button();
            this.txtY = new System.Windows.Forms.TextBox();
            this.txtX = new System.Windows.Forms.TextBox();
            this.labelY = new System.Windows.Forms.Label();
            this.labelX = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnErase = new System.Windows.Forms.Button();
            this.btnDraw = new System.Windows.Forms.Button();
            this.btnEnable = new System.Windows.Forms.Button();
            this.groupBoxPicture = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBoxMessages = new System.Windows.Forms.GroupBox();
            this.labelMsg = new System.Windows.Forms.Label();
            this.groupBoxControl.SuspendLayout();
            this.groupBoxPicture.SuspendLayout();
            this.groupBoxMessages.SuspendLayout();
            this.SuspendLayout();
            this.groupBoxControl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBoxControl.Controls.Add(this.listBoxPoints);
            this.groupBoxControl.Controls.Add(this.btnDrawCustom);
            this.groupBoxControl.Controls.Add(this.btnAddPoint);
            this.groupBoxControl.Controls.Add(this.txtY);
            this.groupBoxControl.Controls.Add(this.txtX);
            this.groupBoxControl.Controls.Add(this.labelY);
            this.groupBoxControl.Controls.Add(this.labelX);
            this.groupBoxControl.Controls.Add(this.btnClear);
            this.groupBoxControl.Controls.Add(this.btnErase);
            this.groupBoxControl.Controls.Add(this.btnDraw);
            this.groupBoxControl.Controls.Add(this.btnEnable);
            this.groupBoxControl.Location = new System.Drawing.Point(12, 12);
            this.groupBoxControl.Name = "groupBoxControl";
            this.groupBoxControl.Size = new System.Drawing.Size(230, 536);
            this.groupBoxControl.TabIndex = 0;
            this.groupBoxControl.TabStop = false;
            this.groupBoxControl.Text = "Управление";
            this.listBoxPoints.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listBoxPoints.FormattingEnabled = true;
            this.listBoxPoints.Location = new System.Drawing.Point(15, 314);
            this.listBoxPoints.Name = "listBoxPoints";
            this.listBoxPoints.Size = new System.Drawing.Size(200, 204);
            this.listBoxPoints.TabIndex = 9;
            this.btnAddPoint.Location = new System.Drawing.Point(15, 236);
            this.btnAddPoint.Name = "btnAddPoint";
            this.btnAddPoint.Size = new System.Drawing.Size(200, 30);
            this.btnAddPoint.TabIndex = 8;
            this.btnAddPoint.Text = "Добавить точку";
            this.btnAddPoint.UseVisualStyleBackColor = true;
            this.btnAddPoint.Click += new System.EventHandler(this.btnAddPoint_Click);
            this.btnDrawCustom.Location = new System.Drawing.Point(15, 274);
            this.btnDrawCustom.Name = "btnDrawCustom";
            this.btnDrawCustom.Size = new System.Drawing.Size(200, 32);
            this.btnDrawCustom.TabIndex = 10;
            this.btnDrawCustom.Text = "Рисовать произвольный";
            this.btnDrawCustom.UseVisualStyleBackColor = true;
            this.btnDrawCustom.Click += new System.EventHandler(this.btnDrawCustom_Click);
            this.txtY.Location = new System.Drawing.Point(36, 204);
            this.txtY.Name = "txtY";
            this.txtY.Size = new System.Drawing.Size(179, 23);
            this.txtY.TabIndex = 7;
            this.txtX.Location = new System.Drawing.Point(36, 176);
            this.txtX.Name = "txtX";
            this.txtX.Size = new System.Drawing.Size(179, 23);
            this.txtX.TabIndex = 6;
            this.labelY.AutoSize = true;
            this.labelY.Location = new System.Drawing.Point(15, 207);
            this.labelY.Name = "labelY";
            this.labelY.Size = new System.Drawing.Size(15, 15);
            this.labelY.TabIndex = 5;
            this.labelY.Text = "Y";
            this.labelX.AutoSize = true;
            this.labelX.Location = new System.Drawing.Point(15, 179);
            this.labelX.Name = "labelX";
            this.labelX.Size = new System.Drawing.Size(15, 15);
            this.labelX.TabIndex = 4;
            this.labelX.Text = "X";
            this.btnClear.Location = new System.Drawing.Point(15, 139);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(200, 30);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Очистить всё";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            this.btnErase.Location = new System.Drawing.Point(15, 101);
            this.btnErase.Name = "btnErase";
            this.btnErase.Size = new System.Drawing.Size(200, 30);
            this.btnErase.TabIndex = 2;
            this.btnErase.Text = "Стереть";
            this.btnErase.UseVisualStyleBackColor = true;
            this.btnErase.Click += new System.EventHandler(this.btnErase_Click);
            this.btnDraw.Location = new System.Drawing.Point(15, 63);
            this.btnDraw.Name = "btnDraw";
            this.btnDraw.Size = new System.Drawing.Size(200, 30);
            this.btnDraw.TabIndex = 1;
            this.btnDraw.Text = "Рисовать";
            this.btnDraw.UseVisualStyleBackColor = true;
            this.btnDraw.Click += new System.EventHandler(this.btnDraw_Click);
            this.btnEnable.Location = new System.Drawing.Point(15, 25);
            this.btnEnable.Name = "btnEnable";
            this.btnEnable.Size = new System.Drawing.Size(200, 30);
            this.btnEnable.TabIndex = 0;
            this.btnEnable.Text = "Вкл";
            this.btnEnable.UseVisualStyleBackColor = true;
            this.btnEnable.Click += new System.EventHandler(this.btnEnable_Click);
            this.groupBoxPicture.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxPicture.Controls.Add(this.panel1);
            this.groupBoxPicture.Location = new System.Drawing.Point(254, 12);
            this.groupBoxPicture.Name = "groupBoxPicture";
            this.groupBoxPicture.Padding = new System.Windows.Forms.Padding(8);
            this.groupBoxPicture.Size = new System.Drawing.Size(634, 390);
            this.groupBoxPicture.TabIndex = 1;
            this.groupBoxPicture.TabStop = false;
            this.groupBoxPicture.Text = "Картинка";
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(8, 24);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(618, 358);
            this.panel1.TabIndex = 0;
            this.groupBoxMessages.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxMessages.Controls.Add(this.labelMsg);
            this.groupBoxMessages.Location = new System.Drawing.Point(254, 414);
            this.groupBoxMessages.Name = "groupBoxMessages";
            this.groupBoxMessages.Size = new System.Drawing.Size(634, 134);
            this.groupBoxMessages.TabIndex = 2;
            this.groupBoxMessages.TabStop = false;
            this.groupBoxMessages.Text = "Сообщения";
            this.labelMsg.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelMsg.Location = new System.Drawing.Point(10, 22);
            this.labelMsg.Name = "labelMsg";
            this.labelMsg.Size = new System.Drawing.Size(614, 100);
            this.labelMsg.TabIndex = 0;
            this.labelMsg.Text = "";
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.groupBoxMessages);
            this.Controls.Add(this.groupBoxPicture);
            this.Controls.Add(this.groupBoxControl);
            this.MinimumSize = new System.Drawing.Size(720, 480);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.groupBoxControl.ResumeLayout(false);
            this.groupBoxControl.PerformLayout();
            this.groupBoxPicture.ResumeLayout(false);
            this.groupBoxMessages.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxControl;
        private System.Windows.Forms.Button btnEnable;
        private System.Windows.Forms.Button btnDraw;
        private System.Windows.Forms.Button btnErase;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label labelX;
        private System.Windows.Forms.Label labelY;
        private System.Windows.Forms.TextBox txtX;
        private System.Windows.Forms.TextBox txtY;
        private System.Windows.Forms.Button btnAddPoint;
        private System.Windows.Forms.Button btnDrawCustom;
        private System.Windows.Forms.ListBox listBoxPoints;
        private System.Windows.Forms.GroupBox groupBoxPicture;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBoxMessages;
        private System.Windows.Forms.Label labelMsg;
    }
}
