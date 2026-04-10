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
using System.Net.NetworkInformation;

namespace HotelManagement2 
{
    public partial class Clientinfo : Form
    {
       SqlConnection Con=new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\adesesan abiodun\OneDrive\Documents\ImperialHoteldb.mdf"";Integrated Security=True;Connect Timeout=30");
        public void populated()
        {
            Con.Open();
            string Myquery = "select * from Client_tbl";
            SqlDataAdapter da = new SqlDataAdapter(Myquery,Con);
            SqlCommandBuilder cbuilder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            ClientGridview.DataSource = ds.Tables[0];

            Con.Close();
        }
        public Clientinfo()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Datelbl.Text = DateTime.Now.ToLongTimeString();
             
        }

        private void Clientinfo_Load(object sender, EventArgs e)
        {
            Datelbl.Text = DateTime.Now.ToLongTimeString();
            timer1.Start();
            populated();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("insert into Client_tbl values(" +clientidtbl.Text+",'"+clientnametb.Text+"','"+clientphonetb.Text+"','"+clientctrycb.SelectedItem.ToString()+"')",Con);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Client Sucessfully Added");
            Con.Close();
            populated();
        }

        private void ClientGridview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            clientidtbl.Text = ClientGridview.SelectedRows[0].Cells[0].Value.ToString();
            clientnametb.Text = ClientGridview.SelectedRows[0].Cells[1].Value.ToString();
            clientphonetb.Text = ClientGridview.SelectedRows[0].Cells[2].Value.ToString();

        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            Con.Open();
            string query = "Delete from client_tbl where Clientid = " + clientidtbl.Text + "";
            SqlCommand cmd = new SqlCommand(query,Con);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Client Sucessfuly Deleted");
            Con.Close();
            populated();

        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            Con.Open();
            string myquery = "UPDATE Client_tbl set ClientId= '" + clientidtbl.Text + "',clientName = '" + clientnametb.Text + "',Clientphone='" + clientphonetb.Text + "',ClientCountry = '" + clientctrycb.SelectedItem.ToString() + "'";
            SqlCommand cmd = new SqlCommand(myquery, Con);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Client Sucessfully Edited");
            Con.Close();
            populated();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Con.Open();
            string Myquery = "select * from Client_tbl where ClientName='"+ClientSearchtb.Text+"'";
            SqlDataAdapter da = new SqlDataAdapter(Myquery, Con);
            SqlCommandBuilder cbuilder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            ClientGridview.DataSource = ds.Tables[0]; 
            Con.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            populated();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            MainForm bck = new MainForm();
            bck.Show();
            this.Hide();
        }

        private void clientctrycb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ClientSearchtb_TextChanged(object sender, EventArgs e)
        {

        }

        private void Datelbl_Click(object sender, EventArgs e)
        {

        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }
    }
}
