using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mahmutov5.FolderModel;

namespace Mahmutov5
{
    public partial class Form1Show : Form
    {
        public Form1Show()
        {
            InitializeComponent();
        }
        private void Form1Show_Load(object sender, EventArgs e)
        {
            Model1 model = new Model1();
            dataGridView1.DataSource = model.Student.ToList();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            Form2AddData form2 = new Form2AddData();
            form2.Show();
            Hide();
        }
    }
}
