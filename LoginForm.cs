using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace WF_HomeWork_1
{
    public partial class LoginForm : Form
    {
        private int attempt = 3;
        private int countdownSeconds = 30;
        public LoginForm()
        {
            InitializeComponent();

        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        Point lastPoint;
        private void label1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        private void label1_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void entranceButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(loginField.Text))
            {
                MessageBox.Show("Введите Логин!", "Ошибка! Поле не может быть пустым", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                loginField.Focus();
            }
            else if (string.IsNullOrWhiteSpace(passwordField.Text))
            {
                MessageBox.Show("Введите Пароль!", "Ошибка! Поле не может быть пустым", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                passwordField.Focus();
            }
            else if (loginField.Text == "admin" && passwordField.Text == "1234")
            {
                MessageBox.Show("Вход выполнен успешно!");
                attempt = 3;
            }
            else
            {
                attempt--;
                if (attempt != 0)
                {
                    MessageBox.Show($"Неверный логин или пароль! Осталось {attempt} попытки");
                }
                else
                {
                    MessageBox.Show($"Неверный логин или пароль!\nДоступ временно заблокирован", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    countdownSeconds = 30;
                    entranceButton.Enabled = false;
                    timerLabel.Text = $"Блокировка: {countdownSeconds} сек";
                    lockedTimer.Start();
                }
            }
        }

        private void lockedTimer_Tick(object sender, EventArgs e)
        {
            countdownSeconds--;
            timerLabel.Text = $"Блокировка: {countdownSeconds} сек";
            if (countdownSeconds <= 0)
            {
                lockedTimer.Stop();
                timerLabel.Text = "";
                entranceButton.Enabled = true;
                attempt = 3;
            }
        }

        private void LoginForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                entranceButton.PerformClick();
            }
        }

        private void LoginForm_Shown(object sender, EventArgs e)
        {
            loginField.Focus();
        }


        private void clearButton_Click(object sender, EventArgs e)
        {
            loginField.Clear();
            passwordField.Clear();
        }

        private void pictureBox3_MouseEnter(object sender, EventArgs e)
        {
            labelShowPassword.Text = "Показать пароль";
        }

        private void pictureBox3_MouseLeave(object sender, EventArgs e)
        {
            labelShowPassword.Text = "";
        }

        private void pictureBox3_MouseDown(object sender, MouseEventArgs e)
        {
            passwordField.PasswordChar = '\0';
        }

        private void pictureBox3_MouseUp(object sender, MouseEventArgs e)
        {
            passwordField.PasswordChar = '*';
        }
    }
}
