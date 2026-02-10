using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSVMailer
{
    public partial class Form1 : Form
    {
        public static List<LanguageCulture> LanguageCultures = new List<LanguageCulture>
        {
            new LanguageCulture("Español (ES)", "es-ES"),
            new LanguageCulture("Français (FR)", "fr-FR"),
        };

        private CultureInfo _cultureInfo;

        public Form1()
        {
            InitializeComponent();
            InitComboboxLanguage();

            dataGridViewRecipients.CellValueChanged += DataGridViewRecipients_CellValueChanged;
            dataGridViewRecipients.CurrentCellDirtyStateChanged += DataGridViewRecipients_CurrentCellDirtyStateChanged;
        }

        #region Language combo box

        public void InitComboboxLanguage()
        {
            comboBoxLanguage.DisplayMember = "Language";
            comboBoxLanguage.SelectedValue = "Culture";

            // fill combobox
            foreach (LanguageCulture genre in LanguageCultures)
                comboBoxLanguage.Items.Add(genre);
  
            comboBoxLanguage.SelectedIndex = 0;

            string defaultCulture = ((LanguageCulture)comboBoxLanguage.Items[comboBoxLanguage.SelectedIndex] as LanguageCulture).Culture;
            _cultureInfo = new CultureInfo(defaultCulture);
        }

        private void comboBoxLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            LanguageCulture item = comboBoxLanguage.SelectedItem as LanguageCulture;
            _cultureInfo = new CultureInfo(item.Culture);
        }

        #endregion

        #region DataGridView callbacks

        private void DataGridViewRecipients_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridViewRecipients.IsCurrentCellDirty)
            {
                dataGridViewRecipients.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void DataGridViewRecipients_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == ColumnSelect.Index)
            {
                UpdatePrepareEmailButtonState();
            }
        }

        private void dataGridViewRecipients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridViewColumn columnClicked = dataGridViewRecipients.Columns[e.ColumnIndex];
            var value = $"{dataGridViewRecipients[e.ColumnIndex, e.RowIndex].Value}";

            if (columnClicked == ColumnWebsite)
            {
                if (Uri.TryCreate(value, UriKind.Absolute, out Uri uri))
                    System.Diagnostics.Process.Start(value);
            }
            else if (columnClicked == ColumnEmail)
            {
                // get clicked row and prepare corresponding email
                DataGridViewRow row = dataGridViewRecipients.Rows[e.RowIndex];
                prepareEmailFromRow(row);
            }
            else if (columnClicked == ColumnPhone)
            {
                // copy phone number to clipboard
                Clipboard.SetText(value);
            }
        }

        #endregion

        private void UpdatePrepareEmailButtonState()
        {
            bool anyChecked = false;
            foreach (DataGridViewRow row in dataGridViewRecipients.Rows)
            {
                if (row.Cells[ColumnSelect.Index].Value is bool checkedValue && checkedValue)
                {
                    anyChecked = true;
                    break;
                }
            }
            buttonPrepareEmails.Enabled = anyChecked;
        }

        private void buttonOpenList_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "CSV files (*.csv)|*.csv";
                openFileDialog.Title = "Open recipients List";
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    LoadCsvData(openFileDialog.FileName);
                }
            }
        }

        private void LoadCsvData(string filePath)
        {
            dataGridViewRecipients.Rows.Clear();

            try
            {
                // Detect encoding: UTF-8 with BOM, or fallback to Windows-1252 for Excel CSV files
                Encoding encoding = StringTools.DetectEncoding(filePath);
                var lines = File.ReadAllLines(filePath, encoding);
                if (lines.Length <= 1) return;

                for (int i = 1; i < lines.Length; i++)
                {
                    var values = StringTools.ParseCsvLine(lines[i]);
                    if (values.Length >= 7)
                    {
                        dataGridViewRecipients.Rows.Add(values[0], values[1], values[2], values[3], values[4], values[5], values[6], false);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading CSV file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonPrepareEmails_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridViewRecipients.Rows)
            {
                if (row.Cells[ColumnSelect.Index].Value is bool checkedValue && checkedValue)
                {
                    prepareEmailFromRow(row);
                }
            }
        }

        private void prepareEmailFromRow(DataGridViewRow row)
        {
            string subjectTemplate = StringTools.GetLocalizedSettingString("subject", _cultureInfo, "es");
            string bodyTemplate = StringTools.GetLocalizedSettingString("body", _cultureInfo, "es");
            string attachments = StringTools.GetLocalizedSettingString("attachments", _cultureInfo, "es");

            string name = row.Cells[ColumnName.Index].Value?.ToString() ?? "";
            string email = row.Cells[ColumnEmail.Index].Value?.ToString() ?? "";

#if DEBUG
            if (!string.IsNullOrEmpty(email))
                email += ".test";
#endif

            string subject = subjectTemplate;
            string body = bodyTemplate.Replace("{%NAME%}", name);

            MailWriter writer = new MailWriter();

            if (!string.IsNullOrEmpty(email))
                writer.AddRecipientTo(email);

            // add attachments
            if (!string.IsNullOrEmpty(attachments))
            {
                string[] attachmentArray = attachments.Split(',');
                foreach (string attachment in attachmentArray)
                {
                    string filePath = attachment.Trim();

                    if (File.Exists(filePath))
                    {
                        // change to absolute file path if file path is relative
                        if (!Path.IsPathRooted(filePath))
                            filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filePath);

                        writer.AddAttachment(filePath);
                    }
                    else
                        MessageBox.Show($"Attachment not found: {filePath}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            writer.SendMailPopup(subject, body);
        }
    }
}
