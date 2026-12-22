namespace Tyuiu.PopovAA.Sprint6.Task6.V29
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            buttonHelp = new Button();
            openFileDialogTask = new OpenFileDialog();
            toolTip = new ToolTip(components);
            buttonOpenFile = new Button();
            buttonDone = new Button();
            groupBoxCond = new GroupBox();
            textBoxCond = new TextBox();
            groupBoxInput = new GroupBox();
            textBoxLoadFromFile = new TextBox();
            dataGridViewInp = new DataGridView();
            groupBoxOutPutData = new GroupBox();
            textBoxResult = new TextBox();
            dataGridViewOut = new DataGridView();
            groupBoxCond.SuspendLayout();
            groupBoxInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInp).BeginInit();
            groupBoxOutPutData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).BeginInit();
            SuspendLayout();
            // 
            // buttonHelp
            // 
            buttonHelp.BackColor = SystemColors.ActiveCaption;
            buttonHelp.Location = new Point(688, 12);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(100, 65);
            buttonHelp.TabIndex = 0;
            buttonHelp.Text = "Справка";
            toolTip.SetToolTip(buttonHelp, "Info\r\n");
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // openFileDialogTask
            // 
            openFileDialogTask.FileName = "openFileDialog1";
            // 
            // buttonOpenFile
            // 
            buttonOpenFile.BackColor = Color.RoyalBlue;
            buttonOpenFile.Location = new Point(12, 12);
            buttonOpenFile.Name = "buttonOpenFile";
            buttonOpenFile.Size = new Size(100, 65);
            buttonOpenFile.TabIndex = 1;
            buttonOpenFile.Text = "Открыть файл";
            toolTip.SetToolTip(buttonOpenFile, "Выберите нужный файл для обработки\r\n");
            buttonOpenFile.UseVisualStyleBackColor = false;
            buttonOpenFile.Click += buttonOpenFile_Click;
            // 
            // buttonDone
            // 
            buttonDone.BackColor = Color.LimeGreen;
            buttonDone.Location = new Point(133, 12);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(100, 65);
            buttonDone.TabIndex = 2;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;
            // 
            // groupBoxCond
            // 
            groupBoxCond.Controls.Add(textBoxCond);
            groupBoxCond.Location = new Point(12, 83);
            groupBoxCond.Name = "groupBoxCond";
            groupBoxCond.Size = new Size(776, 79);
            groupBoxCond.TabIndex = 3;
            groupBoxCond.TabStop = false;
            groupBoxCond.Text = "Условие: ";
            // 
            // textBoxCond
            // 
            textBoxCond.Location = new Point(6, 22);
            textBoxCond.Multiline = true;
            textBoxCond.Name = "textBoxCond";
            textBoxCond.Size = new Size(764, 51);
            textBoxCond.TabIndex = 0;
            textBoxCond.Text = resources.GetString("textBoxCond.Text");
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(textBoxLoadFromFile);
            groupBoxInput.Controls.Add(dataGridViewInp);
            groupBoxInput.Location = new Point(12, 168);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(355, 270);
            groupBoxInput.TabIndex = 4;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Ввод данных";
            // 
            // textBoxLoadFromFile
            // 
            textBoxLoadFromFile.Location = new Point(0, 46);
            textBoxLoadFromFile.Multiline = true;
            textBoxLoadFromFile.Name = "textBoxLoadFromFile";
            textBoxLoadFromFile.Size = new Size(349, 218);
            textBoxLoadFromFile.TabIndex = 6;
            // 
            // dataGridViewInp
            // 
            dataGridViewInp.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInp.Location = new Point(0, 46);
            dataGridViewInp.Name = "dataGridViewInp";
            dataGridViewInp.ScrollBars = ScrollBars.Vertical;
            dataGridViewInp.Size = new Size(349, 218);
            dataGridViewInp.TabIndex = 5;
            // 
            // groupBoxOutPutData
            // 
            groupBoxOutPutData.Controls.Add(textBoxResult);
            groupBoxOutPutData.Controls.Add(dataGridViewOut);
            groupBoxOutPutData.Location = new Point(433, 168);
            groupBoxOutPutData.Name = "groupBoxOutPutData";
            groupBoxOutPutData.Size = new Size(355, 270);
            groupBoxOutPutData.TabIndex = 4;
            groupBoxOutPutData.TabStop = false;
            groupBoxOutPutData.Text = "Вывод данных";
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(6, 22);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.Size = new Size(349, 242);
            textBoxResult.TabIndex = 6;
            // 
            // dataGridViewOut
            // 
            dataGridViewOut.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut.Location = new Point(6, 22);
            dataGridViewOut.Name = "dataGridViewOut";
            dataGridViewOut.ScrollBars = ScrollBars.Vertical;
            dataGridViewOut.Size = new Size(349, 242);
            dataGridViewOut.TabIndex = 5;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBoxOutPutData);
            Controls.Add(groupBoxInput);
            Controls.Add(groupBoxCond);
            Controls.Add(buttonDone);
            Controls.Add(buttonOpenFile);
            Controls.Add(buttonHelp);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            groupBoxCond.ResumeLayout(false);
            groupBoxCond.PerformLayout();
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInp).EndInit();
            groupBoxOutPutData.ResumeLayout(false);
            groupBoxOutPutData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonHelp;
        private OpenFileDialog openFileDialogTask;
        private ToolTip toolTip;
        private Button buttonOpenFile;
        private Button buttonDone;
        private GroupBox groupBoxCond;
        private TextBox textBoxCond;
        private GroupBox groupBoxInput;
        private GroupBox groupBoxOutPutData;
        private DataGridView dataGridViewInp;
        private DataGridView dataGridViewOut;
        private TextBox textBoxResult;
        private TextBox textBoxLoadFromFile;
    }
}
