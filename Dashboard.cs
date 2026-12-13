using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _24_Arid_0198_PropertyRentalManagementSystem_GUI
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }


        private void btnOwner_Click(object sender, EventArgs e)
        {
            OwnerForm f = new OwnerForm();
            f.ShowDialog();
        }


        private void btnTenant_Click(object sender, EventArgs e)
        {
            TenantForm f = new TenantForm();
            f.ShowDialog();
        }


        private void btnProperty_Click(object sender, EventArgs e)
        {
            PropertyForm f = new PropertyForm();
            f.ShowDialog();
        }


        private void btnAgent_Click(object sender, EventArgs e)
        {
            AgentForm f = new AgentForm();
            f.ShowDialog();
        }


        private void btnPayment_Click(object sender, EventArgs e)
        {
            PaymentForm f = new PaymentForm();
            f.ShowDialog();
        }

    }
}
