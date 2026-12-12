using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace MarriageBureauManagementSystem_OOP
{
    public partial class PACKAGES : Form
    {
        private readonly PackageRepository packages = new PackageRepository();
        private readonly ClientRepository clients = new ClientRepository();

        public PACKAGES()
        {
            InitializeComponent();
        }

        private void PACKAGES_Load(object sender, EventArgs e)
        {
            UiHelper.StyleGrid(gridPackages);
            LoadPackages();
        }

        private void LoadPackages()
        {
            List<Package> list = null;
            if (!UiHelper.Run(() => { list = packages.GetAll(); })) return;

            DataTable table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Package");
            table.Columns.Add("Price");
            table.Columns.Add("Duration");
            table.Columns.Add("Requests / month");
            table.Columns.Add("Features");
            foreach (Package p in list)
            {
                table.Rows.Add(p.PackageID, p.Name, p.PriceText, p.DurationText, p.LimitText, p.Features);
            }
            UiHelper.Bind(gridPackages, table);
            gridPackages.Columns["Features"].FillWeight = 250;

            labelCurrent.Text = "Your current package: " + Session.Current.PackageName;
        }

        private void buttonSubscribe_Click(object sender, EventArgs e)
        {
            int? packageId = UiHelper.SelectedId(gridPackages);
            if (!packageId.HasValue)
            {
                UiHelper.ShowError(labelStatus, "Please select a package first.");
                return;
            }

            if (packageId.Value == Session.Current.PackageID)
            {
                UiHelper.ShowError(labelStatus, "You already have this package.");
                return;
            }

            string name = Convert.ToString(gridPackages.CurrentRow.Cells["Package"].Value);
            DialogResult answer = MessageBox.Show("Switch to the " + name + " package?", "Change package",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            Client updated = null;
            bool ok = UiHelper.Run(() =>
            {
                packages.Subscribe(Session.Current.ClientID, packageId.Value);
                updated = clients.GetById(Session.Current.ClientID);
            });
            if (!ok || updated == null) return;

            Session.Start(updated);
            LoadPackages();
            UiHelper.ShowSuccess(labelStatus, "You are now on the " + name + " package.");
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
