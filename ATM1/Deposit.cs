using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATM1
{
    public partial class Deposit : Form
    {
        public Deposit()
        {
            InitializeComponent();
        }
       
       SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-B0VB63U\SQLEXPRESS;Initial Catalog=ATM;Integrated Security=True;Encrypt=False");
        int oldBalance, newBalance;
        string Acc = login.accountNum;
        public void GetBalanceMethod()
        {
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter(" select Balance from AccountTbl where AccNum = '" + Acc + "'", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            oldBalance =Convert.ToInt32( dt.Rows[0][0].ToString());
            Con.Close();
        }
        private void AddTransctionMethod()
        {
            string transactionType = "Deposit";
            try
            {
                
               
                Con.Open();
                string query = "insert into TransactionTbl values('" + Acc + "' ,'" + transactionType + "', " + DepositAmtLbl.Text + " ,'" +DateTime.Today.ToString()+"' )";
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
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Deposit_Load(object sender, EventArgs e)
        {
            GetBalanceMethod();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(DepositAmtLbl.Text== "" || Convert.ToInt32(DepositAmtLbl.Text) <= 0)
            {
                MessageBox.Show("Enter ammount to Deposit");
            }
            else
            {
                newBalance = oldBalance + Convert.ToInt32(DepositAmtLbl.Text);
                try
                
                {
                    Con.Open();
                    string query = "Update AccountTbl set Balance = " + newBalance + " where AccNum= '" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show(" Ammount successfully Deposit");
                    Con.Close();
                    AddTransctionMethod();
                    Home home = new Home();
                    home.Show();
                    this.Hide();
                }
                catch(Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
