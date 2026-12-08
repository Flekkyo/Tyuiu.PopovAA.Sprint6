namespace Tyuiu.PopovAA.Sprint6.Task2.V11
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
            textBoxStartStep = new TextBox();
            textBoxStopStep = new TextBox();
            dataGridViewFunction = new DataGridView();
            ColumnX = new DataGridViewTextBoxColumn();
            Column = new DataGridViewTextBoxColumn();
            chartFunction = new System.Windows.Forms.DataVisualization.Charting.Chart();
            buttonHelp = new Button();
            buttonDone = new Button();
            groupBoxCond = new GroupBox();
            textBoxCond = new TextBox();
            groupBoxInput = new GroupBox();
            labelStop = new Label();
            labelStart = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction).BeginInit();
            groupBoxCond.SuspendLayout();
            groupBoxInput.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxStartStep
            // 
            textBoxStartStep.Location = new Point(176, 37);
            textBoxStartStep.Name = "textBoxStartStep";
            textBoxStartStep.Size = new Size(100, 23);
            textBoxStartStep.TabIndex = 0;
            textBoxStartStep.Text = "-5";
            // 
            // textBoxStopStep
            // 
            textBoxStopStep.Location = new Point(6, 37);
            textBoxStopStep.Name = "textBoxStopStep";
            textBoxStopStep.Size = new Size(100, 23);
            textBoxStopStep.TabIndex = 1;
            textBoxStopStep.Text = "5";
            // 
            // dataGridViewFunction
            // 
            dataGridViewFunction.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction.Columns.AddRange(new DataGridViewColumn[] { ColumnX, Column });
            dataGridViewFunction.Location = new Point(545, 34);
            dataGridViewFunction.Name = "dataGridViewFunction";
            dataGridViewFunction.RowHeadersVisible = false;
            dataGridViewFunction.ScrollBars = ScrollBars.Vertical;
            dataGridViewFunction.Size = new Size(133, 323);
            dataGridViewFunction.TabIndex = 3;
            // 
            // ColumnX
            // 
            ColumnX.HeaderText = "X";
            ColumnX.Name = "ColumnX";
            ColumnX.Width = 50;
            // 
            // Column
            // 
            Column.HeaderText = "F(X)";
            Column.Name = "Column";
            Column.Width = 50;
            // 
            // chartFunction
            // 
            chartArea1.Name = "ChartArea1";
            chartFunction.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunction.Legends.Add(legend1);
            chartFunction.Location = new Point(684, 34);
            chartFunction.Name = "chartFunction";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.IsVisibleInLegend = false;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction.Series.Add(series1);
            chartFunction.Size = new Size(288, 329);
            chartFunction.TabIndex = 4;
            // 
            // buttonHelp
            // 
            buttonHelp.BackColor = Color.RoyalBlue;
            buttonHelp.Location = new Point(300, 378);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(65, 60);
            buttonHelp.TabIndex = 5;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // buttonDone
            // 
            buttonDone.BackColor = Color.Green;
            buttonDone.Location = new Point(371, 378);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(145, 60);
            buttonDone.TabIndex = 6;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;
            buttonDone.MouseDown += buttonDone_Down;
            buttonDone.MouseEnter += buttonDone_Enter;
            buttonDone.MouseLeave += buttonDone_Leave;
            // 
            // groupBoxCond
            // 
            groupBoxCond.Controls.Add(textBoxCond);
            groupBoxCond.Location = new Point(12, 12);
            groupBoxCond.Name = "groupBoxCond";
            groupBoxCond.Size = new Size(510, 351);
            groupBoxCond.TabIndex = 7;
            groupBoxCond.TabStop = false;
            groupBoxCond.Text = "Условие: ";
            // 
            // textBoxCond
            // 
            textBoxCond.Location = new Point(6, 22);
            textBoxCond.Multiline = true;
            textBoxCond.Name = "textBoxCond";
            textBoxCond.Size = new Size(498, 323);
            textBoxCond.TabIndex = 0;
            textBoxCond.Text = "Произвести табулирование f(x) на заданном диапазоне [-5; 5] с шагом 1.";
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(labelStop);
            groupBoxInput.Controls.Add(labelStart);
            groupBoxInput.Controls.Add(textBoxStartStep);
            groupBoxInput.Controls.Add(textBoxStopStep);
            groupBoxInput.Location = new Point(12, 371);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(282, 67);
            groupBoxInput.TabIndex = 8;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Ввод данных";
            // 
            // labelStop
            // 
            labelStop.AutoSize = true;
            labelStop.Location = new Point(176, 19);
            labelStop.Name = "labelStop";
            labelStop.Size = new Size(78, 15);
            labelStop.TabIndex = 2;
            labelStop.Text = "Конец шага: ";
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(6, 19);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(75, 15);
            labelStart.TabIndex = 0;
            labelStart.Text = "Старт шага: ";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 450);
            Controls.Add(groupBoxInput);
            Controls.Add(groupBoxCond);
            Controls.Add(buttonDone);
            Controls.Add(buttonHelp);
            Controls.Add(chartFunction);
            Controls.Add(dataGridViewFunction);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 2 | Вариант 11 | Попов А.А.";
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction).EndInit();
            groupBoxCond.ResumeLayout(false);
            groupBoxCond.PerformLayout();
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBoxStartStep;
        private TextBox textBoxStopStep;
        private DataGridView dataGridViewFunction;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction;
        private Button buttonHelp;
        private Button buttonDone;
        private DataGridViewTextBoxColumn ColumnX;
        private DataGridViewTextBoxColumn Column;
        private GroupBox groupBoxCond;
        private TextBox textBoxCond;
        private GroupBox groupBoxInput;
        private Label labelStart;
        private Label labelStop;
    }
}
