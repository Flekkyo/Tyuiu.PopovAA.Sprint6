namespace Tyuiu.PopovAA.Sprint6.Task1.V15
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonDone = new Button();
            textBoxStartStep = new TextBox();
            textBoxStopStep = new TextBox();
            textBoxResult = new TextBox();
            buttonHelp = new Button();
            groupBoxCondition = new GroupBox();
            textBoxCondition = new TextBox();
            groupBoxResult = new GroupBox();
            labelResult = new Label();
            groupBoxImport = new GroupBox();
            labelFinish = new Label();
            labelStart = new Label();
            groupBoxCondition.SuspendLayout();
            groupBoxResult.SuspendLayout();
            groupBoxImport.SuspendLayout();
            SuspendLayout();
            // 
            // buttonDone
            // 
            buttonDone.BackColor = Color.LimeGreen;
            buttonDone.Location = new Point(371, 289);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(149, 60);
            buttonDone.TabIndex = 0;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;
            // 
            // textBoxStartStep
            // 
            textBoxStartStep.Location = new Point(6, 37);
            textBoxStartStep.Name = "textBoxStartStep";
            textBoxStartStep.ReadOnly = true;
            textBoxStartStep.Size = new Size(125, 23);
            textBoxStartStep.TabIndex = 1;
            textBoxStartStep.Text = "-5";
            // 
            // textBoxStopStep
            // 
            textBoxStopStep.Location = new Point(150, 37);
            textBoxStopStep.Name = "textBoxStopStep";
            textBoxStopStep.ReadOnly = true;
            textBoxStopStep.Size = new Size(125, 23);
            textBoxStopStep.TabIndex = 2;
            textBoxStopStep.Text = "5";
            // 
            // textBoxResult
            // 
            textBoxResult.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxResult.Location = new Point(6, 37);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.Size = new Size(244, 294);
            textBoxResult.TabIndex = 3;
            // 
            // buttonHelp
            // 
            buttonHelp.BackColor = Color.DodgerBlue;
            buttonHelp.Location = new Point(300, 289);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(65, 60);
            buttonHelp.TabIndex = 4;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // groupBoxCondition
            // 
            groupBoxCondition.Controls.Add(textBoxCondition);
            groupBoxCondition.Location = new Point(12, 12);
            groupBoxCondition.Name = "groupBoxCondition";
            groupBoxCondition.Size = new Size(514, 235);
            groupBoxCondition.TabIndex = 5;
            groupBoxCondition.TabStop = false;
            groupBoxCondition.Text = "Условие: ";
            // 
            // textBoxCondition
            // 
            textBoxCondition.Location = new Point(6, 22);
            textBoxCondition.Multiline = true;
            textBoxCondition.Name = "textBoxCondition";
            textBoxCondition.ReadOnly = true;
            textBoxCondition.Size = new Size(502, 163);
            textBoxCondition.TabIndex = 0;
            textBoxCondition.Text = "Произвести табулирование f(x) на заданном диапазоне [-5; 5]\r\nс шагом 1.";
            // 
            // groupBoxResult
            // 
            groupBoxResult.Controls.Add(labelResult);
            groupBoxResult.Controls.Add(textBoxResult);
            groupBoxResult.Location = new Point(532, 12);
            groupBoxResult.Name = "groupBoxResult";
            groupBoxResult.Size = new Size(256, 337);
            groupBoxResult.TabIndex = 6;
            groupBoxResult.TabStop = false;
            groupBoxResult.Text = "Вывод данных";
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(6, 19);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(63, 15);
            labelResult.TabIndex = 0;
            labelResult.Text = "Результат:";
            // 
            // groupBoxImport
            // 
            groupBoxImport.Controls.Add(labelFinish);
            groupBoxImport.Controls.Add(labelStart);
            groupBoxImport.Controls.Add(textBoxStopStep);
            groupBoxImport.Controls.Add(textBoxStartStep);
            groupBoxImport.Location = new Point(12, 282);
            groupBoxImport.Name = "groupBoxImport";
            groupBoxImport.Size = new Size(282, 67);
            groupBoxImport.TabIndex = 7;
            groupBoxImport.TabStop = false;
            groupBoxImport.Text = "Ввод данных";
            // 
            // labelFinish
            // 
            labelFinish.AutoSize = true;
            labelFinish.Location = new Point(150, 19);
            labelFinish.Name = "labelFinish";
            labelFinish.Size = new Size(75, 15);
            labelFinish.TabIndex = 3;
            labelFinish.Text = "Конец шага:";
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(6, 19);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(72, 15);
            labelStart.TabIndex = 0;
            labelStart.Text = "Старт шага:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 361);
            Controls.Add(groupBoxImport);
            Controls.Add(groupBoxResult);
            Controls.Add(groupBoxCondition);
            Controls.Add(buttonHelp);
            Controls.Add(buttonDone);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 1 | Вариант 15 | Попов.А.А.";
            groupBoxCondition.ResumeLayout(false);
            groupBoxCondition.PerformLayout();
            groupBoxResult.ResumeLayout(false);
            groupBoxResult.PerformLayout();
            groupBoxImport.ResumeLayout(false);
            groupBoxImport.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonDone;
        private TextBox textBoxStartStep;
        private TextBox textBoxStopStep;
        private TextBox textBoxResult;
        private Button buttonHelp;
        private GroupBox groupBoxCondition;
        private TextBox textBoxCondition;
        private GroupBox groupBoxResult;
        private Label labelResult;
        private GroupBox groupBoxImport;
        private Label labelFinish;
        private Label labelStart;
    }
}
