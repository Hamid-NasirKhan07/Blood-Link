using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Blood_link
{
    public partial class Mainfram : Form
    {
        public Mainfram()
        {
            InitializeComponent();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            login Log = new login();
            Log.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            Donar donar = new Donar();
            donar.Show();
            this.Hide();
        }

        private void label10_Click(object sender, EventArgs e)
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
            Bloodstock Bstock = new Bloodstock();
            Bstock.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Bloodtransfert ob = new Bloodtransfert();
            ob.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Dashboard ob = new Dashboard();
            ob.Show();
            this.Hide();
        }
    }
}
