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
    public partial class ReservationInfo : Form
    {
        public ReservationInfo()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\adesesan abiodun\OneDrive\Documents\ImperialHoteldb.mdf"";Integrated Security=True;Connect Timeout=30");
        DateTime today;
        public void populated()
        {
            Con.Open();
            string Myquery = "select * from Reservation_tbl";
            SqlDataAdapter da = new SqlDataAdapter(Myquery, Con);
            SqlCommandBuilder cbuilder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            ReservationGridview.DataSource = ds.Tables[0];
            Con.Close();
        }
        public void fillroomcombo()
        {
            Con.Open();
            string roomstate = "free";
            SqlCommand cmd = new SqlCommand("select RoomId from Room_tbl Where RoomFree= '" +roomstate+"'", Con);
            SqlDataReader rdr;
            rdr= cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("RoomId",typeof(int));
            dt.Load(rdr);
            roomcb.ValueMember = "RoomId";
            roomcb.DataSource = dt;
            Con.Close();
        }
        public void fillClientcombo()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("select ClientName from Client_tbl", Con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add(" ClientName", typeof(string));
            dt.Load(rdr);
            Clientcb.ValueMember = " ClientName";
            Clientcb.DataSource = dt;
            Con.Close();
        }
        private void ReservationInfo_Load(object sender, EventArgs e)
        {
            Datelbl.Text = DateTime.Now.ToLongTimeString();
            timer1.Start();
            today = DateIn.Value;
            fillroomcombo();
            fillClientcombo();
            populated();
            //Datelbl.Text = DateTime.Day.ToString() +"-"+ DateTime.Month.ToString()+"-"+ DateTime.Year.ToString();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            int res = DateTime.Compare(DateIn.Value, today);
            if (res < 0)
                MessageBox.Show("Wrong Date For Reservation");
        }

        private void DateOut_ValueChanged(object sender, EventArgs e)
        {
            int res = DateTime.Compare(DateOut.Value,DateIn.Value);
            if (res < 0)
                MessageBox.Show("Wrong DateOut, Check Once More");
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
        public void updateroomstate()
        {
            Con.Open();
            string newstate = "Busy";
            string myquery = "UPDATE Room_tbl set RoomFree = '" + newstate + "' where RoomId='" + Convert.ToInt32(roomcb.SelectedValue.ToString())+"'";
            SqlCommand cmd = new SqlCommand(myquery, Con);
            cmd.ExecuteNonQuery();
            //MessageBox.Show("Staff Sucessfully Edited");
            Con.Close();
            fillroomcombo();
        }
        public void updateroomondelete()
        {
            Con.Open();
            string newstate = "free";
            int roomid = Convert.ToInt32(ReservationGridview.SelectedRows[0].Cells[2].Value.ToString());
            string myquery = "UPDATE Room_tbl set RoomFree = '" + newstate + "' where RoomId='" +roomid +"';";
            SqlCommand cmd = new SqlCommand(myquery, Con);
            cmd.ExecuteNonQuery();
            //MessageBox.Show("Staff Sucessfully Edited");
            Con.Close();
            fillroomcombo();
        }
        private void AddRoomBtn_Click(object sender, EventArgs e)
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("insert into Reservation_tbl values(" + ReserIdtb.Text + ",'" + Clientcb.SelectedValue.ToString() + "','" + roomcb.SelectedValue.ToString() + "','" + DateIn.Value + "','" + DateOut.Text + "')", Con);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Reservation Sucessfully Added");
            Con.Close();
            updateroomstate();
            populated();
            
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void ReservationGridview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            ReserIdtb.Text = ReservationGridview.SelectedRows[0].Cells[0].Value.ToString();
           
        }

        private void DeleteRoomBtn_Click(object sender, EventArgs e)
        {
            if (ReserIdtb.Text == "")
            {
                MessageBox.Show("Enter the Reservation to be deleted");
            }
            else
            {
                Con.Open();
                string query = "Delete from Reservation_tbl where ResId = " + ReserIdtb.Text + "";
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Reservation Sucessfuly Deleted");
                Con.Close();
                updateroomondelete();
                populated();
            }
        }

        private void RoomEditBtn_Click(object sender, EventArgs e)
        {
            if (ReserIdtb.Text == "")
            {
                MessageBox.Show("Enter The Reservation Id");
            }
            else
            {
                Con.Open();
                string myquery = "UPDATE Reservation_tbl set client = '" + Clientcb.SelectedValue.ToString() + "',Room='" + roomcb.SelectedValue.ToString() + "',DateIn= '" + DateIn.Value.ToString() + "',DateOut='" + DateOut.Value.ToString() + "' where ResId='" + ReserIdtb.Text + "'";
                SqlCommand cmd = new SqlCommand(myquery, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Staff Sucessfully Edited");
                Con.Close();
                populated();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Con.Open();
            string Myquery = "select * from Reservation_tbl where ResId='" + ReservationSearchtb.Text + "'";
            SqlDataAdapter da = new SqlDataAdapter(Myquery, Con);
            SqlCommandBuilder cbuilder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            ReservationGridview.DataSource = ds.Tables[0];

            Con.Close();
        }

        private void Clientcb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Datelbl.Text = DateTime.Now.ToLongTimeString();
        }
    }
}
