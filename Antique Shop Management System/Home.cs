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
    public partial class Home : Form
    {
        public Home()
        {

            InitializeComponent();
            countjar();
            countcarpet();
            countfurniture();
            countinstrument();
            countpaint();
            countpot();
        }
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-AR6J3GF\SQLEXPRESS; Initial catalog =AntiquesShopDb; Integrated Security =True;");

        private void labelpro_Click(object sender, EventArgs e)
        {
            Products ob = new Products();
            ob.Show();
            this.Hide();
        }

        private void labelemp_Click(object sender, EventArgs e)
        {
            if (empSession.EmployeeName == "Admin")
            {
                Employees ob = new Employees();
                ob.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Only Admin Can Enter");
            }
        }

        private void labelcust_Click(object sender, EventArgs e)
        {
            customers ob = new customers();
            ob.Show();
            this.Hide();
        }

        private void labelbill_Click(object sender, EventArgs e)
        {
            Billing ob = new Billing();
            ob.Show();
            this.Hide();
        }

        private void Home_Load(object sender, EventArgs e)
        {
            emplab.Text = empSession.EmployeeName;

        }
        private void countjar()
        {
            string cat = "Jar";
            con.Open();
            string q1 = $"Select count(*) from ProductTbl where PrCat='{cat}'";
            SqlDataAdapter sda = new SqlDataAdapter(q1, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            jar.Text = dt.Rows[0][0].ToString();
            con.Close();
        }
        private void countinstrument()
        {
            string cat = "Old musical instruments";
            con.Open();
            string q2 = $"Select count(*) from ProductTbl where PrCat='{cat}'";
            SqlDataAdapter sda1 = new SqlDataAdapter(q2, con);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            mi.Text = dt1.Rows[0][0].ToString();
            con.Close();
        }
        private void countcarpet()
        {
            string cat = "Antique carpet";
            con.Open();
            string q3 = $"Select count(*) from ProductTbl where PrCat='{cat}'";
            SqlDataAdapter sda3 = new SqlDataAdapter(q3, con);
            DataTable dt3 = new DataTable();
            sda3.Fill(dt3);
            carpet.Text = dt3.Rows[0][0].ToString();
            con.Close();
        }
        private void countpaint()
        {
            string cat = "Antique paintings";
            con.Open();
            string q4 = $"Select count(*) from ProductTbl where PrCat='{cat}'";
            SqlDataAdapter sda4 = new SqlDataAdapter(q4, con);
            DataTable dt4 = new DataTable();
            sda4.Fill(dt4);
            paint.Text = dt4.Rows[0][0].ToString();
            con.Close();
        }
        private void countpot()
        {
            string cat = "Antique pots";
            con.Open();
            string q5 = $"Select count(*) from ProductTbl where PrCat='{cat}'";
            SqlDataAdapter sda5 = new SqlDataAdapter(q5, con);
            DataTable dt5 = new DataTable();
            sda5.Fill(dt5);
            pot.Text = dt5.Rows[0][0].ToString();
            con.Close();
        }
        private void countfurniture()
        {
            string cat = "Antique furniture";
            con.Open();
            string q6 = $"Select count(*) from ProductTbl where PrCat='{cat}'";
            SqlDataAdapter sda6 = new SqlDataAdapter(q6, con);
            DataTable dt6 = new DataTable();
            sda6.Fill(dt6);
            furt.Text = dt6.Rows[0][0].ToString();
            con.Close();
        }

        private void loglable_Click(object sender, EventArgs e)
        {
            Login ob = new Login();
            ob.Show();
            this.Hide();
        }
    }
}
