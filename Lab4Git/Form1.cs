using System;
using System.Windows.Forms;

namespace Lab4Git
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Переход на вторую форму
        private void btnNext_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show();
            this.Hide();
        }

        // Выход из приложения
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        // Вычисление суммы чисел от 1 до N
        private void btnCalc_Click(object sender, EventArgs e)
        {
            int n;
            if (int.TryParse(tbNumber.Text, out n))
            {
                long sum = (long)n * (n + 1) / 2;
                MessageBox.Show("Сумма чисел от 1 до " + n + " = " + sum,
                                "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbNumber.Clear();

            }
            else
            {
                MessageBox.Show("Введите целое число!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Открытие формы настроек
        private void btnSettings_Click(object sender, EventArgs e)
        {
            SettingsForm sf = new SettingsForm();
            sf.ShowDialog(); // ShowDialog блокирует главную форму, пока настройки открыты
        }

    }


}
