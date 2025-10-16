using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WF_HomeWork_1
{
    public partial class ResumeForm : Form
    {
        public ResumeForm()
        {
            InitializeComponent();
        }

        private void ResumeForm_Load(object sender, EventArgs e)
        {
            pictureBoxResume.Left = (this.ClientSize.Width - pictureBoxResume.Width) / 2;
            pictureBoxResume.Top = (this.ClientSize.Height - pictureBoxResume.Height) / 2;
            buttonResume.Left = (this.ClientSize.Width - buttonResume.Width) / 2;
            buttonResume.Top = (this.ClientSize.Height - buttonResume.Height) / 2 + pictureBoxResume.Height / 2;
            if (resume != null)
            {
                label1.Text = $"Показано {page} из {resume.Length} страниц";
            }
        }

        private int page = 0;
        private bool flag = true;
        private string[] resume = { "Ф.И.О.: Иванов Сергей Иванович\nДолжность: Архитектор",
            "Образование: Высшее образование - АЛтГТУ,\nНавыки: знание английского языка, владение 1С",
            "Опыт: 2000-2008 - АлтГТУ заведующий кафедрой\nЛичные качества: ответственный, пунктуальный" };
        private void buttonResume_Click(object sender, EventArgs e)
        {
            if (resume == null)
            {
                MessageBox.Show("Резюме не загружено!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);                
            }
            else
            { 
                if (flag)
                {
                    page++;
                    for (int i = 0; i < resume.Length - 1; i++, page++)
                    {
                        label1.Text = $"Показано {page} из {resume.Length} страниц";
                        MessageBox.Show($"{resume[i]}", $"Резюме, страница {i + 1} / {resume.Length}", MessageBoxButtons.OK);
                    }
                    int totalChars = resume.Sum(s => s.Length);
                    double averageChars = (double)totalChars / resume.Length;
                    label1.Text = $"Показано {page} из {resume.Length} страниц";
                    MessageBox.Show($"{resume[resume.Length - 1]}", $"Резюме, страница {resume.Length}/{resume.Length}. Cреднее кол-во символов {averageChars}", MessageBoxButtons.OK);
                    flag = false;
                    buttonResume.Enabled = false; //дополнительно
                }
                else
                {
                    MessageBox.Show("Все страницы резюме уже показаны", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void ResumeForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                buttonResume.PerformClick();
            }
        }
    }
}
