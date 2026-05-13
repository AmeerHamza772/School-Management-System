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
    public partial class Teacher : Form
    {
        public Teacher()
        {
            InitializeComponent();
        }



        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker2.CustomFormat = "dd/MM/yyyy";
        }

        private void dateTimePicker1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                dateTimePicker2.CustomFormat = "";
            }
            if (e.KeyCode == Keys.Enter)
            {
                txtGender.Focus();
                e.SuppressKeyPress = true;
            }
        }

        void ClearFields()
        {
            txtTeacherName.Text = "";
            txtQualification.Text = "";
            txtGender.Text = "";
            txtAddress.Text = "";
            txtContact.Text = "";
            dateTimePicker2.Value = DateTime.Now;
            txtTeacherName.Focus();
        }



        private void ShowNextId()
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
            string query = "SELECT ISNULL(MAX(TeacherId),0) +1 FROM TeacherTb";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            txtTeacherId.Text = cmd.ExecuteScalar().ToString();
            txtTeacherName.Focus();
            con.Close();


        }

        void LoadData()
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
            SqlCommand cmd = new SqlCommand("SELECT * FROM TeacherTb", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView2.DataSource = dt;
            foreach (DataGridViewColumn col in dataGridView2.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            txtTeacherName.Focus();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (txtAddress.Text != "" || txtContact.Text != "" || txtGender.Text != "" || txtQualification.Text != "" || txtTeacherName.Text != "" || dateTimePicker2.Text != "")
            {

                ClearFields();
                MessageBox.Show("Fields cleared successfully.", "successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Fields are already cleared.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void lblTeacherName_Click(object sender, EventArgs e)
        {

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if(txtTeacherName.Text != " " && txtQualification.Text != "" && txtGender.Text != "" && txtContact.Text != "" && txtAddress.Text != "")
            {
                SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO TeacherTb VALUES (@TeacherName,@Qualification,@Enrollment,@Gender,@Contact,@Address)", con);
                cmd.Parameters.AddWithValue("@TeacherName", txtTeacherName.Text);
                cmd.Parameters.AddWithValue("@Qualification", txtQualification.Text);
                cmd.Parameters.AddWithValue("@Enrollment", dateTimePicker2.Value);
                cmd.Parameters.AddWithValue("@Gender", txtGender.Text);
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                
                cmd.ExecuteNonQuery();
                con.Close();
                LoadData();
                MessageBox.Show("Record Successfully Inserted", "Insert Successful",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowNextId();
                ClearFields();
                txtTeacherName.Focus();
            }
            else
            {
                txtTeacherName.Focus();
                MessageBox.Show("No record inserted. Check TeacherId.","Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtTeacherName.Text != " " && txtQualification.Text != "" && txtGender.Text != "" && txtContact.Text != "" && txtAddress.Text != "")
            {
                txtTeacherName.Focus();
                SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
                SqlCommand cmd = new SqlCommand("UPDATE TeacherTb  SET TeacherName=@TeacherName,Qualification=@Qualification,Enrollment=@Enrollment,Gender=@Gender,Contact=@Contact,Address=@Address WHERE TeacherId=@TeacherId", con);
                cmd.Parameters.AddWithValue("@TeacherId", txtTeacherId.Text);
                cmd.Parameters.AddWithValue("@TeacherName", txtTeacherName.Text);
                cmd.Parameters.AddWithValue("@Qualification", txtQualification.Text);
                cmd.Parameters.AddWithValue("@Enrollment", dateTimePicker2.Value);
                cmd.Parameters.AddWithValue("@Gender", txtGender.Text);
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                LoadData();
                MessageBox.Show("Record Successfully Updated", "Update Successful",MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                txtTeacherName.Focus();
            }
            else
            {
                txtTeacherName.Focus();
                MessageBox.Show("No record updated. Check TeacherId.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }

        }



        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtTeacherName.Text != " " && txtQualification.Text != "" && txtGender.Text != "" && txtContact.Text != "" && txtAddress.Text != "")
            {
                txtTeacherName.Focus();
                SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE TeacherTb  WHERE TeacherId=@TeacherId", con);
                
                cmd.Parameters.AddWithValue("@TeacherId", txtTeacherId.Text);

                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Record Successfully Deleted", "Delete Successful",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearFields();
            }
            else
            {
                txtTeacherName.Focus();
                MessageBox.Show("No record deleted. Check StudentId.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void txtTeacherName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtQualification.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtQualification_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker2.CustomFormat = "dd/MM/yyyy";

        }

        private void txtQualification_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                dateTimePicker2.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void dateTimePicker2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtGender.Focus();
                e.SuppressKeyPress = true;
            }
        }


        private void txtGender_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {

                txtContact.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtContact_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtAddress.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void Teacher_Load(object sender, EventArgs e)
        {
            txtTeacherName.Focus();
            LoadData();
            ShowNextId();
            
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView2.Rows[e.RowIndex];

                    //MessageBox.Show("Row clicked"); // debug

                    txtTeacherId.Text = row.Cells[0].Value?.ToString();
                    txtTeacherName.Text = row.Cells[1].Value?.ToString();
                    txtQualification.Text = row.Cells[2].Value?.ToString();

                    if (row.Cells[3].Value != null)
                        dateTimePicker2.Value = Convert.ToDateTime(row.Cells[3].Value);

                    txtGender.Text = row.Cells[4].Value?.ToString();
                    txtContact.Text = row.Cells[5].Value?.ToString();
                    txtAddress.Text = row.Cells[6].Value?.ToString();
                    txtTeacherName.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
