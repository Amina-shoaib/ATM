using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATM1
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            login log = new login();
            log.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FastCash cash = new FastCash();
            cash.Show();
            this.Hide();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Balance bal= new Balance();
            bal.Show();
            this.Hide();    

        }

        private void button6_Click(object sender, EventArgs e)
        {
            MiniStatement Min = new MiniStatement();    
            Min.Show();
            this.Hide();
        }

        private void Home_Load(object sender, EventArgs e)
        {
            AccNumLbl.Text = "Account Number :" + login.accountNum;
        }

        private void AccNumLbl_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Deposit dep = new Deposit();
            dep.Show();
            this.Hide();
        }

        private void SignUPBtn_Click(object sender, EventArgs e)
        {
            ChangePin cPin = new ChangePin();
            cPin.Show();
            this.Hide();

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Withdraw wd = new Withdraw();
            wd.Show();
            this.Hide();
        }
    }
}
