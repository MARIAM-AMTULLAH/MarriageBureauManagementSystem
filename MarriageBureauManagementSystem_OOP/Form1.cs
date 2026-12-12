using System;
using System.Windows.Forms;

namespace MarriageBureauManagementSystem_OOP
{
    /// <summary>
    /// Welcome screen. Opens Login or Register; after a successful login it
    /// opens Home, and comes back here when the member logs out.
    /// </summary>
    public partial class Form1 : Form
    {
        public static Form1 instance;
        public Button tb1;
        public Button tb2;

        public Form1()
        {
            InitializeComponent();
            instance = this;
            tb1 = button1;
            tb2 = button2;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        // LOGIN
        private void button1_Click(object sender, EventArgs e)
        {
            Hide();
            using (LOGIN login = new LOGIN())
            {
                login.ShowDialog();
            }

            if (Session.IsLoggedIn)
            {
                using (hOME home = new hOME())
                {
                    home.ShowDialog();
                }
                Session.End();
            }
            Show();
        }

        // REGISTER
        private void button2_Click(object sender, EventArgs e)
        {
            Hide();
            using (REGISTER register = new REGISTER())
            {
                register.ShowDialog();
            }
            Show();
        }

        // EXIT
        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
