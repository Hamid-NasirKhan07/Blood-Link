using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data.Common;
namespace Blood_link
{
    public partial class Donateblood : Form
    {
        public Donateblood()
        {
            InitializeComponent();
            populate();
            bloodstock();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Lenovo\Documents\Bloodlinkdb.mdf;Integrated Security=True;Connect Timeout=30");
        private void populate()
        {
            Con.Open();
            string Query = "select * from DonarTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            DonarDGV.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void bloodstock()
        {
            Con.Open();
            string Query = "select * from BloodTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            BloodStockDGV.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void DNameTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void Donateblood_Load(object sender, EventArgs e)
        {

        }

    
        private void label12_Click(object sender, EventArgs e)
        {

        }
        int oldstock;
        private void GetStock(string Bgroup)
        {
            //hels to get actual stock of blood based on particular Blood group
            Con.Open();
            string query = "select * from BloodTbl where BGroup = '" + Bgroup + "'";
            SqlCommand cmd = new SqlCommand(query,Con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach(DataRow dr in dt.Rows)
            {
                oldstock = Convert.ToInt32(dr["BStock"].ToString());

            }
            Con.Close() ;
        }
        private void DonarDGV_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            DNameTb.Text = DonarDGV.SelectedRows[0].Cells[1].Value.ToString();
            BGroupTb.Text = DonarDGV.SelectedRows[0].Cells[6].Value.ToString();
            GetStock(BGroupTb.Text);
        }
            private void reset()
            {
                DNameTb.Text = "";
                BGroupTb.Text = "";
            }
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (DNameTb.Text == "")
            {
                MessageBox.Show("Select a Donor", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    int stock = oldstock + 1;
                    string query = "UPDATE BloodTbl SET BStock = @Stock WHERE BGroup = @BGroup";

                    Con.Open();
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.Parameters.AddWithValue("@Stock", stock);
                    cmd.Parameters.AddWithValue("@BGroup", BGroupTb.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Donation Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Con.Close();

                    reset();
                    bloodstock();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void BloodStockDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            Donar donar = new Donar();
            donar.Show();
            this.Hide();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            Donateblood ob = new Donateblood();
            ob.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            View_Donar ob = new View_Donar();
            ob.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Patient ob = new Patient();
            ob.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            view_patient ob = new view_patient();
            ob.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Bloodstock ob = new Bloodstock();
            ob.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Bloodtransfert Bt = new Bloodtransfert();
            Bt.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Dashboard ob = new Dashboard();
            ob.Show();
            this.Hide();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            login Log = new login();
            Log.Show();
            this.Hide();
        }
    }
}
