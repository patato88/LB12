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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public static Users Enter_User;
        private void button1_Click(object sender, EventArgs e)
        {
            Enter_User = null;
            ModelEF model = new ModelEF();
            Enter_User = model.Users.FirstOrDefault(x => x.Login == textBox1.Text && x.Password == textBox2.Text);
            if (Enter_User != null)
            {
                switch (Enter_User.RoleID)
                {
                    case 1:
                        FormM formM = new FormM();
                        formM.ShowDialog();
                        break;
                    case 2:
                        FormD formD = new FormD();
                        formD.ShowDialog();
                        break;
                    case 3:
                        FormS formS = new FormS();
                        formS.ShowDialog();
                        break;
                    default: throw new Exception("Роль не найдена");
                }

            }
        }
    }
}
