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
    public partial class Patients : Form
    {
        public Patients()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-659UQTS\SQLEXPRESS;Initial Catalog=HospitalDB;Integrated Security=True");
        private void btnPatients_Click(object sender, EventArgs e)
        {
            Patients obj2 = new Patients();
            obj2.Show();
        }

        private void btnDiagnosis_Click(object sender, EventArgs e)
        {
            this.Hide();
            Diagnosis obj3 = new Diagnosis();
            obj3.Show();

        }

        private void btnMedicine_Click(object sender, EventArgs e)
        {
            this.Hide();
            Medicine obj4 = new Medicine();
            obj4.Show();

        }

        private void btnDoctors_Click(object sender, EventArgs e)
        {
            this.Hide(); this.Hide();
            Doctors obj = new Doctors();
            obj.Show();
           
            
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Patients_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'hospitalDBDataSet10.tbpatients' table. You can move, or remove it, as needed.
            this.tbpatientsTableAdapter1.Fill(this.hospitalDBDataSet10.tbpatients);
           
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                String patientid = txtpatientid.Text;
                String patientname = txtpatientname.Text;
                int patientage = int.Parse(txtpatientage.Text);
                String patientaddress = txtpatientaddress.Text;


                String gender = cmbgender.Text;
                String patientbloodgroup = cmbbloodgroup.Text;
                int patientphoneno = int.Parse(txtpatientphoneno.Text);
                String disease=txtdisease.Text;
                String query_insert = "INSERT INTO tbpatients VALUES('" + patientid + "','" + patientname + "'," + patientage + ",'" + patientaddress + "','" + gender + "','" + patientbloodgroup + "',"+patientphoneno+",'" + disease + "')";
                SqlCommand cmnd = new SqlCommand(query_insert, con);
                con.Open();
                cmnd.ExecuteNonQuery();
                MessageBox.Show("Saved Successfully");


                txtpatientid.Clear();
                txtpatientname.Clear();
                txtpatientage.Clear();
                cmbgender.Text = "";
                cmbbloodgroup.Text = "";
                txtpatientaddress.Clear();
                txtpatientphoneno.Clear();
                txtdisease.Clear();

                txtpatientid.Focus();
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

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                String patientid = txtpatientid.Text;
                String patientname = txtpatientname.Text;
                int patientage = int.Parse(txtpatientage.Text);
                String patientaddress = txtpatientaddress.Text;
                String gender = cmbgender.Text;
                String patientbloodgroup = cmbbloodgroup.Text;
                int patientphoneno = int.Parse(txtpatientphoneno.Text);
                String disease = txtdisease.Text;

                String query_update = "UPDATE tbpatients SET PatientId='" + patientid + "',PatientName='" + patientname + "',PatientAge=" + patientage + ",PatientAddress='"+patientaddress+"',gender='" + gender + "',BloodGroup='" + patientbloodgroup + "',PhoneNumber=" + patientphoneno + ",Disease='"+disease+"' WHERE PatientId='"+patientid+"'";
                SqlCommand cmnd = new SqlCommand(query_update, con);
                con.Open();
                cmnd.ExecuteNonQuery();
                MessageBox.Show("Updated Successfully");

                txtpatientid.Clear();
                txtpatientname.Clear();
                txtpatientage.Clear();
                cmbgender.Text = "";
                cmbbloodgroup.Text = "";
                txtpatientaddress.Clear();
                txtpatientphoneno.Clear();
                txtdisease.Clear();

                txtpatientid.Focus();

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

        private void DGVpatients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                String patientid = txtpatientid.Text;
                String patientname = txtpatientname.Text;
                int patientage = int.Parse(txtpatientage.Text);
                String patientaddress = txtpatientaddress.Text;


                String gender = cmbgender.Text;
                String patientbloodgroup = cmbbloodgroup.Text;
                int patientphoneno = int.Parse(txtpatientphoneno.Text);
                String disease = txtdisease.Text;
                String query_delete = "DELETE FROM tbpatients WHERE PatientId='" + patientid + "'";
                SqlCommand cmnd = new SqlCommand(query_delete, con);
                con.Open();
                cmnd.ExecuteNonQuery();
                MessageBox.Show("Deleted Successfully");

                txtpatientid.Clear();
                txtpatientname.Clear();
                txtpatientage.Clear();
                cmbgender.Text = "";
                cmbbloodgroup.Text = "";
                txtpatientaddress.Clear();
                txtpatientphoneno.Clear();
                txtdisease.Clear();

                txtpatientid.Focus();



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

        private void btnsearch_Click(object sender, EventArgs e)
        {
            try
            {
                String patient_id = txtsearch.Text;
                String query_search = "SELECT * FROM tbpatients WHERE PatientId='" + patient_id + "'";
                SqlCommand cmnd = new SqlCommand(query_search, con);
                con.Open();
                SqlDataReader r = cmnd.ExecuteReader();
                while (r.Read())
                {
                    txtpatientid.Text =r[0].ToString();
                    txtpatientname.Text = r[1].ToString();
                    txtpatientage.Text = r[2].ToString();
                    txtpatientaddress.Text = r[3].ToString();
                    cmbgender.Text = r[4].ToString();
                    cmbbloodgroup.Text = r[5].ToString();
                    txtpatientphoneno.Text =r[6].ToString();
                    txtdisease.Text = r[7].ToString();
                    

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
    }
}
