namespace Tyuiu.PopovAA.Sprint6.Task5.V9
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            buttonDone = new Button();
            chartDiag = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dataGridViewNums = new DataGridView();
            buttonOpenFile = new Button();
            buttonHelp = new Button();
            groupBoxCondition = new GroupBox();
            textBoxCond = new TextBox();
            groupBoxOut = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)chartDiag).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums).BeginInit();
            groupBoxCondition.SuspendLayout();
            groupBoxOut.SuspendLayout();
            SuspendLayout();
            // 
            // buttonDone
            // 
            buttonDone.BackColor = Color.PaleGreen;
            buttonDone.Location = new Point(470, 34);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(100, 60);
            buttonDone.TabIndex = 1;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;
            // 
            // chartDiag
            // 
            chartArea1.Name = "ChartArea1";
            chartDiag.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartDiag.Legends.Add(legend1);
            chartDiag.Location = new Point(196, 100);
            chartDiag.Name = "chartDiag";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartDiag.Series.Add(series1);
            chartDiag.Size = new Size(592, 332);
            chartDiag.TabIndex = 2;
            chartDiag.Text = "chart1";
            // 
            // dataGridViewNums
            // 
            dataGridViewNums.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNums.Location = new Point(6, 22);
            dataGridViewNums.Name = "dataGridViewNums";
            dataGridViewNums.ScrollBars = ScrollBars.Vertical;
            dataGridViewNums.Size = new Size(166, 310);
            dataGridViewNums.TabIndex = 3;
            // 
            // buttonOpenFile
            // 
            buttonOpenFile.BackColor = Color.PaleTurquoise;
            buttonOpenFile.Location = new Point(582, 34);
            buttonOpenFile.Name = "buttonOpenFile";
            buttonOpenFile.Size = new Size(100, 60);
            buttonOpenFile.TabIndex = 4;
            buttonOpenFile.Text = "Открыть файл";
            buttonOpenFile.UseVisualStyleBackColor = false;
            buttonOpenFile.Click += buttonOpenFile_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.BackColor = Color.SkyBlue;
            buttonHelp.Location = new Point(688, 34);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(100, 60);
            buttonHelp.TabIndex = 5;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // groupBoxCondition
            // 
            groupBoxCondition.Controls.Add(textBoxCond);
            groupBoxCondition.Location = new Point(12, 12);
            groupBoxCondition.Name = "groupBoxCondition";
            groupBoxCondition.Size = new Size(458, 82);
            groupBoxCondition.TabIndex = 6;
            groupBoxCondition.TabStop = false;
            groupBoxCondition.Text = "Условие:";
            // 
            // textBoxCond
            // 
            textBoxCond.Location = new Point(6, 22);
            textBoxCond.Multiline = true;
            textBoxCond.Name = "textBoxCond";
            textBoxCond.Size = new Size(446, 54);
            textBoxCond.TabIndex = 0;
            textBoxCond.Text = "Прочитать данные из файла InPutFileTask5V9.txt. Вывести в dataGridView.Дан список из чисел. Вывести все элементы, равные 0. Построить диаграмму по этим значениям.";
            // 
            // groupBoxOut
            // 
            groupBoxOut.Controls.Add(dataGridViewNums);
            groupBoxOut.Location = new Point(12, 100);
            groupBoxOut.Name = "groupBoxOut";
            groupBoxOut.Size = new Size(178, 338);
            groupBoxOut.TabIndex = 7;
            groupBoxOut.TabStop = false;
            groupBoxOut.Text = "Вывод данных";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBoxOut);
            Controls.Add(groupBoxCondition);
            Controls.Add(buttonHelp);
            Controls.Add(buttonOpenFile);
            Controls.Add(chartDiag);
            Controls.Add(buttonDone);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 5 | Вариант 9 | Попов.А.А.";
            ((System.ComponentModel.ISupportInitialize)chartDiag).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums).EndInit();
            groupBoxCondition.ResumeLayout(false);
            groupBoxCondition.PerformLayout();
            groupBoxOut.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Button buttonDone;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDiag;
        private DataGridView dataGridViewNums;
        private Button buttonOpenFile;
        private Button buttonHelp;
        private GroupBox groupBoxCondition;
        private TextBox textBoxCond;
        private GroupBox groupBoxOut;
    }
}
