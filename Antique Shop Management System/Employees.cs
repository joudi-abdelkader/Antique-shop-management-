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
using System.Diagnostics.Eventing.Reader;

namespace Antique_Shop_Management_System
{
    public partial class Employees : Form
    {
        public Employees()
        {
            InitializeComponent();
            displayEmployee();

        }
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-AR6J3GF\SQLEXPRESS; Initial catalog =AntiquesShopDb; Integrated Security =True;");

        public void displayEmployee()
        {
            string query1 = "Select * from EmployeeTbl";
            SqlCommand cmd = new SqlCommand(query1, con);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                lstEmp.Items.Clear();
                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(
                        reader["EmpName"].ToString());
                    item.SubItems.Add(reader["EmpAdd"].ToString());
                    item.SubItems.Add(reader["EmpBd"].ToString());
                    item.SubItems.Add(reader["EmpPhone"].ToString());
                    item.SubItems.Add(reader["EmpPass"].ToString());
                    item.Tag = reader["EmpNum"].ToString();
                    lstEmp.Items.Add(item);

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


        private void btn_save_Click(object sender, EventArgs e)
        {
            string empName = EmpNameTb.Text;
            string empAdd = EmpAddTb.Text;
            string empBd = EmpDobDtp.Value.ToString();
            string empPhone = EmpPhoneTb.Text;
            string empPass = EmpPassTb.Text;

            if (EmpNameTb.Text == string.Empty || EmpAddTb.Text == string.Empty || EmpPhoneTb.Text == string.Empty || EmpPassTb.Text == string.Empty)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                string query = $"INSERT INTO EmployeeTbl ([EmpName],[EmpAdd],[EmpBd],[EmpPhone],[EmpPass])VALUES('{empName}','{empAdd}','{empBd}','{empPhone}','{empPass}')";
                SqlCommand cmd = new SqlCommand(query, con);
                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Employee Added");




                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                }
                displayEmployee();
                EmpNameTb.Text = "";
                EmpAddTb.Text = "";
                EmpPhoneTb.Text = "";
                EmpPassTb.Text = "";
                EmpDobDtp.Value = DateTime.Now;
            }
        }

        private void lstEmp_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstEmp.SelectedItems.Count > 0)
            {
                ListViewItem list = lstEmp.SelectedItems[0];
                EmpNameTb.Text = list.Text;
                EmpAddTb.Text = list.SubItems[1].Text;
                if (DateTime.TryParse(list.SubItems[2].Text, out DateTime birthDate))
                {
                    EmpDobDtp.Value = birthDate;
                }
                EmpPhoneTb.Text = list.SubItems[3].Text;
                EmpPassTb.Text = list.SubItems[4].Text;





            }
        }
        
        private void btn_edit_Click(object sender, EventArgs e)

        {
            if (lstEmp.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lstEmp.SelectedItems[0];
                string empNumber = selectedItem.Tag.ToString();
                string empName = EmpNameTb.Text;
                string empAdd = EmpAddTb.Text;
                string empBd = EmpDobDtp.Value.ToString();
                string empPhone = EmpPhoneTb.Text;
                string empPass = EmpPassTb.Text;



                string query1 = $"UPDATE EmployeeTbl set [EmpName]='{empName}',[EmpAdd]='{empAdd}',[EmpBd]='{empBd}',[EmpPhone]='{empPhone}',[EmpPass]='{empPass}' where EmpNum= '{empNumber}'";
                SqlCommand cmd1 = new SqlCommand(query1, con);
                string query4 = $"UPDATE BillTbl set [EmpName]='{empName}' where EmpNum= '{empNumber}'";
                SqlCommand cmd4= new SqlCommand(query4, con);
                try
                {
                    con.Open();
                    cmd1.ExecuteNonQuery();
                    cmd4.ExecuteNonQuery();
                    MessageBox.Show("Employee Updated Succesfully");




                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                }

                displayEmployee();
                EmpNameTb.Text = "";
                EmpAddTb.Text = "";
                EmpPhoneTb.Text = "";
                EmpPassTb.Text = "";
                EmpDobDtp.Value = DateTime.Now;
            }
            else
            {
                MessageBox.Show("You Should Select an Employee First!");

            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (lstEmp.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lstEmp.SelectedItems[0];
                string empNumber = selectedItem.Tag.ToString();



                string query2 = $"DELETE from EmployeeTbl where EmpNum= '{empNumber}'";
                SqlCommand cmd2 = new SqlCommand(query2, con);
                try
                {
                    con.Open();
                    cmd2.ExecuteNonQuery();
                    MessageBox.Show("Employee Deleted Succesfully");




                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                }

                displayEmployee();
                EmpNameTb.Text = "";
                EmpAddTb.Text = "";
                EmpPhoneTb.Text = "";
                EmpPassTb.Text = "";
                EmpDobDtp.Value = DateTime.Now;
            }
            else
            {
                MessageBox.Show("You Should Select an Employee First!");

            }

        }


        private void CustomerLabel_Click(object sender, EventArgs e)
        {
            customers ob = new customers();
            ob.Show();
            this.Hide();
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

        private void BillingLabel_Click(object sender, EventArgs e)
        {
            Billing ob = new Billing();
            ob.Show();
            this.Hide();

        }

        private void loglabl_Click(object sender, EventArgs e)
        {
            Login ob = new Login();
            ob.Show();
            this.Hide();
        }
    }
}
