using Tyuiu.PopovAA.Sprint6.Task3.V21.Lib;
namespace Tyuiu.PopovAA.Sprint6.Task3.V21
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        int[,] mtrx = { { 26, -15, 7, 1, -4 }, { 14, 26, 22, 17, 27 }, { -8, 31, 22, 34, 4 }, { -18, 16, -2, 16, 27 }, { 5, 2, -4, 16, 15 } };
        private void ButtonDone_Click(object sender, EventArgs e)
        {
            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;

            dataGridViewMatrix.ColumnCount = columns;
            dataGridViewMatrix.RowCount = rows;

            for (int i = 0; i < rows; i++)
            {
                dataGridViewMatrix.Columns[i].Width = 25;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrix.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ПИНб-26-1 Попов Артем Андреевич");
        }
    }
}
