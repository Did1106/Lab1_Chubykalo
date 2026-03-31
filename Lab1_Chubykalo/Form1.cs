using System;
using System.Linq;
using System.Windows.Forms;

namespace Lab1_Chubykalo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Заповнюємо випадаючий список завданнями
            comboBox1.Items.Add("1 - Математичний вираз");
            comboBox1.Items.Add("2 - Периметр і площа прямокутного трикутника");
            comboBox1.Items.Add("3 - Перевірка цифр тризначного числа");
            comboBox1.Items.Add("4 - Сума найбільшого і найменшого з 3 чисел");
            comboBox1.Items.Add("5 - M-значні числа (сума непарних розрядів)");
            comboBox1.Items.Add("6 - Елементи масиву на відрізку [c, d]");
            comboBox1.Items.Add("7 - Розшифровка слів (задом наперед)");

            comboBox1.SelectedIndex = 0; // За замовчуванням обрано перше
        }

        // --- ОСЬ ЦЕЙ МЕТОД ШУКАВ ДИЗАЙНЕР! ТЕПЕР ВІН ТУТ Є ---
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox1.Clear(); textBox2.Clear(); textBox3.Clear();
            label1.Text = "Тут буде результат";

            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    labelHint.Text = "Введіть дійсне x (поле 1) та y (поле 2):";
                    textBox2.Visible = true; textBox3.Visible = false;
                    break;
                case 1:
                    labelHint.Text = "Введіть катети a (поле 1) та b (поле 2):";
                    textBox2.Visible = true; textBox3.Visible = false;
                    break;
                case 2:
                    labelHint.Text = "Введіть тризначне натуральне число:";
                    textBox2.Visible = false; textBox3.Visible = false;
                    break;
                case 3:
                    labelHint.Text = "Введіть три числа у три поля:";
                    textBox2.Visible = true; textBox3.Visible = true;
                    break;
                case 4:
                    labelHint.Text = "Введіть M (кількість цифр < 5) та N (сума <= 30):";
                    textBox2.Visible = true; textBox3.Visible = false;
                    break;
                case 5:
                    labelHint.Text = "Поле 1: масив (через пробіл)\nПоле 2: початок (c), Поле 3: кінець (d)";
                    textBox2.Visible = true; textBox3.Visible = true;
                    break;
                case 6:
                    labelHint.Text = "Введіть зашифровані слова (через пробіл):";
                    textBox2.Visible = false; textBox3.Visible = false;
                    break;
            }
        }

        // Кнопка "Виконати"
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
                    case 6: Task7(); break;
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Помилка формату! Введіть правильні дані (цифри).");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        // --- Логіка завдань 25-го варіанту ---
        private void Task1()
        {
            double x = Convert.ToDouble(textBox1.Text);
            double y = Convert.ToDouble(textBox2.Text);
            double result = x - Math.Pow(10, Math.Sin(x)) + Math.Cos(x - y);
            label1.Text = "Результат: " + result.ToString("F4");
        }

        private void Task2()
        {
            double a = Convert.ToDouble(textBox1.Text);
            double b = Convert.ToDouble(textBox2.Text);
            if (a <= 0 || b <= 0) throw new Exception("Катети мають бути додатними!");
            double c = Math.Sqrt(a * a + b * b);
            double p = a + b + c;
            double s = 0.5 * a * b;
            label1.Text = $"Периметр: {p:F2}\nПлоща: {s:F2}";
        }

        private void Task3()
        {
            int n = Math.Abs(Convert.ToInt32(textBox1.Text));
            if (n < 100 || n > 999) throw new Exception("Число має бути тризначним!");
            int d1 = n / 100;
            int d2 = (n / 10) % 10;
            int d3 = n % 10;
            bool isTrue = (d1 + d2 == d3) || (d1 + d3 == d2) || (d2 + d3 == d1);
            label1.Text = "Результат логічного виразу: " + isTrue.ToString();
        }

        private void Task4()
        {
            double n1 = Convert.ToDouble(textBox1.Text);
            double n2 = Convert.ToDouble(textBox2.Text);
            double n3 = Convert.ToDouble(textBox3.Text);
            double max = Math.Max(n1, Math.Max(n2, n3));
            double min = Math.Min(n1, Math.Min(n2, n3));
            label1.Text = $"Max: {max}, Min: {min}\nСума найбільшого і найменшого: {max + min}";
        }

        private void Task5()
        {
            int M = Convert.ToInt32(textBox1.Text);
            int N = Convert.ToInt32(textBox2.Text);
            if (M <= 0 || M >= 5 || N < 1 || N > 30)
                throw new Exception("Умова: 0 < M < 5, 1 <= N <= 30");
            int count = 0;
            int start = (int)Math.Pow(10, M - 1);
            int end = (int)Math.Pow(10, M) - 1;
            for (int i = start; i <= end; i++)
            {
                string s = i.ToString();
                int sum = 0;
                for (int j = 0; j < s.Length; j += 2) sum += s[j] - '0';
                if (sum == N) count++;
            }
            label1.Text = $"Знайдено {count} таких чисел.";
        }

        private void Task6()
        {
            string[] arr = textBox1.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            double c = Convert.ToDouble(textBox2.Text);
            double d = Convert.ToDouble(textBox3.Text);
            string res = "";
            foreach (string s in arr)
            {
                double num = Convert.ToDouble(s);
                if (num >= c && num <= d) res += num + " ";
            }
            label1.Text = res == "" ? "Немає чисел у цьому проміжку." : "Відібрані числа: " + res;
        }

        private void Task7()
        {
            string text = textBox1.Text;
            string[] words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < words.Length; i++)
            {
                char[] chars = words[i].ToCharArray();
                Array.Reverse(chars);
                words[i] = new string(chars);
            }
            label1.Text = "Розшифроване повідомлення:\n" + string.Join(" ", words);
        }
    }
}