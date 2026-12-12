using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace MarriageBureauManagementSystem_OOP
{
    public partial class SEARCH : Form
    {
        private const string Any = "Any";
        private readonly ClientRepository clients = new ClientRepository();
        private readonly RequestRepository requests = new RequestRepository();

        public SEARCH()
        {
            InitializeComponent();
        }

        private void SEARCH_Load(object sender, EventArgs e)
        {
            UiHelper.StyleGrid(gridResults);
            UiHelper.FillCombo(comboGender, Lookups.Genders, Any);
            UiHelper.FillCombo(comboCity, Lookups.Cities, Any);
            UiHelper.FillCombo(comboEducation, Education.Names(), Any);

            // Default: show members of the opposite gender
            string opposite = Session.Current.Gender == "Male" ? "Female" : "Male";
            UiHelper.Select(comboGender, opposite);
            comboCity.SelectedIndex = 0;
            comboEducation.SelectedIndex = 0;

            ShowRemaining();
            RunSearch();
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            RunSearch();
        }

        private void RunSearch()
        {
            labelStatus.Text = "";
            int minAge = (int)numericAgeFrom.Value;
            int maxAge = (int)numericAgeTo.Value;

            string error = Validator.AgeRange(minAge, maxAge);
            if (error != null)
            {
                UiHelper.ShowError(labelStatus, error);
                return;
            }

            List<Client> results = null;
            bool ok = UiHelper.Run(() =>
            {
                results = clients.Search(Session.Current.ClientID, Filter(comboGender), minAge, maxAge,
                    Filter(comboCity), Filter(comboEducation));
            });
            if (!ok) return;

            DataTable table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Name");
            table.Columns.Add("Age", typeof(int));
            table.Columns.Add("City");
            table.Columns.Add("Education");
            table.Columns.Add("Profession");
            table.Columns.Add("Marital status");
            foreach (Client c in results)
            {
                table.Rows.Add(c.ClientID, c.FullName, c.Age, c.City, c.Education, c.Profession, c.MaritalStatus);
            }
            UiHelper.Bind(gridResults, table);

            if (results.Count == 0)
                UiHelper.ShowError(labelStatus, "No members match these filters. Try a wider age range or 'Any' city.");
            else
                UiHelper.ShowSuccess(labelStatus, results.Count + " member(s) found. Select one and click SEND REQUEST.");
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            int? receiverId = UiHelper.SelectedId(gridResults);
            if (!receiverId.HasValue)
            {
                UiHelper.ShowError(labelStatus, "Please select a member from the list first.");
                return;
            }

            string name = Convert.ToString(gridResults.CurrentRow.Cells["Name"].Value);
            string result = null;
            bool ok = UiHelper.Run(() =>
            {
                result = requests.Send(Session.Current.ClientID, receiverId.Value, textMessage.Text);
            });
            if (!ok) return;

            if (result != null)
            {
                UiHelper.ShowError(labelStatus, result);
            }
            else
            {
                UiHelper.ShowSuccess(labelStatus, "Request sent to " + name + ". You can follow it in 'My Requests'.");
                textMessage.Clear();
                ShowRemaining();
            }
        }

        private void ShowRemaining()
        {
            int? remaining = null;
            if (UiHelper.Run(() => { remaining = requests.RemainingThisMonth(Session.Current.ClientID); }))
            {
                labelRemaining.Text = remaining.HasValue
                    ? "Requests left this month: " + remaining.Value + " (" + Session.Current.PackageName + " package)"
                    : "Unlimited requests (" + Session.Current.PackageName + " package)";
            }
        }

        private static string Filter(ComboBox combo)
        {
            string value = combo.SelectedItem as string;
            return value == null || value == Any ? null : value;
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
