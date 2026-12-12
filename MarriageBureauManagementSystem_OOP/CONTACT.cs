using System;
using System.Windows.Forms;

namespace MarriageBureauManagementSystem_OOP
{
    public partial class CONTACT : Form
    {
        private readonly ContactRepository contacts = new ContactRepository();

        public CONTACT()
        {
            InitializeComponent();
        }

        private void CONTACT_Load(object sender, EventArgs e)
        {
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textSubject.Text) || string.IsNullOrWhiteSpace(textMessage.Text))
            {
                UiHelper.ShowError(labelStatus, "Please enter both a subject and a message.");
                return;
            }

            if (UiHelper.Run(() => contacts.Save(Session.Current.ClientID, textSubject.Text, textMessage.Text)))
            {
                textSubject.Clear();
                textMessage.Clear();
                UiHelper.ShowSuccess(labelStatus, "Thank you! Your message has been sent to the bureau.");
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
