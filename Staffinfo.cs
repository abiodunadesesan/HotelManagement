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
namespace HotelManagement2
{
    public partial class Staffinfo : Form
    { 
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\adesesan abiodun\OneDrive\Documents\ImperialHoteldb.mdf"";Integrated Security=True;Connect Timeout=30");
        public void populated()
        {
            Con.Open();
            string Myquery = "select * from Staff_tbl";
            SqlDataAdapter da = new SqlDataAdapter(Myquery, Con);
            SqlCommandBuilder cbuilder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            StaffGridview.DataSource = ds.Tables[0];
            Con.Close();
        }
        public Staffinfo()
        {
            InitializeComponent();
        }

        private void Staffinfo_Load(object sender, EventArgs e)
        {
            Datelbl.Text = DateTime.Now.ToLongTimeString();
            timer1.Start();
            populated();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("insert into Staff_tbl values(" + Staffidtbl.Text + ",'" + Staffnametb.Text + "','" + staffphonetb.Text + "','" + staffgendercb.SelectedItem.ToString() + "','"+passwordtb.Text+"')", Con);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Staff Sucessfully Added");
            Con.Close();
            populated();
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            Con.Open();
            string myquery = "UPDATE Staff_tbl set staffName = '" + Staffnametb.Text + "',Staffphone='" + staffphonetb.Text +"',Gender= '" + staffgendercb.SelectedItem.ToString() + "',Staffpassword='" + passwordtb.Text + "' where StaffId='" + Staffidtbl.Text + "'";
            SqlCommand cmd = new SqlCommand(myquery, Con);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Staff Sucessfully Edited");
            Con.Close();
            populated();
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            Con.Open();
            string query = "Delete from Staff_tbl where StaffId = " + Staffidtbl.Text + "";
            SqlCommand cmd = new SqlCommand(query, Con);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Staff Sucessfuly Deleted");
            Con.Close();
            populated();
        }

        private void StaffGridview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
            Staffidtbl.Text = StaffGridview.SelectedRows[0].Cells[0].Value.ToString();
            Staffnametb.Text = StaffGridview.SelectedRows[0].Cells[1].Value.ToString();
            staffphonetb.Text = StaffGridview.SelectedRows[0].Cells[2].Value.ToString();
            passwordtb.Text = StaffGridview.SelectedRows[0].Cells[4].Value.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Con.Open();
            string Myquery = "select * from Staff_tbl where staffName='" + StaffSearchtb.Text + "'";
            SqlDataAdapter da = new SqlDataAdapter(Myquery, Con);
            SqlCommandBuilder cbuilder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            StaffGridview.DataSource = ds.Tables[0];

            Con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainForm bck = new MainForm();
            bck.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            populated();
        }

        private void ClientSearchtb_TextChanged(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Datelbl.Text = DateTime.Now.ToLongTimeString();
        }

        private void Datelbl_Click(object sender, EventArgs e)
        {

        }
    }
}

