namespace MarriageBureauManagementSystem_OOP
{
    partial class PACKAGES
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
            this.labelCurrent = new System.Windows.Forms.Label();
            this.gridPackages = new System.Windows.Forms.DataGridView();
            this.labelNote = new System.Windows.Forms.Label();
            this.buttonSubscribe = new System.Windows.Forms.Button();
            this.labelStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridPackages)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.panelFooter.SuspendLayout();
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
            this.labelTitle.Text = "OUR PACKAGES";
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
            // labelCurrent
            // 
            this.labelCurrent.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCurrent.Location = new System.Drawing.Point(20, 72);
            this.labelCurrent.AutoSize = false;
            this.labelCurrent.Size = new System.Drawing.Size(760, 24);
            this.labelCurrent.Text = "";
            this.labelCurrent.Name = "labelCurrent";
            // 
            // gridPackages
            // 
            this.gridPackages.BackgroundColor = System.Drawing.Color.White;
            this.gridPackages.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridPackages.Location = new System.Drawing.Point(20, 105);
            this.gridPackages.Size = new System.Drawing.Size(760, 200);
            this.gridPackages.TabIndex = 2;
            this.gridPackages.Name = "gridPackages";
            // 
            // labelNote
            // 
            this.labelNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNote.Location = new System.Drawing.Point(20, 318);
            this.labelNote.AutoSize = false;
            this.labelNote.Size = new System.Drawing.Size(540, 36);
            this.labelNote.ForeColor = System.Drawing.Color.DimGray;
            this.labelNote.Text = "Choosing a package updates your account straight away. Payment is made at the bureau office.";
            this.labelNote.Name = "labelNote";
            // 
            // buttonSubscribe
            // 
            this.buttonSubscribe.BackColor = System.Drawing.Color.Black;
            this.buttonSubscribe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSubscribe.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSubscribe.ForeColor = System.Drawing.Color.White;
            this.buttonSubscribe.Location = new System.Drawing.Point(580, 315);
            this.buttonSubscribe.Size = new System.Drawing.Size(200, 38);
            this.buttonSubscribe.TabIndex = 3;
            this.buttonSubscribe.Text = "CHOOSE THIS PACKAGE";
            this.buttonSubscribe.UseVisualStyleBackColor = false;
            this.buttonSubscribe.Name = "buttonSubscribe";
            this.buttonSubscribe.Click += new System.EventHandler(this.buttonSubscribe_Click);
            // 
            // labelStatus
            // 
            this.labelStatus.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStatus.Location = new System.Drawing.Point(20, 368);
            this.labelStatus.AutoSize = false;
            this.labelStatus.Size = new System.Drawing.Size(760, 40);
            this.labelStatus.Text = "";
            this.labelStatus.Name = "labelStatus";
            // 
            // PACKAGES
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.buttonSubscribe);
            this.Controls.Add(this.labelNote);
            this.Controls.Add(this.gridPackages);
            this.Controls.Add(this.labelCurrent);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PACKAGES";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PACKAGES";
            this.Load += new System.EventHandler(this.PACKAGES_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridPackages)).EndInit();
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
        private System.Windows.Forms.Label labelCurrent;
        private System.Windows.Forms.DataGridView gridPackages;
        private System.Windows.Forms.Label labelNote;
        private System.Windows.Forms.Button buttonSubscribe;
        private System.Windows.Forms.Label labelStatus;
    }
}
