using System;
using System.Windows.Forms;

namespace MarriageBureauManagementSystem_OOP
{
    public partial class REGISTER : Form
    {
        public static REGISTER instance;
        private readonly ClientRepository clients = new ClientRepository();

        public REGISTER()
        {
            InitializeComponent();
            instance = this;
        }

        private void REGISTER_Load(object sender, EventArgs e)
        {
            UiHelper.FillCombo(comboGender, Lookups.Genders, null);
            UiHelper.FillCombo(comboCity, Lookups.Cities, null);
            comboGender.SelectedIndex = -1;
            comboCity.SelectedIndex = -1;

            // Members must be 18 or older
            dateDob.MaxDate = DateTime.Today.AddYears(-Validator.MinimumAge);
            dateDob.MinDate = DateTime.Today.AddYears(-80);
            dateDob.Value = DateTime.Today.AddYears(-22);
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            labelError.Text = "";

            string gender = comboGender.SelectedItem as string;
            string city = comboCity.SelectedItem as string;

            string error = Validator.Registration(textFullName.Text, textUsername.Text, textPassword.Text,
                textConfirm.Text, gender, dateDob.Value.Date, city, textPhone.Text, textEmail.Text);
            if (error != null)
            {
                UiHelper.ShowError(labelError, error);
                return;
            }

            Client client = new Client
            {
                FullName = textFullName.Text,
                Username = textUsername.Text.Trim(),
                Gender = gender,
                DateOfBirth = dateDob.Value.Date,
                City = city,
                Phone = textPhone.Text.Trim(),
                Email = textEmail.Text.Trim()
            };

            bool taken = false;
            bool ok = UiHelper.Run(() =>
            {
                if (clients.UsernameExists(client.Username))
                {
                    taken = true;
                    return;
                }
                clients.Register(client, textPassword.Text);
            });

            if (!ok) return;
            if (taken)
            {
                UiHelper.ShowError(labelError, "This username is already taken. Please choose another one.");
                return;
            }

            MessageBox.Show("Your account has been created. You can now log in.", "Welcome",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
