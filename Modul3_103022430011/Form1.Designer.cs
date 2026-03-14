namespace Modul3_103022430011
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            cbAwal = new ComboBox();
            cbAkhir = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            txtAwal = new TextBox();
            txtAkhir = new TextBox();
            btnConvert = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(69, 82);
            label1.Name = "label1";
            label1.Size = new Size(91, 20);
            label1.TabIndex = 0;
            label1.Text = "Satuan Awal";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(69, 168);
            label2.Name = "label2";
            label2.Size = new Size(92, 20);
            label2.TabIndex = 1;
            label2.Text = "Satuan Akhir";
            // 
            // cbAwal
            // 
            cbAwal.FormattingEnabled = true;
            cbAwal.Items.AddRange(new object[] { "Celcius", "Fahrenheit", "Kelvin", "Reamur" });
            cbAwal.Location = new Point(69, 105);
            cbAwal.Name = "cbAwal";
            cbAwal.Size = new Size(92, 28);
            cbAwal.TabIndex = 2;
            // 
            // cbAkhir
            // 
            cbAkhir.FormattingEnabled = true;
            cbAkhir.Items.AddRange(new object[] { "Celcius", "Fahrenheit", "Kelvin", "Reamur" });
            cbAkhir.Location = new Point(68, 191);
            cbAkhir.Name = "cbAkhir";
            cbAkhir.Size = new Size(92, 28);
            cbAkhir.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(213, 82);
            label3.Name = "label3";
            label3.Size = new Size(77, 20);
            label3.TabIndex = 4;
            label3.Text = "Nilai Awal";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(213, 168);
            label4.Name = "label4";
            label4.Size = new Size(78, 20);
            label4.TabIndex = 5;
            label4.Text = "Nilai Akhir";
            // 
            // txtAwal
            // 
            txtAwal.Location = new Point(213, 105);
            txtAwal.Name = "txtAwal";
            txtAwal.Size = new Size(125, 27);
            txtAwal.TabIndex = 6;
            // 
            // txtAkhir
            // 
            txtAkhir.Location = new Point(213, 192);
            txtAkhir.Name = "txtAkhir";
            txtAkhir.ReadOnly = true;
            txtAkhir.Size = new Size(125, 27);
            txtAkhir.TabIndex = 7;
            // 
            // btnConvert
            // 
            btnConvert.Location = new Point(378, 103);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(94, 29);
            btnConvert.TabIndex = 8;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnConvert);
            Controls.Add(txtAkhir);
            Controls.Add(txtAwal);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cbAkhir);
            Controls.Add(cbAwal);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox cbAwal;
        private ComboBox cbAkhir;
        private Label label3;
        private Label label4;
        private TextBox txtAwal;
        private TextBox txtAkhir;
        private Button btnConvert;
    }
}
