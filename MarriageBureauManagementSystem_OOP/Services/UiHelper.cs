using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace MarriageBureauManagementSystem_OOP
{
    /// <summary>
    /// Small helpers shared by all screens: database error handling,
    /// status messages and table styling.
    /// </summary>
    internal static class UiHelper
    {
        public static readonly Color Pink = Color.FromArgb(255, 128, 128);
        public static readonly Color Success = Color.ForestGreen;
        public static readonly Color Error = Color.Firebrick;

        /// <summary>
        /// Runs a database action and shows a friendly message if SQL Server
        /// cannot be reached. Returns true if the action succeeded.
        /// </summary>
        public static bool Run(Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Could not complete the request because of a database error:\n\n" + ex.Message +
                    "\n\nCheck that SQL Server is running and that the connection string in App.config is correct.",
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Configuration error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static void ShowError(Label label, string message)
        {
            label.ForeColor = Error;
            label.Text = message;
        }

        public static void ShowSuccess(Label label, string message)
        {
            label.ForeColor = Success;
            label.Text = message;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = Pink;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        /// <summary>
        /// Shows a table in the grid and hides the "ID" column used to
        /// remember which row is which.
        /// </summary>
        public static void Bind(DataGridView grid, DataTable table)
        {
            grid.DataSource = table;
            if (grid.Columns.Contains("ID")) grid.Columns["ID"].Visible = false;
        }

        /// <summary>Returns the hidden ID of the selected row, or null.</summary>
        public static int? SelectedId(DataGridView grid)
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains("ID")) return null;
            object value = grid.CurrentRow.Cells["ID"].Value;
            if (value == null || value == DBNull.Value) return null;
            return Convert.ToInt32(value);
        }

        public static void FillCombo(ComboBox combo, string[] items, string firstItem)
        {
            combo.Items.Clear();
            if (firstItem != null) combo.Items.Add(firstItem);
            combo.Items.AddRange(items);
        }

        /// <summary>Selects the item if it exists, otherwise the first item.</summary>
        public static void Select(ComboBox combo, string value)
        {
            int index = value == null ? -1 : combo.Items.IndexOf(value);
            combo.SelectedIndex = index >= 0 ? index : (combo.Items.Count > 0 ? 0 : -1);
        }
    }
}
