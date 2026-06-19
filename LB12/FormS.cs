using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LB12.Model;

namespace LB12
{
    public partial class FormS : Form
    {
        public FormS()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FormS_Load(object sender, EventArgs e)
        {
            ModelEF model = new ModelEF();
            label2.Text = Form1.Enter_User.First_Name + " " + Form1.Enter_User.Second_Name;
            label3.Text = model.Roles.First(x => x.ID == Form1.Enter_User.RoleID).Name;
            pictureBox1.Image = Image.FromFile(@"Photo\" + Form1.Enter_User.Pictures);
        }
    }
}
