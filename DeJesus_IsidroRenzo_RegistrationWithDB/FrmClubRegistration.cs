using System;
using System.Windows.Forms;

namespace DeJesus_IsidroRenzo_RegistrationWithDB
{
    public partial class FrmClubRegistration : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;
        private int ID, Age, count;
        private string FirstName, MiddleName, LastName, Gender, Program;
        private long StudentId;

        public FrmClubRegistration()
        {
            InitializeComponent();
        }

        private void FrmClubRegistration_Load(object sender, EventArgs e)
        {
            clubRegistrationQuery = new ClubRegistrationQuery();
            count = clubRegistrationQuery.GetNextID();
            RefreshListOfClubMembers();
        }

        public void RefreshListOfClubMembers()
        {
            clubRegistrationQuery.DisplayList();
            dataGridView.DataSource = clubRegistrationQuery.bindingSource;
        }

        public int RegistrationID()
        {
            count++;
            return count;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtStudentId.Text) ||
                    string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(txtLastName.Text) ||
                    string.IsNullOrWhiteSpace(txtAge.Text) ||
                    cbGender.SelectedIndex == -1 ||
                    cbProgram.SelectedIndex == -1)
                {
                    MessageBox.Show("Please fill out all required fields before registering.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ID = RegistrationID();
                StudentId = long.Parse(txtStudentId.Text.Trim());
                FirstName = txtFirstName.Text.Trim();
                MiddleName = txtMiddleName.Text.Trim();
                LastName = txtLastName.Text.Trim();
                Age = int.Parse(txtAge.Text.Trim());
                Gender = cbGender.SelectedItem.ToString();
                Program = cbProgram.SelectedItem.ToString();

                bool isRegistered = clubRegistrationQuery.RegisterStudent(ID, StudentId, FirstName, MiddleName, LastName, Age, Gender, Program);
                if (isRegistered)
                {
                    MessageBox.Show("Student registered successfully!", "Registration", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshListOfClubMembers();
                    ClearFields();
                }
            }
            catch (FormatException)
            {
                count--;
                MessageBox.Show("Student ID and Age must be valid numeric values.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                count--;
                MessageBox.Show("Error registering student: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshListOfClubMembers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (FrmUpdateMember updateForm = new FrmUpdateMember())
            {
                updateForm.ShowDialog(this);
                RefreshListOfClubMembers();
            }
        }

        private void ClearFields()
        {
            txtStudentId.Clear();
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtAge.Clear();
            cbGender.SelectedIndex = -1;
            cbProgram.SelectedIndex = -1;
            txtStudentId.Focus();
        }
    }
}
