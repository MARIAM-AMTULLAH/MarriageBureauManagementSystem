using System;
using System.Windows.Forms;

namespace MarriageBureauManagementSystem_OOP
{
    public partial class LOGIN : Form
    {
        public static LOGIN instance;
        public Button tb2;
        private readonly ClientRepository clients = new ClientRepository();

        public LOGIN()
        {
            InitializeComponent();
            instance = this;
            tb2 = button2;
        }

        private void LOGIN_Load(object sender, EventArgs e)
        {
            textBox1.Focus();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
        }

        // SUBMIT
        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Please enter your username and password.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Client client = null;
            if (!UiHelper.Run(() => { client = clients.Login(username, password); })) return;

            if (client == null)
            {
                // Same message for a wrong username or a wrong password,
                // so the screen does not reveal which usernames exist.
                MessageBox.Show("Incorrect username or password.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Clear();
                textBox2.Focus();
                return;
            }

            Session.Start(client);
            Close();
        }

        // REGISTER
        private void button2_Click(object sender, EventArgs e)
        {
            // Opened on top of Login (Login is a dialog, so it must not be hidden).
            using (REGISTER register = new REGISTER())
            {
                register.ShowDialog(this);
            }
        }

        // BACK
        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
