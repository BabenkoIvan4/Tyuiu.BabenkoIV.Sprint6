using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using Tyuiu.BabenkoIV.Sprint6.Task5.V5.Lib;

namespace Tyuiu.BabenkoIV.Sprint6.Task5.V5
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        private string currentFilePath = @"C:\DataSprint6\InPutFileTask5V5.txt";

        public FormMain()
        {
            InitializeComponent();
            SetupGrid();
        }

        private void SetupGrid()
        {
            dataGridViewResult.ColumnCount = 1;
            dataGridViewResult.Columns[0].Name = "Значение";
            dataGridViewResult.Columns[0].Width = 100;
            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.AllowUserToDeleteRows = false;
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.RowHeadersVisible = true;
            dataGridViewResult.RowHeadersWidth = 45; // <-- место под номера 0, 1, 2...
            dataGridViewResult.ScrollBars = ScrollBars.Vertical;
            dataGridViewResult.BackgroundColor = Color.White;
        }

        // Отрисовка столбчатой диаграммы (как на скриншоте)
        private void DrawDiagram(double[] values)
        {
            Bitmap bmp = new Bitmap(pictureBoxGraph.Width, pictureBoxGraph.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;

                int w = bmp.Width;
                int h = bmp.Height;
                int leftMargin = 55;
                int rightMargin = 25;
                int topMargin = 30;
                int bottomMargin = 45;

                int plotW = w - leftMargin - rightMargin;
                int plotH = h - topMargin - bottomMargin;

                if (values == null || values.Length == 0)
                {
                    pictureBoxGraph.Image = bmp;
                    return;
                }

                // Учитываем и положительные, и отрицательные значения
                double minVal = 0, maxVal = 0;
                foreach (double v in values)
                {
                    if (v < minVal) minVal = v;
                    if (v > maxVal) maxVal = v;
                }
                if (maxVal == 0 && minVal == 0) maxVal = 1;

                double yMax = Math.Ceiling(maxVal);
                double yMin = Math.Floor(minVal);
                if (yMax - yMin < 1) yMax = yMin + 1;

                Func<double, float> mapY = val =>
                    (float)(topMargin + plotH - ((val - yMin) / (yMax - yMin)) * plotH);

                // Сетка и подписи по Y
                using (Pen gridPen = new Pen(Color.Black, 1f))
                using (Font axisFont = new Font("Arial", 9))
                {
                    int ySteps = 4;
                    for (int i = 0; i <= ySteps; i++)
                    {
                        double gy = yMin + (yMax - yMin) * i / ySteps;
                        float py = mapY(gy);
                        g.DrawLine(gridPen, leftMargin, py, leftMargin + plotW, py);
                        g.DrawString(Math.Round(gy, 1).ToString(), axisFont, Brushes.Black, 12, py - 7);
                    }

                    // Вертикальные линии сетки
                    int verticalSteps = 5;
                    for (int i = 0; i <= verticalSteps; i++)
                    {
                        float px = leftMargin + (float)i / verticalSteps * plotW;
                        g.DrawLine(gridPen, px, topMargin, px, topMargin + plotH);

                        int xIndex = i == 0 ? -1 : (int)Math.Round((values.Length - 1) * (double)i / verticalSteps);
                        g.DrawString(xIndex.ToString(), axisFont, Brushes.Black, px - 10, topMargin + plotH + 5);
                    }

                    g.DrawString("Ось X", axisFont, Brushes.Black, leftMargin + plotW / 2 - 20, topMargin + plotH + 22);
                    g.DrawString("Ось Y", axisFont, Brushes.Black, 10, topMargin - 18);
                }

                // Столбцы (положительные вверх от 0, отрицательные вниз от 0)
                float zeroY = mapY(0);
                float barAreaW = plotW - 20;
                float step = barAreaW / values.Length;
                float barW = Math.Max(4, step * 0.65f);

                using (Brush barBrush = new SolidBrush(Color.ForestGreen))
                {
                    for (int i = 0; i < values.Length; i++)
                    {
                        float barX = leftMargin + 10 + i * step + (step - barW) / 2f;
                        float barValY = mapY(values[i]);

                        float barTop = Math.Min(zeroY, barValY);
                        float barHeight = Math.Abs(zeroY - barValY);

                        g.FillRectangle(barBrush, barX, barTop, barW, barHeight);
                    }
                }
            }

            pictureBoxGraph.Image = bmp;
        }

        // Заполнение таблицы и построение диаграммы
        private void LoadAndShowData(string path)
        {
            if (!File.Exists(path))
            {
                MessageBox.Show($"Файл не найден по пути:\n{path}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                double[] res = ds.LoadFromDataFile(path);

                dataGridViewResult.Rows.Clear();
                for (int i = 0; i < res.Length; i++)
                {
                    int rowIndex = dataGridViewResult.Rows.Add(res[i].ToString("F3"));
                    dataGridViewResult.Rows[rowIndex].HeaderCell.Value = i.ToString();
                }

                dataGridViewResult.Refresh(); // <-- заставляем таблицу перерисоваться
                DrawDiagram(res);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при чтении файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Кнопка "Выполнить"
        private void buttonDone_Click(object sender, EventArgs e)
        {
            LoadAndShowData(currentFilePath);
        }

        // Кнопка "Открыть файл"
        private void buttonOpen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.InitialDirectory = @"C:\DataSprint6";
                ofd.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                ofd.FileName = "InPutFileTask5V5.txt";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = ofd.FileName;
                    LoadAndShowData(currentFilePath);
                }
            }
        }

        // Кнопка "Справка"
        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 5 выполнил студент группы АСОиУБ-26-1 Бабенко И.В.",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}