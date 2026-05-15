namespace _1_Converter
{
    partial class frmConv
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConv));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtUSD = new TextBox();
            txtCourse = new TextBox();
            lblUAH = new Label();
            btnCalc = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(340, 40);
            label1.TabIndex = 0;
            label1.Text = "Введіть курс, ціну у доларах та натисніть кнопку Розрахунок";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 80);
            label2.Name = "label2";
            label2.Size = new Size(95, 20);
            label2.TabIndex = 1;
            label2.Text = "Ціна (USD):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 130);
            label3.Name = "label3";
            label3.Size = new Size(135, 20);
            label3.TabIndex = 3;
            label3.Text = "Курс (UAH/USD):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 180);
            label4.Name = "label4";
            label4.Size = new Size(95, 20);
            label4.TabIndex = 5;
            label4.Text = "Ціна (UAH):";
            // 
            // txtUSD
            // 
            txtUSD.Location = new Point(180, 80);
            txtUSD.Name = "txtUSD";
            txtUSD.Size = new Size(120, 26);
            txtUSD.TabIndex = 2;
            // 
            // txtCourse
            // 
            txtCourse.Location = new Point(180, 130);
            txtCourse.Name = "txtCourse";
            txtCourse.Size = new Size(120, 26);
            txtCourse.TabIndex = 4;
            txtCourse.Text = "43,97";
            // 
            // lblUAH
            // 
            lblUAH.AutoSize = true;
            lblUAH.Location = new Point(180, 180);
            lblUAH.Name = "lblUAH";
            lblUAH.Size = new Size(18, 20);
            lblUAH.TabIndex = 6;
            lblUAH.Text = "_";
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(20, 240);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(130, 40);
            btnCalc.TabIndex = 7;
            btnCalc.Text = "Розрахунок";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(170, 240);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(130, 40);
            btnExit.TabIndex = 8;
            btnExit.Text = "Вихід";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // frmConv
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(686, 318);
            Controls.Add(btnExit);
            Controls.Add(btnCalc);
            Controls.Add(lblUAH);
            Controls.Add(label4);
            Controls.Add(txtCourse);
            Controls.Add(label3);
            Controls.Add(txtUSD);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Microsoft Sans Serif", 12F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            Name = "frmConv";
            Text = "Конвертер";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtUSD;
        private System.Windows.Forms.TextBox txtCourse;
        private System.Windows.Forms.Label lblUAH;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.Button btnExit;
    }
}