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
namespace ATM1
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-B0VB63U\SQLEXPRESS;Initial Catalog=ATM;Integrated Security=True;Encrypt=False");
        public static string accountNum;
        private void AccNumTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void SignUPBtn_Click(object sender, EventArgs e)
        {
            Account acc = new Account();
            acc.Show();
            this.Hide();
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit(); 
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            Con.Open();
            SqlDataAdapter sda =new SqlDataAdapter("select count(*) from AccountTbl where AccNum='"+AccNumTb.Text+"' and pin= "+PinTb.Text+" ",Con); 
           DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows[0][0].ToString()== "1")
                {
                accountNum = AccNumTb.Text;
                Home home = new Home();
                home.Show();
                this.Hide();
                Con.Close();
            }
            else
            {
                MessageBox.Show("wrong Account Number or PIN Code");
            }
            Con.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
