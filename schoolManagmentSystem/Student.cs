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
    public partial class Student : Form
    {
        public Student()
        {
            InitializeComponent();
        }
        

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
        }

        private void dateTimePicker1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                dateTimePicker1.CustomFormat = "";
            }
            if (e.KeyCode == Keys.Enter)
            {
                txtGender.Focus();
                e.SuppressKeyPress = true;
            }
        }

        //data load function
        void LoadData()
        {
            SqlConnection con = new SqlConnection(@"Data Source =DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;TrustServerCertificate=True");
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM [Table]",con);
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
            txtStudentName.Text = "";
            txtFatherName.Text = "";
            txtClass.Text = "";
            txtGender.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
            dateTimePicker1.Value = DateTime.Now;
            txtStudentName.Focus();
        }


        //auto index increament with screen display
        private void ShowNextId()
        {
            SqlConnection con = new SqlConnection(@"Data Source =DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;TrustServerCertificate=True");
            string query = "SELECT ISNULL(MAX(StudentId),0) +1 FROM [Table]";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            txtStudentId.Text = cmd.ExecuteScalar().ToString();
            txtStudentName.Focus();
            con.Close();


        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
      
            if(txtStudentName.Text != "" && txtFatherName.Text != "" && txtClass.Text != "" && txtGender.Text != "" && txtAddress.Text != "" && txtPhone.Text != "") {
            txtStudentName.Focus();
            SqlConnection con = new SqlConnection(@"Data Source =DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;TrustServerCertificate=True");
            SqlCommand cmd = new SqlCommand("INSERT INTO [Table] VALUES(@StudentName,@FatherName,@Class,@Dob,@Gender,@Phone,@Address)",con);
            cmd.Parameters.AddWithValue("@StudentName", txtStudentName.Text);
            cmd.Parameters.AddWithValue("@FatherName", txtFatherName.Text);
            cmd.Parameters.AddWithValue("@Class", txtClass.Text);
            cmd.Parameters.AddWithValue("@Dob", dateTimePicker1.Value);
            cmd.Parameters.AddWithValue("@Gender", txtGender.Text);
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            LoadData();
            
            MessageBox.Show("Record Successfully Inserted","Insert Successfull",MessageBoxButtons.OK,MessageBoxIcon.Information);
                ShowNextId();
                ClearFields();
            txtStudentName.Focus();
            }
            else
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }
   
        private void btnClear_Click(object sender, EventArgs e)
        {
        }



        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    //MessageBox.Show("Row clicked"); // debug

                    txtStudentId.Text = row.Cells[0].Value?.ToString();
                    txtStudentName.Text = row.Cells[1].Value?.ToString();
                    txtFatherName.Text = row.Cells[2].Value?.ToString();
                    txtClass.Text = row.Cells[3].Value?.ToString();

                    if (row.Cells[4].Value != null)
                        dateTimePicker1.Value = Convert.ToDateTime(row.Cells[4].Value);

                    txtGender.Text = row.Cells[5].Value?.ToString();
                    txtPhone.Text = row.Cells[6].Value?.ToString();
                    txtAddress.Text = row.Cells[7].Value?.ToString();
                    txtStudentName.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void btnClear_Click_1(object sender, EventArgs e)
        {
            if (txtStudentName.Text != "" || txtFatherName.Text != "" || txtClass.Text != "" || txtGender.Text != "" || txtAddress.Text != "" || txtPhone.Text != "")
            {

                ClearFields();
            }
            else
            {
                MessageBox.Show("Fields are already cleared.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }

        }

        private void Student_Load(object sender, EventArgs e)
        {
            txtStudentName.Focus();
            LoadData();
            ShowNextId();
            
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtStudentName.Text != "" && txtFatherName.Text != "" && txtClass.Text != "" && txtGender.Text != "" && txtAddress.Text != "" && txtPhone.Text != "")
            {
                txtStudentName.Focus();
                SqlConnection con = new SqlConnection(@"Data Source =DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;TrustServerCertificate=True");

                SqlCommand cmd = new SqlCommand(
                    "UPDATE [Table] SET StudentName=@StudentName, FatherName=@FatherName, Class=@Class, Dob=@Dob, Gender=@Gender, Phone=@Phone, Address=@Address WHERE StudentId=@StudentId",
                    con);
                cmd.Parameters.AddWithValue("@StudentId", txtStudentId.Text); // IMPORTANT
                cmd.Parameters.AddWithValue("@StudentName", txtStudentName.Text);
                cmd.Parameters.AddWithValue("@FatherName", txtFatherName.Text);
                cmd.Parameters.AddWithValue("@Class", txtClass.Text);
                cmd.Parameters.AddWithValue("@Dob", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@Gender", txtGender.Text);
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);

                con.Open();
                int rows = cmd.ExecuteNonQuery();
                con.Close();

                if (rows > 0)
                {
                    MessageBox.Show("Record Successfully Updated", "Update Successful",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("No record updated. Check StudentId.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error
                        );
                    txtStudentName.Focus();
                }
            }
            else
            {
                MessageBox.Show("No record updated. Check StudentId.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error
                        );

            }


        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)

        {
            if (txtStudentName.Text != "" && txtFatherName.Text != "" && txtClass.Text != "" && txtGender.Text != "" && txtAddress.Text != "" && txtPhone.Text != "")
            {
                txtStudentName.Focus();
                SqlConnection con = new SqlConnection(@"Data Source =DESKTOP-Q0PASOD;Initial Catalog=SchoolDb;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM [Table] WHERE StudentId=@StudentId", con);
                cmd.Parameters.AddWithValue("@StudentId", txtStudentId.Text);
                var rows = cmd.ExecuteNonQuery();
                con.Close();

                if (rows > 0)
                {
                    MessageBox.Show("Record Successfully Deleted", "Delete Successful",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("No record deleted. Check StudentId.");
                }

                txtStudentName.Focus();
            }
            else
            {
                MessageBox.Show("No record deleted. Check StudentId.", "Validation Error",
                       MessageBoxButtons.OK, MessageBoxIcon.Error
                       );
                txtStudentName.Focus();
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGender_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFatherName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtStudentName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtStudentId_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void lblClass_Click(object sender, EventArgs e)
        {

        }

        private void lblFatherName_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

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
                dateTimePicker1.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtGender_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPhone.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtAddress.Focus();
                e.SuppressKeyPress = true;
            }
        }
    }
}

