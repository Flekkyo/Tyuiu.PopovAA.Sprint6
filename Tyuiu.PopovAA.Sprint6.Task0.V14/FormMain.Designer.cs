namespace Tyuiu.PopovAA.Sprint6.Task0.V14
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            textBoxResult = new TextBox();
            textBoxVarX = new TextBox();
            textBoxTask = new TextBox();
            pictureBoxFormula = new PictureBox();
            groupBoxCondition = new GroupBox();
            groupBox1 = new GroupBox();
            groupBoxVvod = new GroupBox();
            labelVarX = new Label();
            groupBoxVblvod = new GroupBox();
            buttonResult = new Button();
            buttonHelp = new Button();
            labelResult = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula).BeginInit();
            groupBoxCondition.SuspendLayout();
            groupBoxVvod.SuspendLayout();
            groupBoxVblvod.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(20, 52);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(112, 23);
            textBoxResult.TabIndex = 0;
            // 
            // textBoxVarX
            // 
            textBoxVarX.Location = new Point(15, 52);
            textBoxVarX.Name = "textBoxVarX";
            textBoxVarX.Size = new Size(108, 23);
            textBoxVarX.TabIndex = 1;
            textBoxVarX.KeyPress += textBoxVarX_KeyPress;
            // 
            // textBoxTask
            // 
            textBoxTask.Location = new Point(0, 22);
            textBoxTask.Multiline = true;
            textBoxTask.Name = "textBoxTask";
            textBoxTask.ReadOnly = true;
            textBoxTask.Size = new Size(572, 263);
            textBoxTask.TabIndex = 2;
            textBoxTask.Text = "Дано выражение, вычислить его значение при x = 3";
            // 
            // pictureBoxFormula
            // 
            pictureBoxFormula.Image = (Image)resources.GetObject("pictureBoxFormula.Image");
            pictureBoxFormula.Location = new Point(632, 22);
            pictureBoxFormula.Name = "pictureBoxFormula";
            pictureBoxFormula.Size = new Size(138, 79);
            pictureBoxFormula.TabIndex = 3;
            pictureBoxFormula.TabStop = false;
            // 
            // groupBoxCondition
            // 
            groupBoxCondition.Controls.Add(groupBox1);
            groupBoxCondition.Controls.Add(pictureBoxFormula);
            groupBoxCondition.Controls.Add(textBoxTask);
            groupBoxCondition.Location = new Point(12, 12);
            groupBoxCondition.Name = "groupBoxCondition";
            groupBoxCondition.Size = new Size(776, 285);
            groupBoxCondition.TabIndex = 5;
            groupBoxCondition.TabStop = false;
            groupBoxCondition.Text = "Условие:";
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(434, 291);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(342, 135);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // groupBoxVvod
            // 
            groupBoxVvod.Controls.Add(labelVarX);
            groupBoxVvod.Controls.Add(textBoxVarX);
            groupBoxVvod.Location = new Point(12, 303);
            groupBoxVvod.Name = "groupBoxVvod";
            groupBoxVvod.Size = new Size(270, 135);
            groupBoxVvod.TabIndex = 6;
            groupBoxVvod.TabStop = false;
            groupBoxVvod.Text = "Ввод данных:";
            // 
            // labelVarX
            // 
            labelVarX.AutoSize = true;
            labelVarX.Location = new Point(15, 34);
            labelVarX.Name = "labelVarX";
            labelVarX.Size = new Size(89, 15);
            labelVarX.TabIndex = 2;
            labelVarX.Text = "Переменная X:";
            // 
            // groupBoxVblvod
            // 
            groupBoxVblvod.Controls.Add(buttonResult);
            groupBoxVblvod.Controls.Add(buttonHelp);
            groupBoxVblvod.Controls.Add(labelResult);
            groupBoxVblvod.Controls.Add(textBoxResult);
            groupBoxVblvod.Location = new Point(452, 303);
            groupBoxVblvod.Name = "groupBoxVblvod";
            groupBoxVblvod.Size = new Size(336, 147);
            groupBoxVblvod.TabIndex = 7;
            groupBoxVblvod.TabStop = false;
            groupBoxVblvod.Text = "Вывод данных: ";
            // 
            // buttonResult
            // 
            buttonResult.Location = new Point(116, 98);
            buttonResult.Name = "buttonResult";
            buttonResult.Size = new Size(139, 43);
            buttonResult.TabIndex = 3;
            buttonResult.Text = "Выполнить";
            buttonResult.UseVisualStyleBackColor = true;
            buttonResult.Click += buttonDone_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.FlatStyle = FlatStyle.Flat;
            buttonHelp.Location = new Point(37, 98);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(46, 43);
            buttonHelp.TabIndex = 2;
            buttonHelp.Text = "?";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(20, 34);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(63, 15);
            labelResult.TabIndex = 1;
            labelResult.Text = "Результат:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBoxVblvod);
            Controls.Add(groupBoxVvod);
            Controls.Add(groupBoxCondition);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 14 | Попов.А.А.";
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula).EndInit();
            groupBoxCondition.ResumeLayout(false);
            groupBoxCondition.PerformLayout();
            groupBoxVvod.ResumeLayout(false);
            groupBoxVvod.PerformLayout();
            groupBoxVblvod.ResumeLayout(false);
            groupBoxVblvod.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBoxResult;
        private TextBox textBoxVarX;
        private TextBox textBoxTask;
        private PictureBox pictureBoxFormula;
        private Label labelCondition;
        private GroupBox groupBoxCondition;
        private GroupBox groupBox1;
        private GroupBox groupBoxVvod;
        private Label labelVarX;
        private GroupBox groupBoxVblvod;
        private Button buttonHelp;
        private Label labelResult;
        private Button buttonResult;
    }
}
