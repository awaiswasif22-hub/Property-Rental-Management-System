
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace _24_Arid_0198_PropertyRentalManagementSystem_GUI
{
    public partial class AgentForm : Form
    {
        public AgentForm()
        {
            InitializeComponent();

            btnInsert.Click += btnInsert_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnView.Click += btnView_Click;

            dgvAgents.CellClick += dgvAgents_CellClick;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtAgentID.Text == "" || txtAgentName.Text == "" ||
                txtPhone.Text == "" || txtEmail.Text == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("sp_AddAgent", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@agent_id", Convert.ToInt32(txtAgentID.Text));
                    cmd.Parameters.AddWithValue("@name", txtAgentName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Agent Added Successfully!");
                LoadAgents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadAgents();
        }

        private void LoadAgents()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT * FROM dbo.AGENT", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvAgents.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtAgentID.Text == "")
            {
                MessageBox.Show("Enter Agent ID.");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "SELECT * FROM dbo.AGENT WHERE agent_id=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtAgentID.Text));

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtAgentName.Text = dr["name"].ToString();
                        txtPhone.Text = dr["phone"].ToString();
                        txtEmail.Text = dr["email"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Agent Not Found!");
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
            if (txtAgentID.Text == "")
            {
                MessageBox.Show("Enter Agent ID.");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "UPDATE dbo.AGENT SET name=@name, phone=@phone, " +
                        "email=@email WHERE agent_id=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtAgentID.Text));
                    cmd.Parameters.AddWithValue("@name", txtAgentName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Agent Updated Successfully!");
                        LoadAgents();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Agent Not Found!");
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
            if (txtAgentID.Text == "")
            {
                MessageBox.Show("Enter Agent ID.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this agent?",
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
                            "DELETE FROM dbo.AGENT WHERE agent_id=@id", con);

                        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtAgentID.Text));

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Agent Deleted Successfully!");
                            LoadAgents();
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("Agent Not Found!");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 547)
                    {
                        MessageBox.Show(
                            "Cannot delete this agent because property records are linked with it.");
                    }
                    else
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void dgvAgents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAgents.Rows[e.RowIndex];

                txtAgentID.Text = row.Cells["agent_id"].Value.ToString();
                txtAgentName.Text = row.Cells["name"].Value.ToString();
                txtPhone.Text = row.Cells["phone"].Value.ToString();
                txtEmail.Text = row.Cells["email"].Value.ToString();
            }
        }

        private void ClearFields()
        {
            txtAgentID.Clear();
            txtAgentName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
