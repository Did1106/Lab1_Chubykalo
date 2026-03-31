namespace Lab1_Chubykalo
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelHint;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.labelHint = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // comboBox1 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Location = new System.Drawing.Point(20, 20);
            this.comboBox1.Size = new System.Drawing.Size(350, 21);
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);

            // labelHint 
            this.labelHint.Location = new System.Drawing.Point(20, 60);
            this.labelHint.Size = new System.Drawing.Size(350, 20);
            this.labelHint.Text = "Введіть дані:";

            // textBox1
            this.textBox1.Location = new System.Drawing.Point(20, 85);
            this.textBox1.Size = new System.Drawing.Size(350, 23);

            // textBox2
            this.textBox2.Location = new System.Drawing.Point(20, 115);
            this.textBox2.Size = new System.Drawing.Size(350, 23);

            // textBox3
            this.textBox3.Location = new System.Drawing.Point(20, 145);
            this.textBox3.Size = new System.Drawing.Size(350, 23);

            // button1 
            this.button1.Location = new System.Drawing.Point(20, 180);
            this.button1.Size = new System.Drawing.Size(120, 35);
            this.button1.Text = "Виконати";
            this.button1.Click += new System.EventHandler(this.button1_Click);

            // label1 
            this.label1.Location = new System.Drawing.Point(20, 230);
            this.label1.Size = new System.Drawing.Size(350, 120);
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            // Form1
            this.ClientSize = new System.Drawing.Size(400, 380);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.labelHint);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Text = "Лабораторна 1 - Варіант 25";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}