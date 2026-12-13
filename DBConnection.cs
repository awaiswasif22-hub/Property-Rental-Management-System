using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24_Arid_0198_PropertyRentalManagementSystem_GUI
{
    class DBConnection
    {
        public static SqlConnection GetConnection()
        {
            string connectionString = @"Data Source=DESKTOP-TN5KPJ1\SQLEXPRESS;Initial Catalog=PropertyRentalManagementSystem;Integrated Security=True";

            SqlConnection con = new SqlConnection(connectionString);

            return con;
        }
    }
}
