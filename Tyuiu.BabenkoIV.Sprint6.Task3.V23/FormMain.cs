using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.BabenkoIV.Sprint6.Task3.V23.Lib;

namespace Tyuiu.BabenkoIV.Sprint6.Task3.V23
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();

        private int[,] initialMatrix = new int[,]
        {
            {  0, -19,  25,  34,   0 },
            { -19, -16,  1,  -5,  34 },
            {  1,  13, -5, -17,  -5 },
            {  3,  -9, -15, -1,   0 },
            {  1,  20,  15, -5,  31 }
        };

        public FormMain()
        {
            InitializeComponent();
            SetupGrid(dataGridViewInput);
            SetupGrid(dataGridViewResult);

            FillGrid(dataGridViewInput, initialMatrix);
        }

        // Настройка внешнего вида DataGridView без серых пустот
        private void SetupGrid(DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }

        // Заполнение таблицы матрицей и растягивание строк по высоте
        private void FillGrid(DataGridView dgv, int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            dgv.Rows.Clear();
            dgv.Columns.Clear();

            for (int j = 0; j < cols; j++)
            {
                dgv.Columns.Add("Col" + j, (j + 1).ToString());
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

            // Растягиваем строки, чтобы таблица заняла всю высоту
            int availableHeight = dgv.Height - dgv.ColumnHeadersHeight - 2;
            int rowHeight = availableHeight / rows;
            if (rowHeight < 22) rowHeight = 22;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                row.Height = rowHeight;
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            int[,] sortedMatrix = ds.Calculate(initialMatrix);
            FillGrid(dataGridViewResult, sortedMatrix);
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 3 выполнил студент группы АСОиУБ-26-1 Бабенко И.В.",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}