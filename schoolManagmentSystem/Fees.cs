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
    public partial class Fees : Form
    {
        public Fees()
        {
            InitializeComponent();
        }



        void ClearFields()
        {
            txtStudentName.Text = "";
            txtClass.Text = string.Empty;
            txtFee.Text = string.Empty;
            txtPhone.Clear();
            txtFatherName.Text = "";
            txtStudentName.Focus();

        }


        void LoadData()
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
            SqlDataAdapter ad = new SqlDataAdapter("SELECT * FROM FeeTb", con);
            con.Open();
            DataTable dt = new DataTable();
            ad.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;

            }
        }

        void ShowNextId()
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
            string query = "SELECT ISNULL(MAX(StudentId),0) +1 FROM FeeTb";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            txtStudentId.Text = cmd.ExecuteScalar().ToString();
            txtStudentName.Focus();
            con.Close();

        }
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtStudentName.Text != "" && txtFatherName.Text != "" && txtClass.Text != "" && txtFee.Text != "" && txtPhone.Text != "")
            {
                txtStudentName.Focus();
                SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO FeeTb (StudentName, FatherName, Class, Fee, Phone) VALUES (@StudentName, @FatherName, @Class, @Fee, @Phone)", con);
                cmd.Parameters.AddWithValue("StudentName", txtStudentName.Text);
                cmd.Parameters.AddWithValue("FatherName", txtFatherName.Text);
                cmd.Parameters.AddWithValue("Class", txtClass.Text);
                cmd.Parameters.AddWithValue("Fee", txtFee.Text);
                cmd.Parameters.AddWithValue("Phone", txtPhone.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                LoadData();
                MessageBox.Show("Data inserted Successfully ", "Insert Successfull", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            else
            {
                MessageBox.Show("Fill all required fields", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtStudentName.Focus();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtStudentName.Text != "" && txtFatherName.Text != "" && txtClass.Text != "" && txtFee.Text != "" && txtPhone.Text != "")
            {
                txtStudentName.Focus();
                SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
                SqlCommand cmd = new SqlCommand("UPDATE FeeTb SET StudentName=@StudentName,FatherName=@FatherName,Class=@Class,Fee=@Fee,Phone=@Phone WHERE StudentId=@StudentId", con);
                cmd.Parameters.AddWithValue("StudentId", txtStudentId.Text);
                cmd.Parameters.AddWithValue("StudentName", txtStudentName.Text);
                cmd.Parameters.AddWithValue("FatherName", txtFatherName.Text);
                cmd.Parameters.AddWithValue("Class", txtClass.Text);
                cmd.Parameters.AddWithValue("Fee", txtFee.Text);
                cmd.Parameters.AddWithValue("Phone", txtPhone.Text);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                LoadData();
                MessageBox.Show("Data updated Successfully ", "Update Successfull", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            else
            {
                MessageBox.Show("NO record deleted, plz check StudentId", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtStudentName.Focus();

            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtStudentName.Text != "" && txtFatherName.Text != "" && txtClass.Text != "" && txtFee.Text != "" && txtPhone.Text != "")
            {
                txtStudentName.Focus();
                SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
                SqlCommand cmd = new SqlCommand("DELETE FROM FeeTb WHERE StudentId = @StudentId", con);
                cmd.Parameters.AddWithValue("StudentId", txtStudentId.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                LoadData();
                MessageBox.Show("Data deleted Successfully ", "delete Successfull", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            else
            {
                MessageBox.Show("NO record deleted, plz check StudentId", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtStudentName.Focus();

            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (txtStudentName.Text != "" || txtFatherName.Text != "" || txtFee.Text != "" || txtClass.Text != "" || txtPhone.Text != "")
            {

                ClearFields();
                MessageBox.Show("Fields cleared successfully.", "successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Fields are already cleared.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentName.Focus();
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
           
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex > 0)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    txtStudentId.Text = row.Cells[0].Value?.ToString();
                    txtStudentName.Text = row.Cells[1].Value?.ToString();
                    txtFatherName.Text = row.Cells[2].Value?.ToString();
                    txtClass.Text = row.Cells[3].Value?.ToString();
                    txtFee.Text = row.Cells[4].Value?.ToString();
                    txtPhone.Text = row.Cells[5].Value?.ToString();
                    txtStudentName.Focus();


                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                txtStudentName.Focus();


            }
        }

        private void txtStudentName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtFatherName.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtFatherName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtClass.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtClass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtFee.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtFee_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPhone.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void Fees_Load(object sender, EventArgs e)
        {
            txtStudentName.Focus();
            LoadData();
            ShowNextId();
            

        }

        private void txtStudentName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtStudentName_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtFatherName.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtFatherName_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtClass.Focus();
                e.SuppressKeyPress = true;
            }

        }

        private void txtClass_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtFee.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtFee_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPhone.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtFee_KeyPress(object sender, KeyPressEventArgs e)
        {
            // صرف digits allow ہوں
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }

        }


    }
}
