namespace MarriageBureauManagementSystem_OOP
{
    partial class CONTACT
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
            this.labelSubject = new System.Windows.Forms.Label();
            this.textSubject = new System.Windows.Forms.TextBox();
            this.labelMessage = new System.Windows.Forms.Label();
            this.textMessage = new System.Windows.Forms.TextBox();
            this.labelStatus = new System.Windows.Forms.Label();
            this.buttonSend = new System.Windows.Forms.Button();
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
            this.labelTitle.Text = "CONTACT US";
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
            this.panelInfo.Location = new System.Drawing.Point(30, 80);
            this.panelInfo.Size = new System.Drawing.Size(310, 240);
            this.panelInfo.Name = "panelInfo";
            // 
            // labelInfoTitle
            // 
            this.labelInfoTitle.AutoSize = true;
            this.labelInfoTitle.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelInfoTitle.Location = new System.Drawing.Point(15, 12);
            this.labelInfoTitle.Text = "We are here to help";
            this.labelInfoTitle.Name = "labelInfoTitle";
            // 
            // labelInfo
            // 
            this.labelInfo.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelInfo.Location = new System.Drawing.Point(15, 45);
            this.labelInfo.AutoSize = false;
            this.labelInfo.Size = new System.Drawing.Size(280, 170);
            this.labelInfo.Text = "Questions about your profile, a package or a request? Send us a message. Our team will reply on the phone number or email in your profile.";
            this.labelInfo.Name = "labelInfo";
            // 
            // labelSubject
            // 
            this.labelSubject.AutoSize = true;
            this.labelSubject.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSubject.Location = new System.Drawing.Point(380, 80);
            this.labelSubject.Text = "Subject";
            this.labelSubject.Name = "labelSubject";
            // 
            // textSubject
            // 
            this.textSubject.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textSubject.Location = new System.Drawing.Point(380, 105);
            this.textSubject.Size = new System.Drawing.Size(390, 22);
            this.textSubject.MaxLength = 100;
            this.textSubject.TabIndex = 2;
            this.textSubject.Name = "textSubject";
            // 
            // labelMessage
            // 
            this.labelMessage.AutoSize = true;
            this.labelMessage.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMessage.Location = new System.Drawing.Point(380, 140);
            this.labelMessage.Text = "Message";
            this.labelMessage.Name = "labelMessage";
            // 
            // textMessage
            // 
            this.textMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textMessage.Location = new System.Drawing.Point(380, 165);
            this.textMessage.Multiline = true;
            this.textMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textMessage.Size = new System.Drawing.Size(390, 150);
            this.textMessage.MaxLength = 1000;
            this.textMessage.TabIndex = 3;
            this.textMessage.Name = "textMessage";
            // 
            // labelStatus
            // 
            this.labelStatus.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStatus.Location = new System.Drawing.Point(30, 340);
            this.labelStatus.AutoSize = false;
            this.labelStatus.Size = new System.Drawing.Size(540, 40);
            this.labelStatus.Text = "";
            this.labelStatus.Name = "labelStatus";
            // 
            // buttonSend
            // 
            this.buttonSend.BackColor = System.Drawing.Color.Black;
            this.buttonSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSend.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSend.ForeColor = System.Drawing.Color.White;
            this.buttonSend.Location = new System.Drawing.Point(610, 335);
            this.buttonSend.Size = new System.Drawing.Size(160, 38);
            this.buttonSend.TabIndex = 4;
            this.buttonSend.Text = "SEND MESSAGE";
            this.buttonSend.UseVisualStyleBackColor = false;
            this.buttonSend.Name = "buttonSend";
            this.buttonSend.Click += new System.EventHandler(this.buttonSend_Click);
            // 
            // CONTACT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonSend);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.textMessage);
            this.Controls.Add(this.labelMessage);
            this.Controls.Add(this.textSubject);
            this.Controls.Add(this.labelSubject);
            this.Controls.Add(this.panelInfo);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CONTACT";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CONTACT";
            this.Load += new System.EventHandler(this.CONTACT_Load);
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
        private System.Windows.Forms.Label labelSubject;
        private System.Windows.Forms.TextBox textSubject;
        private System.Windows.Forms.Label labelMessage;
        private System.Windows.Forms.TextBox textMessage;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.Button buttonSend;
    }
}
