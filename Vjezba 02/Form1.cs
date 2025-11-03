using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vjezba_02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnPotvrdi_Click(object sender, EventArgs e)
        {
            string imePrezime, mjestoRodjenja, vozackaDozvola, mobilni, spol, fakultet;
            DateTime datumRodjenja, danasnjiDatum;
            imePrezime = txtIme.Text;
            mjestoRodjenja = cbMjestoRodjenja.SelectedItem.ToString();  
            if(rbMusko.Checked==true)
            {
                spol = "Muško";
            }
            else
            {
                spol = "Žensko";
            }
            if (cbA.Checked == true)
                vozackaDozvola = "A";
            else if (cbB.Checked == true)
                vozackaDozvola = "B";
            else if(cbC.Checked == true)
                vozackaDozvola = "C";
            else if(cbD.Checked == true)
                vozackaDozvola = "D";
            else
                vozackaDozvola = "Nema vozačku dozvolu";
            fakultet = lbFakultet.SelectedItem.ToString();
            datumRodjenja = dateTimePicker1.Value;
            danasnjiDatum = DateTime.Now;
            MessageBox.Show("Ime i Prezime:" + imePrezime + "\ndatumrođenja:" +
                datumRodjenja.ToShortDateString() + "\nmjesto rođenja: " + mjestoRodjenja + "\nFakultet:" + fakultet);




        }
    }
}
