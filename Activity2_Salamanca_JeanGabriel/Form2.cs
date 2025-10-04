using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Activity2_Salamanca_JeanGabriel
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            textBox1.Text = Form1.SetValueText1;
            textBox2.Text = Form1.SetValueText2;
            textBox3.Text = Form1.SetValueText3;
            textBox4.Text = Form1.SetValueText4;
            textBox5.Text = Form1.SetValueText5;
            textBox6.Text = Form1.SetValueText6;
            textBox7.Text = Form1.SetValueText7;
           
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

    }
}