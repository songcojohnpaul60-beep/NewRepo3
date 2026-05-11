namespace billot
{
    partial class newlist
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
            this.bacBtn = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.newlistLbl = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.addimageBtn = new System.Windows.Forms.Button();
            this.roomDUD = new System.Windows.Forms.DomainUpDown();
            this.availableCmb = new System.Windows.Forms.ComboBox();
            this.amenitiesTxt = new System.Windows.Forms.TextBox();
            this.typeCmb = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.priceTxt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.locationTxt = new System.Windows.Forms.TextBox();
            this.descriptionTxt = new System.Windows.Forms.TextBox();
            this.addressTxt = new System.Windows.Forms.TextBox();
            this.titleTxtbox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.newlistPicbox = new System.Windows.Forms.PictureBox();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.newlistPicbox)).BeginInit();
            this.SuspendLayout();
            // 
            // bacBtn
            // 
            this.bacBtn.Location = new System.Drawing.Point(27, 26);
            this.bacBtn.Margin = new System.Windows.Forms.Padding(4);
            this.bacBtn.Name = "bacBtn";
            this.bacBtn.Size = new System.Drawing.Size(94, 32);
            this.bacBtn.TabIndex = 0;
            this.bacBtn.Text = "Back";
            this.bacBtn.UseVisualStyleBackColor = true;
            this.bacBtn.Click += new System.EventHandler(this.bacBtn_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(789, 394);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(94, 32);
            this.button2.TabIndex = 1;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // newlistLbl
            // 
            this.newlistLbl.AutoSize = true;
            this.newlistLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.newlistLbl.Location = new System.Drawing.Point(152, 42);
            this.newlistLbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.newlistLbl.Name = "newlistLbl";
            this.newlistLbl.Size = new System.Drawing.Size(125, 26);
            this.newlistLbl.TabIndex = 3;
            this.newlistLbl.Text = "New Listing";
            this.newlistLbl.Click += new System.EventHandler(this.label1_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // panel2
            // 
            this.panel2.AutoScroll = true;
            this.panel2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Controls.Add(this.newlistLbl);
            this.panel2.Controls.Add(this.bacBtn);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1370, 749);
            this.panel2.TabIndex = 4;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.btnAdd);
            this.panel1.Controls.Add(this.newlistPicbox);
            this.panel1.Controls.Add(this.addimageBtn);
            this.panel1.Controls.Add(this.roomDUD);
            this.panel1.Controls.Add(this.availableCmb);
            this.panel1.Controls.Add(this.amenitiesTxt);
            this.panel1.Controls.Add(this.typeCmb);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.priceTxt);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.locationTxt);
            this.panel1.Controls.Add(this.descriptionTxt);
            this.panel1.Controls.Add(this.addressTxt);
            this.panel1.Controls.Add(this.titleTxtbox);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(233, 78);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(819, 672);
            this.panel1.TabIndex = 4;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(622, 589);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(141, 70);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "ADD";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // addimageBtn
            // 
            this.addimageBtn.Location = new System.Drawing.Point(359, 539);
            this.addimageBtn.Name = "addimageBtn";
            this.addimageBtn.Size = new System.Drawing.Size(133, 29);
            this.addimageBtn.TabIndex = 23;
            this.addimageBtn.Text = "Add image";
            this.addimageBtn.UseVisualStyleBackColor = true;
            this.addimageBtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // roomDUD
            // 
            this.roomDUD.Items.Add("1");
            this.roomDUD.Items.Add("2");
            this.roomDUD.Items.Add("3");
            this.roomDUD.Items.Add("4");
            this.roomDUD.Items.Add("5");
            this.roomDUD.Items.Add("6");
            this.roomDUD.Items.Add("7");
            this.roomDUD.Items.Add("8");
            this.roomDUD.Items.Add("9");
            this.roomDUD.Items.Add("10");
            this.roomDUD.Location = new System.Drawing.Point(458, 297);
            this.roomDUD.Name = "roomDUD";
            this.roomDUD.Size = new System.Drawing.Size(318, 25);
            this.roomDUD.TabIndex = 22;
            // 
            // availableCmb
            // 
            this.availableCmb.FormattingEnabled = true;
            this.availableCmb.Items.AddRange(new object[] {
            "YES",
            "NO"});
            this.availableCmb.Location = new System.Drawing.Point(461, 107);
            this.availableCmb.Name = "availableCmb";
            this.availableCmb.Size = new System.Drawing.Size(318, 26);
            this.availableCmb.TabIndex = 21;
            // 
            // amenitiesTxt
            // 
            this.amenitiesTxt.Location = new System.Drawing.Point(34, 539);
            this.amenitiesTxt.Name = "amenitiesTxt";
            this.amenitiesTxt.Size = new System.Drawing.Size(315, 25);
            this.amenitiesTxt.TabIndex = 15;
            // 
            // typeCmb
            // 
            this.typeCmb.AccessibleName = "";
            this.typeCmb.FormattingEnabled = true;
            this.typeCmb.Items.AddRange(new object[] {
            "APARTMENT",
            "BOARDING HOUSE",
            "STUDIO",
            "DORMITORY"});
            this.typeCmb.Location = new System.Drawing.Point(34, 107);
            this.typeCmb.Name = "typeCmb";
            this.typeCmb.Size = new System.Drawing.Size(318, 26);
            this.typeCmb.TabIndex = 20;
            this.typeCmb.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label7.Location = new System.Drawing.Point(33, 357);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(98, 18);
            this.label7.TabIndex = 10;
            this.label7.Text = "DESCRIPTION";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label8.Location = new System.Drawing.Point(33, 514);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(80, 18);
            this.label8.TabIndex = 11;
            this.label8.Text = "AMENITIES";
            // 
            // priceTxt
            // 
            this.priceTxt.Location = new System.Drawing.Point(34, 297);
            this.priceTxt.Name = "priceTxt";
            this.priceTxt.Size = new System.Drawing.Size(315, 25);
            this.priceTxt.TabIndex = 19;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label6.Location = new System.Drawing.Point(457, 265);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 18);
            this.label6.TabIndex = 9;
            this.label6.Text = "ROOMS";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label5.Location = new System.Drawing.Point(33, 260);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(124, 18);
            this.label5.TabIndex = 8;
            this.label5.Text = "PRICE($/MONTH)";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // locationTxt
            // 
            this.locationTxt.Location = new System.Drawing.Point(37, 203);
            this.locationTxt.Name = "locationTxt";
            this.locationTxt.Size = new System.Drawing.Size(315, 25);
            this.locationTxt.TabIndex = 17;
            // 
            // descriptionTxt
            // 
            this.descriptionTxt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.descriptionTxt.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.descriptionTxt.Location = new System.Drawing.Point(37, 382);
            this.descriptionTxt.Multiline = true;
            this.descriptionTxt.Name = "descriptionTxt";
            this.descriptionTxt.Size = new System.Drawing.Size(455, 121);
            this.descriptionTxt.TabIndex = 14;
            // 
            // addressTxt
            // 
            this.addressTxt.Location = new System.Drawing.Point(461, 203);
            this.addressTxt.Name = "addressTxt";
            this.addressTxt.Size = new System.Drawing.Size(315, 25);
            this.addressTxt.TabIndex = 16;
            // 
            // titleTxtbox
            // 
            this.titleTxtbox.Location = new System.Drawing.Point(37, 40);
            this.titleTxtbox.Name = "titleTxtbox";
            this.titleTxtbox.Size = new System.Drawing.Size(742, 25);
            this.titleTxtbox.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label4.Location = new System.Drawing.Point(457, 154);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(151, 18);
            this.label4.TabIndex = 7;
            this.label4.Text = "ADDRESS(OPTIONAL)";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label9.Location = new System.Drawing.Point(18, 82);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(41, 18);
            this.label9.TabIndex = 12;
            this.label9.Text = "TYPE";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label2.Location = new System.Drawing.Point(457, 82);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 18);
            this.label2.TabIndex = 5;
            this.label2.Text = "AVAILABE";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label3.Location = new System.Drawing.Point(30, 164);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(161, 18);
            this.label3.TabIndex = 6;
            this.label3.Text = "LOCATION(CITY/AREA)";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label1.Location = new System.Drawing.Point(33, 15);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 18);
            this.label1.TabIndex = 4;
            this.label1.Text = "Title";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // newlistPicbox
            // 
            this.newlistPicbox.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.newlistPicbox.Location = new System.Drawing.Point(512, 357);
            this.newlistPicbox.Name = "newlistPicbox";
            this.newlistPicbox.Size = new System.Drawing.Size(267, 186);
            this.newlistPicbox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.newlistPicbox.TabIndex = 24;
            this.newlistPicbox.TabStop = false;
            this.newlistPicbox.Click += new System.EventHandler(this.newlistPicbox_Click);
            // 
            // newlist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1370, 749);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.button2);
            this.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "newlist";
            this.Text = "newlist";
            this.Load += new System.EventHandler(this.newlist_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.newlistPicbox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button bacBtn;
        private System.Windows.Forms.Label newlistLbl;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.PictureBox newlistPicbox;
        private System.Windows.Forms.Button addimageBtn;
        private System.Windows.Forms.DomainUpDown roomDUD;
        private System.Windows.Forms.ComboBox availableCmb;
        private System.Windows.Forms.TextBox amenitiesTxt;
        private System.Windows.Forms.ComboBox typeCmb;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox priceTxt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox locationTxt;
        private System.Windows.Forms.TextBox descriptionTxt;
        private System.Windows.Forms.TextBox addressTxt;
        private System.Windows.Forms.TextBox titleTxtbox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
    }
}