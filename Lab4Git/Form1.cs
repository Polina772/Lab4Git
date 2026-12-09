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
    }
}
