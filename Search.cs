using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace billot
{
    public partial class Search : Form
    {


       
       public Search(string cmbTypeData, string cmbavailableData, Image picData, string[] lblData)
        {
            
            InitializeComponent();
            /*
            searchPicBox.Image = picData;
            lblNewAvailable.Text = cmbavailableData;
       
            lblNewTitle.Text = lblData[0];
            lblNewLocation.Text = lblData[1];   
            lblNewPrice.Text = lblData[2];
            lblAmenities.Text =lblData[3];
            string btndescription = txtHidedescription.Text = lblData[5];
         lblAvailableRoom.Text = lblData[6];
            labelNewAddress.Text= lblData[4];
            lblNewType.Text = cmbTypeData;*/

           
        }
        
        
        public Search()
        {

            InitializeComponent();


        }

        private void PerformSearch()
        {
            try
            {
                Database db = new Database();

                // 1. Buuin ang Base Query
                // Gagamit tayo ng "1=1" para madaling mag-dugtong ng "AND" sa huli
                string query = "SELECT * FROM Rents WHERE 1=1";

                // 2. I-check ang bawat Filter (Dynamic Construction)
                if (!string.IsNullOrWhiteSpace(txtSearchTitle.Text))
                    query += " AND Title LIKE @title";

                if (!string.IsNullOrWhiteSpace(txtSearchLocation.Text))
                    query += " AND Location LIKE @loc";

                if (cmbSearchType.Text != "All" && !string.IsNullOrWhiteSpace(cmbSearchType.Text))
                    query += " AND Type = @type";

                // Filter para sa Price Range
                query += " AND CAST(Price AS DECIMAL) >= @min";
                query += " AND CAST(Price AS DECIMAL) <= @max";

                query += " ORDER BY Id DESC";

                flowLayoutPanel1.Controls.Clear();

                using (SqlCommand cmd = new SqlCommand(query, db.sqlCon))
                {
                    // 3. I-assign ang Parameters (Safe against SQL Injection)
                    cmd.Parameters.AddWithValue("@title", "%" + txtSearchTitle.Text + "%");
                    cmd.Parameters.AddWithValue("@loc", "%" + txtSearchLocation.Text + "%");
                    cmd.Parameters.AddWithValue("@type", cmbSearchType.Text);

                    // Handle Price Range (May default kung walang nakalagay)
                    decimal minPrice = decimal.TryParse(txtMinPrice.Text, out decimal min) ? min : 0;
                    decimal maxPrice = decimal.TryParse(txtMaxPrice.Text, out decimal max) ? max : 999999;

                    cmd.Parameters.AddWithValue("@min", minPrice);
                    cmd.Parameters.AddWithValue("@max", maxPrice);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            RentItemControl card = new RentItemControl();

                            // Kunin ang Image Data
                            Image houseImg = null;
                            if (reader["ImageData"] != DBNull.Value)
                            {
                                byte[] imgBytes = (byte[])reader["ImageData"];
                                using (var ms = new System.IO.MemoryStream(imgBytes))
                                {
                                    houseImg = new Bitmap(ms);
                                }
                            }

                            // I-load sa Card
                            card.SetData(
                                reader["Title"].ToString(),
                                reader["Location"].ToString(),
                                reader["Price"].ToString(),
                                reader["Type"].ToString(),
                                reader["Address"].ToString(),
                                reader["Available"].ToString(),
                                reader["Rooms"].ToString(),
                                reader["Amenities"].ToString(),
                                reader["Description"].ToString(),
                                houseImg
                            );

                            flowLayoutPanel1.Controls.Add(card);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching: " + ex.Message);
            }
        }
        private void LoadLatestData()
        {
            try
            {
                Database db = new Database();
                string query = "SELECT * FROM Rents ORDER BY Id DESC";
                flowLayoutPanel1.Controls.Clear();

                using (SqlCommand cmd = new SqlCommand(query, db.sqlCon))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            RentItemControl card = new RentItemControl();

                            Image houseImg = null;
                            if (reader["ImageData"] != DBNull.Value)
                            {
                                byte[] imgBytes = (byte[])reader["ImageData"];
                                using (var ms = new System.IO.MemoryStream(imgBytes))
                                {
                                    houseImg = new Bitmap(ms);
                                }
                            }

                            // Hanapin mo yung card.SetData sa loob ng LoadLatestData()
                            // Hanapin mo yung card.SetData sa loob ng LoadLatestData()
                            card.SetData(
                                reader["Title"].ToString(),
                                reader["Location"].ToString(),
                                reader["Price"].ToString(),
                                reader["Type"].ToString(),
                                reader["Address"].ToString(),
                                reader["Available"].ToString(),
                                reader["Rooms"].ToString(),
                                reader["Amenities"].ToString(),
                                reader["Description"].ToString(), // Idagdag itong line para sa description
                                houseImg
                            );

                            card.Margin = new Padding(10);
                            flowLayoutPanel1.Controls.Add(card);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void Search_Load(object     sender, EventArgs e)
        {
            // Background ng search panel
            BackColor = Color.FromArgb(240, 240, 240);

    
            // Default values para sa price
            txtMinPrice.Text = "0";
            txtMaxPrice.Text = "10000";

            // Initial load ng lahat ng data
            PerformSearch();
            LoadLatestData(); 
        }
        
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            s Form = new s();
                this.Hide();
            Form.Show();
            
        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {
            

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
           
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {














        }

        private void lblNewTitle_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnNewDescription_Click(object sender, EventArgs e)
        {
           
            MessageBox.Show(txtHidedescription.Text);
        }

        private void searchPicBox_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Renter form = new Renter();
            this.Hide();
            form.Show();

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void txtHidedescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void panelSearch_Paint(object sender, PaintEventArgs e)
        {

        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }
        private void txtTitle_TextChanged(object sender, EventArgs e)
        {
            PerformSearch(); // Automatic search agad!
        }

        private void btnSearchNow_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void txtSearchTitle_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
