using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace schoolManagmentSystem
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Student st =new Student();
            st.Show();
            //this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Teacher t = new Teacher();
            t.Show();
            //this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Fees f = new Fees();
            f.Show();
            //this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Expanse ep = new Expanse();
            ep.Show();
            //this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Dashboard d = new Dashboard();
            d.Show();
            //this.Close();
        }
    }
}
