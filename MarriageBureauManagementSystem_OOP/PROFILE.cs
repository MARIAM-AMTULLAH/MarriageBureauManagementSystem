using System;
using System.Windows.Forms;

namespace MarriageBureauManagementSystem_OOP
{
    public partial class PROFILE : Form
    {
        private readonly ClientRepository clients = new ClientRepository();
        private Client me;

        public PROFILE()
        {
            InitializeComponent();
        }

        private void PROFILE_Load(object sender, EventArgs e)
        {
            UiHelper.FillCombo(comboCity, Lookups.Cities, null);
            UiHelper.FillCombo(comboEducation, Education.Names(), "Not specified");
            UiHelper.FillCombo(comboMarital, Lookups.MaritalStatuses, null);
            LoadProfile();
        }

        private void LoadProfile()
        {
            UiHelper.Run(() => { me = clients.GetById(Session.Current.ClientID); });
            if (me == null) return;

            labelInfo.Text =
                "Name:  " + me.FullName + Environment.NewLine + Environment.NewLine +
                "Username:  " + me.Username + Environment.NewLine + Environment.NewLine +
                "Gender:  " + me.Gender + Environment.NewLine + Environment.NewLine +
                "Age:  " + me.Age + Environment.NewLine + Environment.NewLine +
                "Package:  " + me.PackageName;

            UiHelper.Select(comboCity, me.City);
            textPhone.Text = me.Phone;
            textEmail.Text = me.Email;
            UiHelper.Select(comboEducation, me.Education);
            textProfession.Text = me.Profession;
            UiHelper.Select(comboMarital, me.MaritalStatus);
            textAbout.Text = me.About;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (me == null) return;

            string error = Validator.Contact(textPhone.Text, textEmail.Text);
            if (error != null)
            {
                UiHelper.ShowError(labelStatus, error);
                return;
            }

            me.City = comboCity.SelectedItem as string;
            me.Phone = textPhone.Text.Trim();
            me.Email = textEmail.Text.Trim();
            me.Education = comboEducation.SelectedIndex <= 0 ? null : comboEducation.SelectedItem as string;
            me.Profession = textProfession.Text.Trim();
            me.MaritalStatus = comboMarital.SelectedItem as string;
            me.About = textAbout.Text.Trim();

            if (UiHelper.Run(() => clients.UpdateProfile(me)))
            {
                Session.Start(me);
                UiHelper.ShowSuccess(labelStatus, "Your profile has been saved.");
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
