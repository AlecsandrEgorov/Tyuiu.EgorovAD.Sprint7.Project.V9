using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Tyuiu.EgorovAD.Sprint7.Project.V9.Lib;
namespace Tyuiu.EgorovAD.Sprint7.Project.V9
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }
        DataService ds = new DataService();
        string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "DataSet.csv");
        static string openFile;
        static int rows;
        static int columns;
        static string[,] matrix;

        private void buttonLoad_EAD_Click(object sender, EventArgs e)
        {
            try
            {

                openFileDialogMain_EAD.ShowDialog();
                openFile = openFileDialogMain_EAD.FileName;

                matrix = ds.LoadDataSet(openFile);
                rows = matrix.GetLength(0);
                columns = matrix.GetLength(1);
                dataGridViewBase_EAD.RowCount = rows + 1;
                dataGridViewBase_EAD.ColumnCount = columns;


                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        dataGridViewBase_EAD.Rows[i].Cells[j].Value = matrix[i, j];
                        dataGridViewBase_EAD.Rows[i].Cells[j].Selected = false;
                    }
                }

                dataGridViewBase_EAD.Columns[0].Width = 100;
                dataGridViewBase_EAD.Columns[1].Width = 150;
                dataGridViewBase_EAD.Columns[3].Width = 150;
                dataGridViewBase_EAD.Columns[5].Width = 200;
                buttonReset_EAD.Enabled = true;

            }
            catch
            {

            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }



        private void openFileDialogMain_EAD_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void buttonSave_EAD_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialogMain_EAD.FileName = "OutPutFileTask7.csv";
                saveFileDialogMain_EAD.InitialDirectory = Directory.GetCurrentDirectory();

                if (saveFileDialogMain_EAD.ShowDialog() == DialogResult.OK)
                {
                    string path = saveFileDialogMain_EAD.FileName;

                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }

                    int rows = dataGridViewBase_EAD.RowCount;
                    int columns = dataGridViewBase_EAD.ColumnCount;

                    StringBuilder strBuilder = new StringBuilder();

                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < columns; j++)
                        {
                            strBuilder.Append(dataGridViewBase_EAD.Rows[i].Cells[j].Value);

                            if (j != columns - 1)
                            {
                                strBuilder.Append(";");
                            }
                        }

                        strBuilder.AppendLine();
                    }

                    File.WriteAllText(path, strBuilder.ToString(), Encoding.UTF8);

                    MessageBox.Show("Файл успешно сохранен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить файл. Ошибка: {ex.Message}", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSearch_EAD_Click(object sender, EventArgs e)
        {
            dataGridViewBase_EAD.ClearSelection();
            if (textBoxSearch_EAD.Text == "")
            {
                MessageBox.Show("Введите критерий для поиска", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else
            {
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        if (matrix[i, j].ToLower().Contains(textBoxSearch_EAD.Text.ToLower()))
                        {
                            dataGridViewBase_EAD.Rows[i].Selected = true;
                        }
                    }
                }
            }
        }

        private void buttonLeft_EAD_Click(object sender, EventArgs e)
        {
            if (dataGridViewBase_EAD.HorizontalScrollingOffset >= 10)
            {
                dataGridViewBase_EAD.HorizontalScrollingOffset = dataGridViewBase_EAD.HorizontalScrollingOffset - 10;
            }
            else
            {
                dataGridViewBase_EAD.HorizontalScrollingOffset = 0;
            }
        }

        private void buttonRight_EAD_Click(object sender, EventArgs e)
        {
            {
                dataGridViewBase_EAD.HorizontalScrollingOffset = dataGridViewBase_EAD.HorizontalScrollingOffset + 10;
            }
        }

        private void buttonReset_EAD_Click(object sender, EventArgs e)
        {
            try
            {
                for (int v = 0; v < rows; v++)
                {
                    dataGridViewBase_EAD.Rows[v].Visible = true;
                }

                dataGridViewBase_EAD.Rows.Clear();
                matrix = ds.LoadDataSet(path);
                rows = matrix.GetLength(0);
                columns = matrix.GetLength(1);
                dataGridViewBase_EAD.RowCount = rows + 1;
                dataGridViewBase_EAD.ColumnCount = columns;


                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        dataGridViewBase_EAD.Rows[i].Cells[j].Value = matrix[i, j];
                        dataGridViewBase_EAD.Rows[i].Cells[j].Selected = false;
                    }
                }
                dataGridViewBase_EAD.Columns[0].Width = 100;
                dataGridViewBase_EAD.Columns[1].Width = 150;
                dataGridViewBase_EAD.Columns[3].Width = 150;
            }
            catch
            {

            }
        }

        private void dataGridViewBase_EAD_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void buttonAbout_Click(object sender, EventArgs e)
        {
            FormName fa = new FormName();
            fa.ShowDialog();
        }
    }
}
