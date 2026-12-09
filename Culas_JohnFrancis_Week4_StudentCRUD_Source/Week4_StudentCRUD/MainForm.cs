using Microsoft.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Week4_StudentCRUD.Data;

namespace Week4_StudentCRUD
{
    public sealed class MainForm : Form
    {
        private readonly StudentRepository repository = new();
        private readonly TextBox txtFullName = new();
        private readonly TextBox txtCourse = new();
        private readonly TextBox txtYearLevel = new();
        private readonly DataGridView dgvStudents = new();
        private readonly Label lblStatus = new();
        private readonly Button btnAdd = new();
        private readonly Button btnUpdate = new();
        private readonly Button btnDelete = new();
        private readonly Button btnRefresh = new();
        private readonly Button btnClear = new();
        private int? selectedStudentId;

        public MainForm()
        {
            Text = "ITELEC2 Week 4 - Student CRUD";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(850, 560);
            Size = new Size(1000, 680);
            BuildInterface();
            Load += (_, _) => LoadStudents();
        }

        private void BuildInterface()
        {
            var title = new Label
            {
                Text = "Student Records Management",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(24, 18)
            };
            Controls.Add(title);

            AddField("Full Name", txtFullName, 28, 78, 250);
            AddField("Course", txtCourse, 300, 78, 180);
            AddField("Year Level (1–4)", txtYearLevel, 502, 78, 150);

            ConfigureButton(btnAdd, "Add", 28, 135, (_, _) => AddStudent());
            ConfigureButton(btnUpdate, "Update Selected", 130, 135, (_, _) => UpdateStudent());
            ConfigureButton(btnDelete, "Delete Selected", 280, 135, (_, _) => DeleteStudent());
            ConfigureButton(btnRefresh, "Refresh", 430, 135, (_, _) => LoadStudents());
            ConfigureButton(btnClear, "Clear Fields", 532, 135, (_, _) => ClearFields());

            dgvStudents.Location = new Point(28, 195);
            dgvStudents.Size = new Size(920, 380);
            dgvStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.MultiSelect = false;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.SelectionChanged += (_, _) => CopySelectedRowToFields();
            Controls.Add(dgvStudents);

            lblStatus.Text = "Status: Ready";
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(30, 590);
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Controls.Add(lblStatus);

            AcceptButton = btnAdd;
        }

        private void AddField(string label, TextBox box, int x, int y, int width)
        {
            var caption = new Label { Text = label, AutoSize = true, Location = new Point(x, y) };
            box.Location = new Point(x, y + 24);
            box.Size = new Size(width, 27);
            Controls.Add(caption);
            Controls.Add(box);
        }

        private void ConfigureButton(Button button, string text, int x, int y, EventHandler handler)
        {
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(text.Length > 10 ? 138 : 92, 34);
            button.Click += handler;
            Controls.Add(button);
        }

        private bool TryReadFields(out string fullName, out string course, out int yearLevel)
        {
            fullName = txtFullName.Text.Trim();
            course = txtCourse.Text.Trim();
            yearLevel = 0;

            if (string.IsNullOrWhiteSpace(fullName))
            {
                ShowValidation("Full Name is required.", txtFullName);
                return false;
            }
            if (fullName.Length > 100)
            {
                ShowValidation("Full Name must not exceed 100 characters.", txtFullName);
                return false;
            }
            if (string.IsNullOrWhiteSpace(course))
            {
                ShowValidation("Course is required.", txtCourse);
                return false;
            }
            if (course.Length > 20)
            {
                ShowValidation("Course must not exceed 20 characters.", txtCourse);
                return false;
            }
            if (!int.TryParse(txtYearLevel.Text.Trim(), out yearLevel))
            {
                ShowValidation("Year Level must be a whole number from 1 to 4.", txtYearLevel);
                return false;
            }
            if (yearLevel < 1 || yearLevel > 4)
            {
                ShowValidation("Year Level must be between 1 and 4.", txtYearLevel);
                return false;
            }
            return true;
        }

        private void ShowValidation(string message, Control focus)
        {
            MessageBox.Show(message, "Check Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            lblStatus.Text = "Status: Input needs correction.";
            focus.Focus();
        }

        private void AddStudent()
        {
            if (!TryReadFields(out var name, out var course, out var year)) return;
            try
            {
                int affected = repository.Add(name, course, year);
                LoadStudents(false);
                ClearFields();
                lblStatus.Text = affected == 1 ? "Status: Student added." : "Status: No record was added.";
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        private void LoadStudents() => LoadStudents(true);

        private void LoadStudents(bool updateStatus)
        {
            try
            {
                dgvStudents.DataSource = repository.GetAll();
                if (dgvStudents.Columns["StudentId"] != null)
                    dgvStudents.Columns["StudentId"].HeaderText = "Student ID";
                if (updateStatus) lblStatus.Text = "Status: Records loaded.";
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        private void UpdateStudent()
        {
            if (selectedStudentId == null)
            {
                MessageBox.Show("Select a student record first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!TryReadFields(out var name, out var course, out var year)) return;
            try
            {
                int affected = repository.Update(selectedStudentId.Value, name, course, year);
                LoadStudents(false);
                ClearFields();
                lblStatus.Text = affected == 1 ? "Status: Selected student updated." : "Status: Record not found.";
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        private void DeleteStudent()
        {
            if (selectedStudentId == null)
            {
                MessageBox.Show("Select a student record first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Delete only the selected student record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                lblStatus.Text = "Status: Deletion cancelled.";
                return;
            }

            try
            {
                int affected = repository.Delete(selectedStudentId.Value);
                LoadStudents(false);
                ClearFields();
                lblStatus.Text = affected == 1 ? "Status: Selected student deleted." : "Status: Record not found.";
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        private void CopySelectedRowToFields()
        {
            if (dgvStudents.CurrentRow == null || dgvStudents.CurrentRow.IsNewRow) return;
            if (!dgvStudents.CurrentRow.Selected) return;
            if (dgvStudents.CurrentRow.Cells["StudentId"].Value == null) return;

            selectedStudentId = Convert.ToInt32(dgvStudents.CurrentRow.Cells["StudentId"].Value);
            txtFullName.Text = Convert.ToString(dgvStudents.CurrentRow.Cells["FullName"].Value) ?? "";
            txtCourse.Text = Convert.ToString(dgvStudents.CurrentRow.Cells["Course"].Value) ?? "";
            txtYearLevel.Text = Convert.ToString(dgvStudents.CurrentRow.Cells["YearLevel"].Value) ?? "";
            lblStatus.Text = $"Status: Selected Student ID {selectedStudentId}.";
        }

        private void ClearFields()
        {
            selectedStudentId = null;
            txtFullName.Clear();
            txtCourse.Clear();
            txtYearLevel.Clear();
            dgvStudents.ClearSelection();
            lblStatus.Text = "Status: Ready.";
            txtFullName.Focus();
        }

        private void ShowDatabaseError()
        {
            // Do not show connection strings, server details, or exception secrets to end users.
            MessageBox.Show(
                "The database could not be reached or the operation could not be completed. Check that SQL Server LocalDB is installed, the setup script has been run, and try again.",
                "Database Unavailable",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            lblStatus.Text = "Status: Database operation failed.";
        }
    }
}
