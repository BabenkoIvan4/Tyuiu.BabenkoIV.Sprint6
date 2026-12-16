using System;
using System.Windows.Forms;
using Tyuiu.BabenkoIV.Sprint6.Task0.V14.Lib;

namespace Tyuiu.BabenkoIV.Sprint6.Task0.V14
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        private void pictureBoxFormula_Click(object sender, EventArgs e)
        {
            // пустой обработчик, чтобы компилятор не ругался
        }

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                // Меняем double на int, так как Calculate(int x) принимает int
                int x = Convert.ToInt32(textBoxVarX.Text);

                double res = ds.Calculate(x);
                textBoxResult.Text = Convert.ToString(res);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 0 выполнил студент группы АСОиУБ-26-1 Бабенко И.В.",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}