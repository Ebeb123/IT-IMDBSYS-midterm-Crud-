using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BookMonitoring_CRUD_
{
    public partial class Form1 : Form
    {
        string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=BorrowersDB;Integrated Security=True;TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();
            LoadData();
            dgvBorrowers.ReadOnly = true; // make grid read-only
            dgvBorrowers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowers.MultiSelect = false;
        }

        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Borrowers", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvBorrowers.DataSource = dt;
            }
        }

        private void ClearFields()
        {
            txtID.Text = "";
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtID.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "INSERT INTO Borrowers (Id, FirstName, LastName) VALUES (@Id, @FirstName, @LastName)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", txtID.Text);
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Borrower Added!");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }

                LoadData();
                ClearFields();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvBorrowers.SelectedRows.Count > 0)
            {
                txtID.Text = dgvBorrowers.SelectedRows[0].Cells["Id"].Value.ToString();
                txtFirstName.Text = dgvBorrowers.SelectedRows[0].Cells["FirstName"].Value.ToString();
                txtLastName.Text = dgvBorrowers.SelectedRows[0].Cells["LastName"].Value.ToString();
                txtID.Enabled = false; // prevent changing ID during edit
            }
            else
            {
                MessageBox.Show("Please select a record to edit.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Select a record first.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "UPDATE Borrowers SET FirstName=@FirstName, LastName=@LastName WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", txtID.Text);
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Updated!");
                LoadData();
                ClearFields();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Select a record first.");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "DELETE FROM Borrowers WHERE Id=@Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Id", txtID.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Deleted!");
                    LoadData();
                    ClearFields();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            LoadData();
            MessageBox.Show("Data Refreshed!");
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchValue = txtSearch.Text.Trim();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query;

                if (string.IsNullOrEmpty(searchValue))
                {
                    // If the search box is empty, show all data
                    query = "SELECT * FROM Borrowers";
                }
                else
                {
                    // Search by ID, First Name, or Last Name
                    query = @"SELECT * FROM Borrowers 
                      WHERE 
                      CAST(Id AS NVARCHAR) LIKE @Search 
                      OR FirstName LIKE @Search 
                      OR LastName LIKE @Search";
                }

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@Search", "%" + searchValue + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvBorrowers.DataSource = dt;
            }
        }

    }
}
