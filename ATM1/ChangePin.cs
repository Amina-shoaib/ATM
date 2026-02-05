using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATM1
{
    public partial class ChangePin : Form
    {
        public ChangePin()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-B0VB63U\SQLEXPRESS;Initial Catalog=ATM;Integrated Security=True;Encrypt=False");
        string Acc = login.accountNum;
        private void button1_Click(object sender, EventArgs e)
        {
            if (Pin1Tb.Text == "" || Pin2Tb.Text == "") 
            {
                MessageBox.Show("Enter new and confirm pin");
            }
           else if(Pin2Tb.Text!=Pin1Tb.Text)
                {
                MessageBox.Show(" New pin and confirm are different");
            }
            else
            {
               // newBalance = oldBalance + Convert.ToInt32(DepositAmtLbl.Text);
                try

                {
                    Con.Open();
                    string query = "Update AccountTbl set pin = " + Pin1Tb.Text + " where AccNum= '" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show(" Pin change successfully");
                    Con.Close();
                    login log = new login();
                    log.Show();
                    this.Hide();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        
    }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void DepositAmtLbl_TextChanged(object sender, EventArgs e)
        {

        }

        private void Pin2Tb_TextChanged(object sender, EventArgs e)
        {

        }

        private void Pin1Tb_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
