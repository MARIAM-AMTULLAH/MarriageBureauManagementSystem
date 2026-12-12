using System;
using System.Drawing;
using System.Windows.Forms;

namespace MarriageBureauManagementSystem_OOP
{
    /// <summary>
    /// Member dashboard. Each menu button opens a page; when the page is
    /// closed with BACK, Home is shown again with fresh numbers.
    /// </summary>
    public partial class hOME : Form
    {
        private readonly RequestRepository requests = new RequestRepository();
        private Label labelWelcome;

        public hOME()
        {
            InitializeComponent();
        }

        private void hOME_Load(object sender, EventArgs e)
        {
            labelWelcome = new Label
            {
                AutoSize = false,
                BackColor = Color.FromArgb(220, 255, 255, 255),
                Font = new Font("Cambria", 12F, FontStyle.Bold),
                ForeColor = Color.Black,
                Location = new Point(250, 75),
                Padding = new Padding(10),
                Size = new Size(520, 90)
            };
            Controls.Add(labelWelcome);
            labelWelcome.BringToFront();
            RefreshWelcome();
        }

        private void RefreshWelcome()
        {
            if (!Session.IsLoggedIn || labelWelcome == null) return;

            int pending = 0;
            UiHelper.Run(() => { pending = requests.PendingReceivedCount(Session.Current.ClientID); });

            labelWelcome.Text = "Welcome, " + Session.Current.FullName + "!" + Environment.NewLine +
                "Package: " + Session.Current.PackageName + Environment.NewLine +
                (pending > 0
                    ? "You have " + pending + " new request(s). Open MY REQUESTS to answer."
                    : "No new requests. Use SEARCH to find a match.");
        }

        // Opens a page on top of Home, then refreshes Home when it closes.
        // (Home itself is a dialog, so it must not be hidden: hiding a dialog closes it.)
        private void OpenPage(Form page)
        {
            using (page)
            {
                page.ShowDialog(this);
            }
            RefreshWelcome();
        }

        // HOME
        private void button1_Click(object sender, EventArgs e)
        {
            RefreshWelcome();
        }

        // PROFILE
        private void button2_Click(object sender, EventArgs e)
        {
            OpenPage(new PROFILE());
        }

        // SEARCH
        private void button3_Click(object sender, EventArgs e)
        {
            OpenPage(new SEARCH());
        }

        // OUR PACKAGES
        private void button4_Click(object sender, EventArgs e)
        {
            OpenPage(new PACKAGES());
        }

        // CONTACT US
        private void button5_Click(object sender, EventArgs e)
        {
            OpenPage(new CONTACT());
        }

        // LOGOUT
        private void button6_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Do you want to log out?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes) Close();
        }

        // MY REQUESTS
        private void button7_Click(object sender, EventArgs e)
        {
            OpenPage(new REQUESTED());
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
        }
    }
}
