namespace HotelManagement2
{
    partial class ReservationInfo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReservationInfo));
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.Datelbl = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ReserIdtb = new System.Windows.Forms.TextBox();
            this.DateIn = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.DateOut = new System.Windows.Forms.DateTimePicker();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button2 = new System.Windows.Forms.Button();
            this.ReservationSearchtb = new System.Windows.Forms.TextBox();
            this.ReservationGridview = new System.Windows.Forms.DataGridView();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.AddRoomBtn = new System.Windows.Forms.Button();
            this.RoomEditBtn = new System.Windows.Forms.Button();
            this.DeleteRoomBtn = new System.Windows.Forms.Button();
            this.Clientcb = new System.Windows.Forms.ComboBox();
            this.roomcb = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReservationGridview)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DodgerBlue;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.Datelbl);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(826, 88);
            this.panel1.TabIndex = 8;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.HotPink;
            this.button1.Location = new System.Drawing.Point(781, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(33, 32);
            this.button1.TabIndex = 1;
            this.button1.Text = "X";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Datelbl
            // 
            this.Datelbl.AutoSize = true;
            this.Datelbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Datelbl.Location = new System.Drawing.Point(717, 52);
            this.Datelbl.Name = "Datelbl";
            this.Datelbl.Size = new System.Drawing.Size(48, 24);
            this.Datelbl.TabIndex = 0;
            this.Datelbl.Text = "Date";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(113, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(371, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Reservation Informations";
            // 
            // ReserIdtb
            // 
            this.ReserIdtb.ForeColor = System.Drawing.Color.DodgerBlue;
            this.ReserIdtb.Location = new System.Drawing.Point(16, 131);
            this.ReserIdtb.Name = "ReserIdtb";
            this.ReserIdtb.Size = new System.Drawing.Size(264, 20);
            this.ReserIdtb.TabIndex = 9;
            this.ReserIdtb.Text = "Reservation Id";
            // 
            // DateIn
            // 
            this.DateIn.CalendarForeColor = System.Drawing.Color.DodgerBlue;
            this.DateIn.CalendarTitleBackColor = System.Drawing.Color.DodgerBlue;
            this.DateIn.Location = new System.Drawing.Point(96, 286);
            this.DateIn.Name = "DateIn";
            this.DateIn.Size = new System.Drawing.Size(184, 20);
            this.DateIn.TabIndex = 12;
            this.DateIn.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label2.Location = new System.Drawing.Point(12, 282);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 24);
            this.label2.TabIndex = 13;
            this.label2.Text = "DateIn";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label3.Location = new System.Drawing.Point(12, 327);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 24);
            this.label3.TabIndex = 14;
            this.label3.Text = "DateOut";
            // 
            // DateOut
            // 
            this.DateOut.CalendarForeColor = System.Drawing.Color.DodgerBlue;
            this.DateOut.CalendarTitleBackColor = System.Drawing.Color.DodgerBlue;
            this.DateOut.Location = new System.Drawing.Point(96, 331);
            this.DateOut.Name = "DateOut";
            this.DateOut.Size = new System.Drawing.Size(184, 20);
            this.DateOut.TabIndex = 15;
            this.DateOut.ValueChanged += new System.EventHandler(this.DateOut_ValueChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(654, 97);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(33, 28);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 25;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.DodgerBlue;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.button2.Location = new System.Drawing.Point(582, 97);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 28);
            this.button2.TabIndex = 24;
            this.button2.Text = "Search";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // ReservationSearchtb
            // 
            this.ReservationSearchtb.ForeColor = System.Drawing.Color.DodgerBlue;
            this.ReservationSearchtb.Location = new System.Drawing.Point(454, 104);
            this.ReservationSearchtb.Name = "ReservationSearchtb";
            this.ReservationSearchtb.Size = new System.Drawing.Size(122, 20);
            this.ReservationSearchtb.TabIndex = 23;
            this.ReservationSearchtb.Text = "ReservationSearch";
            // 
            // ReservationGridview
            // 
            this.ReservationGridview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ReservationGridview.GridColor = System.Drawing.Color.DodgerBlue;
            this.ReservationGridview.Location = new System.Drawing.Point(322, 131);
            this.ReservationGridview.Name = "ReservationGridview";
            this.ReservationGridview.Size = new System.Drawing.Size(468, 361);
            this.ReservationGridview.TabIndex = 26;
            this.ReservationGridview.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ReservationGridview_CellContentClick);
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Free",
            "Busy"});
            this.comboBox1.Location = new System.Drawing.Point(356, 100);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(92, 26);
            this.comboBox1.TabIndex = 27;
            this.comboBox1.Text = "Rooms";
            // 
            // AddRoomBtn
            // 
            this.AddRoomBtn.FlatAppearance.BorderSize = 0;
            this.AddRoomBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddRoomBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddRoomBtn.ForeColor = System.Drawing.Color.DodgerBlue;
            this.AddRoomBtn.Location = new System.Drawing.Point(16, 390);
            this.AddRoomBtn.Name = "AddRoomBtn";
            this.AddRoomBtn.Size = new System.Drawing.Size(67, 32);
            this.AddRoomBtn.TabIndex = 28;
            this.AddRoomBtn.Text = "ADD";
            this.AddRoomBtn.UseVisualStyleBackColor = true;
            this.AddRoomBtn.Click += new System.EventHandler(this.AddRoomBtn_Click);
            // 
            // RoomEditBtn
            // 
            this.RoomEditBtn.FlatAppearance.BorderSize = 0;
            this.RoomEditBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RoomEditBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RoomEditBtn.ForeColor = System.Drawing.Color.DodgerBlue;
            this.RoomEditBtn.Location = new System.Drawing.Point(106, 390);
            this.RoomEditBtn.Name = "RoomEditBtn";
            this.RoomEditBtn.Size = new System.Drawing.Size(58, 32);
            this.RoomEditBtn.TabIndex = 29;
            this.RoomEditBtn.Text = "EDIT";
            this.RoomEditBtn.UseVisualStyleBackColor = true;
            this.RoomEditBtn.Click += new System.EventHandler(this.RoomEditBtn_Click);
            // 
            // DeleteRoomBtn
            // 
            this.DeleteRoomBtn.FlatAppearance.BorderSize = 0;
            this.DeleteRoomBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DeleteRoomBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteRoomBtn.ForeColor = System.Drawing.Color.DodgerBlue;
            this.DeleteRoomBtn.Location = new System.Drawing.Point(188, 390);
            this.DeleteRoomBtn.Name = "DeleteRoomBtn";
            this.DeleteRoomBtn.Size = new System.Drawing.Size(92, 32);
            this.DeleteRoomBtn.TabIndex = 30;
            this.DeleteRoomBtn.Text = "DELETE ";
            this.DeleteRoomBtn.UseVisualStyleBackColor = true;
            this.DeleteRoomBtn.Click += new System.EventHandler(this.DeleteRoomBtn_Click);
            // 
            // Clientcb
            // 
            this.Clientcb.ForeColor = System.Drawing.Color.DodgerBlue;
            this.Clientcb.FormattingEnabled = true;
            this.Clientcb.Location = new System.Drawing.Point(96, 180);
            this.Clientcb.Name = "Clientcb";
            this.Clientcb.Size = new System.Drawing.Size(184, 21);
            this.Clientcb.TabIndex = 31;
            this.Clientcb.Text = "ClientName";
            this.Clientcb.SelectedIndexChanged += new System.EventHandler(this.Clientcb_SelectedIndexChanged);
            // 
            // roomcb
            // 
            this.roomcb.ForeColor = System.Drawing.Color.DodgerBlue;
            this.roomcb.FormattingEnabled = true;
            this.roomcb.Location = new System.Drawing.Point(96, 229);
            this.roomcb.Name = "roomcb";
            this.roomcb.Size = new System.Drawing.Size(184, 21);
            this.roomcb.TabIndex = 32;
            this.roomcb.Text = "RoomId";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label4.Location = new System.Drawing.Point(12, 177);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 24);
            this.label4.TabIndex = 33;
            this.label4.Text = "Client";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label5.Location = new System.Drawing.Point(12, 226);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 24);
            this.label5.TabIndex = 34;
            this.label5.Text = "Room";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // ReservationInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(826, 496);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.roomcb);
            this.Controls.Add(this.Clientcb);
            this.Controls.Add(this.DeleteRoomBtn);
            this.Controls.Add(this.RoomEditBtn);
            this.Controls.Add(this.AddRoomBtn);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.ReservationGridview);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.ReservationSearchtb);
            this.Controls.Add(this.DateOut);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.DateIn);
            this.Controls.Add(this.ReserIdtb);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ReservationInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ReservationInfo";
            this.Load += new System.EventHandler(this.ReservationInfo_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReservationGridview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label Datelbl;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox ReserIdtb;
        private System.Windows.Forms.DateTimePicker DateIn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker DateOut;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox ReservationSearchtb;
        private System.Windows.Forms.DataGridView ReservationGridview;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button AddRoomBtn;
        private System.Windows.Forms.Button RoomEditBtn;
        private System.Windows.Forms.Button DeleteRoomBtn;
        private System.Windows.Forms.ComboBox Clientcb;
        private System.Windows.Forms.ComboBox roomcb;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Timer timer1;
    }
}