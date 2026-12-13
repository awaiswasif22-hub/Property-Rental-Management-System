using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace _24_Arid_0198_PropertyRentalManagementSystem_GUI
{
    public partial class OwnerForm : Form
    {
        public OwnerForm()
        {
            InitializeComponent();

            btnInsert.Click += btnInsert_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnView.Click += btnView_Click;

            dgvOwners.CellClick += dgvOwners_CellClick;
        }

        // INSERT OWNER
        private void btnInsert_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(txtOwnerID.Text, out id))
            {
                MessageBox.Show("Enter a valid Owner ID");
                return;
            }

            if (txtOwnerName.Text == "" || txtPhone.Text == "" ||
                txtEmail.Text == "" || txtAddress.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("sp_AddOwner", con);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@owner_id", id);
                    cmd.Parameters.AddWithValue("@name", txtOwnerName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Owner Added Successfully!");

                    LoadOwners();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // VIEW ALL OWNERS
        private void btnView_Click(object sender, EventArgs e)
        {
            LoadOwners();
        }

        private void LoadOwners()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = "SELECT * FROM dbo.OWNER";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvOwners.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // SEARCH OWNER
        private void btnSearch_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(txtOwnerID.Text, out id))
            {
                MessageBox.Show("Enter Owner ID to search");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = "SELECT * FROM dbo.OWNER WHERE owner_id = @id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@id", id);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtOwnerName.Text = dr["name"].ToString();
                        txtPhone.Text = dr["phone"].ToString();
                        txtEmail.Text = dr["email"].ToString();
                        txtAddress.Text = dr["address"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Owner Not Found");
                    }

                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // UPDATE OWNER
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(txtOwnerID.Text, out id))
            {
                MessageBox.Show("Enter a valid Owner ID");
                return;
            }

            if (txtOwnerName.Text == "" || txtPhone.Text == "" ||
                txtEmail.Text == "" || txtAddress.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"UPDATE dbo.OWNER
                                     SET name=@name,
                                         phone=@phone,
                                         email=@email,
                                         address=@address
                                     WHERE owner_id=@id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", txtOwnerName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Owner Updated Successfully!");
                        LoadOwners();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Owner Not Found");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // DELETE OWNER
        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(txtOwnerID.Text, out id))
            {
                MessageBox.Show("Enter Owner ID");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this owner?",
                "Confirm Delete",
                MessageBoxButtons.YesNo
            );

            if (answer == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    {
                        con.Open();

                        string query = "DELETE FROM dbo.OWNER WHERE owner_id=@id";

                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", id);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Owner Deleted Successfully!");
                            LoadOwners();
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("Owner Not Found");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 547)
                    {
                        MessageBox.Show(
                            "Cannot delete this owner because property records are linked with it."
                        );
                    }
                    else
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // SELECT ROW FROM DATAGRIDVIEW
        private void dgvOwners_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvOwners.Rows[e.RowIndex];

                txtOwnerID.Text = row.Cells["owner_id"].Value.ToString();
                txtOwnerName.Text = row.Cells["name"].Value.ToString();
                txtPhone.Text = row.Cells["phone"].Value.ToString();
                txtEmail.Text = row.Cells["email"].Value.ToString();
                txtAddress.Text = row.Cells["address"].Value.ToString();
            }
        }

        // CLEAR TEXTBOXES
        private void ClearFields()
        {
            txtOwnerID.Clear();
            txtOwnerName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
        }
    }
}
