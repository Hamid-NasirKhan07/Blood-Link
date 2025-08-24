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

namespace Blood_link
{
    /* Document Level commenting
 * Blood_link - Login Form
 * 
 * This application provides a login interface for employees to access the system.
 * 
 * The login form verifies employee credentials against a database table named EmployeeTbl.
 * 
 * Features:
 *  - Connection to a local SQL Server database (Bloodlinkdb.mdf)
 *  - Validation of employee ID and password
 *  - Display of appropriate messages upon successful or failed login attempts
 *  - Option to switch to an admin login form or close the application
 * 
 * Developed by [Hamid]
 */

    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Lenovo\Documents\Bloodlinkdb.mdf;Integrated Security=True;Connect Timeout=30");
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select count(*) from EmployeeTbl where EmpId ='" +EmpIdTb.Text+"'and EmpPass='"+EmpPassTb.Text+"'",Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            //login information saved
            if (dt.Rows[0][0].ToString() == "1")
            {
                MessageBox.Show("Login Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Mainfram main = new Mainfram();
                main.Show();
                this.Hide();
                Con.Close();
            }
            else
            {
                MessageBox.Show("Wrong Username or Password", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            Con.Close();
        }
        //Going to Continue as admin form
        private void label4_Click(object sender, EventArgs e)
        {
            AdminLogin Adm = new AdminLogin();
            Adm.Show();
            this.Hide();
        }
        // cross button function
        private void label5_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Do yo want to leave this Window", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
                this.Close();
            
        }

        private void login_Load(object sender, EventArgs e)
        {

        }
    }
}
