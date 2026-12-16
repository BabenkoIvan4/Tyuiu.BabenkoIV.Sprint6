namespace Tyuiu.BabenkoIV.Sprint6.Task1.V5
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            groupBoxTask = new GroupBox();
            labelTask = new Label();
            pictureBoxFormula = new PictureBox();
            groupBoxInput = new GroupBox();
            labelStart = new Label();
            textBoxStart = new TextBox();
            labelStop = new Label();
            textBoxStop = new TextBox();
            groupBoxOutput = new GroupBox();
            labelResult = new Label();
            textBoxResult = new TextBox();
            buttonHelp = new Button();
            buttonDone = new Button();
            groupBoxTask.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula).BeginInit();
            groupBoxInput.SuspendLayout();
            groupBoxOutput.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask
            // 
            groupBoxTask.Controls.Add(labelTask);
            groupBoxTask.Controls.Add(pictureBoxFormula);
            groupBoxTask.Location = new Point(20, 23);
            groupBoxTask.Margin = new Padding(5, 6, 5, 6);
            groupBoxTask.Name = "groupBoxTask";
            groupBoxTask.Padding = new Padding(5, 6, 5, 6);
            groupBoxTask.Size = new Size(783, 519);
            groupBoxTask.TabIndex = 0;
            groupBoxTask.TabStop = false;
            groupBoxTask.Text = "Условие";
            // 
            // labelTask
            // 
            labelTask.AutoSize = true;
            labelTask.Location = new Point(25, 58);
            labelTask.Margin = new Padding(5, 0, 5, 0);
            labelTask.Name = "labelTask";
            labelTask.Size = new Size(443, 50);
            labelTask.TabIndex = 1;
            labelTask.Text = "Протабулировать функцию на заданном диапазоне.\r\nРезультат вывести в виде таблице.";
            // 
            // pictureBoxFormula
            // 
            pictureBoxFormula.Location = new Point(130, 135);
            pictureBoxFormula.Margin = new Padding(5, 6, 5, 6);
            pictureBoxFormula.Name = "pictureBoxFormula";
            pictureBoxFormula.Size = new Size(320, 95);
            pictureBoxFormula.TabIndex = 0;
            pictureBoxFormula.TabStop = false;
            pictureBoxFormula.Click += pictureBoxFormula_Click;
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(labelStart);
            groupBoxInput.Controls.Add(textBoxStart);
            groupBoxInput.Controls.Add(labelStop);
            groupBoxInput.Controls.Add(textBoxStop);
            groupBoxInput.Location = new Point(20, 577);
            groupBoxInput.Margin = new Padding(5, 6, 5, 6);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Padding = new Padding(5, 6, 5, 6);
            groupBoxInput.Size = new Size(508, 192);
            groupBoxInput.TabIndex = 1;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Ввод данных";
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(25, 48);
            labelStart.Margin = new Padding(5, 0, 5, 0);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(105, 25);
            labelStart.TabIndex = 0;
            labelStart.Text = "Старт шага:";
            // 
            // textBoxStart
            // 
            textBoxStart.Location = new Point(30, 106);
            textBoxStart.Margin = new Padding(5, 6, 5, 6);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(197, 31);
            textBoxStart.TabIndex = 1;
            textBoxStart.Text = "-5";
            // 
            // labelStop
            // 
            labelStop.AutoSize = true;
            labelStop.Location = new Point(267, 48);
            labelStop.Margin = new Padding(5, 0, 5, 0);
            labelStop.Name = "labelStop";
            labelStop.Size = new Size(111, 25);
            labelStop.TabIndex = 2;
            labelStop.Text = "Конец шага:";
            // 
            // textBoxStop
            // 
            textBoxStop.Location = new Point(272, 106);
            textBoxStop.Margin = new Padding(5, 6, 5, 6);
            textBoxStop.Name = "textBoxStop";
            textBoxStop.Size = new Size(197, 31);
            textBoxStop.TabIndex = 3;
            textBoxStop.Text = "5";
            // 
            // groupBoxOutput
            // 
            groupBoxOutput.Controls.Add(labelResult);
            groupBoxOutput.Controls.Add(textBoxResult);
            groupBoxOutput.Location = new Point(830, 23);
            groupBoxOutput.Margin = new Padding(5, 6, 5, 6);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Padding = new Padding(5, 6, 5, 6);
            groupBoxOutput.Size = new Size(550, 827);
            groupBoxOutput.TabIndex = 2;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Вывод данных";
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(17, 48);
            labelResult.Margin = new Padding(5, 0, 5, 0);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(93, 25);
            labelResult.TabIndex = 0;
            labelResult.Text = "Результат:";
            // 
            // textBoxResult
            // 
            textBoxResult.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxResult.Location = new Point(22, 96);
            textBoxResult.Margin = new Padding(5, 6, 5, 6);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.Size = new Size(497, 698);
            textBoxResult.TabIndex = 1;
            textBoxResult.TextChanged += textBoxResult_TextChanged;
            // 
            // buttonHelp
            // 
            buttonHelp.BackColor = Color.SkyBlue;
            buttonHelp.Location = new Point(558, 606);
            buttonHelp.Margin = new Padding(5, 6, 5, 6);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(133, 96);
            buttonHelp.TabIndex = 3;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // buttonDone
            // 
            buttonDone.BackColor = Color.MediumSeaGreen;
            buttonDone.Location = new Point(708, 606);
            buttonDone.Margin = new Padding(5, 6, 5, 6);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(112, 96);
            buttonDone.TabIndex = 4;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1400, 875);
            Controls.Add(buttonDone);
            Controls.Add(buttonHelp);
            Controls.Add(groupBoxOutput);
            Controls.Add(groupBoxInput);
            Controls.Add(groupBoxTask);
            Margin = new Padding(5, 6, 5, 6);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 1 | Вариант 5 | Бабенко И.В.";
            groupBoxTask.ResumeLayout(false);
            groupBoxTask.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula).EndInit();
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxOutput.ResumeLayout(false);
            groupBoxOutput.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupBoxTask;
        private System.Windows.Forms.Label labelTask;
        private System.Windows.Forms.PictureBox pictureBoxFormula;
        private System.Windows.Forms.GroupBox groupBoxInput;
        private System.Windows.Forms.Label labelStart;
        private System.Windows.Forms.TextBox textBoxStart;
        private System.Windows.Forms.Label labelStop;
        private System.Windows.Forms.TextBox textBoxStop;
        private System.Windows.Forms.GroupBox groupBoxOutput;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.Button buttonHelp;
        private System.Windows.Forms.Button buttonDone;
    }
}