using System.Globalization;

namespace WF_HomeWork_1
{
    public partial class Zadanie1 : Form
    {
        public Zadanie1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                label2.Text = "Дата не введена! Введите дату";
            }
            else if (DateTime.TryParse(textBox1.Text, out DateTime date))
            {
                CultureInfo culture = new CultureInfo("ru-RU");
                label2.Text = $"{date:dd. MMMM. yyyy} - {culture.TextInfo.ToTitleCase(culture.DateTimeFormat.GetDayName(date.DayOfWeek))}";
            }
            else
            {
                label2.Text = "Ошибка!";
            }
        }

        private void Zadanie1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1.PerformClick();
            }
        }        

        private void Zadanie1_Shown(object sender, EventArgs e)
        {
            textBox1.Focus();
        }
    }
}
