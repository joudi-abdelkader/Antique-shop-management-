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

namespace Antique_Shop_Management_System
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-AR6J3GF\SQLEXPRESS; Initial catalog =AntiquesShopDb; Integrated Security =True;");
        private void btn_log_Click(object sender, EventArgs e)
        {
            string username = Employee.Text;
            string password = Password.Text;
            string query = $"SELECT * FROM EmployeeTbl WHERE EmpName='{username}' AND EmpPass = '{password}'";
            SqlCommand cmd = new SqlCommand(query, con);
            
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                reader.Read();
                string empName = reader["EmpName"].ToString();
                empSession.EmployeeName = empName;
                Home ob = new Home();
                ob.Show();
                this.Hide();
                

            }
            else
            {
                MessageBox.Show("Username Or Password Incorrect");
                Employee.Text = "";
                Password.Text = "";

            }
            con.Close();

        }

        private void label4_Click(object sender, EventArgs e)
        {
            string name = "Admin";
            empSession.EmployeeName = name;
            Employees ob = new  Employees();
            ob.Show();
            this.Hide();

        }
    }
}
