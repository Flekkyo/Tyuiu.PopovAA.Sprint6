namespace Tyuiu.PopovAA.Sprint6.Task7.V2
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
            openFileDialogTask = new OpenFileDialog();
            saveFileDialogMatrix = new SaveFileDialog();
            dataGridViewOutMatrix = new DataGridView();
            dataGridViewInMatrix = new DataGridView();
            panelMid = new Panel();
            buttonSaveFile = new Button();
            buttonDone = new Button();
            panelTop = new Panel();
            buttonHelp = new Button();
            buttonOpenFile = new Button();
            panelLeft = new Panel();
            panelRight = new Panel();
            toolTipButton = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutMatrix).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInMatrix).BeginInit();
            panelTop.SuspendLayout();
            panelLeft.SuspendLayout();
            panelRight.SuspendLayout();
            SuspendLayout();
            // 
            // openFileDialogTask
            // 
            openFileDialogTask.FileName = "openFileDialogTask";
            // 
            // saveFileDialogMatrix
            // 
            saveFileDialogMatrix.FileName = "saveFileDialogMatrix";
            // 
            // dataGridViewOutMatrix
            // 
            dataGridViewOutMatrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOutMatrix.Location = new Point(0, 0);
            dataGridViewOutMatrix.Name = "dataGridViewOutMatrix";
            dataGridViewOutMatrix.Size = new Size(377, 368);
            dataGridViewOutMatrix.TabIndex = 0;
            // 
            // dataGridViewInMatrix
            // 
            dataGridViewInMatrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInMatrix.Location = new Point(0, 0);
            dataGridViewInMatrix.Name = "dataGridViewInMatrix";
            dataGridViewInMatrix.Size = new Size(377, 368);
            dataGridViewInMatrix.TabIndex = 0;
            // 
            // panelMid
            // 
            panelMid.Dock = DockStyle.Fill;
            panelMid.Location = new Point(0, 82);
            panelMid.Name = "panelMid";
            panelMid.Size = new Size(800, 368);
            panelMid.TabIndex = 3;
            // 
            // buttonSaveFile
            // 
            buttonSaveFile.BackColor = Color.LightSkyBlue;
            buttonSaveFile.Location = new Point(184, 12);
            buttonSaveFile.Name = "buttonSaveFile";
            buttonSaveFile.Size = new Size(80, 60);
            buttonSaveFile.TabIndex = 1;
            buttonSaveFile.Text = "Сохранить файл";
            buttonSaveFile.UseVisualStyleBackColor = false;
            buttonSaveFile.Click += buttonSaveFile_Click;
            // 
            // buttonDone
            // 
            buttonDone.BackColor = Color.PaleGreen;
            buttonDone.Location = new Point(98, 12);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(80, 60);
            buttonDone.TabIndex = 2;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(buttonHelp);
            panelTop.Controls.Add(buttonSaveFile);
            panelTop.Controls.Add(buttonOpenFile);
            panelTop.Controls.Add(buttonDone);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(800, 82);
            panelTop.TabIndex = 3;
            // 
            // buttonHelp
            // 
            buttonHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp.BackColor = Color.RosyBrown;
            buttonHelp.Location = new Point(708, 12);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(80, 60);
            buttonHelp.TabIndex = 4;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // buttonOpenFile
            // 
            buttonOpenFile.BackColor = Color.NavajoWhite;
            buttonOpenFile.Location = new Point(12, 12);
            buttonOpenFile.Name = "buttonOpenFile";
            buttonOpenFile.Size = new Size(80, 60);
            buttonOpenFile.TabIndex = 3;
            buttonOpenFile.Text = "Выбрать файл";
            buttonOpenFile.UseVisualStyleBackColor = false;
            buttonOpenFile.Click += buttonOpenFile_Click;
            // 
            // panelLeft
            // 
            panelLeft.Controls.Add(dataGridViewInMatrix);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 82);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(377, 368);
            panelLeft.TabIndex = 4;
            // 
            // panelRight
            // 
            panelRight.Controls.Add(dataGridViewOutMatrix);
            panelRight.Dock = DockStyle.Right;
            panelRight.Location = new Point(423, 82);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(377, 368);
            panelRight.TabIndex = 4;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelRight);
            Controls.Add(panelLeft);
            Controls.Add(panelMid);
            Controls.Add(panelTop);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 7 | Вариант 2 | Попов.А.А.";
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutMatrix).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInMatrix).EndInit();
            panelTop.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private OpenFileDialog openFileDialogTask;
        private SaveFileDialog saveFileDialogMatrix;
        private DataGridView dataGridViewOutMatrix;
        private DataGridView dataGridViewInMatrix;
        private Panel panelMid;
        private Button buttonSaveFile;
        private Button buttonDone;
        private Panel panelTop;
        private Panel panelLeft;
        private Panel panelRight;
        private ToolTip toolTipButton;
        private Button buttonOpenFile;
        private Button buttonHelp;
    }
}
