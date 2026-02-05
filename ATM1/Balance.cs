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
    public partial class Balance : Form
    {
        public Balance()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-B0VB63U\SQLEXPRESS;Initial Catalog=ATM;Integrated Security=True;Encrypt=False");

        public void GetBalanceMethod()
        {
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter(" select Balance from AccountTbl where AccNum = '"+AccNumLbl.Text+"'", Con);
            DataTable dt = new DataTable(); 
            sda.Fill(dt);
            BalanceLbl.Text = dt.Rows[0][0].ToString();
            Con.Close();
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();    
            this.Close();
        }

        private void Balance_Load(object sender, EventArgs e)
        {
            AccNumLbl.Text= login.accountNum;
            GetBalanceMethod();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
