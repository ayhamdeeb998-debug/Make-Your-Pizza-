using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza_Project
{
 
    public partial class Form1 : Form
    {
       private int TotalPrice = 0;
        public Form1()
        {
             
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void rbLarg_CheckedChanged(object sender, EventArgs e)
        {
            TotalPrice = 40;
            lbSize.Text = "Larg";
            if (rbThickCrust.Checked == true)
            {
                TotalPrice += 10;
            }
            if (cbExtraChees.Checked == true)
            {
                TotalPrice += 5;
            }
            if (cbGreenPeppers.Checked == true)
            {
                TotalPrice += 5;
            }
            if (cbOnon.Checked == true)
            {
                TotalPrice += 5;
            }
            if (cbMushrooms.Checked == true)
            {
                TotalPrice += 5;
            }
            if (cbTomatoes.Checked == true)
            {
                TotalPrice += 5;
            }
            if (cbOlves.Checked == true)
            {
                TotalPrice += 5;
            }
            lbPrice.Text = "$" + TotalPrice.ToString();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            TotalPrice = 20;
            lbSize.Text = "Small";
            
            if (rbThickCrust.Checked == true)
            {
                TotalPrice += 10;
               
            }
            if(cbExtraChees.Checked == true)
            {
                TotalPrice += 5;
            }
            if (cbGreenPeppers.Checked == true)
            {
                TotalPrice += 5;
            }
            if (cbOnon.Checked == true)
            {
                TotalPrice += 5;
            }
            if (cbMushrooms.Checked == true)
            {
                TotalPrice += 5;
            }
            if (cbTomatoes.Checked == true)
            {
                TotalPrice += 5;
            }
            if (cbOlves.Checked == true)
            {
                TotalPrice += 5;
            }

            lbPrice.Text = "$" + TotalPrice.ToString();
        }

        private void rbMedum_CheckedChanged(object sender, EventArgs e)
        {
            TotalPrice = 30;
            lbSize.Text = "Medium";
            if (rbThickCrust.Checked == true)
            {
                TotalPrice += 10;
            }
            if (cbExtraChees.Checked == true)
            {
                TotalPrice += 5;
            }
            if (cbGreenPeppers.Checked == true)
            {
                TotalPrice += 5;
            }
            if (cbOnon.Checked == true)
            {
                TotalPrice += 5;
            }
            if (cbMushrooms.Checked == true)
            {
                TotalPrice += 5;
            }
            if (cbTomatoes.Checked == true)
            {
                TotalPrice += 5;
            }
            if (cbOlves.Checked == true)
            {
                TotalPrice += 5;
            }

            lbPrice.Text = "$" + TotalPrice.ToString();
        }

        private void rbThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            if( rbThickCrust.Checked == true)
            {
                TotalPrice += 10;
            }
            if(rbThickCrust.Checked==false)
            {
                TotalPrice-= 10;
            }
            lbPrice.Text = "$" + TotalPrice.ToString();
        }

        private void cbExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            
            if (cbExtraChees.Checked == true)
            {
                TotalPrice += 5;     
            }
            else
            {
                TotalPrice -= 5;

            }
            lbPrice.Text = "$" + TotalPrice.ToString();
        }

        private void cbMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            if (cbMushrooms.Checked == true)
            {
                TotalPrice += 5;

            }
            else
            {
                TotalPrice -= 5;
            }
            lbPrice.Text = "$" + TotalPrice.ToString();
        }

        private void cbTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            if (cbTomatoes.Checked == true)
            {
                TotalPrice += 5;

            }
            else
            {
                TotalPrice -= 5;
            }
            lbPrice.Text = "$" + TotalPrice.ToString();
        }

        private void cbOnon_CheckedChanged(object sender, EventArgs e)
        {
            if (cbOnon.Checked == true)
            {
                TotalPrice += 5;

            }
            else
            {
                TotalPrice -= 5;
            }
            lbPrice.Text = "$" + TotalPrice.ToString();
        }

        private void cbOlves_CheckedChanged(object sender, EventArgs e)
        {
            if (cbOlves.Checked == true)
            {
                TotalPrice += 5;

            }
            else
            {
                TotalPrice -= 5;
            }
            lbPrice.Text = "$" + TotalPrice.ToString();
        }

        private void cbGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            if (cbGreenPeppers.Checked == true)
            {
                TotalPrice += 5;

            }
            else
            {
                TotalPrice -= 5;
            }
            lbPrice.Text = "$" + TotalPrice.ToString();
        }

        private void lbSzie_Click(object sender, EventArgs e)
        {

        }

        private void gbToppngs_Enter(object sender, EventArgs e)
        {

            
        }
    }
}
