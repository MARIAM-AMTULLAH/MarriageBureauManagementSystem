using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MarriageBureauManagementSystem_OOP
{
    public partial class LOGIN : Form
    {
        public static LOGIN instance;
        public Button tb2;
        public LOGIN()
        {
            InitializeComponent();
            instance = this;
            tb2 = button2;
        }

        private void LOGIN_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            hOME home = new hOME();
            home.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            REGISTER register = new REGISTER();
            register.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
