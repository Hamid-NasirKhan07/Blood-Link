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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Lenovo\Documents\Bloodlinkdb.mdf;Integrated Security=True;Connect Timeout=30");
        private void GetData()
        {
            Con.Open();
            //To Show Number of Donars
            SqlDataAdapter sda = new SqlDataAdapter("select count(*) from DonarTbl ",Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            DonarLbl.Text = dt.Rows[0][0].ToString();
            //To Shoe Number of Transfers
            SqlDataAdapter sda1 = new SqlDataAdapter("select count(*) from TransferTbl ", Con);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            TransferLbl.Text = dt1.Rows[0][0].ToString();
            //To Show Number of Users
            SqlDataAdapter sda2 = new SqlDataAdapter("select count(*) from EmployeeTbl ", Con);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            EmployeeLbl.Text = dt2.Rows[0][0].ToString();
            //To Show Total Number of Blood Stock
            SqlDataAdapter sda3 = new SqlDataAdapter("select Sum(BStock) from BloodTbl ", Con);
            DataTable dt3 = new DataTable();
            sda3.Fill(dt3);
            int BStock = Convert.ToInt32(dt3.Rows[0][0].ToString());
            TotalLbl.Text = "" + BStock;
            //To show A+ Blood Stock With Progress Bar
            SqlDataAdapter sda4 = new SqlDataAdapter("select BStock from BloodTbl where BGroup='"+"A+"+"'", Con);
            DataTable dt4 = new DataTable();
            sda4.Fill(dt4);
            APlusNumLbl.Text = dt4.Rows[0][0].ToString();
            double APlusPercentage = (Convert.ToDouble(dt4.Rows[0][0].ToString()) / BStock) * 100;
            APlusProgress.Value = Convert.ToInt32(APlusPercentage);
            //To show A- Blood Stock With Progress Bar
            SqlDataAdapter sda5 = new SqlDataAdapter("select BStock from BloodTbl where BGroup='" + "A-" + "'", Con);
            DataTable dt5 = new DataTable();
            sda5.Fill(dt5);
            ANegLbl.Text = dt5.Rows[0][0].ToString();
            double ANegPercentage = (Convert.ToDouble(dt5.Rows[0][0].ToString()) / BStock) * 100;
            ANegProgress.Value = Convert.ToInt32(ANegPercentage);
            //To show B+ Blood Stock With Progress Bar
            SqlDataAdapter sda6 = new SqlDataAdapter("select BStock from BloodTbl where BGroup='" + "B+" + "'", Con);
            DataTable dt6 = new DataTable();
            sda6.Fill(dt6);
            BPlusLbl.Text = dt6.Rows[0][0].ToString();
            double BPlusPercentage = (Convert.ToDouble(dt6.Rows[0][0].ToString()) / BStock) * 100;
            BPlusProgress.Value = Convert.ToInt32(BPlusPercentage);
            //To show B- Blood Stock With Progress Bar
            SqlDataAdapter sda7 = new SqlDataAdapter("select BStock from BloodTbl where BGroup='" + "B-" + "'", Con);
            DataTable dt7 = new DataTable();
            sda7.Fill(dt7);
            BNegLbl.Text = dt7.Rows[0][0].ToString();
            double BNegPercentage = (Convert.ToDouble(dt7.Rows[0][0].ToString()) / BStock) * 100;
            BNegProgress.Value = Convert.ToInt32(BNegPercentage);
            //To show AB+ Blood Stock With Progress Bar
            SqlDataAdapter sda8 = new SqlDataAdapter("select BStock from BloodTbl where BGroup='" + "AB+" + "'", Con);
            DataTable dt8 = new DataTable();
            sda8.Fill(dt8);
            ABPlusLbl.Text = dt8.Rows[0][0].ToString();
            double ABPlusPercentage = (Convert.ToDouble(dt8.Rows[0][0].ToString()) / BStock) * 100;
            ABPlusProgress.Value = Convert.ToInt32(ABPlusPercentage);
            //To show AB- Blood Stock With Progress Bar
            SqlDataAdapter sda9 = new SqlDataAdapter("select BStock from BloodTbl where BGroup='" + "AB-" + "'", Con);
            DataTable dt9 = new DataTable();
            sda9.Fill(dt9);
            ABNegLbl.Text = dt9.Rows[0][0].ToString();
            double ABNegPercentage = (Convert.ToDouble(dt5.Rows[0][0].ToString()) / BStock) * 100;
            ABNegProgress.Value = Convert.ToInt32(ABNegPercentage);
            //To show O+ Blood Stock With Progress Bar
            SqlDataAdapter sda10 = new SqlDataAdapter("select BStock from BloodTbl where BGroup='" + "O+" + "'", Con);
            DataTable dt10 = new DataTable();
            sda10.Fill(dt10);
            OPlusLbl.Text = dt10.Rows[0][0].ToString();
            double OPlusPercentage = (Convert.ToDouble(dt10.Rows[0][0].ToString()) / BStock) * 100;
            OPlusProgress.Value = Convert.ToInt32(OPlusPercentage);
            //To show O- Blood Stock With Progress Bar
            SqlDataAdapter sda11 = new SqlDataAdapter("select BStock from BloodTbl where BGroup='" + "O-" + "'", Con);
            DataTable dt11 = new DataTable();
            sda11.Fill(dt11);
            ONegLbl.Text = dt11.Rows[0][0].ToString();
            double ONegPercentage = (Convert.ToDouble(dt11.Rows[0][0].ToString()) / BStock) * 100;
            ONegProgress.Value = Convert.ToInt32(ONegPercentage);
            Con.Close();
        }
        private void guna2CircleProgressBar5_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            GetData();
        }

        private void label32_Click(object sender, EventArgs e)
        {

        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void APlusNumLbl_Click(object sender, EventArgs e)
        {

        }

        private void ABPlusLbl_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {
            Donar donar = new Donar();
            donar.Show();
            this.Hide();
        }

        private void label19_Click(object sender, EventArgs e)
        {
            Donateblood ob = new Donateblood();
            ob.Show();
            this.Hide();
        }

        private void label16_Click(object sender, EventArgs e)
        {
            View_Donar ob = new View_Donar();
            ob.Show();
            this.Hide();
        }

        private void label15_Click(object sender, EventArgs e)
        {
            Patient ob = new Patient();
            ob.Show();
            this.Hide();
        }

        private void label14_Click(object sender, EventArgs e)
        {
            view_patient ob = new view_patient();
            ob.Show();
            this.Hide();
        }

        private void label11_Click(object sender, EventArgs e)
        {
            Bloodstock Bstock = new Bloodstock();
            Bstock.Show();
            this.Hide();
        }

        private void label12_Click(object sender, EventArgs e)
        {
            Bloodtransfert ob = new Bloodtransfert();
            ob.Show();
            this.Hide();
        }

        private void label13_Click(object sender, EventArgs e)
        {
            Dashboard ob = new Dashboard();
            ob.Show();
            this.Hide();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            login Log = new login();
            Log.Show();
            this.Hide();
        }
    }
}
