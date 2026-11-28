using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DeJesus_IsidroRenzo_RegistrationWithDB
{
    public class ClubRegistrationQuery
    {
        private SqlConnection sqlConnect;
        private SqlCommand sqlCommand;
        private SqlDataAdapter sqlAdapter;
        private SqlDataReader sqlReader;

        public DataTable dataTable;
        public BindingSource bindingSource;

        private string connectionString;

        public string _FirstName, _MiddleName, _LastName, _Gender, _Program;
        public int _Age;

        private string serverName = @"ANNEX-PC00";
        private string dbName = "ClubDB_Dejesus";
        private string sqlUser = "Dejesus.423318";
        private string sqlPassword = "123456";

        public ClubRegistrationQuery()
        {
            EnsureDatabaseExists();

            connectionString = $@"Server={serverName};Database={dbName};User Id={sqlUser};Password={sqlPassword};TrustServerCertificate=True;Connect Timeout=30;";
            sqlConnect = new SqlConnection(connectionString);

            dataTable = new DataTable();
            bindingSource = new BindingSource();
        }

        private void EnsureDatabaseExists()
        {
            try
            {
                string masterConnStr = $@"Server={serverName};Database=master;User Id={sqlUser};Password={sqlPassword};TrustServerCertificate=True;Connect Timeout=30;";
                using (SqlConnection masterConn = new SqlConnection(masterConnStr))
                {
                    masterConn.Open();
                    string checkDbQuery = "SELECT COUNT(*) FROM sys.databases WHERE name = @dbName";
                    using (SqlCommand checkCmd = new SqlCommand(checkDbQuery, masterConn))
                    {
                        checkCmd.Parameters.AddWithValue("@dbName", dbName);
                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (exists == 0)
                        {
                            using (SqlCommand createCmd = new SqlCommand($"CREATE DATABASE [{dbName}]", masterConn))
                            {
                                createCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                string targetConnStr = $@"Server={serverName};Database={dbName};User Id={sqlUser};Password={sqlPassword};TrustServerCertificate=True;Connect Timeout=30;";
                using (SqlConnection conn = new SqlConnection(targetConnStr))
                {
                    conn.Open();
                    string createTableQuery = @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ClubMembers')
                        BEGIN
                            CREATE TABLE ClubMembers (
                                ID INT PRIMARY KEY,
                                StudentId BIGINT NOT NULL,
                                FirstName VARCHAR(50),
                                MiddleName VARCHAR(50),
                                LastName VARCHAR(50),
                                Age INT,
                                Gender VARCHAR(50),
                                Program VARCHAR(50)
                            );
                        END";
                    using (SqlCommand cmd = new SqlCommand(createTableQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL Server Connection Error: " + ex.Message,
                    "Database Connection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public bool DisplayList()
        {
            string ViewClubMembers = "SELECT StudentId, FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers";
            sqlAdapter = new SqlDataAdapter(ViewClubMembers, sqlConnect);

            dataTable.Clear();
            sqlAdapter.Fill(dataTable);
            bindingSource.DataSource = dataTable;

            return true;
        }

        public bool RegisterStudent(int ID, long StudentID, string FirstName, string MiddleName, string LastName, int Age, string Gender, string Program)
        {
            sqlCommand = new SqlCommand("INSERT INTO ClubMembers VALUES (@ID, @StudentID, @FirstName, @MiddleName, @LastName, @Age, @Gender, @Program)", sqlConnect);
            sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = ID;
            sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;
            sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
            sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
            sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
            sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
            sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
            sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;

            sqlConnect.Open();
            sqlCommand.ExecuteNonQuery();
            sqlConnect.Close();

            return true;
        }

        public int GetNextID()
        {
            int maxId = 0;
            try
            {
                sqlCommand = new SqlCommand("SELECT ISNULL(MAX(ID), 0) FROM ClubMembers", sqlConnect);
                sqlConnect.Open();
                maxId = Convert.ToInt32(sqlCommand.ExecuteScalar());
            }
            finally
            {
                if (sqlConnect.State == ConnectionState.Open)
                    sqlConnect.Close();
            }
            return maxId;
        }

        public void PopulateStudentIDs(ComboBox cbStudentId)
        {
            cbStudentId.Items.Clear();
            sqlCommand = new SqlCommand("SELECT StudentId FROM ClubMembers", sqlConnect);
            sqlConnect.Open();
            sqlReader = sqlCommand.ExecuteReader();
            while (sqlReader.Read())
            {
                cbStudentId.Items.Add(sqlReader["StudentId"].ToString());
            }
            sqlReader.Close();
            sqlConnect.Close();
        }

        public bool GetStudentByID(long studentId)
        {
            bool found = false;
            sqlCommand = new SqlCommand("SELECT FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers WHERE StudentId = @StudentId", sqlConnect);
            sqlCommand.Parameters.Add("@StudentId", SqlDbType.BigInt).Value = studentId;

            sqlConnect.Open();
            sqlReader = sqlCommand.ExecuteReader();
            if (sqlReader.Read())
            {
                _FirstName = sqlReader["FirstName"].ToString();
                _MiddleName = sqlReader["MiddleName"].ToString();
                _LastName = sqlReader["LastName"].ToString();
                _Age = Convert.ToInt32(sqlReader["Age"]);
                _Gender = sqlReader["Gender"].ToString();
                _Program = sqlReader["Program"].ToString();
                found = true;
            }
            sqlReader.Close();
            sqlConnect.Close();

            return found;
        }

        public bool UpdateStudent(long StudentID, string FirstName, string MiddleName, string LastName, int Age, string Gender, string Program)
        {
            sqlCommand = new SqlCommand("UPDATE ClubMembers SET FirstName = @FirstName, MiddleName = @MiddleName, LastName = @LastName, Age = @Age, Gender = @Gender, Program = @Program WHERE StudentId = @StudentID", sqlConnect);
            sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;
            sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
            sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
            sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
            sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
            sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
            sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;

            sqlConnect.Open();
            sqlCommand.ExecuteNonQuery();
            sqlConnect.Close();

            return true;
        }
    }
}