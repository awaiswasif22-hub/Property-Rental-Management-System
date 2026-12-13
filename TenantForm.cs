using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _24_Arid_0198_PropertyRentalManagementSystem_GUI
{
    public partial class TenantForm : Form
    {
        public TenantForm()
        {
            InitializeComponent();

            btnInsert.Click += btnInsert_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnView.Click += btnView_Click;
            dgvTenants.CellClick += dgvTenants_CellClick;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtTenantID.Text == "" || txtTenantName.Text == "" ||
                txtPhone.Text == "" || txtEmail.Text == "" ||
                txtAddress.Text == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("sp_AddTenant", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@tenant_id", txtTenantID.Text);
                    cmd.Parameters.AddWithValue("@name", txtTenantName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Tenant Added Successfully!");
                LoadTenants();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadTenants();
        }

        private void LoadTenants()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT * FROM dbo.TENANT", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvTenants.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtTenantID.Text == "")
            {
                MessageBox.Show("Enter Tenant ID.");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "SELECT * FROM dbo.TENANT WHERE tenant_id = @id", con);

                    cmd.Parameters.AddWithValue("@id", txtTenantID.Text);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtTenantName.Text = dr["name"].ToString();
                        txtPhone.Text = dr["phone"].ToString();
                        txtEmail.Text = dr["email"].ToString();
                        txtAddress.Text = dr["address"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Tenant Not Found!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtTenantID.Text == "")
            {
                MessageBox.Show("Enter Tenant ID.");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "UPDATE dbo.TENANT SET name=@name, phone=@phone, " +
                        "email=@email, address=@address WHERE tenant_id=@id", con);

                    cmd.Parameters.AddWithValue("@id", txtTenantID.Text);
                    cmd.Parameters.AddWithValue("@name", txtTenantName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Tenant Updated Successfully!");
                        LoadTenants();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Tenant Not Found!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtTenantID.Text == "")
            {
                MessageBox.Show("Enter Tenant ID.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this tenant?",
                "Confirm Delete",
                MessageBoxButtons.YesNo);

            if (answer == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    {
                        con.Open();

                        SqlCommand cmd = new SqlCommand(
                            "DELETE FROM dbo.TENANT WHERE tenant_id=@id", con);

                        cmd.Parameters.AddWithValue("@id", txtTenantID.Text);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Tenant Deleted Successfully!");
                            LoadTenants();
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("Tenant Not Found!");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 547)
                    {
                        MessageBox.Show(
                            "Cannot delete this tenant because related records exist.");
                    }
                    else
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void dgvTenants_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTenants.Rows[e.RowIndex];

                txtTenantID.Text = row.Cells["tenant_id"].Value.ToString();
                txtTenantName.Text = row.Cells["name"].Value.ToString();
                txtPhone.Text = row.Cells["phone"].Value.ToString();
                txtEmail.Text = row.Cells["email"].Value.ToString();
                txtAddress.Text = row.Cells["address"].Value.ToString();
            }
        }

        private void ClearFields()
        {
            txtTenantID.Clear();
            txtTenantName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
        }
    }
}
