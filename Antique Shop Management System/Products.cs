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
    public partial class Products : Form
    {
        public Products()
        {
            InitializeComponent();
            displayProduct();
        }
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-AR6J3GF\SQLEXPRESS; Initial catalog =AntiquesShopDb; Integrated Security =True;");
        public void displayProduct()
        {
            string query1 = "Select * from ProductTbl";
            SqlCommand cmd = new SqlCommand(query1, con);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                lstProd.Items.Clear();
                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(
                        reader["PrName"].ToString());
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
        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (lstProd.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lstProd.SelectedItems[0];
                string prId = selectedItem.Tag.ToString();



                string query2 = $"DELETE from ProductTbl where PrId= '{prId}'";
                SqlCommand cmd2 = new SqlCommand(query2, con);
                try
                {
                    con.Open();
                    cmd2.ExecuteNonQuery();
                    MessageBox.Show("Product Deleted Succesfully");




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
                prodName.Text = "";
                prodQty.Text = "";
                prodPrice.Text = "";
                prodCtg.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("You Should Select a Product First!");

            }

        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            string prName = prodName.Text;
            string prCat = prodCtg.SelectedItem.ToString();
            string prQty = prodQty.Text;
            string prPrice = prodPrice.Text;


            if (prodName.Text == string.Empty || prodPrice.Text == string.Empty || prodQty.Text == string.Empty || prodCtg.SelectedIndex < 0)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                string query = $"INSERT INTO ProductTbl ([PrName],[PrCat],[PrQty],[PrPrice])VALUES('{prName}','{prCat}','{prQty}','{prPrice}')";
                SqlCommand cmd = new SqlCommand(query, con);
                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product Added");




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
                prodName.Text = "";
                prodQty.Text = "";
                prodPrice.Text = "";
                prodCtg.SelectedIndex = 0;

            }

        }

        private void btn_edit_Click(object sender, EventArgs e)
        {

            if (lstProd.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lstProd.SelectedItems[0];
                string prId = selectedItem.Tag.ToString();
                string prName = prodName.Text;
                string prCat = prodCtg.SelectedItem.ToString();
                string prQty = prodQty.Text;
                string prPrice = prodPrice.Text;


                string query1 = $"UPDATE ProductTbl set [PrName]='{prName}',[PrCat]='{prCat}',[PrQty]='{prQty}',[PrPrice]= '{prPrice}' where PrId= '{prId}'";
                SqlCommand cmd1 = new SqlCommand(query1, con);
                try
                {
                    con.Open();
                    cmd1.ExecuteNonQuery();
                    MessageBox.Show("Product Updated Succesfully");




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
                prodName.Text = "";
                prodQty.Text = "";
                prodPrice.Text = "";
                prodCtg.SelectedIndex = 0;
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
                prodName.Text = list.Text;
                prodCtg.Text = list.SubItems[1].Text;
                prodQty.Text = list.SubItems[2].Text;
                prodPrice.Text = list.SubItems[3].Text;






            }

        }

        private void HomeLabel_Click(object sender, EventArgs e)
        {
            Home ob = new Home();
            ob.Show();
            this.Hide();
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

        private void CustomerLabel_Click(object sender, EventArgs e)
        {
            customers ob = new customers();
            ob.Show();
            this.Hide();
        }

        private void BillingLabel_Click(object sender, EventArgs e)
        {
            Billing ob = new Billing();
            ob.Show();
            this.Hide();

        }

        private void Products_Load(object sender, EventArgs e)
        {
            emplabel.Text = empSession.EmployeeName;
        }

        private void loglable_Click(object sender, EventArgs e)
        {
            Login ob = new Login();
            ob.Show();
            this.Hide();
        }
    }
}
