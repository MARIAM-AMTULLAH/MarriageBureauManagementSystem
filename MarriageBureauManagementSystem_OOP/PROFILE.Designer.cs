namespace MarriageBureauManagementSystem_OOP
{
    partial class PROFILE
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
            this.panelInfo = new System.Windows.Forms.Panel();
            this.labelInfoTitle = new System.Windows.Forms.Label();
            this.labelInfo = new System.Windows.Forms.Label();
            this.labelCity = new System.Windows.Forms.Label();
            this.comboCity = new System.Windows.Forms.ComboBox();
            this.labelPhone = new System.Windows.Forms.Label();
            this.textPhone = new System.Windows.Forms.TextBox();
            this.labelEmail = new System.Windows.Forms.Label();
            this.textEmail = new System.Windows.Forms.TextBox();
            this.labelEducation = new System.Windows.Forms.Label();
            this.comboEducation = new System.Windows.Forms.ComboBox();
            this.labelProfession = new System.Windows.Forms.Label();
            this.textProfession = new System.Windows.Forms.TextBox();
            this.labelMarital = new System.Windows.Forms.Label();
            this.comboMarital = new System.Windows.Forms.ComboBox();
            this.labelAbout = new System.Windows.Forms.Label();
            this.textAbout = new System.Windows.Forms.TextBox();
            this.labelStatus = new System.Windows.Forms.Label();
            this.buttonSave = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.panelInfo.SuspendLayout();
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
            this.labelTitle.Text = "MY PROFILE";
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
            // panelInfo
            // 
            this.panelInfo.Controls.Add(this.labelInfoTitle);
            this.panelInfo.Controls.Add(this.labelInfo);
            this.panelInfo.BackColor = System.Drawing.Color.MistyRose;
            this.panelInfo.Location = new System.Drawing.Point(30, 75);
            this.panelInfo.Size = new System.Drawing.Size(310, 230);
            this.panelInfo.Name = "panelInfo";
            // 
            // labelInfoTitle
            // 
            this.labelInfoTitle.AutoSize = true;
            this.labelInfoTitle.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelInfoTitle.Location = new System.Drawing.Point(15, 12);
            this.labelInfoTitle.Text = "Account";
            this.labelInfoTitle.Name = "labelInfoTitle";
            // 
            // labelInfo
            // 
            this.labelInfo.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelInfo.Location = new System.Drawing.Point(15, 45);
            this.labelInfo.AutoSize = false;
            this.labelInfo.Size = new System.Drawing.Size(280, 170);
            this.labelInfo.Text = "";
            this.labelInfo.Name = "labelInfo";
            // 
            // labelCity
            // 
            this.labelCity.AutoSize = true;
            this.labelCity.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCity.Location = new System.Drawing.Point(370, 78);
            this.labelCity.Text = "City";
            this.labelCity.Name = "labelCity";
            // 
            // comboCity
            // 
            this.comboCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboCity.FormattingEnabled = true;
            this.comboCity.Location = new System.Drawing.Point(510, 75);
            this.comboCity.Size = new System.Drawing.Size(260, 24);
            this.comboCity.TabIndex = 2;
            this.comboCity.Name = "comboCity";
            // 
            // labelPhone
            // 
            this.labelPhone.AutoSize = true;
            this.labelPhone.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPhone.Location = new System.Drawing.Point(370, 113);
            this.labelPhone.Text = "Phone";
            this.labelPhone.Name = "labelPhone";
            // 
            // textPhone
            // 
            this.textPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textPhone.Location = new System.Drawing.Point(510, 110);
            this.textPhone.Size = new System.Drawing.Size(260, 22);
            this.textPhone.MaxLength = 11;
            this.textPhone.TabIndex = 3;
            this.textPhone.Name = "textPhone";
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEmail.Location = new System.Drawing.Point(370, 148);
            this.labelEmail.Text = "Email";
            this.labelEmail.Name = "labelEmail";
            // 
            // textEmail
            // 
            this.textEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEmail.Location = new System.Drawing.Point(510, 145);
            this.textEmail.Size = new System.Drawing.Size(260, 22);
            this.textEmail.MaxLength = 150;
            this.textEmail.TabIndex = 4;
            this.textEmail.Name = "textEmail";
            // 
            // labelEducation
            // 
            this.labelEducation.AutoSize = true;
            this.labelEducation.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEducation.Location = new System.Drawing.Point(370, 183);
            this.labelEducation.Text = "Education";
            this.labelEducation.Name = "labelEducation";
            // 
            // comboEducation
            // 
            this.comboEducation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboEducation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboEducation.FormattingEnabled = true;
            this.comboEducation.Location = new System.Drawing.Point(510, 180);
            this.comboEducation.Size = new System.Drawing.Size(260, 24);
            this.comboEducation.TabIndex = 5;
            this.comboEducation.Name = "comboEducation";
            // 
            // labelProfession
            // 
            this.labelProfession.AutoSize = true;
            this.labelProfession.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelProfession.Location = new System.Drawing.Point(370, 218);
            this.labelProfession.Text = "Profession";
            this.labelProfession.Name = "labelProfession";
            // 
            // textProfession
            // 
            this.textProfession.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textProfession.Location = new System.Drawing.Point(510, 215);
            this.textProfession.Size = new System.Drawing.Size(260, 22);
            this.textProfession.MaxLength = 100;
            this.textProfession.TabIndex = 6;
            this.textProfession.Name = "textProfession";
            // 
            // labelMarital
            // 
            this.labelMarital.AutoSize = true;
            this.labelMarital.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMarital.Location = new System.Drawing.Point(370, 253);
            this.labelMarital.Text = "Marital status";
            this.labelMarital.Name = "labelMarital";
            // 
            // comboMarital
            // 
            this.comboMarital.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboMarital.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboMarital.FormattingEnabled = true;
            this.comboMarital.Location = new System.Drawing.Point(510, 250);
            this.comboMarital.Size = new System.Drawing.Size(260, 24);
            this.comboMarital.TabIndex = 7;
            this.comboMarital.Name = "comboMarital";
            // 
            // labelAbout
            // 
            this.labelAbout.AutoSize = true;
            this.labelAbout.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAbout.Location = new System.Drawing.Point(370, 288);
            this.labelAbout.Text = "About me";
            this.labelAbout.Name = "labelAbout";
            // 
            // textAbout
            // 
            this.textAbout.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textAbout.Location = new System.Drawing.Point(510, 285);
            this.textAbout.Multiline = true;
            this.textAbout.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textAbout.Size = new System.Drawing.Size(260, 70);
            this.textAbout.MaxLength = 500;
            this.textAbout.TabIndex = 8;
            this.textAbout.Name = "textAbout";
            // 
            // labelStatus
            // 
            this.labelStatus.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStatus.Location = new System.Drawing.Point(30, 375);
            this.labelStatus.AutoSize = false;
            this.labelStatus.Size = new System.Drawing.Size(460, 36);
            this.labelStatus.Text = "";
            this.labelStatus.Name = "labelStatus";
            // 
            // buttonSave
            // 
            this.buttonSave.BackColor = System.Drawing.Color.Black;
            this.buttonSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSave.ForeColor = System.Drawing.Color.White;
            this.buttonSave.Location = new System.Drawing.Point(610, 370);
            this.buttonSave.Size = new System.Drawing.Size(160, 38);
            this.buttonSave.TabIndex = 9;
            this.buttonSave.Text = "SAVE CHANGES";
            this.buttonSave.UseVisualStyleBackColor = false;
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // PROFILE
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.textAbout);
            this.Controls.Add(this.labelAbout);
            this.Controls.Add(this.comboMarital);
            this.Controls.Add(this.labelMarital);
            this.Controls.Add(this.textProfession);
            this.Controls.Add(this.labelProfession);
            this.Controls.Add(this.comboEducation);
            this.Controls.Add(this.labelEducation);
            this.Controls.Add(this.textEmail);
            this.Controls.Add(this.labelEmail);
            this.Controls.Add(this.textPhone);
            this.Controls.Add(this.labelPhone);
            this.Controls.Add(this.comboCity);
            this.Controls.Add(this.labelCity);
            this.Controls.Add(this.panelInfo);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PROFILE";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PROFILE";
            this.Load += new System.EventHandler(this.PROFILE_Load);
            this.panelInfo.ResumeLayout(false);
            this.panelInfo.PerformLayout();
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
        private System.Windows.Forms.Panel panelInfo;
        private System.Windows.Forms.Label labelInfoTitle;
        private System.Windows.Forms.Label labelInfo;
        private System.Windows.Forms.Label labelCity;
        private System.Windows.Forms.ComboBox comboCity;
        private System.Windows.Forms.Label labelPhone;
        private System.Windows.Forms.TextBox textPhone;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.TextBox textEmail;
        private System.Windows.Forms.Label labelEducation;
        private System.Windows.Forms.ComboBox comboEducation;
        private System.Windows.Forms.Label labelProfession;
        private System.Windows.Forms.TextBox textProfession;
        private System.Windows.Forms.Label labelMarital;
        private System.Windows.Forms.ComboBox comboMarital;
        private System.Windows.Forms.Label labelAbout;
        private System.Windows.Forms.TextBox textAbout;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.Button buttonSave;
    }
}
