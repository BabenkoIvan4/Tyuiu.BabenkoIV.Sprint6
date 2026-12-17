namespace Tyuiu.BabenkoIV.Sprint6.Task0.V14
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxTask = new GroupBox();
            labelTask = new Label();
            pictureBoxFormula = new PictureBox();
            groupBoxInput = new GroupBox();
            labelVarX = new Label();
            textBoxVarX = new TextBox();
            groupBoxOutput = new GroupBox();
            labelResult = new Label();
            textBoxResult = new TextBox();
            buttonDone = new Button();
            buttonHelp = new Button();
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
            groupBoxTask.Size = new Size(1267, 481);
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
            labelTask.Size = new Size(302, 25);
            labelTask.TabIndex = 1;
            labelTask.Text = "Вычислить выражение по формуле";
            // 
            // pictureBoxFormula
            // 
            pictureBoxFormula.Image = (Image)resources.GetObject("pictureBoxFormula.Image");
            pictureBoxFormula.Location = new Point(933, 38);
            pictureBoxFormula.Margin = new Padding(5, 6, 5, 6);
            pictureBoxFormula.Name = "pictureBoxFormula";
            pictureBoxFormula.Size = new Size(324, 269);
            pictureBoxFormula.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBoxFormula.TabIndex = 0;
            pictureBoxFormula.TabStop = false;
            pictureBoxFormula.Click += pictureBoxFormula_Click;
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(labelVarX);
            groupBoxInput.Controls.Add(textBoxVarX);
            groupBoxInput.Location = new Point(20, 538);
            groupBoxInput.Margin = new Padding(5, 6, 5, 6);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Padding = new Padding(5, 6, 5, 6);
            groupBoxInput.Size = new Size(750, 231);
            groupBoxInput.TabIndex = 1;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Ввод данных";
            // 
            // labelVarX
            // 
            labelVarX.AutoSize = true;
            labelVarX.Location = new Point(25, 67);
            labelVarX.Margin = new Padding(5, 0, 5, 0);
            labelVarX.Name = "labelVarX";
            labelVarX.Size = new Size(134, 25);
            labelVarX.TabIndex = 0;
            labelVarX.Text = "Переменная X:";
            // 
            // textBoxVarX
            // 
            textBoxVarX.Location = new Point(30, 115);
            textBoxVarX.Margin = new Padding(5, 6, 5, 6);
            textBoxVarX.Name = "textBoxVarX";
            textBoxVarX.Size = new Size(197, 31);
            textBoxVarX.TabIndex = 1;
            textBoxVarX.TextChanged += this.textBoxVarX_TextChanged;
            // 
            // groupBoxOutput
            // 
            groupBoxOutput.Controls.Add(labelResult);
            groupBoxOutput.Controls.Add(textBoxResult);
            groupBoxOutput.Location = new Point(797, 538);
            groupBoxOutput.Margin = new Padding(5, 6, 5, 6);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Padding = new Padding(5, 6, 5, 6);
            groupBoxOutput.Size = new Size(490, 231);
            groupBoxOutput.TabIndex = 2;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Вывод данных";
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(25, 67);
            labelResult.Margin = new Padding(5, 0, 5, 0);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(93, 25);
            labelResult.TabIndex = 0;
            labelResult.Text = "Результат:";
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(30, 115);
            textBoxResult.Margin = new Padding(5, 6, 5, 6);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(264, 31);
            textBoxResult.TabIndex = 1;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(1120, 788);
            buttonDone.Margin = new Padding(5, 6, 5, 6);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(167, 67);
            buttonDone.TabIndex = 4;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(983, 788);
            buttonHelp.Margin = new Padding(5, 6, 5, 6);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(125, 67);
            buttonHelp.TabIndex = 3;
            buttonHelp.Text = "?";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1307, 887);
            Controls.Add(buttonDone);
            Controls.Add(buttonHelp);
            Controls.Add(groupBoxOutput);
            Controls.Add(groupBoxInput);
            Controls.Add(groupBoxTask);
            Margin = new Padding(5, 6, 5, 6);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 14 | Бабенко И. В.";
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
        private System.Windows.Forms.Label labelVarX;
        private System.Windows.Forms.TextBox textBoxVarX;
        private System.Windows.Forms.GroupBox groupBoxOutput;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Button buttonHelp;
    }
}