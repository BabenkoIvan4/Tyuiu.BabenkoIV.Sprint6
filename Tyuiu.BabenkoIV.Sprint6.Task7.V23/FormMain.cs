using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Tyuiu.BabenkoIV.Sprint6.Task7.V23.Lib;

namespace Tyuiu.BabenkoIV.Sprint6.Task7.V23
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        private string currentFilePath = "";
        private int[,] processedMatrix = null;

        public FormMain()
        {
            InitializeComponent();
            SetupGrid(dataGridViewIn);
            SetupGrid(dataGridViewOut);
        }

        // Настройка таблиц + отрисовка пустой сетки как на скриншоте
        private void SetupGrid(DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;

            dgv.RowHeadersVisible = true;
            dgv.RowHeadersWidth = 35; // ширина колонки со стрелкой
            dgv.ColumnHeadersVisible = true;
            dgv.ScrollBars = ScrollBars.Both;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 24;
            dgv.SelectionMode = DataGridViewSelectionMode.CellSelect;

            // Рисуем пустую сетку: 12 столбцов, 25 строк
            CreateEmptyGrid(dgv, 12, 25);
        }

        private void CreateEmptyGrid(DataGridView dgv, int cols, int rows)
        {
            dgv.Rows.Clear();
            dgv.Columns.Clear();

            for (int j = 0; j < cols; j++)
            {
                dgv.Columns.Add("Col" + j, "");
                dgv.Columns[j].Width = 55; // <-- было 35, увеличили, чтобы влезали числа
                dgv.Columns[j].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            dgv.Rows.Add(rows);

            foreach (DataGridViewRow r in dgv.Rows)
            {
                r.Height = 24;
            }
        }

        private void FillGrid(DataGridView dgv, int[,] matrix)
        {
            if (matrix == null) return;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            dgv.Rows.Clear();
            dgv.Columns.Clear();

            for (int j = 0; j < cols; j++)
            {
                dgv.Columns.Add("Col" + j, "");
                dgv.Columns[j].Width = 55; // <-- тоже 55
                dgv.Columns[j].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            for (int i = 0; i < rows; i++)
            {
                object[] rowValues = new object[cols];
                for (int j = 0; j < cols; j++)
                {
                    rowValues[j] = matrix[i, j];
                }
                dgv.Rows.Add(rowValues);
            }

            foreach (DataGridViewRow r in dgv.Rows)
            {
                r.Height = 24;
            }
        }

        // Чтение исходной матрицы для левой таблицы (без изменений)
        private int[,] ReadRawMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            if (lines.Length == 0) return new int[0, 0];

            string[] firstCols = lines[0].Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
            int rows = lines.Length;
            int cols = firstCols.Length;
            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] vals = lines[i].Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = Convert.ToInt32(vals[j].Trim());
                }
            }

            return matrix;
        }

        // Кнопка "Открыть"
        private void buttonOpen_Click(object sender, EventArgs e)
        {
            openFileDialog1.InitialDirectory = @"C:\DataSprint6";
            openFileDialog1.FileName = "InPutFileTask7V23.csv";
            openFileDialog1.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = openFileDialog1.FileName;

                try
                {
                    int[,] raw = ReadRawMatrix(currentFilePath);
                    FillGrid(dataGridViewIn, raw);

                    // Сбрасываем правую таблицу в пустую сетку до нажатия "Выполнить"
                    processedMatrix = null;
                    CreateEmptyGrid(dataGridViewOut, 12, 25);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка чтения файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Кнопка "Выполнить"
        private void buttonDone_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath) || !File.Exists(currentFilePath))
            {
                MessageBox.Show("Сначала откройте файл InPutFileTask7V23.csv!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                processedMatrix = ds.GetMatrix(currentFilePath);
                FillGrid(dataGridViewOut, processedMatrix);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обработки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Кнопка "Сохранить"
        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (processedMatrix == null)
            {
                MessageBox.Show("Сначала выполните обработку данных (нажмите «Выполнить»)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            saveFileDialog1.FileName = "OutPutFileTask7.csv";
            saveFileDialog1.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    int rows = processedMatrix.GetLength(0);
                    int cols = processedMatrix.GetLength(1);

                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < cols; j++)
                        {
                            sb.Append(processedMatrix[i, j]);
                            if (j < cols - 1) sb.Append(";");
                        }
                        if (i < rows - 1) sb.AppendLine();
                    }

                    File.WriteAllText(saveFileDialog1.FileName, sb.ToString());
                    MessageBox.Show("Файл успешно сохранён:\n" + saveFileDialog1.FileName, "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Кнопка "?" (Справка)
        private void buttonHelp_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}