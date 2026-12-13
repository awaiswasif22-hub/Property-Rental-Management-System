using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace _24_Arid_0198_PropertyRentalManagementSystem_GUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = DBConnection.GetConnection();

                con.Open();

                MessageBox.Show("Database Connected Successfully!");

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Failed: " + ex.Message);
            }
        }
    }
}
