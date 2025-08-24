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
    public partial class Bloodtransfert : Form
    {
        public Bloodtransfert()
        {
            InitializeComponent();
            fillPatientCb();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Lenovo\Documents\Bloodlinkdb.mdf;Integrated Security=True;Connect Timeout=30");
        private void fillPatientCb()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("select PNum from PatientTbl", Con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("PNum", typeof(int));
            dt.Load(rdr);
            PatientIdCb.ValueMember = "PNum";
            PatientIdCb.DataSource = dt;
            Con.Close();
        }
        private void GetData()
        {
            //hels to get the blood group an Patient name 
            Con.Open();
            string query = "select * from PatientTbl where PNum = '" + PatientIdCb.SelectedValue.ToString()+ "'";
            SqlCommand cmd = new SqlCommand(query, Con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                PatNametb.Text = dr["PName"].ToString();
                BloodGroup.Text = dr["PBgroup"].ToString();

            }
            Con.Close();
        }
        int stock =0;
        private void GetStock(string Bgroup)
        {
            //hels to get actual stock of blood based on particular Blood group
            Con.Open();
            string query = "select * from BloodTbl where BGroup = '" + Bgroup + "'";
            SqlCommand cmd = new SqlCommand(query, Con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                stock = Convert.ToInt32(dr["BStock"].ToString());

            }
            Con.Close();
        }
        private void Bloodtransfert_Load(object sender, EventArgs e)
        {

        }
       /* int oldstock;
        private void GetStock(string Bgroup)
        {
            //hels to get actual stock of blood based on particular Blood group
            Con.Open();
            string query = "select * from BloodTbl where BGroup = '" + Bgroup + "'";
            SqlCommand cmd = new SqlCommand(query, Con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                oldstock = Convert.ToInt32(dr["BStock"].ToString());

            }
            Con.Close();
        }*/
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void PatientIdCb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetData();
            GetStock(BloodGroup.Text);
            if(stock > 0)
            {
                TransferBtn.Visible = true;
                AvailableLbl.Text = "Available in Stock";
                AvailableLbl.Visible = true;
            }
            else
            {
                AvailableLbl.Text = "Not available in Stock";
                AvailableLbl.Visible = true;
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Patient Pat =  new Patient();
            Pat.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Bloodtransfert ob = new Bloodtransfert();
            ob.Show();
            this.Hide();

        }

        private void label5_Click(object sender, EventArgs e)
        {
            view_patient ob = new view_patient();
            ob.Show();
            this.Hide();
        }
        private void Reset()
        {
            PatNametb.Text = "";
            BloodGroup.Text = "";
            //PatientIdCb.SelectedIndex = -1;
            AvailableLbl.Visible = false;
            TransferBtn.Visible = false;
        }
        private void updateStock()
        {
            int newstock = stock - 1;
            try
            {
                string query = "update BloodTbl set BStock='" + newstock + "' where BGroup='" + BloodGroup.Text + "';";
                Con.Open();
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.ExecuteNonQuery();
                //MessageBox.Show("Patient Information Successfully Updated");
                Con.Close();
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }

        private void TransferBtn_Click(object sender, EventArgs e)
        {
            if (PatNametb.Text == "" )
            {
                MessageBox.Show("Please Enter Complete Information", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    string query = "insert into TransferTbl values('" + PatNametb.Text + "','" + BloodGroup.Text + "')";
                    Con.Open();
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Blood Transfer Successfully ", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Con.Close();
                    GetStock(BloodGroup.Text);
                    updateStock();
                    Reset();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Bloodstock Bstock = new Bloodstock();
            Bstock.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Donar donar = new Donar();
            donar.Show();
            this.Hide();
        }

        private void label14_Click(object sender, EventArgs e)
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
