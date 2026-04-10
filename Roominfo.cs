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
    public partial class Roominfo : Form
    {
        public Roominfo()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\adesesan abiodun\OneDrive\Documents\ImperialHoteldb.mdf"";Integrated Security=True;Connect Timeout=30");
        public void populated()
        {
            Con.Open();
            string Myquery = "select * from Room_tbl";
            SqlDataAdapter da = new SqlDataAdapter(Myquery, Con);
            SqlCommandBuilder cbuilder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            RoomGridview.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void AddRoomBtn_Click(object sender, EventArgs e)
        {
            string isfree;
            if (Yesradio.Checked == true)
                isfree = "free";
            else 
                isfree = "busy";
            Con.Open();
            SqlCommand cmd = new SqlCommand("insert into Room_tbl values (" + Roomnumtbl.Text + ",'" + Roomphonetb.Text + "','"+ isfree+"')", Con);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Room Sucessfully Added");
            Con.Close();
           populated();
        }

        private void Roominfo_Load(object sender, EventArgs e)
        {
            Datelbl.Text = DateTime.Now.ToLongTimeString();
            timer1.Start();
            populated();
            
        }

        private void RoomGridview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Roomnumtbl.Text = RoomGridview.SelectedRows[0].Cells[0].Value.ToString();
            Roomphonetb.Text = RoomGridview.SelectedRows[0].Cells[1].Value.ToString();
           
        }

        private void DeleteRoomBtn_Click(object sender, EventArgs e)
        {
            Con.Open();
            string query = "Delete from Room_tbl where RoomId = '" + Roomnumtbl.Text + "'";
            SqlCommand cmd = new SqlCommand(query, Con);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Room Sucessfuly Deleted");
            Con.Close();
            populated();
        }

        private void RoomEditBtn_Click(object sender, EventArgs e)
        {
            string isfree;
            if (Yesradio.Checked == true)
                isfree = "free";
            else
                isfree = "busy";
            Con.Open();
            string myquery = "UPDATE Room_tbl set RoomPhone = '" + Roomphonetb.Text + "',RoomFree ='" + isfree + "' where RoomId='" + Roomnumtbl.Text + "'";
            SqlCommand cmd = new SqlCommand(myquery, Con);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Room Sucessfully Edited");
            Con.Close();
            populated();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Con.Open();
            string Myquery = "select * from Room_tbl where RoomId='" + RoomSearchtb.Text + "'";
            SqlDataAdapter da = new SqlDataAdapter(Myquery, Con);
            SqlCommandBuilder cbuilder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            RoomGridview.DataSource = ds.Tables[0];

            Con.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            populated();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainForm bck = new MainForm();
            bck.Show();
            this.Hide();
        }

        private void Datelbl_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Datelbl.Text = DateTime.Now.ToLongTimeString();
        }

        private void RoomSearchtb_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
