using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MarriageBureauManagementSystem_OOP
{
    public partial class hOME : Form
    {
        public hOME()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void hOME_Load(object sender, EventArgs e)
        {

                              }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            hOME home = new hOME();
            home.Show();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            PROFILE profile = new PROFILE();
            profile.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SEARCH search = new SEARCH ();
            search.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            CONTACT contact = new CONTACT();
            contact.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            PACKAGES package = new PACKAGES();
            package.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Hide();
            REQUESTED request = new REQUESTED();
            request.ShowDialog();
            this.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            
        }
    }
}
