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

namespace schoolManagmentSystem
{
    public partial class Expanse : Form
    {
        public Expanse()
        {
            InitializeComponent();
        }

        private void txtExpanseMonth_MouseDown(object sender, MouseEventArgs e)
        {
            
        }
        //data load function
        void LoadData()
        {
            SqlConnection con = new SqlConnection(@"Data Source =DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;TrustServerCertificate=True");
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM ExpanseTb", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }


        //data ki fields clear karnaay ka liya function
        void ClearFields()
        {
            txtExpanseDetails.Text = "";
            txtAmount.Text = "";
            txtExpanseMonth.Text = "";
            
            txtExpanseMonth.Focus();
        }


        //auto index increament with screen display
        private void ShowNextId()
        {
            SqlConnection con = new SqlConnection(@"Data Source =DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;TrustServerCertificate=True");
            string query = "SELECT ISNULL(MAX(ExpanseId),0) +1 FROM ExpanseTb";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            txtExpanseId.Text = cmd.ExecuteScalar().ToString();
            txtExpanseMonth.Focus();
            con.Close();


        }


        private void txtExpanseMonth_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtExpanseDetails.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtExpanseDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtAmount.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (txtExpanseMonth.Text != "" && txtExpanseDetails.Text != "" && txtAmount.Text != "" )
            {
                txtExpanseMonth.Focus();
                SqlConnection con = new SqlConnection(@"Data Source =DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;TrustServerCertificate=True");
                SqlCommand cmd = new SqlCommand("INSERT INTO ExpanseTb VALUES(@ExpanseMonth,@ExpanseDetails,@Amount)", con);
                cmd.Parameters.AddWithValue("@ExpanseMonth", txtExpanseMonth.Text);
                cmd.Parameters.AddWithValue("@ExpanseDetails", txtExpanseDetails.Text);
                cmd.Parameters.AddWithValue("@Amount", txtAmount.Text);
                
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                LoadData();

                MessageBox.Show("Record Successfully Inserted", "Insert Successfull", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowNextId();
                ClearFields();
                txtExpanseMonth.Focus();
            }
            else
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (txtExpanseMonth.Text != "" && txtExpanseDetails.Text != "" && txtAmount.Text != "")
            {
                txtExpanseMonth.Focus();
                SqlConnection con = new SqlConnection(@"Data Source =DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;TrustServerCertificate=True");
                SqlCommand cmd = new SqlCommand("UPDATE ExpanseTb SET  ExpanseMonth=@ExpanseMonth, ExpanseDetails=@ExpanseDetails, Amount=@Amount WHERE ExpanseId=@ExpanseId",con);
                cmd.Parameters.AddWithValue("@ExpanseId", txtExpanseId.Text); // IMPORTANT
                cmd.Parameters.AddWithValue("@ExpanseMonth", txtExpanseMonth.Text);
                cmd.Parameters.AddWithValue("@ExpanseDetails", txtExpanseDetails.Text);
                cmd.Parameters.AddWithValue("@Amount", txtAmount.Text);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Record Successfully Updated", "Update Successful",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearFields();
            }
            else
            {
                MessageBox.Show("No record updated. Check ExpanseId.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtExpanseMonth.Focus();
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtExpanseMonth.Text != "" && txtExpanseDetails.Text != "" && txtAmount.Text != "")
            {
                 txtExpanseMonth.Focus();
                 SqlConnection con = new SqlConnection(@"Data Source =DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;TrustServerCertificate=True");
                 con.Open();
                 SqlCommand cmd = new SqlCommand("DELETE FROM ExpanseTb WHERE ExpanseId=@ExpanseId", con);
                 cmd.Parameters.AddWithValue("@ExpanseId", txtExpanseId.Text);
                 cmd.ExecuteNonQuery();
                 con.Close();
                 MessageBox.Show("Record Successfully Deleted", "Delete Successful",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                 LoadData();
                 ClearFields();
            }
            else
            {
                MessageBox.Show("No record deleted. Check ExpanseId.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtExpanseMonth.Focus();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtAmount.Text != "" || txtExpanseDetails.Text != "" || txtExpanseMonth.Text != "" )
            {

                ClearFields();
            }
            else
            {
                MessageBox.Show("Fields are already cleared.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void Expanse_Load(object sender, EventArgs e)
        {
            txtExpanseMonth.Focus();
            LoadData();
            ShowNextId();
            
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    //MessageBox.Show("Row clicked"); // debug

                    txtExpanseId.Text = row.Cells[0].Value?.ToString();
                    txtExpanseMonth.Text = row.Cells[1].Value?.ToString();
                    txtExpanseDetails.Text = row.Cells[2].Value?.ToString();
                    txtAmount.Text = row.Cells[3].Value?.ToString();
                    txtExpanseMonth.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                txtExpanseMonth.Focus();
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
