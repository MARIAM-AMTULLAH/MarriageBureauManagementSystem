namespace MarriageBureauManagementSystem_OOP
{
    partial class SEARCH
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
            this.labelGender = new System.Windows.Forms.Label();
            this.comboGender = new System.Windows.Forms.ComboBox();
            this.labelAge = new System.Windows.Forms.Label();
            this.numericAgeFrom = new System.Windows.Forms.NumericUpDown();
            this.labelTo = new System.Windows.Forms.Label();
            this.numericAgeTo = new System.Windows.Forms.NumericUpDown();
            this.labelCity = new System.Windows.Forms.Label();
            this.comboCity = new System.Windows.Forms.ComboBox();
            this.labelEducation = new System.Windows.Forms.Label();
            this.comboEducation = new System.Windows.Forms.ComboBox();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.gridResults = new System.Windows.Forms.DataGridView();
            this.labelMessage = new System.Windows.Forms.Label();
            this.textMessage = new System.Windows.Forms.TextBox();
            this.buttonSend = new System.Windows.Forms.Button();
            this.labelRemaining = new System.Windows.Forms.Label();
            this.labelStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericAgeFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericAgeTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).BeginInit();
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
            this.labelTitle.Text = "SEARCH MEMBERS";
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
            // labelGender
            // 
            this.labelGender.AutoSize = true;
            this.labelGender.Font = new System.Drawing.Font("Cambria", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelGender.Location = new System.Drawing.Point(20, 74);
            this.labelGender.Text = "Gender";
            this.labelGender.Name = "labelGender";
            // 
            // comboGender
            // 
            this.comboGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboGender.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboGender.FormattingEnabled = true;
            this.comboGender.Location = new System.Drawing.Point(78, 71);
            this.comboGender.Size = new System.Drawing.Size(85, 24);
            this.comboGender.TabIndex = 2;
            this.comboGender.Name = "comboGender";
            // 
            // labelAge
            // 
            this.labelAge.AutoSize = true;
            this.labelAge.Font = new System.Drawing.Font("Cambria", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAge.Location = new System.Drawing.Point(172, 74);
            this.labelAge.Text = "Age";
            this.labelAge.Name = "labelAge";
            // 
            // numericAgeFrom
            // 
            this.numericAgeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericAgeFrom.Location = new System.Drawing.Point(205, 71);
            this.numericAgeFrom.Maximum = new decimal(new int[] { 80, 0, 0, 0});
            this.numericAgeFrom.Minimum = new decimal(new int[] { 18, 0, 0, 0});
            this.numericAgeFrom.Size = new System.Drawing.Size(48, 22);
            this.numericAgeFrom.TabIndex = 3;
            this.numericAgeFrom.Value = new decimal(new int[] { 18, 0, 0, 0});
            this.numericAgeFrom.Name = "numericAgeFrom";
            // 
            // labelTo
            // 
            this.labelTo.AutoSize = true;
            this.labelTo.Font = new System.Drawing.Font("Cambria", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTo.Location = new System.Drawing.Point(257, 74);
            this.labelTo.Text = "to";
            this.labelTo.Name = "labelTo";
            // 
            // numericAgeTo
            // 
            this.numericAgeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericAgeTo.Location = new System.Drawing.Point(278, 71);
            this.numericAgeTo.Maximum = new decimal(new int[] { 80, 0, 0, 0});
            this.numericAgeTo.Minimum = new decimal(new int[] { 18, 0, 0, 0});
            this.numericAgeTo.Size = new System.Drawing.Size(48, 22);
            this.numericAgeTo.TabIndex = 4;
            this.numericAgeTo.Value = new decimal(new int[] { 40, 0, 0, 0});
            this.numericAgeTo.Name = "numericAgeTo";
            // 
            // labelCity
            // 
            this.labelCity.AutoSize = true;
            this.labelCity.Font = new System.Drawing.Font("Cambria", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCity.Location = new System.Drawing.Point(335, 74);
            this.labelCity.Text = "City";
            this.labelCity.Name = "labelCity";
            // 
            // comboCity
            // 
            this.comboCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboCity.FormattingEnabled = true;
            this.comboCity.Location = new System.Drawing.Point(368, 71);
            this.comboCity.Size = new System.Drawing.Size(105, 24);
            this.comboCity.TabIndex = 5;
            this.comboCity.Name = "comboCity";
            // 
            // labelEducation
            // 
            this.labelEducation.AutoSize = true;
            this.labelEducation.Font = new System.Drawing.Font("Cambria", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEducation.Location = new System.Drawing.Point(482, 74);
            this.labelEducation.Text = "Education";
            this.labelEducation.Name = "labelEducation";
            // 
            // comboEducation
            // 
            this.comboEducation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboEducation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboEducation.FormattingEnabled = true;
            this.comboEducation.Location = new System.Drawing.Point(552, 71);
            this.comboEducation.Size = new System.Drawing.Size(110, 24);
            this.comboEducation.TabIndex = 6;
            this.comboEducation.Name = "comboEducation";
            // 
            // buttonSearch
            // 
            this.buttonSearch.BackColor = System.Drawing.Color.Black;
            this.buttonSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSearch.ForeColor = System.Drawing.Color.White;
            this.buttonSearch.Location = new System.Drawing.Point(675, 68);
            this.buttonSearch.Size = new System.Drawing.Size(105, 30);
            this.buttonSearch.TabIndex = 7;
            this.buttonSearch.Text = "SEARCH";
            this.buttonSearch.UseVisualStyleBackColor = false;
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click);
            // 
            // gridResults
            // 
            this.gridResults.BackgroundColor = System.Drawing.Color.White;
            this.gridResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridResults.Location = new System.Drawing.Point(20, 108);
            this.gridResults.Size = new System.Drawing.Size(760, 205);
            this.gridResults.TabIndex = 8;
            this.gridResults.Name = "gridResults";
            // 
            // labelMessage
            // 
            this.labelMessage.AutoSize = true;
            this.labelMessage.Font = new System.Drawing.Font("Cambria", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMessage.Location = new System.Drawing.Point(20, 327);
            this.labelMessage.Text = "Message (optional)";
            this.labelMessage.Name = "labelMessage";
            // 
            // textMessage
            // 
            this.textMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textMessage.Location = new System.Drawing.Point(150, 324);
            this.textMessage.Size = new System.Drawing.Size(430, 22);
            this.textMessage.MaxLength = 300;
            this.textMessage.TabIndex = 9;
            this.textMessage.Name = "textMessage";
            // 
            // buttonSend
            // 
            this.buttonSend.BackColor = System.Drawing.Color.Black;
            this.buttonSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSend.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSend.ForeColor = System.Drawing.Color.White;
            this.buttonSend.Location = new System.Drawing.Point(600, 319);
            this.buttonSend.Size = new System.Drawing.Size(180, 34);
            this.buttonSend.TabIndex = 10;
            this.buttonSend.Text = "SEND REQUEST";
            this.buttonSend.UseVisualStyleBackColor = false;
            this.buttonSend.Name = "buttonSend";
            this.buttonSend.Click += new System.EventHandler(this.buttonSend_Click);
            // 
            // labelRemaining
            // 
            this.labelRemaining.Font = new System.Drawing.Font("Cambria", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRemaining.Location = new System.Drawing.Point(20, 360);
            this.labelRemaining.AutoSize = false;
            this.labelRemaining.Size = new System.Drawing.Size(760, 22);
            this.labelRemaining.ForeColor = System.Drawing.Color.DimGray;
            this.labelRemaining.Text = "";
            this.labelRemaining.Name = "labelRemaining";
            // 
            // labelStatus
            // 
            this.labelStatus.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStatus.Location = new System.Drawing.Point(20, 385);
            this.labelStatus.AutoSize = false;
            this.labelStatus.Size = new System.Drawing.Size(760, 34);
            this.labelStatus.Text = "";
            this.labelStatus.Name = "labelStatus";
            // 
            // SEARCH
            // 
            this.AcceptButton = this.buttonSearch;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.labelRemaining);
            this.Controls.Add(this.buttonSend);
            this.Controls.Add(this.textMessage);
            this.Controls.Add(this.labelMessage);
            this.Controls.Add(this.gridResults);
            this.Controls.Add(this.buttonSearch);
            this.Controls.Add(this.comboEducation);
            this.Controls.Add(this.labelEducation);
            this.Controls.Add(this.comboCity);
            this.Controls.Add(this.labelCity);
            this.Controls.Add(this.numericAgeTo);
            this.Controls.Add(this.labelTo);
            this.Controls.Add(this.numericAgeFrom);
            this.Controls.Add(this.labelAge);
            this.Controls.Add(this.comboGender);
            this.Controls.Add(this.labelGender);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SEARCH";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SEARCH";
            this.Load += new System.EventHandler(this.SEARCH_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericAgeFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericAgeTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).EndInit();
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
        private System.Windows.Forms.Label labelGender;
        private System.Windows.Forms.ComboBox comboGender;
        private System.Windows.Forms.Label labelAge;
        private System.Windows.Forms.NumericUpDown numericAgeFrom;
        private System.Windows.Forms.Label labelTo;
        private System.Windows.Forms.NumericUpDown numericAgeTo;
        private System.Windows.Forms.Label labelCity;
        private System.Windows.Forms.ComboBox comboCity;
        private System.Windows.Forms.Label labelEducation;
        private System.Windows.Forms.ComboBox comboEducation;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.DataGridView gridResults;
        private System.Windows.Forms.Label labelMessage;
        private System.Windows.Forms.TextBox textMessage;
        private System.Windows.Forms.Button buttonSend;
        private System.Windows.Forms.Label labelRemaining;
        private System.Windows.Forms.Label labelStatus;
    }
}
