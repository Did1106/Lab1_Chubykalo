using System;
using System.Windows.Forms;

namespace Variant12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBox1.Items.Add("1 - Вираз");
            comboBox1.Items.Add("2 - Квадратне рівняння");
            comboBox1.Items.Add("3 - Різні цифри");
            comboBox1.Items.Add("4 - Конвертація");
            comboBox1.Items.Add("5 - Квадрат суми цифр");
            comboBox1.Items.Add("6 - Стиснення масиву");

            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                switch (comboBox1.SelectedIndex)
                {
                    case 0: Task1(); break;
                    case 1: Task2(); break;
                    case 2: Task3(); break;
                    case 3: Task4(); break;
                    case 4: Task5(); break;
                    case 5: Task6(); break;
                }
            }
            catch
            {
                label1.Text = "Помилка!";
            }
        }

        // 1
        private void Task1()
        {
            double x = Convert.ToDouble(textBox1.Text);

            double num = x * x - 7 * x + 10;
            double den = x * x - 8 * x + 12;

            if (den == 0)
                label1.Text = "Ділення на 0!";
            else
                label1.Text = (num / den).ToString("F2");
        }

        // 2
        private void Task2()
        {
            double a = Convert.ToDouble(textBox1.Text);
            double b = Convert.ToDouble(textBox2.Text);
            double c = Convert.ToDouble(textBox3.Text);

            double D = b * b - 4 * a * c;

            if (D < 0)
                label1.Text = "Немає коренів";
            else
            {
                double x1 = (-b + Math.Sqrt(D)) / (2 * a);
                double x2 = (-b - Math.Sqrt(D)) / (2 * a);

                label1.Text = $"x1={x1:F2}, x2={x2:F2}";
            }
        }

        // 3
        private void Task3()
        {
            int n = Convert.ToInt32(textBox1.Text);

            int a = n / 1000;
            int b = (n / 100) % 10;
            int c = (n / 10) % 10;
            int d = n % 10;

            bool res = (a != b && a != c && a != d &&
                        b != c && b != d &&
                        c != d);

            label1.Text = res.ToString();
        }

        // 4
        private void Task4()
        {
            double val = Convert.ToDouble(textBox1.Text);

            if (radioButton1.Checked)
                label1.Text = (val * 180 / Math.PI).ToString("F2");
            else
                label1.Text = (val * Math.PI / 180).ToString("F2");
        }

        // 5
        private void Task5()
        {
            int n = Convert.ToInt32(textBox1.Text);
            int t = Convert.ToInt32(textBox2.Text);

            string res = "";

            for (int i = 1; i < n; i++)
            {
                int sum = 0, temp = i;

                while (temp > 0)
                {
                    sum += temp % 10;
                    temp /= 10;
                }

                if (sum * sum == t)
                    res += i + " ";
            }

            label1.Text = res == "" ? "Немає" : res;
        }

        // 6
        private void Task6()
        {
            string[] arr = textBox1.Text.Split(' ');
            string res = "";

            foreach (string s in arr)
            {
                if (s != "0")
                    res += s + " ";
            }

            label1.Text = res;
        }
    }
}