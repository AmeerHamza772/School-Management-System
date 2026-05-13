using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace schoolManagmentSystem
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            display1();
            display2();
            display3();
            display4();
            display5();


        }
        private void display1()
        {
            SqlConnection con = new SqlConnection(@"Data Source =DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [Table]", con);
            Int32 count = Convert.ToInt32(cmd.ExecuteScalar());
            if (count > 0)
            {
                lblStuCount.Text = Convert.ToString(count.ToString());
            }
            else
            {
                lblStuCount.Text = "0";
            }
            con.Close();
        }

        private void display2()
        {
            SqlConnection con = new SqlConnection(@"Data Source =DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM TeacherTb", con);
            Int32 count = Convert.ToInt32(cmd.ExecuteScalar());
            if (count > 0)
            {
                lblTeaCount.Text = Convert.ToString(count.ToString());
            }
            else
            {
                lblTeaCount.Text = "0";
            }
            con.Close();

        }


        private void display3()
        {
            SqlConnection con = new SqlConnection(@"Data Source =DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;TrustServerCertificate=True");
            SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(Fee),0) FROM FeeTb", con);
            con.Open();
            Int32 TotalFee = Convert.ToInt32(cmd.ExecuteScalar());
            if (TotalFee > 0)
            {
                lblStuFee.Text = Convert.ToString(TotalFee.ToString());
            }
            else
            {
                lblStuFee.Text = "0";
            }
            con.Close();

        }


        private void display4()
        {
            SqlConnection con = new SqlConnection(@"Data Source =DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;TrustServerCertificate=True");
            SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(CAST(Amount AS INT)),0) FROM ExpanseTb", con);
            con.Open();
            Int32 totalExpanse = Convert.ToInt32(cmd.ExecuteScalar());
            if (totalExpanse > 0)
            {
                lblExpanse.Text = Convert.ToString(totalExpanse.ToString());
            }
            else
            {
                lblExpanse.Text = "0";
            }
            con.Close();

        }
        private void display5() {
            SqlConnection con = new SqlConnection(@"Data Source =DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;TrustServerCertificate=True");
            SqlCommand cmd = new SqlCommand(@"SELECT ISNULL((SELECT SUM(Fee)FROM FeeTb),0)- ISNULL((SELECT SUM(TRY_CAST(Amount AS INT)) FROM ExpanseTb),0)", con);
            con.Open();
            int profit = Convert.ToInt32(cmd.ExecuteScalar());
            if (profit > 0)
            {
                lblProfit.Text = Convert.ToString(profit.ToString());
            }
            else
            {
                lblProfit.Text = "0";
            }
            con.Close();

        }





    }
}
