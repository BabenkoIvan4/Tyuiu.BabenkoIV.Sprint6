using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Tyuiu.BabenkoIV.Sprint6.Task2.V14.Lib;

namespace Tyuiu.BabenkoIV.Sprint6.Task2.V14
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();

        public FormMain()
        {
            InitializeComponent();
            DrawFormula();

            // Настраиваем таблицу
            dataGridViewResult.ColumnCount = 2;
            dataGridViewResult.Columns[0].Name = "X";
            dataGridViewResult.Columns[1].Name = "F(X)";

            // Убираем фиксированную ширину, вместо неё — растяжение на всю ширину
            dataGridViewResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Убираем серый фон (если где-то останется)
            dataGridViewResult.BackgroundColor = Color.White;

            dataGridViewResult.RowHeadersVisible = false;
            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.ScrollBars = ScrollBars.None; // скролл не нужен, всё влезает
        }

        // Отрисовка формулы в pictureBox
        private void DrawFormula()
        {
            pictureBoxFormula.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxFormula.BackColor = Color.White;

            Bitmap bmp = new Bitmap(pictureBoxFormula.Width, pictureBoxFormula.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                using (Font mainFont = new Font("Times New Roman", 13, FontStyle.Italic))
                using (Font fracFont = new Font("Times New Roman", 11, FontStyle.Italic))
                using (Pen pen = new Pen(Color.Black, 1.5f))
                {
                    StringFormat sf = StringFormat.GenericTypographic;

                    float x = 8;
                    float centerY = bmp.Height / 2f;
                    float mainH = mainFont.GetHeight(g);

                    // "F(x) = 5 - 3x + "
                    string left = "F(x) = 5 - 3x + ";
                    g.DrawString(left, mainFont, Brushes.Black, x, centerY - mainH / 2f, sf);
                    x += g.MeasureString(left, mainFont, 1000, sf).Width - 4;

                    // Дробь: (1 + sin(x)) / (2x - 0.5)
                    string num = "1 + sin(x)";
                    string den = "2x - 0.5";

                    SizeF numSize = g.MeasureString(num, fracFont, 1000, sf);
                    SizeF denSize = g.MeasureString(den, fracFont, 1000, sf);

                    float fracW = Math.Max(numSize.Width, denSize.Width) + 6;
                    float lineY = centerY + 3;

                    // Числитель
                    g.DrawString(num, fracFont, Brushes.Black,
                        x + (fracW - numSize.Width) / 2f,
                        lineY - numSize.Height + 2, sf);

                    // Черта дроби
                    g.DrawLine(pen, x, lineY, x + fracW, lineY);

                    // Знаменатель
                    g.DrawString(den, fracFont, Brushes.Black,
                        x + (fracW - denSize.Width) / 2f,
                        lineY + 2, sf);
                }
            }

            pictureBoxFormula.Image = bmp;
        }

        // Отрисовка графика функции
        private void DrawGraph(int start, int stop, double[] values)
        {
            Bitmap bmp = new Bitmap(pictureBoxGraph.Width, pictureBoxGraph.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;

                int w = bmp.Width;
                int h = bmp.Height;
                int leftMargin = 50;
                int rightMargin = 20;
                int topMargin = 35;
                int bottomMargin = 35;

                int plotW = w - leftMargin - rightMargin;
                int plotH = h - topMargin - bottomMargin;

                // Заголовок
                using (Font titleFont = new Font("Arial", 10, FontStyle.Regular))
                {
                    string title = "График функции F(x)";
                    SizeF ts = g.MeasureString(title, titleFont);
                    g.DrawString(title, titleFont, Brushes.Black, (w - ts.Width) / 2, 8);
                }

                // Определяем границы по X и Y
                double minX = -6;
                double maxX = 6;
                double minY = double.MaxValue;
                double maxY = double.MinValue;
                foreach (double v in values)
                {
                    if (v < minY) minY = v;
                    if (v > maxY) maxY = v;
                }
                if (Math.Abs(maxY - minY) < 0.001) { maxY += 1; minY -= 1; }
                double padY = (maxY - minY) * 0.1;
                minY -= padY;
                maxY += padY;

                // Функции перевода координат
                Func<double, float> mapX = val => (float)(leftMargin + (val - minX) / (maxX - minX) * plotW);
                Func<double, float> mapY = val => (float)(topMargin + plotH - (val - minY) / (maxY - minY) * plotH);

                // Сетка по X
                using (Pen gridPen = new Pen(Color.Black, 1f))
                using (Font axisFont = new Font("Arial", 8))
                {
                    for (int gx = -6; gx <= 6; gx++)
                    {
                        float px = mapX(gx);
                        g.DrawLine(gridPen, px, topMargin, px, topMargin + plotH);
                        g.DrawString(gx.ToString(), axisFont, Brushes.Black, px - 8, topMargin + plotH + 4);
                    }

                    // Сетка по Y (5 делений)
                    int ySteps = 5;
                    for (int i = 0; i <= ySteps; i++)
                    {
                        double gy = minY + (maxY - minY) * i / ySteps;
                        float py = mapY(gy);
                        g.DrawLine(gridPen, leftMargin, py, leftMargin + plotW, py);
                        g.DrawString(Math.Round(gy, 1).ToString(), axisFont, Brushes.Black, 5, py - 6);
                    }

                    // Подписи осей
                    g.DrawString("Ось X", axisFont, Brushes.Black, leftMargin + plotW / 2 - 15, topMargin + plotH + 18);
                    g.DrawString("Ось Y", axisFont, Brushes.Black, 5, topMargin - 18);
                }

                // Рисуем график синим цветом
                using (Pen curvePen = new Pen(Color.RoyalBlue, 2f))
                {
                    for (int i = 0; i < values.Length - 1; i++)
                    {
                        float x1 = mapX(start + i);
                        float y1 = mapY(values[i]);
                        float x2 = mapX(start + i + 1);
                        float y2 = mapY(values[i + 1]);
                        g.DrawLine(curvePen, x1, y1, x2, y2);
                    }
                }
            }

            pictureBoxGraph.Image = bmp;
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                int startValue = Convert.ToInt32(textBoxStart.Text);
                int stopValue = Convert.ToInt32(textBoxStop.Text);

                if (startValue > stopValue)
                {
                    MessageBox.Show("Начальное значение не может быть больше конечного!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double[] res = ds.GetMassFunction(startValue, stopValue);

                // Заполняем DataGridView
                dataGridViewResult.Rows.Clear();
                int count = 0;
                for (int x = startValue; x <= stopValue; x++)
                {
                    dataGridViewResult.Rows.Add(x, res[count].ToString("F2"));
                    count++;
                }

                // Строим график
                DrawGraph(startValue, stopValue, res);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 2 выполнил студент группы АСОиУБ-26-1 Бабенко И.В.",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}