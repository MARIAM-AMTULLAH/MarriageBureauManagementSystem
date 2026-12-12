namespace MarriageBureauManagementSystem_OOP
{
    partial class REQUESTED
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.buttonBack = new System.Windows.Forms.Button();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.labelFooter = new System.Windows.Forms.Label();
            this.tabRequests = new System.Windows.Forms.TabControl();
            this.tabReceived = new System.Windows.Forms.TabPage();
            this.tabSent = new System.Windows.Forms.TabPage();
            this.gridReceived = new System.Windows.Forms.DataGridView();
            this.gridSent = new System.Windows.Forms.DataGridView();
            this.buttonAccept = new System.Windows.Forms.Button();
            this.buttonReject = new System.Windows.Forms.Button();
            this.labelStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridReceived)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSent)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.tabRequests.SuspendLayout();
            this.tabReceived.SuspendLayout();
            this.tabSent.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.labelTitle);
            this.panelHeader.Controls.Add(this.buttonBack);
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Size = new System.Drawing.Size(800, 56);
            this.panelHeader.Name = "panelHeader";
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelTitle.Font = new System.Drawing.Font("Book Antiqua", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.Location = new System.Drawing.Point(20, 15);
            this.labelTitle.Text = "MY REQUESTS";
            this.labelTitle.Name = "labelTitle";
            // 
            // buttonBack
            // 
            this.buttonBack.BackColor = System.Drawing.Color.Black;
            this.buttonBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBack.ForeColor = System.Drawing.Color.White;
            this.buttonBack.Location = new System.Drawing.Point(690, 12);
            this.buttonBack.Size = new System.Drawing.Size(90, 32);
            this.buttonBack.TabIndex = 1;
            this.buttonBack.Text = "BACK";
            this.buttonBack.UseVisualStyleBackColor = false;
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // panelFooter
            // 
            this.panelFooter.Controls.Add(this.labelFooter);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.panelFooter.Location = new System.Drawing.Point(0, 424);
            this.panelFooter.Size = new System.Drawing.Size(800, 26);
            this.panelFooter.Name = "panelFooter";
            // 
            // labelFooter
            // 
            this.labelFooter.AutoSize = true;
            this.labelFooter.Location = new System.Drawing.Point(340, 7);
            this.labelFooter.Text = "MBMS@2024 COPYRIGHT";
            this.labelFooter.Name = "labelFooter";
            // 
            // tabRequests
            // 
            this.tabRequests.Controls.Add(this.tabReceived);
            this.tabRequests.Controls.Add(this.tabSent);
            this.tabRequests.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabRequests.Location = new System.Drawing.Point(20, 68);
            this.tabRequests.SelectedIndex = 0;
            this.tabRequests.Size = new System.Drawing.Size(760, 300);
            this.tabRequests.TabIndex = 2;
            this.tabRequests.Name = "tabRequests";
            this.tabRequests.SelectedIndexChanged += new System.EventHandler(this.tabRequests_SelectedIndexChanged);
            // 
            // tabReceived
            // 
            this.tabReceived.Controls.Add(this.gridReceived);
            this.tabReceived.Location = new System.Drawing.Point(4, 25);
            this.tabReceived.Padding = new System.Windows.Forms.Padding(3);
            this.tabReceived.Size = new System.Drawing.Size(752, 271);
            this.tabReceived.Text = "Received";
            this.tabReceived.UseVisualStyleBackColor = true;
            this.tabReceived.Name = "tabReceived";
            // 
            // tabSent
            // 
            this.tabSent.Controls.Add(this.gridSent);
            this.tabSent.Location = new System.Drawing.Point(4, 25);
            this.tabSent.Padding = new System.Windows.Forms.Padding(3);
            this.tabSent.Size = new System.Drawing.Size(752, 271);
            this.tabSent.Text = "Sent";
            this.tabSent.UseVisualStyleBackColor = true;
            this.tabSent.Name = "tabSent";
            // 
            // gridReceived
            // 
            this.gridReceived.BackgroundColor = System.Drawing.Color.White;
            this.gridReceived.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridReceived.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridReceived.TabIndex = 3;
            this.gridReceived.Name = "gridReceived";
            // 
            // gridSent
            // 
            this.gridSent.BackgroundColor = System.Drawing.Color.White;
            this.gridSent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridSent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSent.TabIndex = 4;
            this.gridSent.Name = "gridSent";
            // 
            // buttonAccept
            // 
            this.buttonAccept.BackColor = System.Drawing.Color.Black;
            this.buttonAccept.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonAccept.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAccept.ForeColor = System.Drawing.Color.White;
            this.buttonAccept.Location = new System.Drawing.Point(20, 376);
            this.buttonAccept.Size = new System.Drawing.Size(120, 34);
            this.buttonAccept.TabIndex = 5;
            this.buttonAccept.Text = "ACCEPT";
            this.buttonAccept.UseVisualStyleBackColor = false;
            this.buttonAccept.Name = "buttonAccept";
            this.buttonAccept.Click += new System.EventHandler(this.buttonAccept_Click);
            // 
            // buttonReject
            // 
            this.buttonReject.BackColor = System.Drawing.Color.Black;
            this.buttonReject.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonReject.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonReject.ForeColor = System.Drawing.Color.White;
            this.buttonReject.Location = new System.Drawing.Point(150, 376);
            this.buttonReject.Size = new System.Drawing.Size(120, 34);
            this.buttonReject.TabIndex = 6;
            this.buttonReject.Text = "REJECT";
            this.buttonReject.UseVisualStyleBackColor = false;
            this.buttonReject.Name = "buttonReject";
            this.buttonReject.Click += new System.EventHandler(this.buttonReject_Click);
            // 
            // labelStatus
            // 
            this.labelStatus.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStatus.Location = new System.Drawing.Point(290, 380);
            this.labelStatus.AutoSize = false;
            this.labelStatus.Size = new System.Drawing.Size(490, 36);
            this.labelStatus.Text = "";
            this.labelStatus.Name = "labelStatus";
            // 
            // REQUESTED
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.buttonReject);
            this.Controls.Add(this.buttonAccept);
            this.Controls.Add(this.tabRequests);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "REQUESTED";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "REQUESTED";
            this.Load += new System.EventHandler(this.REQUESTED_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridReceived)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSent)).EndInit();
            this.tabSent.ResumeLayout(false);
            this.tabSent.PerformLayout();
            this.tabReceived.ResumeLayout(false);
            this.tabReceived.PerformLayout();
            this.tabRequests.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Button buttonBack;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label labelFooter;
        private System.Windows.Forms.TabControl tabRequests;
        private System.Windows.Forms.TabPage tabReceived;
        private System.Windows.Forms.TabPage tabSent;
        private System.Windows.Forms.DataGridView gridReceived;
        private System.Windows.Forms.DataGridView gridSent;
        private System.Windows.Forms.Button buttonAccept;
        private System.Windows.Forms.Button buttonReject;
        private System.Windows.Forms.Label labelStatus;
    }
}
