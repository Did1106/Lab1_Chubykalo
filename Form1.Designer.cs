namespace Variant12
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
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;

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
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();

            // comboBox
            this.comboBox1.Location = new System.Drawing.Point(20, 20);
            this.comboBox1.Size = new System.Drawing.Size(250, 21);

            // textBox1
            this.textBox1.Location = new System.Drawing.Point(20, 60);
            this.textBox1.Size = new System.Drawing.Size(200, 20);

            // textBox2
            this.textBox2.Location = new System.Drawing.Point(20, 90);
            this.textBox2.Size = new System.Drawing.Size(200, 20);

            // textBox3
            this.textBox3.Location = new System.Drawing.Point(20, 120);
            this.textBox3.Size = new System.Drawing.Size(200, 20);

            // radioButton1
            this.radioButton1.Location = new System.Drawing.Point(250, 60);
            this.radioButton1.Text = "рад → град";

            // radioButton2
            this.radioButton2.Location = new System.Drawing.Point(250, 90);
            this.radioButton2.Text = "град → рад";

            // button
            this.button1.Location = new System.Drawing.Point(20, 160);
            this.button1.Size = new System.Drawing.Size(100, 30);
            this.button1.Text = "OK";
            this.button1.Click += new System.EventHandler(this.button1_Click);

            // label
            this.label1.Location = new System.Drawing.Point(20, 210);
            this.label1.Size = new System.Drawing.Size(350, 100);

            // Form
            this.ClientSize = new System.Drawing.Size(400, 320);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.radioButton2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Text = "Варіант 12";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}