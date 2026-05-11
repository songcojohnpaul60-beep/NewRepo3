using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace billot
{
    public partial class s : Form
    {
        
        public s()
        {
            
            InitializeComponent();
        }
        public void labasData()
        {
            Database db = new Database();
            dataGridView.DataSource = db.selectCmd("Select * from TblInfo");
        }

        public void linis()
        {
            emailTxt.Clear();
            passTxt.Clear();
                }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
       
        }

        public void button2_Click(object sender, EventArgs e)
        {
                  //Insert into TblInfo Values('jeendy@gmail.com', '1234');
            string sql = "Insert into TblInfo Values('" + emailTxt.Text + "', '" + passTxt.Text + "')";
            Database db = new Database();
            s labas= new s();



            if (db.cudCMD(sql) > 0)
            {
                labasData();
                linis();
                // Nilagyan natin ng Title na "System Message" at Information icon
                MessageBox.Show("Great! Your account has been created successfully. You can now log in.",
                                "Registration Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            else
            {
                // Mas specific na error message
                MessageBox.Show("Registration failed. It seems like there was a problem saving your information. Please try again.",
                                "System Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            
        }

                string creatUser = emailTxt.Text;
            string createpass = passTxt.Text;
     
        }
      
        private void button1_Click(object sender, EventArgs e)
        {bool found = false;
            bool admin = false;
          string user = emailTxt.Text;
            string pass = passTxt.Text;
            string welcome = emailTxt.Text;
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.IsNewRow) continue;

                    string email = row.Cells["Email"].Value?.ToString();
                    string password = row.Cells["Password"].Value?.ToString();
                    if (email == emailTxt.Text && password == passTxt.Text)

                    {
                        found = true;
                        break;
                    }
               
                

             
                else if (user == "admin" && pass == "1234")
                    {
                        admin = true;
                        break;


                    }
   
            }

            if (found)
            {
                MessageBox.Show("Welcome back! Login Successful.", "Access Granted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Renter Name = new Renter(welcome);
                Name.Show();
                this.Hide();
            }
            else if (admin)
            {
                // Ginawa nating 'Asterisk' o 'Information' para safe sa error
                MessageBox.Show("Admin privileges detected. Welcome to the Dashboard.", "Administrator Login", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                Form2 adminForm = new Form2();
                adminForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("The email or password you entered is incorrect. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                Database db = new Database();
                toolStripStatusLabel1.ForeColor = Color.Green;
                labasData();
            }
            catch
            {
                toolStripStatusLabel1.ForeColor = Color.Red;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void backgroundWorker2_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void aBOUTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Ginagamitan natin ng string interpolation ($) para mas malinis ang code
            string aboutMessage = "Bilot Property Rental System\n\n" +
                                  "DEVELOPERS:\n" +
                                  "• Winzel Kaye Aceveda\n" +
                                  "• Jeendy Ann Anonuevo\n" +
                                  "• John Paul Songco\n" +
                                  "• Rochelle Afable\n\n" +
                                  "Version 1.0 | © 2024";

            MessageBox.Show(aboutMessage, "About the Developers", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void dASHBOARDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 dashboard = new Form2();
            dashboard.Show();
        }

        private void forgotLbl_Click(object sender, EventArgs e)
        {

        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
