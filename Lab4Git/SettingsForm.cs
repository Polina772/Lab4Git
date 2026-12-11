using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab4Git
{
    public partial class SettingsForm : Form
    {
        private bool isDarkTheme = false;

        public SettingsForm()
        {
            InitializeComponent();
        }

        // Логика переключения темы
        private void btnToggleTheme_Click(object sender, EventArgs e)
        {
            isDarkTheme = !isDarkTheme;

            if (isDarkTheme)
            {
                this.BackColor = Color.FromArgb(45, 45, 48);
                this.lblSettings.ForeColor = Color.White;
                this.btnToggleTheme.ForeColor = Color.Black;
                this.btnClose.ForeColor = Color.Black;
                MessageBox.Show("Включена тёмная тема", "Тема изменена");
            }
            else
            {
                this.BackColor = SystemColors.Control;
                this.lblSettings.ForeColor = SystemColors.ControlText;
                this.btnToggleTheme.ForeColor = SystemColors.ControlText;
                this.btnClose.ForeColor = SystemColors.ControlText;
                MessageBox.Show("Включена светлая тема", "Тема изменена");
            }
        }

        // Закрытие формы настроек
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}