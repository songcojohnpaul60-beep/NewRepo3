using System;
using System.Drawing;
using System.Windows.Forms;

namespace billot
{
    public partial class RentItemControl : UserControl
    {
        // UI Elements
        public GroupBox gb = new GroupBox();
        public PictureBox picBox = new PictureBox();

        // Data Labels (Dito lalabas yung galing sa Database)
        public Label lblTitle = new Label();
        public Label lblPrice = new Label();
        public Label lblLocation = new Label();
        public Label lblType = new Label();
        public Label lblAvailable = new Label();
        public Label lblAddress = new Label();
        public Label lblRoom = new Label();
        public Label lblAmenities = new Label();

        public Button btnRent = new Button();
        public Button btnDescription = new Button();

        private string fullDescription = "";

        public RentItemControl()
        {
            // Setup Click Events
            btnDescription.Click += BtnDescription_Click;
            btnRent.Click += BtnRent_Click;

            // Control Settings
            this.Size = new Size(680, 280); // Mas pinalapad para sa 3 columns
            this.Padding = new Padding(10);

            // GroupBox Container
            gb.Text = "Property Details";
            gb.Dock = DockStyle.Fill;
            gb.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            // PictureBox (Left Side)
            picBox.Size = new Size(180, 130);
            picBox.Location = new Point(15, 30);
            picBox.SizeMode = PictureBoxSizeMode.Zoom;
            picBox.BorderStyle = BorderStyle.FixedSingle;
            picBox.BackColor = Color.WhiteSmoke;

            // --- COLUMN 1 (TITLE, LOCATION, PRICE) ---
            AddLabelPair("TITLE", lblTitle, 210, 30);
            AddLabelPair("LOCATION", lblLocation, 210, 85);
            AddLabelPair("PRICE", lblPrice, 210, 140, Color.DarkGreen);

            // --- COLUMN 2 (TYPE, ADDRESS, DESCRIPTION BUTTON) ---
            AddLabelPair("TYPE", lblType, 360, 30);
            AddLabelPair("ADDRESS", lblAddress, 360, 85);

            btnDescription.Text = "Description";
            btnDescription.Size = new Size(100, 30);
            btnDescription.Location = new Point(360, 145);
            btnDescription.Font = new Font("Segoe UI", 9, FontStyle.Regular);

            // --- COLUMN 3 (AVAILABLE, ROOM, AMENITIES) ---
            AddLabelPair("AVAILABLE", lblAvailable, 520, 30);
            AddLabelPair("AVAILABLE ROOM", lblRoom, 520, 85);
            AddLabelPair("AMENITIES", lblAmenities, 520, 140);

            // Rent Button (Bottom - Full Width)
            btnRent.Text = "RENT";
            btnRent.Size = new Size(630, 40);
            btnRent.Location = new Point(20, 220);
            btnRent.BackColor = Color.LightGray;
            btnRent.FlatStyle = FlatStyle.Flat;
            btnRent.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Add static elements to GroupBox
            gb.Controls.Add(picBox);
            gb.Controls.Add(btnDescription);
            gb.Controls.Add(btnRent);

            this.Controls.Add(gb);
        }

        // Helper function para magawa yung "May Header sa Taas, Data sa Baba"
        private void AddLabelPair(string headerText, Label dataLabel, int x, int y, Color? dataColor = null)
        {
            // Ang Header (Static text like "TITLE")
            Label lblHeader = new Label();
            lblHeader.Text = headerText;
            lblHeader.Location = new Point(x, y);
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 7, FontStyle.Regular);
            lblHeader.ForeColor = Color.DimGray;

            // Ang Data (Info from DB like "bilot")
            dataLabel.Text = "---";
            dataLabel.Location = new Point(x, y + 15); // Nilagay sa ilalim ng header
            dataLabel.AutoSize = true;
            dataLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            if (dataColor != null) dataLabel.ForeColor = dataColor.Value;

            gb.Controls.Add(lblHeader);
            gb.Controls.Add(dataLabel);
        }

        public void SetData(string title, string loc, string price, string type, string addr, string avail, string room, string amen, string desc, Image img)
        {
            lblTitle.Text = title;
            lblLocation.Text = loc;
            lblPrice.Text = "₱" + price;
            lblType.Text = type;
            lblAddress.Text = addr;
            lblAvailable.Text = avail;
            lblRoom.Text = room;
            lblAmenities.Text = amen;
            this.fullDescription = desc;

            if (img != null) picBox.Image = img;
            gb.Text = title;
        }

        private void BtnDescription_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(fullDescription))
                MessageBox.Show(fullDescription, "Property Description", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("No description available.");
        }

        private void BtnRent_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Processing rent request for: " + lblTitle.Text, "Rent Request");
        }
    }
}