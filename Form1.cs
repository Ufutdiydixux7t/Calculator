using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
namespace WindowsFormsApplication24
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void guna2CircleButton17_Click(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void but0_Click(object sender, EventArgs e)
        {
            txtstor.Text = txtstor.Text + "0";
           

        }

        private void but19_Click(object sender, EventArgs e)
        {
            txtstor.Text = txtstor.Text + "9";
        }

        private void but8_Click(object sender, EventArgs e)
        {
            txtstor.Text = txtstor.Text + "8";
        }

        private void but7_Click(object sender, EventArgs e)
        {
            txtstor.Text = txtstor.Text + "7";
        }

        private void but6_Click(object sender, EventArgs e)
        {
            txtstor.Text = txtstor.Text + "6";
        }

        private void but5_Click(object sender, EventArgs e)
        {
            txtstor.Text = txtstor.Text + "5";
        }

        private void but4_Click(object sender, EventArgs e)
        {
            txtstor.Text = txtstor.Text + "4";
        }

        private void but3_Click(object sender, EventArgs e)
        {
            txtstor.Text = txtstor.Text + "3";
        }

        private void but2_Click(object sender, EventArgs e)
        {
            txtstor.Text = txtstor.Text + "2";
        }

        private void but1_Click(object sender, EventArgs e)
        {
            txtstor.Text = txtstor.Text + "1";
        }

        private void butpoint_Click(object sender, EventArgs e)
        {
            if (!(txtstor.Text.Contains('.')
                     && (((Guna2Button)sender).Text == ".")))
                txtstor.Text += ((Guna2Button)sender).Text;
            
            //if (txtstor.Text = txtstor.ForeColor = System.Drawing.Color.Green)
            //{
            //    txtstor.Clear();
           // }
        }

        private void guna2CircleButton9_Click(object sender, EventArgs e)
        {
            //txtstor.Text = txtstor.Text + "-";
            //txtstor.Text = 0 = float.Parse(txtstor.Text) * -1;
            //if (txtstor.Text != "")
            //{
            //    txtstor = float.Parse(txtstor.Text) * -1;
            //    txtstor.Text = txtstor.Text + "-";
            //    txtstor.Clear();
            //}
        }
        float a;
        int b;
        private void butplus_Click(object sender, EventArgs e)
        {

            if (txtstor.Text != "")
            {
                a = float.Parse(txtstor.Text);
                txtresult.Text = txtstor.Text + "+";
                txtstor.Clear();

                b = 2;
            }
        }

        private void butmin_Click(object sender, EventArgs e)
        {
            if (txtstor.Text != "")
            {
                a = float.Parse(txtstor.Text);
                txtresult.Text = txtstor.Text + "-";
                txtstor.Clear();
                b = 1;
            }
        }

        private void butmulti_Click(object sender, EventArgs e)
        {
            if (txtstor.Text != "")
            {
                a = float.Parse(txtstor.Text);
                txtresult.Text = txtstor.Text + "×";
                txtstor.Clear();
                b = 3;
            }
        }

        private void butdivide_Click(object sender, EventArgs e)
        {
            if (txtstor.Text != "")
            {
                a = float.Parse(txtstor.Text);
                txtresult.Text = txtstor.Text + "÷";
                txtstor.Clear();
                b = 4;
            }

        }

        private void butmod_Click(object sender, EventArgs e)
        {
            if (txtstor.Text != "")
            {
                a = float.Parse(txtstor.Text);
                txtresult.Text = txtstor.Text + "%";
                txtstor.Clear();
                b = 5;
            }
        }

        private void butclear_Click(object sender, EventArgs e)
        {
            txtresult.Clear();
            txtstor.Clear();
            txtstor.ForeColor = System.Drawing.Color.Black;
        }

        private void guna2CircleButton3_Click(object sender, EventArgs e)
        {
            float answer;
            switch (b)
            {
                case 1:
                    answer = a - float.Parse(txtstor.Text);
                    txtresult.Text = txtresult.Text + txtstor.Text + "=" + answer;
                    txtstor.Text = answer.ToString();
                    txtstor.ForeColor = System.Drawing.Color.Green;
                    break;

                case 2:
                    answer = a + float.Parse(txtstor.Text);
                    txtresult.Text = txtresult.Text + txtstor.Text + "=" + answer;
                    txtstor.Text = answer.ToString();
                    txtstor.ForeColor = System.Drawing.Color.Green;
                    break;
                case 3:
                    answer = a * float.Parse(txtstor.Text);
                    txtresult.Text = txtresult.Text + txtstor.Text + "=" + answer;
                    txtstor.Text = answer.ToString();
                    txtstor.ForeColor = System.Drawing.Color.Green;
                    break;
                case 4:
                    answer = a / float.Parse(txtstor.Text);
                    txtresult.Text = txtresult.Text + txtstor.Text + "=" + answer;
                    txtstor.Text = answer.ToString();
                    txtstor.ForeColor = System.Drawing.Color.Green;
                    break;
                case 5:
                    answer = a % float.Parse(txtstor.Text);
                    txtresult.Text = txtresult.Text + txtstor.Text + "=" + answer;
                    txtstor.Text = answer.ToString();
                    txtstor.ForeColor = System.Drawing.Color.Green;
                    break;
                //case 6:
                //    answer = a / a float.Parse(txtstor.Text);
                //    txtresult.Text = txtresult.Text + txtstor.Text + "=" + answer;
                //    txtstor.Text = answer.ToString();
                //    txtstor.ForeColor = System.Drawing.Color.Green;
                //    break;




            }
        }

        private void txtresult_TextChanged(object sender, EventArgs e)
        {

            
        }

        private void txtstor_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            txtstor.Text = txtresult.Text;
        }

        private void guna2CircleButton1_Click_1(object sender, EventArgs e)
        {
           
             txtstor.Text = txtstor.Text.Remove(txtstor.Text.Length - 1);
        }

        private void guna2CircleButton2_Click(object sender, EventArgs e)
        {
            txtstor.Text = txtstor.Text.Remove(txtstor.Text.Length - 1);
            txtstor.ForeColor = System.Drawing.Color.Black;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void guna2CircleButton4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}