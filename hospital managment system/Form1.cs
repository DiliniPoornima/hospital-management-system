using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace hospital_managment_system
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            String email = txtusername.Text;
            String password = txtpassword.Text;
            if (email == "Hospital" && password == "Admin123")
            {
                MessageBox.Show("Login success");
                this.Hide();
                Doctors obj = new Doctors();
                obj.Show();

                txtusername.Text = "";
                txtusername.Text = "";


            }
            else
            {
                MessageBox.Show("Login not success");
                txtusername.Clear();
                txtpassword.Clear();
                txtusername.Focus();
            }
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblusername_Click(object sender, EventArgs e)
        {

        }
    }
}
