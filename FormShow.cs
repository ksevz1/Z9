using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Z9.Models;

namespace Z9
{
    public partial class FormShow : Form
    {
        public FormShow()
        {
            InitializeComponent();
        }

       

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            FormAddData formAddData = new FormAddData();
            formAddData.Show();
            Hide();
       
        }

        private void FormShow_Load(object sender, EventArgs e)
        {
            ModelDB db = new ModelDB();
            dataGridView.DataSource = db.Student.ToList();
        }
    }
}
