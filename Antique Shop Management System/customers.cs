using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Antique_Shop_Management_System
{
    public partial class customers : Form
    {
        public customers()
        {

            InitializeComponent();
            displayCustomer();
        }
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-AR6J3GF\SQLEXPRESS; Initial catalog =AntiquesShopDb; Integrated Security =True;");
        public void displayCustomer()
        {
            string query1 = "Select * from CustomerTbl";
            SqlCommand cmd = new SqlCommand(query1, con);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                lstCust.Items.Clear();
                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(
                        reader["CustName"].ToString());
                    item.SubItems.Add(reader["CustAdd"].ToString());
                    item.SubItems.Add(reader["CustPhone"].ToString());
                    item.Tag = reader["CustId"].ToString();
                    lstCust.Items.Add(item);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            string cusName = CusName.Text;
            string cusAdd = CusAdd.Text;
            string cusPhone = CusPhone.Text;


            if (CusName.Text == string.Empty || CusAdd.Text == string.Empty || CusPhone.Text == string.Empty)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                string query = $"INSERT INTO CustomerTbl ([CustName],[CustAdd],[CustPhone])VALUES('{cusName}','{cusAdd}','{cusPhone}')";
                SqlCommand cmd = new SqlCommand(query, con);
                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer Added");




                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                }
                displayCustomer();
                CusName.Text = "";
                CusAdd.Text = "";
                CusPhone.Text = "";

            }

        }

        private void lstCust_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstCust.SelectedItems.Count > 0)
            {
                ListViewItem list = lstCust.SelectedItems[0];
                CusName.Text = list.Text;
                CusAdd.Text = list.SubItems[1].Text;
                CusPhone.Text = list.SubItems[2].Text;






            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lstCust.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lstCust.SelectedItems[0];
                string cusId = selectedItem.Tag.ToString();
                string cusName = CusName.Text;
                string cusAdd = CusAdd.Text;
                string cusPhone = CusPhone.Text;


                string query1 = $"UPDATE CustomerTbl set [CustName]='{cusName}',[CustAdd]='{cusAdd}',[CustPhone]='{cusPhone}' where CustId= '{cusId}'";
                string query4= $"UPDATE BillTbl set [CustName]='{cusName}' where CustId= '{cusId}'";
                SqlCommand cmd1 = new SqlCommand(query1, con);
                SqlCommand cmd4 = new SqlCommand (query4, con);
                try
                {
                    con.Open();
                    cmd1.ExecuteNonQuery();
                    cmd4.ExecuteNonQuery();
                    MessageBox.Show("Customer Updated Succesfully");




                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                }

                displayCustomer();
                CusName.Text = "";
                CusAdd.Text = "";
                CusPhone.Text = "";
            }
            else
            {
                MessageBox.Show("You Should Select a Customer First!");

            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstCust.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lstCust.SelectedItems[0];
                string cusId = selectedItem.Tag.ToString();



                string query2 = $"DELETE from CustomerTbl where CustId= '{cusId}'";
                SqlCommand cmd2 = new SqlCommand(query2, con);
                try
                {
                    con.Open();
                    cmd2.ExecuteNonQuery();
                    MessageBox.Show("Customer Deleted Succesfully");




                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                }

                displayCustomer();
                CusName.Text = "";
                CusAdd.Text = "";
                CusPhone.Text = "";
            }
            else
            {
                MessageBox.Show("You Should Select a Customer First!");

            }
        }

        private void EmployeeLabel_Click(object sender, EventArgs e)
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

        private void ProductLabel_Click(object sender, EventArgs e)
        {
            Products ob = new Products();
            ob.Show();
            this.Hide();
        }

        private void HomeLabel_Click(object sender, EventArgs e)
        {
            Home ob = new Home();
            ob.Show();
            this.Hide();

        }

        private void label5_Click(object sender, EventArgs e)
        {
            Billing ob = new Billing();
            ob.Show();
            this.Hide();
        }

        private void customers_Load(object sender, EventArgs e)
        {
            emplabel.Text = empSession.EmployeeName;

        }

        private void loglabl_Click(object sender, EventArgs e)
        {
            Login ob = new Login();
            ob.Show();
            this.Hide();
        }
    }
}
