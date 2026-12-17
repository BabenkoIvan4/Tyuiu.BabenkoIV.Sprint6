using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Tyuiu.BabenkoIV.Sprint6.Task4.V10.Lib;

namespace Tyuiu.BabenkoIV.Sprint6.Task4.V10
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        private double[] lastResults = null;
        private int lastStart = -5;

        public FormMain()
        {
            InitializeComponent();
            DrawFormula();
        }

        // Отрисовка формулы в pictureBoxFormula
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

                    // "F(x) = "
                    string left = "F(x) = ";
                    g.DrawString(left, mainFont, Brushes.Black, x, centerY - mainH / 2f, sf);
                    x += g.MeasureString(left, mainFont, 1000, sf).Width - 4;

                    // Дробь: (5x + 2.5) / (sin(x) + 3)
                    string num = "5x + 2.5";
                    string den = "sin(x) + 3";

                    SizeF numSize = g.MeasureString(num, fracFont, 1000, sf);
                    SizeF denSize = g.MeasureString(den, fracFont, 1000, sf);

                    float fracW = Math.Max(numSize.Width, denSize.Width) + 6;
                    float lineY = centerY + 3;

                    g.DrawString(num, fracFont, Brushes.Black,
                        x + (fracW - numSize.Width) / 2f,
                        lineY - numSize.Height + 2, sf);

                    g.DrawLine(pen, x, lineY, x + fracW, lineY);

                    g.DrawString(den, fracFont, Brushes.Black,
                        x + (fracW - denSize.Width) / 2f,
                        lineY + 1, sf);

                    x += fracW;

                    // Правая часть: " + 2x + cos(x)"
                    string right = " + 2x + cos(x)";
                    g.DrawString(right, mainFont, Brushes.Black, x, centerY - mainH / 2f, sf);
                }
            }

            pictureBoxFormula.Image = bmp;
        }

        // Отрисовка графика
        private void DrawGraph(int start, int stop, double[] values)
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
                int topMargin = 40;
                int bottomMargin = 40;

                int plotW = w - leftMargin - rightMargin;
                int plotH = h - topMargin - bottomMargin;

                // Заголовок
                using (Font titleFont = new Font("Arial", 11, FontStyle.Bold))
                {
                    string title = "График функции F(x)";
                    SizeF ts = g.MeasureString(title, titleFont);
                    g.DrawString(title, titleFont, Brushes.DarkBlue, (w - ts.Width) / 2, 10);
                }

                double minX = -6;
                double maxX = 6;
                double minY = double.MaxValue;
                double maxY = double.MinValue;
                foreach (double v in values)
                {
                    if (v < minY) minY = v;
                    if (v > maxY) maxY = v;
                }
                if (Math.Abs(maxY - minY) < 0.01) { maxY += 1; minY -= 1; }
                double padY = (maxY - minY) * 0.1;
                minY -= padY;
                maxY += padY;

                Func<double, float> mapX = val => (float)(leftMargin + (val - minX) / (maxX - minX) * plotW);
                Func<double, float> mapY = val => (float)(topMargin + plotH - (val - minY) / (maxY - minY) * plotH);

                using (Pen gridPen = new Pen(Color.Black, 1f))
                using (Font axisFont = new Font("Arial", 8.5f))
                {
                    for (int gx = -6; gx <= 6; gx++)
                    {
                        float px = mapX(gx);
                        g.DrawLine(gridPen, px, topMargin, px, topMargin + plotH);
                        g.DrawString(gx.ToString(), axisFont, Brushes.Black, px - 8, topMargin + plotH + 5);
                    }

                    int ySteps = 4;
                    for (int i = 0; i <= ySteps; i++)
                    {
                        double gy = minY + (maxY - minY) * i / ySteps;
                        float py = mapY(gy);
                        g.DrawLine(gridPen, leftMargin, py, leftMargin + plotW, py);
                        g.DrawString(Math.Round(gy, 1).ToString(), axisFont, Brushes.Black, 10, py - 6);
                    }

                    g.DrawString("Ось X", axisFont, Brushes.Black, leftMargin + plotW / 2 - 18, topMargin + plotH + 20);
                    g.DrawString("Ось Y", axisFont, Brushes.Black, 10, topMargin - 18);
                }

                using (Pen curvePen = new Pen(Color.CornflowerBlue, 2f))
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

        // Кнопка "Выполнить"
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

                lastStart = startValue;
                lastResults = ds.GetMassFunction(startValue, stopValue);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < lastResults.Length; i++)
                {
                    sb.AppendLine(lastResults[i].ToString("F2"));
                }

                textBoxOutput.Text = sb.ToString();
                DrawGraph(startValue, stopValue, lastResults);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Кнопка "Сохранить"
        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (lastResults == null || string.IsNullOrWhiteSpace(textBoxOutput.Text))
            {
                MessageBox.Show("Сначала выполните расчёт (нажмите «Выполнить»)!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Сохраняем файл рядом с исполняемым файлом программы (папка bin\Debug\...)
                string fileName = "OutPutFileTask4V10.txt";
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);

                // Можно также использовать диалог выбора папки/файла, но по шаблону из лекции сохраняем автоматически
                File.WriteAllText(filePath, textBoxOutput.Text);

                DialogResult answer = MessageBox.Show(
                    $"Файл\n{filePath} сохранен успешно!\nОткрыть его в блокноте?",
                    "Сообщение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information
                );

                if (answer == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo("notepad.exe", filePath) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Кнопка "Справка"
        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 4 выполнил студент группы АСОиУБ-26-1 Бабенко И.В.",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}