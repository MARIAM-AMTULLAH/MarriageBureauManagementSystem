using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace MarriageBureauManagementSystem_OOP
{
    public partial class REQUESTED : Form
    {
        private readonly RequestRepository requests = new RequestRepository();

        public REQUESTED()
        {
            InitializeComponent();
        }

        private void REQUESTED_Load(object sender, EventArgs e)
        {
            UiHelper.StyleGrid(gridReceived);
            UiHelper.StyleGrid(gridSent);
            gridReceived.SelectionChanged += new EventHandler(gridReceived_SelectionChanged);
            LoadRequests();
        }

        private void LoadRequests()
        {
            List<MatchRequest> received = null;
            List<MatchRequest> sent = null;
            bool ok = UiHelper.Run(() =>
            {
                received = requests.Received(Session.Current.ClientID);
                sent = requests.Sent(Session.Current.ClientID);
            });
            if (!ok) return;

            UiHelper.Bind(gridReceived, ToTable(received, "From"));
            UiHelper.Bind(gridSent, ToTable(sent, "To"));

            int pending = 0;
            foreach (MatchRequest r in received) if (r.IsPending) pending++;
            tabReceived.Text = pending > 0 ? "Received (" + pending + " new)" : "Received";
            tabSent.Text = "Sent (" + sent.Count + ")";

            UpdateButtons();
        }

        // Phone numbers appear only for accepted requests (the repository returns
        // null otherwise), so members share contact details only by mutual consent.
        private static DataTable ToTable(List<MatchRequest> list, string personColumn)
        {
            DataTable table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add(personColumn);
            table.Columns.Add("Age", typeof(int));
            table.Columns.Add("City");
            table.Columns.Add("Message");
            table.Columns.Add("Status");
            table.Columns.Add("Phone");
            table.Columns.Add("Date");
            foreach (MatchRequest r in list)
            {
                table.Rows.Add(r.RequestID, r.OtherName, r.OtherAge, r.OtherCity, r.Message, r.Status,
                    r.OtherPhone ?? "Shared after acceptance", r.SentAt.ToString("dd MMM yyyy"));
            }
            return table;
        }

        private void Respond(bool accept)
        {
            int? requestId = UiHelper.SelectedId(gridReceived);
            if (!requestId.HasValue) return;

            bool updated = false;
            if (!UiHelper.Run(() => { updated = requests.Respond(requestId.Value, Session.Current.ClientID, accept); })) return;

            LoadRequests();
            if (!updated)
                UiHelper.ShowError(labelStatus, "This request has already been answered.");
            else if (accept)
                UiHelper.ShowSuccess(labelStatus, "Request accepted. You can now see each other's phone numbers.");
            else
                UiHelper.ShowSuccess(labelStatus, "Request rejected.");
        }

        private void buttonAccept_Click(object sender, EventArgs e)
        {
            Respond(true);
        }

        private void buttonReject_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Reject this request? This cannot be undone.", "Reject request",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes) Respond(false);
        }

        private void tabRequests_SelectedIndexChanged(object sender, EventArgs e)
        {
            labelStatus.Text = "";
            UpdateButtons();
        }

        private void gridReceived_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        // Accept/Reject only make sense for a pending request on the Received tab.
        private void UpdateButtons()
        {
            bool canAnswer = tabRequests.SelectedTab == tabReceived
                && gridReceived.CurrentRow != null
                && Convert.ToString(gridReceived.CurrentRow.Cells["Status"].Value) == RequestStatus.Pending;
            buttonAccept.Enabled = canAnswer;
            buttonReject.Enabled = canAnswer;
            buttonAccept.Visible = tabRequests.SelectedTab == tabReceived;
            buttonReject.Visible = tabRequests.SelectedTab == tabReceived;
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
