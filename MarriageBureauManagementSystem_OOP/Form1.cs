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
    public partial class Form1 : Form
    {
        public static Form1 instance;
        public Button tb1;
        public Button tb2;
        public Form1()
        {
            InitializeComponent();
            instance= this;
            tb1= button1;
            tb2= button2;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            LOGIN login = new LOGIN();
            login.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            REGISTER register = new REGISTER(); 
            register.Show();    
        }
    }
}
