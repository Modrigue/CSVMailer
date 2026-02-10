namespace CSVMailer
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonOpenList = new System.Windows.Forms.Button();
            this.buttonPrepareEmails = new System.Windows.Forms.Button();
            this.comboBoxLanguage = new System.Windows.Forms.ComboBox();
            this.dataGridViewRecipients = new System.Windows.Forms.DataGridView();
            this.ColumnName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnCity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnWebsite = new System.Windows.Forms.DataGridViewLinkColumn();
            this.ColumnPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnEmail = new System.Windows.Forms.DataGridViewLinkColumn();
            this.ColumnAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRecipients)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonOpenList
            // 
            this.buttonOpenList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonOpenList.Location = new System.Drawing.Point(139, 11);
            this.buttonOpenList.Name = "buttonOpenList";
            this.buttonOpenList.Size = new System.Drawing.Size(100, 23);
            this.buttonOpenList.TabIndex = 2;
            this.buttonOpenList.Text = "Open list";
            this.buttonOpenList.UseVisualStyleBackColor = true;
            this.buttonOpenList.Click += new System.EventHandler(this.buttonOpenList_Click);
            // 
            // buttonPrepareEmails
            // 
            this.buttonPrepareEmails.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.buttonPrepareEmails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonPrepareEmails.Enabled = false;
            this.buttonPrepareEmails.Location = new System.Drawing.Point(444, 600);
            this.buttonPrepareEmails.Name = "buttonPrepareEmails";
            this.buttonPrepareEmails.Size = new System.Drawing.Size(120, 30);
            this.buttonPrepareEmails.TabIndex = 0;
            this.buttonPrepareEmails.Text = "Prepare email(s)";
            this.buttonPrepareEmails.UseVisualStyleBackColor = true;
            this.buttonPrepareEmails.Click += new System.EventHandler(this.buttonPrepareEmails_Click);
            // 
            // comboBoxLanguage
            // 
            this.comboBoxLanguage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.comboBoxLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxLanguage.FormattingEnabled = true;
            this.comboBoxLanguage.Location = new System.Drawing.Point(12, 12);
            this.comboBoxLanguage.Name = "comboBoxLanguage";
            this.comboBoxLanguage.Size = new System.Drawing.Size(121, 21);
            this.comboBoxLanguage.TabIndex = 1;
            this.comboBoxLanguage.SelectedIndexChanged += new System.EventHandler(this.comboBoxLanguage_SelectedIndexChanged);
            // 
            // dataGridViewRecipients
            // 
            this.dataGridViewRecipients.AllowUserToAddRows = false;
            this.dataGridViewRecipients.AllowUserToDeleteRows = false;
            this.dataGridViewRecipients.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewRecipients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewRecipients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRecipients.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnName,
            this.ColumnCity,
            this.ColumnType,
            this.ColumnWebsite,
            this.ColumnPhone,
            this.ColumnEmail,
            this.ColumnAddress,
            this.ColumnSelect});
            this.dataGridViewRecipients.Location = new System.Drawing.Point(12, 50);
            this.dataGridViewRecipients.Name = "dataGridViewRecipients";
            this.dataGridViewRecipients.RowHeadersVisible = false;
            this.dataGridViewRecipients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewRecipients.Size = new System.Drawing.Size(984, 534);
            this.dataGridViewRecipients.TabIndex = 3;
            this.dataGridViewRecipients.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewRecipients_CellContentClick);
            // 
            // ColumnName
            // 
            this.ColumnName.HeaderText = "Name";
            this.ColumnName.Name = "ColumnColumnName";
            this.ColumnName.ReadOnly = true;
            this.ColumnName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // ColumnCity
            // 
            this.ColumnCity.HeaderText = "City";
            this.ColumnCity.Name = "ColumnCity";
            this.ColumnCity.ReadOnly = true;
            // 
            // ColumnType
            // 
            this.ColumnType.HeaderText = "Type";
            this.ColumnType.Name = "ColumnType";
            this.ColumnType.ReadOnly = true;
            // 
            // ColumnWebsite
            // 
            this.ColumnWebsite.HeaderText = "Website";
            this.ColumnWebsite.Name = "ColumnWebsite";
            this.ColumnWebsite.ReadOnly = true;
            this.ColumnWebsite.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColumnWebsite.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // ColumnPhone
            // 
            this.ColumnPhone.HeaderText = "Phone";
            this.ColumnPhone.Name = "ColumnPhone";
            this.ColumnPhone.ReadOnly = true;
            // 
            // ColumnEmail
            // 
            this.ColumnEmail.HeaderText = "Email";
            this.ColumnEmail.Name = "ColumnEmail";
            this.ColumnEmail.ReadOnly = true;
            this.ColumnEmail.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColumnEmail.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // ColumnAddress
            // 
            this.ColumnAddress.HeaderText = "Address";
            this.ColumnAddress.Name = "ColumnAddress";
            this.ColumnAddress.ReadOnly = true;
            // 
            // ColumnSelect
            // 
            this.ColumnSelect.FillWeight = 25F;
            this.ColumnSelect.HeaderText = "";
            this.ColumnSelect.Name = "ColumnSelect";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 661);
            this.Controls.Add(this.dataGridViewRecipients);
            this.Controls.Add(this.comboBoxLanguage);
            this.Controls.Add(this.buttonOpenList);
            this.Controls.Add(this.buttonPrepareEmails);
            this.Name = "Form1";
            this.Text = "CSV Mailer";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRecipients)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonPrepareEmails;
        private System.Windows.Forms.ComboBox comboBoxLanguage;
        private System.Windows.Forms.Button buttonOpenList;
        private System.Windows.Forms.DataGridView dataGridViewRecipients;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnCity;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnType;
        private System.Windows.Forms.DataGridViewLinkColumn ColumnWebsite;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnPhone;
        private System.Windows.Forms.DataGridViewLinkColumn ColumnEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnAddress;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColumnSelect;
    }
}

