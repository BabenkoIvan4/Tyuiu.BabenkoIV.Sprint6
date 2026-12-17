namespace Tyuiu.BabenkoIV.Sprint6.Task6.V26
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
            buttonOpen = new Button();
            buttonDone = new Button();
            buttonHelp = new Button();
            groupBoxTask = new GroupBox();
            labelTask = new Label();
            labelIn = new Label();
            textBoxIn = new TextBox();
            labelOut = new Label();
            textBoxOut = new TextBox();
            openFileDialog1 = new OpenFileDialog();
            groupBoxTask.SuspendLayout();
            SuspendLayout();
            // 
            // buttonOpen
            // 
            buttonOpen.Location = new Point(20, 23);
            buttonOpen.Margin = new Padding(5, 6, 5, 6);
            buttonOpen.Name = "buttonOpen";
            buttonOpen.Size = new Size(108, 106);
            buttonOpen.TabIndex = 0;
            buttonOpen.Text = "Открыть";
            buttonOpen.UseVisualStyleBackColor = true;
            buttonOpen.Click += buttonOpen_Click;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(142, 23);
            buttonDone.Margin = new Padding(5, 6, 5, 6);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(108, 106);
            buttonDone.TabIndex = 1;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp.BackColor = Color.DodgerBlue;
            buttonHelp.Location = new Point(1350, 23);
            buttonHelp.Margin = new Padding(5, 6, 5, 6);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(92, 106);
            buttonHelp.TabIndex = 2;
            buttonHelp.Text = "?";
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // groupBoxTask
            // 
            groupBoxTask.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxTask.Controls.Add(labelTask);
            groupBoxTask.Location = new Point(20, 144);
            groupBoxTask.Margin = new Padding(5, 6, 5, 6);
            groupBoxTask.Name = "groupBoxTask";
            groupBoxTask.Padding = new Padding(5, 6, 5, 6);
            groupBoxTask.Size = new Size(1422, 154);
            groupBoxTask.TabIndex = 3;
            groupBoxTask.TabStop = false;
            groupBoxTask.Text = "Условие:";
            // 
            // labelTask
            // 
            labelTask.AutoSize = true;
            labelTask.Location = new Point(17, 38);
            labelTask.Margin = new Padding(5, 0, 5, 0);
            labelTask.Name = "labelTask";
            labelTask.Size = new Size(976, 50);
            labelTask.TabIndex = 0;
            labelTask.Text = resources.GetString("labelTask.Text");
            // 
            // labelIn
            // 
            labelIn.AutoSize = true;
            labelIn.Location = new Point(20, 317);
            labelIn.Margin = new Padding(5, 0, 5, 0);
            labelIn.Name = "labelIn";
            labelIn.Size = new Size(57, 25);
            labelIn.TabIndex = 4;
            labelIn.Text = "Ввод:";
            // 
            // textBoxIn
            // 
            textBoxIn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            textBoxIn.Location = new Point(20, 356);
            textBoxIn.Margin = new Padding(5, 6, 5, 6);
            textBoxIn.Multiline = true;
            textBoxIn.Name = "textBoxIn";
            textBoxIn.ScrollBars = ScrollBars.Vertical;
            textBoxIn.Size = new Size(697, 689);
            textBoxIn.TabIndex = 5;
            // 
            // labelOut
            // 
            labelOut.AutoSize = true;
            labelOut.Location = new Point(742, 317);
            labelOut.Margin = new Padding(5, 0, 5, 0);
            labelOut.Name = "labelOut";
            labelOut.Size = new Size(70, 25);
            labelOut.TabIndex = 6;
            labelOut.Text = "Вывод:";
            // 
            // textBoxOut
            // 
            textBoxOut.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxOut.BackColor = SystemColors.ControlLightLight;
            textBoxOut.Location = new Point(742, 356);
            textBoxOut.Margin = new Padding(5, 6, 5, 6);
            textBoxOut.Multiline = true;
            textBoxOut.Name = "textBoxOut";
            textBoxOut.ReadOnly = true;
            textBoxOut.ScrollBars = ScrollBars.Vertical;
            textBoxOut.Size = new Size(697, 689);
            textBoxOut.TabIndex = 7;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1462, 1071);
            Controls.Add(textBoxOut);
            Controls.Add(labelOut);
            Controls.Add(textBoxIn);
            Controls.Add(labelIn);
            Controls.Add(groupBoxTask);
            Controls.Add(buttonHelp);
            Controls.Add(buttonDone);
            Controls.Add(buttonOpen);
            Margin = new Padding(5, 6, 5, 6);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 6 | Вариант 26 | Бабенко И.В.";
            groupBoxTask.ResumeLayout(false);
            groupBoxTask.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Button buttonOpen;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Button buttonHelp;
        private System.Windows.Forms.GroupBox groupBoxTask;
        private System.Windows.Forms.Label labelTask;
        private System.Windows.Forms.Label labelIn;
        private System.Windows.Forms.TextBox textBoxIn;
        private System.Windows.Forms.Label labelOut;
        private System.Windows.Forms.TextBox textBoxOut;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}