using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelManagement2
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 login=new Form1();
            login.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Clientinfo cl = new Clientinfo();
            cl.Show();
            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Staffinfo st = new Staffinfo();
            st.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Roominfo ro = new Roominfo();
            ro.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ReservationInfo re = new ReservationInfo();
            re.Show();
            this.Hide();
        }
    }
}
