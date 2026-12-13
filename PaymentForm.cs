
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Globalization;

namespace _24_Arid_0198_PropertyRentalManagementSystem_GUI
{
    public partial class PaymentForm : Form
    {
        public PaymentForm()
        {
            InitializeComponent();

            btnInsert.Click += btnInsert_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnView.Click += btnView_Click;

            dgvPayments.CellClick += dgvPayments_CellClick;
        }

        // DATE VALIDATION
        private bool GetPaymentDate(out DateTime paymentDate)
        {
            return DateTime.TryParseExact(
                txtPaymentDate.Text,
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out paymentDate
            );
        }

        // INSERT
        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime paymentDate;

                if (txtPaymentID.Text == "" ||
                    txtTenantID.Text == "" ||
                    txtUnitID.Text == "" ||
                    txtAmount.Text == "" ||
                    txtPaymentDate.Text == "" ||
                    txtStatus.Text == "")
                {
                    MessageBox.Show("Please fill all fields!");
                    return;
                }

                if (!GetPaymentDate(out paymentDate))
                {
                    MessageBox.Show("Enter date in dd/MM/yyyy format!");
                    return;
                }

                if (txtStatus.Text != "Paid" &&
                    txtStatus.Text != "Pending" &&
                    txtStatus.Text != "Failed")
                {
                    MessageBox.Show("Status must be Paid, Pending or Failed!");
                    return;
                }

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("sp_RecordPayment", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@payment_id",
                        Convert.ToInt32(txtPaymentID.Text));

                    cmd.Parameters.AddWithValue("@tenant_id",
                        Convert.ToInt32(txtTenantID.Text));

                    cmd.Parameters.AddWithValue("@unit_id",
                        Convert.ToInt32(txtUnitID.Text));

                    cmd.Parameters.AddWithValue("@amount",
                        Convert.ToDecimal(txtAmount.Text));

                    cmd.Parameters.AddWithValue("@payment_date",
                        paymentDate);

                    cmd.Parameters.AddWithValue("@status",
                        txtStatus.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Payment Added Successfully!");

                    ViewPayments();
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
                DateTime paymentDate;

                if (!GetPaymentDate(out paymentDate))
                {
                    MessageBox.Show("Enter date in dd/MM/yyyy format!");
                    return;
                }

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"UPDATE PAYMENT
                                     SET tenant_id=@tenant_id,
                                         unit_id=@unit_id,
                                         amount=@amount,
                                         payment_date=@payment_date,
                                         status=@status
                                     WHERE payment_id=@payment_id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@payment_id",
                        Convert.ToInt32(txtPaymentID.Text));

                    cmd.Parameters.AddWithValue("@tenant_id",
                        Convert.ToInt32(txtTenantID.Text));

                    cmd.Parameters.AddWithValue("@unit_id",
                        Convert.ToInt32(txtUnitID.Text));

                    cmd.Parameters.AddWithValue("@amount",
                        Convert.ToDecimal(txtAmount.Text));

                    cmd.Parameters.AddWithValue("@payment_date",
                        paymentDate);

                    cmd.Parameters.AddWithValue("@status",
                        txtStatus.Text);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                        MessageBox.Show("Payment Updated Successfully!");
                    else
                        MessageBox.Show("Payment Not Found!");

                    ViewPayments();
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
                if (txtPaymentID.Text == "")
                {
                    MessageBox.Show("Enter Payment ID!");
                    return;
                }

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query =
                        "DELETE FROM PAYMENT WHERE payment_id=@payment_id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@payment_id",
                        Convert.ToInt32(txtPaymentID.Text));

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                        MessageBox.Show("Payment Deleted Successfully!");
                    else
                        MessageBox.Show("Payment Not Found!");

                    ViewPayments();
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
                if (txtPaymentID.Text == "")
                {
                    MessageBox.Show("Enter Payment ID!");
                    return;
                }

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query =
                        "SELECT * FROM PAYMENT WHERE payment_id=@payment_id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@payment_id",
                        Convert.ToInt32(txtPaymentID.Text));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvPayments.DataSource = dt;

                    if (dt.Rows.Count > 0)
                        MessageBox.Show("Payment Found!");
                    else
                        MessageBox.Show("Payment Not Found!");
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
            ViewPayments();
        }

        private void ViewPayments()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = "SELECT * FROM PAYMENT";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvPayments.DataSource = dt;

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("No Payment Records Found!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("View Error: " + ex.Message);
            }
        }

        // GRID CLICK
        private void dgvPayments_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPayments.Rows[e.RowIndex];

                txtPaymentID.Text =
                    row.Cells["payment_id"].Value.ToString();

                txtTenantID.Text =
                    row.Cells["tenant_id"].Value.ToString();

                txtUnitID.Text =
                    row.Cells["unit_id"].Value.ToString();

                txtAmount.Text =
                    row.Cells["amount"].Value.ToString();

                txtPaymentDate.Text =
                    Convert.ToDateTime(
                        row.Cells["payment_date"].Value
                    ).ToString("dd/MM/yyyy");

                txtStatus.Text =
                    row.Cells["status"].Value.ToString();
            }
        }

        // CLEAR FIELDS
        private void ClearFields()
        {
            txtPaymentID.Clear();
            txtTenantID.Clear();
            txtUnitID.Clear();
            txtAmount.Clear();
            txtPaymentDate.Clear();
            txtStatus.Clear();
        }

        // DESIGNER EVENTS
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
        }
    }
}