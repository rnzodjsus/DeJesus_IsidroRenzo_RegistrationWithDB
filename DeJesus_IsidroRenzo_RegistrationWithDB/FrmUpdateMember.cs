using System;
using System.Windows.Forms;

namespace DeJesus_IsidroRenzo_RegistrationWithDB
{
    public partial class FrmUpdateMember : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;

        public FrmUpdateMember()
        {
            InitializeComponent();
        }

        private void FrmUpdateMember_Load(object sender, EventArgs e)
        {
            clubRegistrationQuery = new ClubRegistrationQuery();
            clubRegistrationQuery.PopulateStudentIDs(cbStudentId);
        }

        private void cbStudentId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbStudentId.SelectedItem == null) return;

            long selectedStudentId = long.Parse(cbStudentId.SelectedItem.ToString());
            if (clubRegistrationQuery.GetStudentByID(selectedStudentId))
            {
                txtLastName.Text = clubRegistrationQuery._LastName;
                txtFirstName.Text = clubRegistrationQuery._FirstName;
                txtMiddleName.Text = clubRegistrationQuery._MiddleName;
                txtAge.Text = clubRegistrationQuery._Age.ToString();
                cbGender.SelectedItem = clubRegistrationQuery._Gender;
                cbProgram.SelectedItem = clubRegistrationQuery._Program;
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbStudentId.SelectedItem == null)
                {
                    MessageBox.Show("Please select a Student ID first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(txtLastName.Text) ||
                    string.IsNullOrWhiteSpace(txtAge.Text) ||
                    cbGender.SelectedIndex == -1 ||
                    cbProgram.SelectedIndex == -1)
                {
                    MessageBox.Show("Please complete all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                long studentId = long.Parse(cbStudentId.SelectedItem.ToString());
                string firstName = txtFirstName.Text.Trim();
                string middleName = txtMiddleName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                int age = int.Parse(txtAge.Text.Trim());
                string gender = cbGender.SelectedItem.ToString();
                string program = cbProgram.SelectedItem.ToString();

                bool isUpdated = clubRegistrationQuery.UpdateStudent(studentId, firstName, middleName, lastName, age, gender, program);
                if (isUpdated)
                {
                    MessageBox.Show("Member details updated successfully!", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Age must be a valid numeric value.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating member: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
