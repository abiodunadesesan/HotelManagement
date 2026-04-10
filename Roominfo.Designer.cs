namespace HotelManagement2
{
    partial class Roominfo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Roominfo));
            this.Roomnumtbl = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.Datelbl = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Roomphonetb = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Yesradio = new System.Windows.Forms.RadioButton();
            this.Noradio = new System.Windows.Forms.RadioButton();
            this.RoomEditBtn = new System.Windows.Forms.Button();
            this.AddRoomBtn = new System.Windows.Forms.Button();
            this.DeleteRoomBtn = new System.Windows.Forms.Button();
            this.RoomGridview = new System.Windows.Forms.DataGridView();
            this.RoomSearchtb = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.RoomGridview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // Roomnumtbl
            // 
            this.Roomnumtbl.ForeColor = System.Drawing.Color.DodgerBlue;
            this.Roomnumtbl.Location = new System.Drawing.Point(46, 159);
            this.Roomnumtbl.Name = "Roomnumtbl";
            this.Roomnumtbl.Size = new System.Drawing.Size(140, 20);
            this.Roomnumtbl.TabIndex = 6;
            this.Roomnumtbl.Text = "Room Number";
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
            this.panel1.Size = new System.Drawing.Size(812, 88);
            this.panel1.TabIndex = 7;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.HotPink;
            this.button1.Location = new System.Drawing.Point(767, 0);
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
            this.Datelbl.Location = new System.Drawing.Point(674, 54);
            this.Datelbl.Name = "Datelbl";
            this.Datelbl.Size = new System.Drawing.Size(48, 24);
            this.Datelbl.TabIndex = 0;
            this.Datelbl.Text = "Date";
            this.Datelbl.Click += new System.EventHandler(this.Datelbl_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(182, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(304, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Rooms Informations";
            // 
            // Roomphonetb
            // 
            this.Roomphonetb.ForeColor = System.Drawing.Color.DodgerBlue;
            this.Roomphonetb.Location = new System.Drawing.Point(46, 211);
            this.Roomphonetb.Name = "Roomphonetb";
            this.Roomphonetb.Size = new System.Drawing.Size(140, 20);
            this.Roomphonetb.TabIndex = 8;
            this.Roomphonetb.Text = "Room Phone";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label2.Location = new System.Drawing.Point(46, 253);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "Free";
            // 
            // Yesradio
            // 
            this.Yesradio.AutoSize = true;
            this.Yesradio.Location = new System.Drawing.Point(98, 256);
            this.Yesradio.Name = "Yesradio";
            this.Yesradio.Size = new System.Drawing.Size(43, 17);
            this.Yesradio.TabIndex = 10;
            this.Yesradio.TabStop = true;
            this.Yesradio.Text = "Yes";
            this.Yesradio.UseVisualStyleBackColor = true;
            // 
            // Noradio
            // 
            this.Noradio.AutoSize = true;
            this.Noradio.Location = new System.Drawing.Point(147, 256);
            this.Noradio.Name = "Noradio";
            this.Noradio.Size = new System.Drawing.Size(39, 17);
            this.Noradio.TabIndex = 11;
            this.Noradio.TabStop = true;
            this.Noradio.Text = "No";
            this.Noradio.UseVisualStyleBackColor = true;
            // 
            // RoomEditBtn
            // 
            this.RoomEditBtn.FlatAppearance.BorderSize = 0;
            this.RoomEditBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RoomEditBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RoomEditBtn.ForeColor = System.Drawing.Color.DodgerBlue;
            this.RoomEditBtn.Location = new System.Drawing.Point(73, 303);
            this.RoomEditBtn.Name = "RoomEditBtn";
            this.RoomEditBtn.Size = new System.Drawing.Size(58, 32);
            this.RoomEditBtn.TabIndex = 16;
            this.RoomEditBtn.Text = "EDIT";
            this.RoomEditBtn.UseVisualStyleBackColor = true;
            this.RoomEditBtn.Click += new System.EventHandler(this.RoomEditBtn_Click);
            // 
            // AddRoomBtn
            // 
            this.AddRoomBtn.FlatAppearance.BorderSize = 0;
            this.AddRoomBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddRoomBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddRoomBtn.ForeColor = System.Drawing.Color.DodgerBlue;
            this.AddRoomBtn.Location = new System.Drawing.Point(0, 303);
            this.AddRoomBtn.Name = "AddRoomBtn";
            this.AddRoomBtn.Size = new System.Drawing.Size(67, 32);
            this.AddRoomBtn.TabIndex = 15;
            this.AddRoomBtn.Text = "ADD";
            this.AddRoomBtn.UseVisualStyleBackColor = true;
            this.AddRoomBtn.Click += new System.EventHandler(this.AddRoomBtn_Click);
            // 
            // DeleteRoomBtn
            // 
            this.DeleteRoomBtn.FlatAppearance.BorderSize = 0;
            this.DeleteRoomBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DeleteRoomBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteRoomBtn.ForeColor = System.Drawing.Color.DodgerBlue;
            this.DeleteRoomBtn.Location = new System.Drawing.Point(147, 303);
            this.DeleteRoomBtn.Name = "DeleteRoomBtn";
            this.DeleteRoomBtn.Size = new System.Drawing.Size(92, 32);
            this.DeleteRoomBtn.TabIndex = 17;
            this.DeleteRoomBtn.Text = "DELETE ";
            this.DeleteRoomBtn.UseVisualStyleBackColor = true;
            this.DeleteRoomBtn.Click += new System.EventHandler(this.DeleteRoomBtn_Click);
            // 
            // RoomGridview
            // 
            this.RoomGridview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.RoomGridview.GridColor = System.Drawing.Color.DodgerBlue;
            this.RoomGridview.Location = new System.Drawing.Point(271, 143);
            this.RoomGridview.Name = "RoomGridview";
            this.RoomGridview.Size = new System.Drawing.Size(451, 361);
            this.RoomGridview.TabIndex = 18;
            this.RoomGridview.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.RoomGridview_CellContentClick);
            // 
            // RoomSearchtb
            // 
            this.RoomSearchtb.ForeColor = System.Drawing.Color.DodgerBlue;
            this.RoomSearchtb.Location = new System.Drawing.Point(355, 117);
            this.RoomSearchtb.Name = "RoomSearchtb";
            this.RoomSearchtb.Size = new System.Drawing.Size(122, 20);
            this.RoomSearchtb.TabIndex = 19;
            this.RoomSearchtb.Text = "RoomSearch";
            this.RoomSearchtb.TextChanged += new System.EventHandler(this.RoomSearchtb_TextChanged);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.DodgerBlue;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.button2.Location = new System.Drawing.Point(480, 111);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 28);
            this.button2.TabIndex = 20;
            this.button2.Text = "Search";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(552, 111);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(33, 28);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 21;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Roominfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(812, 439);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.RoomSearchtb);
            this.Controls.Add(this.RoomGridview);
            this.Controls.Add(this.DeleteRoomBtn);
            this.Controls.Add(this.RoomEditBtn);
            this.Controls.Add(this.AddRoomBtn);
            this.Controls.Add(this.Noradio);
            this.Controls.Add(this.Yesradio);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Roomphonetb);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Roomnumtbl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Roominfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Roominfo";
            this.Load += new System.EventHandler(this.Roominfo_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.RoomGridview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox Roomnumtbl;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label Datelbl;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Roomphonetb;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton Yesradio;
        private System.Windows.Forms.RadioButton Noradio;
        private System.Windows.Forms.Button RoomEditBtn;
        private System.Windows.Forms.Button AddRoomBtn;
        private System.Windows.Forms.Button DeleteRoomBtn;
        private System.Windows.Forms.DataGridView RoomGridview;
        private System.Windows.Forms.TextBox RoomSearchtb;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
    }
}