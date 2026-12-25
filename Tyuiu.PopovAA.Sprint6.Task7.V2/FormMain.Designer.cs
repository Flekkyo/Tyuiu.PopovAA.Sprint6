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
            buttonSaveFile = new Button();
            buttonDone = new Button();
            panelTop = new Panel();
            panel1 = new Panel();
            buttonHelp = new Button();
            buttonOpenFile = new Button();
            toolTipButton = new ToolTip(components);
            panelLeft = new Panel();
            dataGridViewInMatrix = new DataGridView();
            panelRight = new Panel();
            groupBoxCond = new GroupBox();
            textBoxCond = new TextBox();
            panelMid = new Panel();
            dataGridViewOutMatrix = new DataGridView();
            panelTop.SuspendLayout();
            panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInMatrix).BeginInit();
            panelRight.SuspendLayout();
            groupBoxCond.SuspendLayout();
            panelMid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutMatrix).BeginInit();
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
            panelTop.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelTop.Controls.Add(panel1);
            panelTop.Controls.Add(buttonHelp);
            panelTop.Controls.Add(buttonSaveFile);
            panelTop.Controls.Add(buttonOpenFile);
            panelTop.Controls.Add(buttonDone);
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(800, 82);
            panelTop.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.Location = new Point(0, 83);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 100);
            panel1.TabIndex = 7;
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
            panelLeft.Location = new Point(3, 189);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(374, 249);
            panelLeft.TabIndex = 5;
            // 
            // dataGridViewInMatrix
            // 
            dataGridViewInMatrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInMatrix.Dock = DockStyle.Fill;
            dataGridViewInMatrix.Location = new Point(0, 0);
            dataGridViewInMatrix.Name = "dataGridViewInMatrix";
            dataGridViewInMatrix.Size = new Size(374, 249);
            dataGridViewInMatrix.TabIndex = 8;
            // 
            // panelRight
            // 
            panelRight.Controls.Add(dataGridViewOutMatrix);
            panelRight.Location = new Point(423, 189);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(374, 249);
            panelRight.TabIndex = 6;
            // 
            // groupBoxCond
            // 
            groupBoxCond.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxCond.Controls.Add(textBoxCond);
            groupBoxCond.Location = new Point(3, 3);
            groupBoxCond.Name = "groupBoxCond";
            groupBoxCond.Size = new Size(791, 91);
            groupBoxCond.TabIndex = 0;
            groupBoxCond.TabStop = false;
            groupBoxCond.Text = "Условие: ";
            // 
            // textBoxCond
            // 
            textBoxCond.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxCond.Location = new Point(0, 22);
            textBoxCond.Multiline = true;
            textBoxCond.Name = "textBoxCond";
            textBoxCond.Size = new Size(788, 69);
            textBoxCond.TabIndex = 0;
            textBoxCond.Text = "Загрузить файл через openFileDialog в объект dataGridViewIn. Изменить во второй строке четные числа на 555.";
            // 
            // panelMid
            // 
            panelMid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelMid.Controls.Add(groupBoxCond);
            panelMid.Location = new Point(3, 86);
            panelMid.Name = "panelMid";
            panelMid.Size = new Size(794, 97);
            panelMid.TabIndex = 7;
            // 
            // dataGridViewOutMatrix
            // 
            dataGridViewOutMatrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOutMatrix.Dock = DockStyle.Fill;
            dataGridViewOutMatrix.Location = new Point(0, 0);
            dataGridViewOutMatrix.Name = "dataGridViewOutMatrix";
            dataGridViewOutMatrix.Size = new Size(374, 249);
            dataGridViewOutMatrix.TabIndex = 8;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelLeft);
            Controls.Add(panelMid);
            Controls.Add(panelTop);
            Controls.Add(panelRight);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 7 | Вариант 2 | Попов.А.А.";
            panelTop.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewInMatrix).EndInit();
            panelRight.ResumeLayout(false);
            groupBoxCond.ResumeLayout(false);
            groupBoxCond.PerformLayout();
            panelMid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutMatrix).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private OpenFileDialog openFileDialogTask;
        private SaveFileDialog saveFileDialogMatrix;
        private Button buttonSaveFile;
        private Button buttonDone;
        private Panel panelTop;
        private ToolTip toolTipButton;
        private Button buttonOpenFile;
        private Button buttonHelp;
        private Panel panelLeft;
        private Panel panelRight;
        private Panel panel1;
        private GroupBox groupBoxCond;
        private TextBox textBoxCond;
        private Panel panelMid;
        private DataGridView dataGridViewInMatrix;
        private DataGridView dataGridViewOutMatrix;
    }
}
