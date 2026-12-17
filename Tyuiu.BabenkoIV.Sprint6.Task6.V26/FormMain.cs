using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.BabenkoIV.Sprint6.Task6.V26.Lib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Tyuiu.BabenkoIV.Sprint6.Task6.V26
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        private string currentFilePath = "";

        public FormMain()
        {
            InitializeComponent();
        }

        // Кнопка открытия файла (иконка папки)
        private void buttonOpen_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialog1.Title = "Выберите файл InPutFileTask6V26.txt";
            openFileDialog1.FileName = "InPutFileTask6V26.txt";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = openFileDialog1.FileName;

                // Загружаем содержимое файла в textBoxIn
                textBoxIn.Text = File.ReadAllText(currentFilePath);

                // Сразу выполняем расчёт и выводим в textBoxOut
                buttonDone_Click(sender, e);
            }
        }

        // Кнопка выполнения (иконка листа со стрелкой)
        private void buttonDone_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath) || !File.Exists(currentFilePath))
            {
                MessageBox.Show("Сначала выберите файл!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                textBoxOut.Text = ds.CollectTextFromFile(currentFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обработке файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Кнопка "?" — открыть окно "О программе"
        private void buttonHelp_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}