
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace _24_Arid_0198_PropertyRentalManagementSystem_GUI
{
    public partial class PropertyForm : Form
    {
        public PropertyForm()
        {
            InitializeComponent();

            btnInsert.Click += btnInsert_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnView.Click += btnView_Click;

            dgvProperties.CellClick += dgvPropertiies_CellClick;
        }

        // INSERT
        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == "" || textBox2.Text == "" ||
                    textBox3.Text == "" || textBox4.Text == "" ||
                    textBox5.Text == "" || textBox6.Text == "" ||
                    textBox7.Text == "")
                {
                    MessageBox.Show("Please fill all fields!");
                    return;
                }

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("sp_AddProperty", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@property_id",
                        Convert.ToInt32(textBox1.Text));

                    cmd.Parameters.AddWithValue("@owner_id",
                        Convert.ToInt32(textBox2.Text));

                    cmd.Parameters.AddWithValue("@agent_id",
                        Convert.ToInt32(textBox3.Text));

                    cmd.Parameters.AddWithValue("@title", textBox4.Text);
                    cmd.Parameters.AddWithValue("@type", textBox5.Text);
                    cmd.Parameters.AddWithValue("@address", textBox6.Text);

                    cmd.Parameters.AddWithValue("@rent_price",
                        Convert.ToDecimal(textBox7.Text));

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Property Added Successfully!");

                    ViewProperties();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Error: " + ex.Message);
            }
        }

        // UPDATE
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"UPDATE PROPERTY
                                     SET owner_id=@owner_id,
                                         agent_id=@agent_id,
                                         title=@title,
                                         [type]=@type,
                                         address=@address,
                                         rent_price=@rent_price
                                     WHERE property_id=@property_id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@property_id",
                        Convert.ToInt32(textBox1.Text));

                    cmd.Parameters.AddWithValue("@owner_id",
                        Convert.ToInt32(textBox2.Text));

                    cmd.Parameters.AddWithValue("@agent_id",
                        Convert.ToInt32(textBox3.Text));

                    cmd.Parameters.AddWithValue("@title", textBox4.Text);
                    cmd.Parameters.AddWithValue("@type", textBox5.Text);
                    cmd.Parameters.AddWithValue("@address", textBox6.Text);

                    cmd.Parameters.AddWithValue("@rent_price",
                        Convert.ToDecimal(textBox7.Text));

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                        MessageBox.Show("Property Updated Successfully!");
                    else
                        MessageBox.Show("Property Not Found!");

                    ViewProperties();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message);
            }
        }

        // DELETE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == "")
                {
                    MessageBox.Show("Enter Property ID!");
                    return;
                }

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query =
                        "DELETE FROM PROPERTY WHERE property_id=@property_id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@property_id",
                        Convert.ToInt32(textBox1.Text));

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                        MessageBox.Show("Property Deleted Successfully!");
                    else
                        MessageBox.Show("Property Not Found!");

                    ViewProperties();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
            }
        }

        // SEARCH
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == "")
                {
                    MessageBox.Show("Enter Property ID!");
                    return;
                }

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query =
                        "SELECT * FROM PROPERTY WHERE property_id=@property_id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@property_id",
                        Convert.ToInt32(textBox1.Text));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvProperties.DataSource = dt;

                    if (dt.Rows.Count > 0)
                        MessageBox.Show("Property Found!");
                    else
                        MessageBox.Show("Property Not Found!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Error: " + ex.Message);
            }
        }

        // VIEW ALL
        private void btnView_Click(object sender, EventArgs e)
        {
            ViewProperties();
        }

        private void ViewProperties()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = "SELECT * FROM PROPERTY";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvProperties.DataSource = dt;

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("No Property Records Found!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("View Error: " + ex.Message);
            }
        }

        // GRID CLICK
        private void dgvPropertiies_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProperties.Rows[e.RowIndex];

                textBox1.Text = row.Cells["property_id"].Value.ToString();
                textBox2.Text = row.Cells["owner_id"].Value.ToString();
                textBox3.Text = row.Cells["agent_id"].Value.ToString();
                textBox4.Text = row.Cells["title"].Value.ToString();
                textBox5.Text = row.Cells["type"].Value.ToString();
                textBox6.Text = row.Cells["address"].Value.ToString();
                textBox7.Text = row.Cells["rent_price"].Value.ToString();
            }
        }

        // CLEAR FIELDS
        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
        }
    }
}
