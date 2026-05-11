using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace billot
{
    public partial class newlist : Form
    {
        public newlist()
        {
            InitializeComponent();
        }

        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        public void newlist_Load(object sender, EventArgs e)
            
        {/*
            string title = titleTxtbox.Text;
            string location = locationTxt.Text;
            string address = addressTxt.Text;
            int price = int.Parse(priceTxt.Text);
            string decription = descriptionTxt.Text;
            int room = int.Parse(roomDUD.Text);
            string type = typeCmb.Text;
            string available = availableCmb.Text;*/
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
             
        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;";
            openFileDialog1.Title = "Choose an image";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                newlistPicbox.Image= new Bitmap(openFileDialog1.FileName);
            }
        }

        private void bacBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 back = new Form2();
            back.ShowDialog();
        }



        private byte[] ImageToByteArray(Image imageIn)
        {
            if (imageIn == null) return null;
            using (var ms = new System.IO.MemoryStream())
            {
                imageIn.Save(ms, imageIn.RawFormat);
                return ms.ToArray();
            }
        }

        /*    private void btnAdd_Click(object sender, EventArgs e)
            {

            }*/
        /*  public void btnAdd_Click(object sender, EventArgs e)

          {


              try
              {
                  Database db = new Database();
                  byte[] imgBytes = ImageToByteArray(newlistPicbox.Image); // Convert image

                  string query = "INSERT INTO Rents (Type, Title, ImageData) VALUES (@type, @title, @img)";

                  using (SqlCommand cmd = new SqlCommand(query, db.sqlCon))
                  {
                      cmd.Parameters.AddWithValue("@type", typeCmb.Text);
                      cmd.Parameters.AddWithValue("@title", titleTxtbox.Text);

                      // Importante: Kung null ang image, dapat DBNull ang i-save
                      if (imgBytes != null)
                          cmd.Parameters.AddWithValue("@img", imgBytes);
                      else
                          cmd.Parameters.AddWithValue("@img", SqlDbType.VarBinary).Value = DBNull.Value;

                      cmd.ExecuteNonQuery();
                  }
                  MessageBox.Show("Saved with Image!");
              }
              catch (Exception ex) { MessageBox.Show(ex.Message); }

              // Debugging: Tingnan natin kung ano ang value bago mag-insert
              // Kung lumabas na "Null", ibig sabihin hindi nababasa ng code ang selection mo
              if (typeCmb.SelectedItem == null)
              {
                  MessageBox.Show("Ang Type ComboBox ay null!");
                  return;
              }

              try
              {
                  Database db = new Database();

                  // Gamitin natin ang Text property imbes na SelectedItem.ToString()
                  // Mas "safe" ang .Text dahil kahit anong naka-display, yun ang kukunin niya
                  string selectedType = typeCmb.Text;
                  string selectedAvail = availableCmb.Text;

                  string query = "INSERT INTO Rents (Type, Available, Title, Location, Price, Amenities, Address, Description, Rooms) " +
                                 "VALUES (@type, @avail, @title, @loc, @price, @amen, @addr, @desc, @rooms)";

                  using (SqlCommand cmd = new SqlCommand(query, db.sqlCon))
                  {
                      cmd.Parameters.AddWithValue("@type", selectedType);
                      cmd.Parameters.AddWithValue("@avail", selectedAvail);
                      cmd.Parameters.AddWithValue("@title", titleTxtbox.Text);
                      cmd.Parameters.AddWithValue("@loc", locationTxt.Text);
                      cmd.Parameters.AddWithValue("@price", decimal.Parse(priceTxt.Text)); // Mas safe ang decimal sa pera
                      cmd.Parameters.AddWithValue("@amen", amenitiesTxt.Text);
                      cmd.Parameters.AddWithValue("@addr", addressTxt.Text);
                      cmd.Parameters.AddWithValue("@desc", descriptionTxt.Text);
                      cmd.Parameters.AddWithValue("@rooms", roomDUD.Text);

                      cmd.ExecuteNonQuery();
                  }

                  MessageBox.Show("Successfully Added to Database!");
              }
              catch (Exception ex)
              {
                  MessageBox.Show("System Error: " + ex.Message);
              }

          }*/
        public void btnAdd_Click(object sender, EventArgs e)
        {
            // 1. Validation: Check kung may laman ang mga dropdowns
            if (string.IsNullOrEmpty(typeCmb.Text) || string.IsNullOrEmpty(availableCmb.Text))
            {
                MessageBox.Show("Please select Type and Availability first.");
                return;
            }

            try
            {
                Database db = new Database();

                // 2. Query: Isang INSERT na lang para sa lahat ng columns
                string query = "INSERT INTO Rents (Type, Available, Title, Location, Price, Amenities, Address, Description, Rooms, ImageData) " +
                               "VALUES (@type, @avail, @title, @loc, @price, @amen, @addr, @desc, @rooms, @img)";

                using (SqlCommand cmd = new SqlCommand(query, db.sqlCon))
                {
                    // Text and Numeric Parameters
                    cmd.Parameters.AddWithValue("@type", typeCmb.Text);
                    cmd.Parameters.AddWithValue("@avail", availableCmb.Text);
                    cmd.Parameters.AddWithValue("@title", titleTxtbox.Text);
                    cmd.Parameters.AddWithValue("@loc", locationTxt.Text);

                    // Price conversion check
                    decimal price = 0;
                    decimal.TryParse(priceTxt.Text, out price);
                    cmd.Parameters.AddWithValue("@price", price);

                    cmd.Parameters.AddWithValue("@amen", amenitiesTxt.Text);
                    cmd.Parameters.AddWithValue("@addr", addressTxt.Text);
                    cmd.Parameters.AddWithValue("@desc", descriptionTxt.Text);
                    cmd.Parameters.AddWithValue("@rooms", roomDUD.Text);

                    // 3. Image Parameter Handling (Corrected VarBinary)
                    if (newlistPicbox.Image != null)
                    {
                        using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
                        {
                            // I-save as Jpeg para hindi masyadong mabigat sa DB
                            newlistPicbox.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                            byte[] imgBytes = ms.ToArray();
                            // Importante: Sabihin sa SQL na VarBinary ito
                            cmd.Parameters.Add("@img", SqlDbType.VarBinary, -1).Value = imgBytes;
                        }
                    }
                    else
                    {
                        // Kung walang image, i-set as DBNull
                        cmd.Parameters.Add("@img", SqlDbType.VarBinary, -1).Value = DBNull.Value;
                    }

                    // 4. Execute
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Successfully Saved with Image!");

                    // Optional: I-clear ang mga fields pagkatapos i-save
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("System Error: " + ex.Message);
            }
        }

        // Helper method para i-clear ang input (dagdagan mo na lang)
        private void ClearFields()
        {
            titleTxtbox.Clear();
            priceTxt.Clear();
            newlistPicbox.Image = null;
        }


        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void newlistPicbox_Click(object sender, EventArgs e)
        {

        }
    }
}
