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
    public partial class Withdraw : Form
    {
        public Withdraw()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-B0VB63U\SQLEXPRESS;Initial Catalog=ATM;Integrated Security=True;Encrypt=False");
        int newBalance;
        string Acc = login.accountNum;
        int balance;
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
            string transactionType = "Withdraw";
            try
            {


                Con.Open();
                string query = "insert into TransactionTbl values('" + Acc + "' ,'" + transactionType + "', " + WithdrawAmtLbl.Text + " ,'" + DateTime.Today.ToString() + "' )";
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
        private void WithdrawAmtLbl_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (WithdrawAmtLbl.Text == "")
            {
                MessageBox.Show("Missing Amount");
            }
            else if (Convert.ToInt32(WithdrawAmtLbl.Text) <= 0)
            {
                MessageBox.Show("Enter a valid Amount");
            }
            else if (Convert.ToInt32(WithdrawAmtLbl.Text) > balance)
            {
                MessageBox.Show("Balance can't be negative");
            }
            else
            {
                newBalance = balance - Convert.ToInt32(WithdrawAmtLbl.Text);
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

        private void Withdraw_Load(object sender, EventArgs e)
        {
            GetBalanceMethod();
        }
    }
}
