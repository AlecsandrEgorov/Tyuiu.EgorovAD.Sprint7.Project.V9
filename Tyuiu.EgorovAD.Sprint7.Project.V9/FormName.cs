using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tyuiu.EgorovAD.Sprint7.Project.V9
{
    public partial class FormName : Form
    {
        public FormName()
        {
            InitializeComponent();
        }

        private void FormName_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void buttoOK_EAD_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
