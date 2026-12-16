using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Tyuiu.BabenkoIV.Sprint6.Task1.V5.Lib;

namespace Tyuiu.BabenkoIV.Sprint6.Task1.V5
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();

        private void textBoxResult_TextChanged(object sender, EventArgs e)
        {
            // пустой обработчик
        }
        public FormMain()
        {
            InitializeComponent();
            DrawFormula();
        }

        // Отрисовка формулы в pictureBox, чтобы не зависеть от файла картинки
        private void DrawFormula()
        {
            pictureBoxFormula.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxFormula.BackColor = Color.White;

            Bitmap bmp = new Bitmap(pictureBoxFormula.Width, pictureBoxFormula.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                using (Font mainFont = new Font("Times New Roman", 14, FontStyle.Italic))
                using (Font fracFont = new Font("Times New Roman", 11, FontStyle.Italic))
                using (Pen pen = new Pen(Color.Black, 1.5f))
                {
                    // Включаем точный замер без лишних отступов
                    StringFormat sf = StringFormat.GenericTypographic;

                    float x = 10;
                    float centerY = bmp.Height / 2f;
                    float mainH = mainFont.GetHeight(g);

                    // 1. Левая часть: "F(x) = sin(x) + "
                    string left = "F(x) = sin(x) + ";
                    g.DrawString(left, mainFont, Brushes.Black, x, centerY - mainH / 2f, sf);
                    x += g.MeasureString(left, mainFont, 1000, sf).Width - 4;

                    // 2. Дробь: cos(2x) / 2
                    string num = "cos(2x)";
                    string den = "2";

                    SizeF numSize = g.MeasureString(num, fracFont, 1000, sf);
                    SizeF denSize = g.MeasureString(den, fracFont, 1000, sf);

                    float fracW = Math.Max(numSize.Width, denSize.Width) + 6;
                    float lineY = centerY + 3;

                    // Числитель (над чертой)
                    g.DrawString(num, fracFont, Brushes.Black,
                        x + (fracW - numSize.Width) / 2f,
                        lineY - numSize.Height + 2, sf);

                    // Черта дроби
                    g.DrawLine(pen, x, lineY, x + fracW, lineY);

                    // Знаменатель (под чертой)
                    g.DrawString(den, fracFont, Brushes.Black,
                        x + (fracW - denSize.Width) / 2f,
                        lineY + 1, sf);

                    x += fracW;

                    // 3. Правая часть: "- 1.5x" на той же высоте
                    string right = " - 1.5x";
                    g.DrawString(right, mainFont, Brushes.Black, x, centerY - mainH / 2f, sf);
                }
            }

            pictureBoxFormula.Image = bmp;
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

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("+-------+-------+");
                sb.AppendLine("|   X   |  f(x) |");
                sb.AppendLine("+-------+-------+");

                int count = 0;
                for (int x = startValue; x <= stopValue; x++)
                {
                    sb.AppendLine($"| {x,5} | {res[count],5:F2} |");
                    count++;
                }
                sb.AppendLine("+-------+-------+");

                textBoxResult.Text = sb.ToString();
            }
            catch
            {
                MessageBox.Show("Введены неверные данные!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 1 выполнил студент группы АСОиУБ-26-1 Бабенко И.В.",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Если в дизайнере случайно осталась привязка клика по pictureBox
        private void pictureBoxFormula_Click(object sender, EventArgs e)
        {
        }
    }
}