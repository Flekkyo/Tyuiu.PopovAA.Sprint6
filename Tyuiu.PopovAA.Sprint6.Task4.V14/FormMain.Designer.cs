namespace Tyuiu.PopovAA.Sprint6.Task4.V14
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
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            buttonDone = new Button();
            textBoxStartStep = new TextBox();
            textBoxStopStep = new TextBox();
            chartFunction = new System.Windows.Forms.DataVisualization.Charting.Chart();
            textBoxResult = new TextBox();
            buttonHelp = new Button();
            buttonSave = new Button();
            panel1 = new Panel();
            groupBoxInput = new GroupBox();
            labelStop = new Label();
            labelStart = new Label();
            groupBoxCondition = new GroupBox();
            textBoxCondition = new TextBox();
            panel2 = new Panel();
            groupBoxOutput = new GroupBox();
            splitter1 = new Splitter();
            panel3 = new Panel();
            ((System.ComponentModel.ISupportInitialize)chartFunction).BeginInit();
            panel1.SuspendLayout();
            groupBoxInput.SuspendLayout();
            groupBoxCondition.SuspendLayout();
            panel2.SuspendLayout();
            groupBoxOutput.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // buttonDone
            // 
            buttonDone.BackColor = Color.SpringGreen;
            buttonDone.Location = new Point(503, 24);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(80, 52);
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
            textBoxStartStep.Size = new Size(100, 23);
            textBoxStartStep.TabIndex = 1;
            textBoxStartStep.Text = "-5";
            // 
            // textBoxStopStep
            // 
            textBoxStopStep.Location = new Point(136, 37);
            textBoxStopStep.Name = "textBoxStopStep";
            textBoxStopStep.ReadOnly = true;
            textBoxStopStep.Size = new Size(100, 23);
            textBoxStopStep.TabIndex = 1;
            textBoxStopStep.Text = "5";
            // 
            // chartFunction
            // 
            chartArea1.Name = "ChartArea1";
            chartFunction.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunction.Legends.Add(legend1);
            chartFunction.Location = new Point(240, 6);
            chartFunction.Name = "chartFunction";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction.Series.Add(series1);
            chartFunction.Size = new Size(557, 341);
            chartFunction.TabIndex = 2;
            chartFunction.Text = "chart1";
            title1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            title1.ForeColor = Color.DodgerBlue;
            title1.Name = "Title1";
            title1.Text = "График функции sin(x)";
            chartFunction.Titles.Add(title1);
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(6, 22);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.Size = new Size(215, 316);
            textBoxResult.TabIndex = 3;
            // 
            // buttonHelp
            // 
            buttonHelp.BackColor = Color.LightSkyBlue;
            buttonHelp.Location = new Point(589, 24);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(80, 52);
            buttonHelp.TabIndex = 4;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // buttonSave
            // 
            buttonSave.BackColor = Color.Wheat;
            buttonSave.Location = new Point(675, 24);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(80, 52);
            buttonSave.TabIndex = 5;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = false;
            buttonSave.Click += buttonSave_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(buttonSave);
            panel1.Controls.Add(groupBoxInput);
            panel1.Controls.Add(buttonHelp);
            panel1.Controls.Add(groupBoxCondition);
            panel1.Controls.Add(buttonDone);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 100);
            panel1.TabIndex = 6;
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(labelStop);
            groupBoxInput.Controls.Add(labelStart);
            groupBoxInput.Controls.Add(textBoxStopStep);
            groupBoxInput.Controls.Add(textBoxStartStep);
            groupBoxInput.Location = new Point(240, 3);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(242, 94);
            groupBoxInput.TabIndex = 1;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Ввод данных";
            // 
            // labelStop
            // 
            labelStop.AutoSize = true;
            labelStop.Location = new Point(136, 19);
            labelStop.Name = "labelStop";
            labelStop.Size = new Size(72, 15);
            labelStop.TabIndex = 2;
            labelStop.Text = "Конец шага";
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(6, 19);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(69, 15);
            labelStart.TabIndex = 2;
            labelStart.Text = "Старт шага";
            // 
            // groupBoxCondition
            // 
            groupBoxCondition.Controls.Add(textBoxCondition);
            groupBoxCondition.Location = new Point(3, 3);
            groupBoxCondition.Name = "groupBoxCondition";
            groupBoxCondition.Size = new Size(231, 94);
            groupBoxCondition.TabIndex = 0;
            groupBoxCondition.TabStop = false;
            groupBoxCondition.Text = "Условие: ";
            // 
            // textBoxCondition
            // 
            textBoxCondition.Location = new Point(6, 22);
            textBoxCondition.Multiline = true;
            textBoxCondition.Name = "textBoxCondition";
            textBoxCondition.Size = new Size(215, 66);
            textBoxCondition.TabIndex = 0;
            textBoxCondition.Text = "Написать программу, которая выводит таблицу значений функции (произвести табулирование) f(x)";
            // 
            // panel2
            // 
            panel2.BackColor = Color.IndianRed;
            panel2.Controls.Add(groupBoxOutput);
            panel2.Controls.Add(splitter1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 100);
            panel2.Name = "panel2";
            panel2.Size = new Size(234, 350);
            panel2.TabIndex = 6;
            // 
            // groupBoxOutput
            // 
            groupBoxOutput.Controls.Add(textBoxResult);
            groupBoxOutput.Location = new Point(3, 3);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(228, 344);
            groupBoxOutput.TabIndex = 1;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Вывод данных";
            // 
            // splitter1
            // 
            splitter1.Location = new Point(0, 0);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(3, 350);
            splitter1.TabIndex = 0;
            splitter1.TabStop = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Wheat;
            panel3.Controls.Add(chartFunction);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 100);
            panel3.Name = "panel3";
            panel3.Size = new Size(800, 350);
            panel3.TabIndex = 6;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Controls.Add(panel1);
            MinimumSize = new Size(816, 489);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 4 | Вариант 14 | Попов.А.А.";
            ((System.ComponentModel.ISupportInitialize)chartFunction).EndInit();
            panel1.ResumeLayout(false);
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxCondition.ResumeLayout(false);
            groupBoxCondition.PerformLayout();
            panel2.ResumeLayout(false);
            groupBoxOutput.ResumeLayout(false);
            groupBoxOutput.PerformLayout();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button buttonDone;
        private TextBox textBoxStartStep;
        private TextBox textBoxStopStep;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction;
        private TextBox textBoxResult;
        private Button buttonHelp;
        private Button buttonSave;
        private Panel panel1;
        private Panel panel2;
        private Splitter splitter1;
        private Panel panel3;
        private GroupBox groupBoxCondition;
        private TextBox textBoxCondition;
        private GroupBox groupBoxOutput;
        private GroupBox groupBoxInput;
        private Label labelStop;
        private Label labelStart;
    }
}
