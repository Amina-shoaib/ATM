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

namespace ATM1
{
    public partial class FastCash : Form
    {
        public FastCash()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-B0VB63U\SQLEXPRESS;Initial Catalog=ATM;Integrated Security=True;Encrypt=False");
        string Acc = login.accountNum;
        int balance, newBalance, amount=0;
        public void GetBalanceMethod()
        {
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter(" select Balance from AccountTbl where AccNum = '" + Acc + "'", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            BalanceLbl.Text = "Balance Rs:" + dt.Rows[0][0].ToString();
            balance = Convert.ToInt32(dt.Rows[0][0].ToString());
            Con.Close();
        }
        private void AddTransctionMethod()
        {
            string transactionType = "Widthdraw";
            try
            {


                Con.Open();
                string query = "insert into TransactionTbl values('" + Acc + "' ,'" + transactionType + "', " + amount + " ,'" + DateTime.Today.ToString() + "' )";
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.ExecuteNonQuery();
                //MessageBox.Show("Account created successfully");
                Con.Close();

            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);

            }

        }
        private void button8_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (balance < 5000)
            {
                MessageBox.Show(" Balance can't be negative ");
            }
            else
            {
                amount = 5000;
                newBalance = balance - 5000;
                try

                {
                   
                    Con.Open();
                    string query = "Update AccountTbl set Balance = " + newBalance + " where AccNum= '" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show(" Ammount successfully Withdraw");
                    Con.Close();
                    AddTransctionMethod();
                    Home home = new Home();
                    home.Show();
                    this.Hide();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (balance < 100)
            {
                MessageBox.Show(" Balance can't be negative ");
            }
            else
            {
                amount = 100;
                newBalance = balance - 100;
                try

                {
                    Con.Open();
                    string query = "Update AccountTbl set Balance = " + newBalance + " where AccNum= '" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show(" Ammount successfully Withdraw");
                    Con.Close();
                    AddTransctionMethod();
                    Home home = new Home();
                    home.Show();
                    this.Hide();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (balance < 500)
            {
                MessageBox.Show(" Balance can't be negative ");
            }
            else
            {
                amount = 500;
                newBalance = balance - 500;
                try

                {
                    Con.Open();
                    string query = "Update AccountTbl set Balance = " + newBalance + " where AccNum= '" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show(" Ammount successfully Withdraw");
                    Con.Close();
                    AddTransctionMethod();
                    Home home = new Home();
                    home.Show();
                    this.Hide();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (balance < 1000)
            {
                MessageBox.Show(" Balance can't be negative ");
            }
            else
            {
                amount = 1000;
                newBalance = balance - 1000;
                try

                {
                    Con.Open();
                    string query = "Update AccountTbl set Balance = " + newBalance + " where AccNum= '" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show(" Ammount successfully Withdraw");
                    Con.Close();
                    AddTransctionMethod();
                    Home home = new Home();
                    home.Show();
                    this.Hide();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (balance < 2000)
            {
                MessageBox.Show(" Balance can't be negative ");
            }
            else
            {
                amount =2000;
                newBalance = balance - 2000;
                try

                {
                    Con.Open();
                    string query = "Update AccountTbl set Balance = " + newBalance + " where AccNum= '" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show(" Ammount successfully Withdraw");
                    Con.Close();
                    AddTransctionMethod();
                    Home home = new Home();
                    home.Show();
                    this.Hide();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (balance < 10000)
            {
                MessageBox.Show(" Balance can't be negative ");
            }
            else
            {
                amount = 10000;
                newBalance = balance - 10000;
                try

                {
                    Con.Open();
                    string query = "Update AccountTbl set Balance = " + newBalance + " where AccNum= '" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show(" Ammount successfully Withdraw");
                    Con.Close();
                    AddTransctionMethod();
                    Home home = new Home();
                    home.Show();
                    this.Hide();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void FristCash_Load(object sender, EventArgs e)
        {
            GetBalanceMethod();
        }
    }
}
