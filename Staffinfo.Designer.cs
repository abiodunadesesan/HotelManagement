namespace HotelManagement2
{
    partial class Staffinfo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Staffinfo));
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.Datelbl = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Staffidtbl = new System.Windows.Forms.TextBox();
            this.Staffnametb = new System.Windows.Forms.TextBox();
            this.staffphonetb = new System.Windows.Forms.TextBox();
            this.StaffGridview = new System.Windows.Forms.DataGridView();
            this.StaffSearchtb = new System.Windows.Forms.TextBox();
            this.button4 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button2 = new System.Windows.Forms.Button();
            this.passwordtb = new System.Windows.Forms.TextBox();
            this.DeleteBtn = new System.Windows.Forms.Button();
            this.StaffEditBtn = new System.Windows.Forms.Button();
            this.AddStaffBtn = new System.Windows.Forms.Button();
            this.staffgendercb = new System.Windows.Forms.ComboBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.StaffGridview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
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
            this.panel1.Size = new System.Drawing.Size(800, 84);
            this.panel1.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.HotPink;
            this.button1.Location = new System.Drawing.Point(760, 3);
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
            this.Datelbl.Location = new System.Drawing.Point(686, 50);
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
            this.label1.Location = new System.Drawing.Point(276, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(253, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Staff Information";
            // 
            // Staffidtbl
            // 
            this.Staffidtbl.ForeColor = System.Drawing.Color.DodgerBlue;
            this.Staffidtbl.Location = new System.Drawing.Point(31, 139);
            this.Staffidtbl.Name = "Staffidtbl";
            this.Staffidtbl.Size = new System.Drawing.Size(121, 20);
            this.Staffidtbl.TabIndex = 5;
            this.Staffidtbl.Text = "StaffId";
            this.Staffidtbl.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Staffnametb
            // 
            this.Staffnametb.ForeColor = System.Drawing.Color.DodgerBlue;
            this.Staffnametb.Location = new System.Drawing.Point(31, 179);
            this.Staffnametb.Name = "Staffnametb";
            this.Staffnametb.Size = new System.Drawing.Size(121, 20);
            this.Staffnametb.TabIndex = 4;
            this.Staffnametb.Text = "StaffName";
            this.Staffnametb.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // staffphonetb
            // 
            this.staffphonetb.ForeColor = System.Drawing.Color.DodgerBlue;
            this.staffphonetb.Location = new System.Drawing.Point(31, 221);
            this.staffphonetb.Name = "staffphonetb";
            this.staffphonetb.Size = new System.Drawing.Size(121, 20);
            this.staffphonetb.TabIndex = 3;
            this.staffphonetb.Text = "Phone Num";
            this.staffphonetb.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // StaffGridview
            // 
            this.StaffGridview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.StaffGridview.GridColor = System.Drawing.Color.DodgerBlue;
            this.StaffGridview.Location = new System.Drawing.Point(225, 138);
            this.StaffGridview.Name = "StaffGridview";
            this.StaffGridview.Size = new System.Drawing.Size(568, 361);
            this.StaffGridview.TabIndex = 7;
            this.StaffGridview.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.StaffGridview_CellContentClick);
            // 
            // StaffSearchtb
            // 
            this.StaffSearchtb.ForeColor = System.Drawing.Color.DodgerBlue;
            this.StaffSearchtb.Location = new System.Drawing.Point(307, 112);
            this.StaffSearchtb.Name = "StaffSearchtb";
            this.StaffSearchtb.Size = new System.Drawing.Size(122, 20);
            this.StaffSearchtb.TabIndex = 8;
            this.StaffSearchtb.Text = "StaffSearch";
            this.StaffSearchtb.TextChanged += new System.EventHandler(this.ClientSearchtb_TextChanged);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.DodgerBlue;
            this.button4.FlatAppearance.BorderSize = 0;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.button4.Location = new System.Drawing.Point(435, 106);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 28);
            this.button4.TabIndex = 9;
            this.button4.Text = "Search";
            this.button4.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(507, 106);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(33, 28);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 10;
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
            this.button2.Location = new System.Drawing.Point(435, 104);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 28);
            this.button2.TabIndex = 9;
            this.button2.Text = "Search";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // passwordtb
            // 
            this.passwordtb.ForeColor = System.Drawing.Color.DodgerBlue;
            this.passwordtb.Location = new System.Drawing.Point(31, 258);
            this.passwordtb.Name = "passwordtb";
            this.passwordtb.Size = new System.Drawing.Size(121, 20);
            this.passwordtb.TabIndex = 3;
            this.passwordtb.Text = "Password";
            this.passwordtb.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.FlatAppearance.BorderSize = 0;
            this.DeleteBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DeleteBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteBtn.ForeColor = System.Drawing.Color.DodgerBlue;
            this.DeleteBtn.Location = new System.Drawing.Point(127, 347);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.Size = new System.Drawing.Size(92, 32);
            this.DeleteBtn.TabIndex = 14;
            this.DeleteBtn.Text = "DELETE ";
            this.DeleteBtn.UseVisualStyleBackColor = true;
            this.DeleteBtn.Click += new System.EventHandler(this.DeleteBtn_Click);
            // 
            // StaffEditBtn
            // 
            this.StaffEditBtn.FlatAppearance.BorderSize = 0;
            this.StaffEditBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StaffEditBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StaffEditBtn.ForeColor = System.Drawing.Color.DodgerBlue;
            this.StaffEditBtn.Location = new System.Drawing.Point(63, 347);
            this.StaffEditBtn.Name = "StaffEditBtn";
            this.StaffEditBtn.Size = new System.Drawing.Size(58, 32);
            this.StaffEditBtn.TabIndex = 13;
            this.StaffEditBtn.Text = "EDIT";
            this.StaffEditBtn.UseVisualStyleBackColor = true;
            this.StaffEditBtn.Click += new System.EventHandler(this.EditBtn_Click);
            // 
            // AddStaffBtn
            // 
            this.AddStaffBtn.FlatAppearance.BorderSize = 0;
            this.AddStaffBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddStaffBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddStaffBtn.ForeColor = System.Drawing.Color.DodgerBlue;
            this.AddStaffBtn.Location = new System.Drawing.Point(0, 347);
            this.AddStaffBtn.Name = "AddStaffBtn";
            this.AddStaffBtn.Size = new System.Drawing.Size(67, 32);
            this.AddStaffBtn.TabIndex = 12;
            this.AddStaffBtn.Text = "ADD";
            this.AddStaffBtn.UseVisualStyleBackColor = true;
            this.AddStaffBtn.Click += new System.EventHandler(this.AddBtn_Click);
            // 
            // staffgendercb
            // 
            this.staffgendercb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.staffgendercb.ForeColor = System.Drawing.Color.DodgerBlue;
            this.staffgendercb.FormattingEnabled = true;
            this.staffgendercb.Items.AddRange(new object[] {
            "MALE",
            "FEMALE"});
            this.staffgendercb.Location = new System.Drawing.Point(31, 297);
            this.staffgendercb.Name = "staffgendercb";
            this.staffgendercb.Size = new System.Drawing.Size(121, 28);
            this.staffgendercb.TabIndex = 6;
            this.staffgendercb.Text = "Gender";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Staffinfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 611);
            this.Controls.Add(this.DeleteBtn);
            this.Controls.Add(this.StaffEditBtn);
            this.Controls.Add(this.AddStaffBtn);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.StaffSearchtb);
            this.Controls.Add(this.StaffGridview);
            this.Controls.Add(this.passwordtb);
            this.Controls.Add(this.staffgendercb);
            this.Controls.Add(this.staffphonetb);
            this.Controls.Add(this.Staffnametb);
            this.Controls.Add(this.Staffidtbl);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Staffinfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Staffinfo";
            this.Load += new System.EventHandler(this.Staffinfo_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.StaffGridview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label Datelbl;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Staffidtbl;
        private System.Windows.Forms.TextBox Staffnametb;
        private System.Windows.Forms.TextBox staffphonetb;
        private System.Windows.Forms.DataGridView StaffGridview;
        private System.Windows.Forms.TextBox StaffSearchtb;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox passwordtb;
        private System.Windows.Forms.Button DeleteBtn;
        private System.Windows.Forms.Button StaffEditBtn;
        private System.Windows.Forms.Button AddStaffBtn;
        private System.Windows.Forms.ComboBox staffgendercb;
        private System.Windows.Forms.Timer timer1;
    }
}