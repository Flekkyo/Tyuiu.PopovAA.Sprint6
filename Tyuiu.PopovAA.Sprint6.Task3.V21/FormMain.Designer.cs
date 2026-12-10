namespace Tyuiu.PopovAA.Sprint6.Task3.V21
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
            groupBoxCondition = new GroupBox();
            textBoxCondition = new TextBox();
            dataGridViewMatrix = new DataGridView();
            buttonHelp = new Button();
            ButtonDone = new Button();
            groupBoxOutcome = new GroupBox();
            groupBoxCondition.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix).BeginInit();
            groupBoxOutcome.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCondition
            // 
            groupBoxCondition.Controls.Add(textBoxCondition);
            groupBoxCondition.Location = new Point(12, 12);
            groupBoxCondition.Name = "groupBoxCondition";
            groupBoxCondition.Size = new Size(513, 337);
            groupBoxCondition.TabIndex = 0;
            groupBoxCondition.TabStop = false;
            groupBoxCondition.Text = "Условие: ";
            // 
            // textBoxCondition
            // 
            textBoxCondition.Location = new Point(6, 22);
            textBoxCondition.Multiline = true;
            textBoxCondition.Name = "textBoxCondition";
            textBoxCondition.ReadOnly = true;
            textBoxCondition.Size = new Size(501, 309);
            textBoxCondition.TabIndex = 0;
            textBoxCondition.Text = "Дан массив 5 на 5 элементов. Выполнить сортировку по возрастанию в первом столбце.\r\n26 -15   7   1  -4\r\n\r\n14  26  22  17  27\r\n\r\n-8  31  22  34   4\r\n\r\n-18  16  -2  16  27\r\n\r\n   5   2  -4  16  15 ";
            // 
            // dataGridViewMatrix
            // 
            dataGridViewMatrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrix.Location = new Point(6, 22);
            dataGridViewMatrix.Name = "dataGridViewMatrix";
            dataGridViewMatrix.ScrollBars = ScrollBars.None;
            dataGridViewMatrix.Size = new Size(229, 240);
            dataGridViewMatrix.TabIndex = 1;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(6, 268);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(69, 63);
            buttonHelp.TabIndex = 2;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // ButtonDone
            // 
            ButtonDone.Location = new Point(81, 268);
            ButtonDone.Name = "ButtonDone";
            ButtonDone.Size = new Size(154, 63);
            ButtonDone.TabIndex = 2;
            ButtonDone.Text = "Выполнить";
            ButtonDone.UseVisualStyleBackColor = true;
            ButtonDone.Click += ButtonDone_Click;
            // 
            // groupBoxOutcome
            // 
            groupBoxOutcome.Controls.Add(dataGridViewMatrix);
            groupBoxOutcome.Controls.Add(buttonHelp);
            groupBoxOutcome.Controls.Add(ButtonDone);
            groupBoxOutcome.Location = new Point(531, 12);
            groupBoxOutcome.Name = "groupBoxOutcome";
            groupBoxOutcome.Size = new Size(241, 337);
            groupBoxOutcome.TabIndex = 3;
            groupBoxOutcome.TabStop = false;
            groupBoxOutcome.Text = "Вывод данных";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 361);
            Controls.Add(groupBoxOutcome);
            Controls.Add(groupBoxCondition);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 3 | Вариант 21 | Попов.А.А.";
            groupBoxCondition.ResumeLayout(false);
            groupBoxCondition.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix).EndInit();
            groupBoxOutcome.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition;
        private DataGridView dataGridViewMatrix;
        private TextBox textBoxCondition;
        private Button buttonHelp;
        private Button ButtonDone;
        private GroupBox groupBoxOutcome;
    }
}
