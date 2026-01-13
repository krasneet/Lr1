using SalovDanil.EF;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalovDanil
{
    public partial class FormDirector : Form
    {
        public FormDirector()
        {
            InitializeComponent();
        }

        private void FormDirector_Load(object sender, EventArgs e)
        {
            Model1 model = new Model1();
            labelNames.Text = Form1.Enter_Users.First_Name + " " + Form1.Enter_Users.Second_Name;
            labelRole.Text = model.Roles.First(x => x.ID == Form1.Enter_Users.RoleID).Name;
            pictureBox1.Image = Image.FromFile(@"Photo\" + Form1.Enter_Users.Pictures);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
