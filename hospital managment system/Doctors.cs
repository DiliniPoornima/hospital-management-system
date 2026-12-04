using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace hospital_managment_system
{
    public partial class Doctors : Form
    {
        public Doctors()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-659UQTS\SQLEXPRESS;Initial Catalog=HospitalDB;Integrated Security=True");
        private void Main_menu_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'hospitalDBDataSet.tbdoctor' table. You can move, or remove it, as needed.
            this.tbdoctorTableAdapter.Fill(this.hospitalDBDataSet.tbdoctor);

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Diagnosis obj3 = new Diagnosis();
            obj3.Show();

        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
            this.Hide();
            Patients obj2 = new Patients();
            obj2.Show();

        }

        private void btnMedicine_Click(object sender, EventArgs e)
        {
            this.Hide();
            Medicine obj4 = new Medicine();
            obj4.Show();

        }

        private void btnPatients_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Patients obj2 = new Patients();
            obj2.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void Update_Click(object sender, EventArgs e)
        {
            try
            {
                String doctorid = txtdoctorid.Text;
                String doctorname = txtdoctorname.Text;
                int yearsofexp = int.Parse(txtyearsofexp.Text);
                String specility = txtspecility.Text;
                String gender = cmbgender.Text;


                String query_update = "UPDATE tbdoctor SET DocId='" + doctorid + "',DocName='" + doctorname + "',YearsExp=" + yearsofexp + ",gender='" + gender + "',Speci='" + specility + "' WHERE DocId='" + doctorid + "'";
                SqlCommand cmnd = new SqlCommand(query_update, con);
                con.Open();
                cmnd.ExecuteNonQuery();
                MessageBox.Show("Saved Successfully");

                txtdoctorid.Clear();
                txtdoctorname.Clear();
                txtyearsofexp.Clear();
                txtspecility.Clear();
                cmbgender.Text = "";

                txtdoctorid.Focus();


            }
            catch (Exception ex)
            {
                MessageBox.Show("error While Saving" + ex);
            }
            finally
            {
                con.Close();
            }
        }
        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                String doctorid = txtdoctorid.Text;
                String doctorname = txtdoctorname.Text;
                int yearsofexp = int.Parse(txtyearsofexp.Text);
                String specility = txtspecility.Text;


                String gender = cmbgender.Text;
                String query_delete = "DELETE FROM tbdoctor WHERE DocId='" + doctorid + "'";
                SqlCommand cmnd = new SqlCommand(query_delete, con);
                con.Open();
                cmnd.ExecuteNonQuery();
                MessageBox.Show("Saved Successfully");

                txtdoctorid.Clear();
                txtdoctorname.Clear();
                txtyearsofexp.Clear();
                txtspecility.Clear();
                cmbgender.Text = "";

                txtdoctorid.Focus();


            }
            catch
            {
                MessageBox.Show("error While deleting");
            }
            finally
            {
                con.Close();

            }

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                String doctorid = txtdoctorid.Text;
                String doctorname = txtdoctorname.Text;
                int yearsofexp = int.Parse(txtyearsofexp.Text);
                String specility = txtspecility.Text;


                String gender = cmbgender.Text;
                String query_insert = "INSERT INTO tbdoctor VALUES('" + doctorid + "','" + doctorname + "'," + yearsofexp + ",'" + gender + "','" + specility + "')";
                SqlCommand cmnd = new SqlCommand(query_insert, con);
                con.Open();
                cmnd.ExecuteNonQuery();
                MessageBox.Show("Saved Successfully");

                txtdoctorid.Clear();
                txtdoctorname.Clear();
                txtyearsofexp.Clear();
                txtspecility.Clear();
                cmbgender.Text = "";

                txtdoctorid.Focus();


            }

            catch (Exception ex)
            {
                MessageBox.Show("error While Saving" + ex);
            }
            finally
            {
                con.Close();
            }
        }

        private void txtdoctorid_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
           

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            try
            {
                String doctor_id = txtsearch.Text;
                String query_search = "SELECT * FROM tbdoctor WHERE DocId='" + doctor_id + "'";
                SqlCommand cmnd = new SqlCommand(query_search, con);
                con.Open();
                SqlDataReader r = cmnd.ExecuteReader();
                while (r.Read())
                {
                    txtdoctorid.Text = r[0].ToString();
                    txtdoctorname.Text = r[1].ToString();
                    txtyearsofexp.Text = r[2].ToString();
                    cmbgender.Text = r[3].ToString();
                    txtspecility.Text = r[4].ToString();

                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while searching" + ex);

            }
            finally
            {
                con.Close();
            }

        }

        private void DGVdoctor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtdoctorid.Text = DGVdoctors.SelectedRows[0].Cells[0].Value.ToString();
            txtdoctorname.Text = DGVdoctors.SelectedRows[0].Cells[1].Value.ToString();
            txtyearsofexp.Text = DGVdoctors.SelectedRows[0].Cells[2].Value.ToString();
            txtspecility.Text = DGVdoctors.SelectedRows[0].Cells[3].Value.ToString();

        }

        private void btnDoctors_Click(object sender, EventArgs e)
        {
            
        }

        private void btnMedicine_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Medicine obj4 = new Medicine();
            obj4.Show();
        }
    }
}