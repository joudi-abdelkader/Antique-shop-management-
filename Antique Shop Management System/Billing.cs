using Microsoft.VisualBasic.Devices;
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
using System.Xml.Linq;

namespace Antique_Shop_Management_System
{
    public partial class Billing : Form
    {
        private static int id = 0;
        int gtotal = 0;


        public Billing()
        {

            InitializeComponent();
            GetCustomer();
            displayProduct();
            GetCustName();
            displayTransiction();
        }
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-AR6J3GF\SQLEXPRESS; Initial catalog =AntiquesShopDb; Integrated Security =True;");

        private void GetCustomer()
        {
            string query1 = "Select CustId  from CustomerTbl";
            SqlCommand cmd1 = new SqlCommand(query1, con);
            try
            {
                con.Open();
                SqlDataReader reader = cmd1.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Columns.Add("CustId", typeof(int));
                dt.Load(reader);
                CutCB.ValueMember = "CustId";
                CutCB.DataSource = dt;


            }
            catch (Exception ex)
            {
            }
            finally
            {
                con.Close();
            }

        }
        public void displayProduct()
        {
            string query6 = "Select * from ProductTbl";
            SqlCommand cmd6 = new SqlCommand(query6, con);
            try
            {
                con.Open();
                SqlDataReader reader = cmd6.ExecuteReader();
                lstProd.Items.Clear();
                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(
                        reader["PrId"].ToString());
                    item.SubItems.Add(reader["PrName"].ToString());
                    item.SubItems.Add(reader["PrCat"].ToString());
                    item.SubItems.Add(reader["PrQty"].ToString());
                    item.SubItems.Add(reader["PrPrice"].ToString());

                    item.Tag = reader["PrId"].ToString();

                    lstProd.Items.Add(item);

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
        public void displayTransiction()
        {
            string query2 = "Select * from BillTbl";
            SqlCommand cmd2 = new SqlCommand(query2, con);
            try
            {
                con.Open();
                SqlDataReader reader = cmd2.ExecuteReader();
                lsTrans.Items.Clear();
                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(
                        reader["BDate"].ToString());
                    item.SubItems.Add(reader["CustId"].ToString());
                    item.SubItems.Add(reader["CustName"].ToString());
                    item.SubItems.Add(reader["EmpName"].ToString());
                    item.SubItems.Add(reader["Amt"].ToString());
                    lsTrans.Items.Add(item);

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
        public void GetCustName()
        {
            string query3 = "Select * from CustomerTbl where CustId='" + CutCB.SelectedValue.ToString() + "'"; ;
            SqlCommand cmd3 = new SqlCommand(query3, con);
            try
            {
                con.Open();

                DataTable dt = new DataTable();
                SqlDataAdapter adapt = new SqlDataAdapter(cmd3);
                adapt.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    CustName.Text = dr["CustName"].ToString();
                }


            }
            catch (Exception ex)
            {
            }
            finally
            {
                con.Close();
            }

        }



        private void CutCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetCustName();
        }
        private void UpdateStock()
        {
            if (lstProd.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lstProd.SelectedItems[0];
                string prId = selectedItem.Tag.ToString();
                string prQty = PrQuantity.Text;

                try
                {
                    con.Open();

                    string getCurrentQtyQuery = $"SELECT PrQty FROM ProductTbl WHERE PrId = '{prId}'";
                    SqlCommand getCurrentQtyCmd = new SqlCommand(getCurrentQtyQuery, con);
                    int currentQty = Convert.ToInt32(getCurrentQtyCmd.ExecuteScalar());


                    int newQty = currentQty - Convert.ToInt32(prQty);

                    if (newQty < 0)
                    {
                        MessageBox.Show("Insufficient stock!");
                        return;
                    }

                    string query4 = $"UPDATE ProductTbl SET [PrQty]='{newQty}' WHERE PrId= '{prId}'";
                    SqlCommand cmd4 = new SqlCommand(query4, con);
                    cmd4.ExecuteNonQuery();

                    MessageBox.Show("Stock updated successfully.");

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                }
                displayProduct();
            }
            else
            {
                MessageBox.Show("You Should Select a Product First!");
            }
        }

        private void lstProd_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstProd.SelectedItems.Count > 0)
            {
                ListViewItem list = lstProd.SelectedItems[0];
                PrName.Text = list.SubItems[1].Text;
                PrPrice.Text = list.SubItems[4].Text;


            }
        }

        private void savebtn_Click(object sender, EventArgs e)
        {


            if (lstProd.SelectedItems.Count == 0 || PrQuantity.Text == "")
            {

                MessageBox.Show("Missing Information");

            }

            else
            {

                ListViewItem list = lstProd.SelectedItems[0];
                string quatity = list.SubItems[3].Text;
                if (int.Parse(PrQuantity.Text) > int.Parse(quatity))
                {
                    MessageBox.Show("No Enough In House");
                    return;

                }
                id++;

                string prprice = PrPrice.Text;
                string prqty = PrQuantity.Text;

                int total = int.Parse(prprice) * int.Parse(prqty);
                gtotal = gtotal + total;
                ListViewItem item = new ListViewItem();
                item = new ListViewItem(id.ToString());
                item.SubItems.Add(prprice);
                item.SubItems.Add(prqty);
                item.SubItems.Add(total.ToString());
                lsBill.Items.Add(item);
                grandtotal.Text = "Grand Total " + gtotal;

                UpdateStock();

                PrPrice.Text = "";
                PrQuantity.Text = "";
                PrName.Text = "";




            }


        }

        private void resetbtn_Click(object sender, EventArgs e)
        {
            PrPrice.Text = "";
            PrQuantity.Text = "";
            PrName.Text = "";

        }

        private void PrintBtn_Click(object sender, EventArgs e)
        {

            InsertBill();
            lsBill.Items.Clear();
            gtotal = 0;
            grandtotal.Text = "Grand Total " + gtotal;

        }
        private void InsertBill()
        {
            string date1 = DateTime.Today.Date.ToString();
            string custid = CutCB.SelectedValue.ToString();
            string custname = CustName.Text;
            string Empname = emplabel.Text;
            string amout = gtotal.ToString();
            string sql = $"SELECT EmpNum FROM EmployeeTbl WHERE EmpName = '{Empname}'";

            SqlCommand cm = new SqlCommand(sql, con);

            if (custid == string.Empty || custname == string.Empty || Empname == string.Empty || amout == "Grand Total")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();

                    object result = cm.ExecuteScalar();

                    if (result != null)
                    {
                        int empnum = Convert.ToInt32(result);

                        string query = $"INSERT INTO BillTbl ([BDate], [CustId], [CustName], [EmpName], [Amt], [EmpNum]) VALUES ('{date1}', '{custid}', '{custname}', '{Empname}', '{amout}', {empnum})";
                        SqlCommand cmd = new SqlCommand(query, con);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Bill saved");
                    }
                    else
                    {
                        MessageBox.Show("Employee not found!");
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

                displayTransiction();
            }
        }


        private void HomeLabel_Click(object sender, EventArgs e)
        {
            Home ob = new Home();
            ob.Show();
            this.Hide();
        }

        private void CustomerLabel_Click(object sender, EventArgs e)
        {
            customers ob = new customers();
            ob.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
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

        private void Billing_Load(object sender, EventArgs e)
        {
            emplabel.Text = empSession.EmployeeName;



        }

        private void loglb_Click(object sender, EventArgs e)
        {
            Login ob = new Login();
            ob.Show();
            this.Hide();
        }
    }
}
