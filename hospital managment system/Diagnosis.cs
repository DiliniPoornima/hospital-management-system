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
    public partial class Diagnosis : Form
    {
        public Diagnosis()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-659UQTS\SQLEXPRESS;Initial Catalog=HospitalDB;Integrated Security=True");
        private void btnDiagnosis_Click(object sender, EventArgs e)
        {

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

        private void btnDoctors_Click(object sender, EventArgs e)
        {
            this.Hide();
            Doctors obj = new Doctors();
            obj.Show();

        }

        private void txtpatientid_TextChanged(object sender, EventArgs e)
        {

        }

        private void Diagnosis_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'hospitalDBDataSet15.tbdiagnosis' table. You can move, or remove it, as needed.
            this.tbdiagnosisTableAdapter.Fill(this.hospitalDBDataSet15.tbdiagnosis);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                String Diagnosisid = txtdiagnosisid.Text;
                String patientid = txtpatientid.Text;
                String patientname = txtpatientname.Text;
                String symtoms = txtsymtoms.Text;
                String diagnosis = txtdiagnosis.Text;
                String medicine = txtmedicine.Text;
                

                String query_insert = "INSERT INTO tbdiagnosis VALUES('"+Diagnosisid+"','" + patientid + "','" + patientname + "','" + symtoms + "','" + diagnosis + "','" + medicine + "')";
                SqlCommand cmnd = new SqlCommand(query_insert, con);
                con.Open();
                cmnd.ExecuteNonQuery();
                MessageBox.Show("Saved Successfully");

                txtdiagnosisid.Clear();
                txtpatientid.Clear();
                txtpatientname.Clear();
                txtsymtoms.Clear();
                txtdiagnosis.Clear();
                txtmedicine.Clear();
                

                txtdiagnosisid.Focus();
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
                String Diagnosisid = txtdiagnosisid.Text;
                String patientid = txtpatientid.Text;
                String patientname = txtpatientname.Text;
                String symtoms = txtsymtoms.Text;
                String diagnosis = txtdiagnosis.Text;
                String medicine = txtmedicine.Text;
                
                String query_update = "UPDATE tbdiagnosis SET DiagnosisId='"+Diagnosisid+"', PatientId='" + patientid + "',PatientName='" + patientname + "',Symtoms='" + symtoms + "',Diagnosis='" + diagnosis + "',Medicine='" + medicine + "' WHERE DiagnosisId='" + Diagnosisid + "'";
                SqlCommand cmnd = new SqlCommand(query_update, con);
                con.Open();
                cmnd.ExecuteNonQuery();
                MessageBox.Show("Updated Successfully");

                txtdiagnosisid.Clear();
                txtpatientid.Clear();
                txtpatientname.Clear();
                txtsymtoms.Clear();
                txtdiagnosis.Clear();
                txtmedicine.Clear();


                txtdiagnosisid.Focus();

            }
            catch (Exception ex)
            {
                MessageBox.Show("error While Updating" + ex);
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
                String Diagnosisid = txtdiagnosisid.Text;
                String patientid = txtpatientid.Text;
                String patientname = txtpatientname.Text;
                String symtoms = txtsymtoms.Text;
                String diagnosis = txtdiagnosis.Text;
                String medicine = txtmedicine.Text;

                String query_delete = "DELETE FROM tbpatients WHERE PatientId='" + Diagnosisid + "'";
                SqlCommand cmnd = new SqlCommand(query_delete, con);
                con.Open();
                cmnd.ExecuteNonQuery();
                MessageBox.Show("Deleted Successfully");

                txtdiagnosisid.Clear();
                txtpatientid.Clear();
                txtpatientname.Clear();
                txtsymtoms.Clear();
                txtdiagnosis.Clear();
                txtmedicine.Clear();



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
                String Diagnosis_id = txtsearch.Text;
                String query_search = "SELECT * FROM tbdiagnosis WHERE DiagnosisId='" + Diagnosis_id + "'";
                SqlCommand cmnd = new SqlCommand(query_search, con);
                con.Open();
                SqlDataReader r = cmnd.ExecuteReader();
                while (r.Read())
                {   
                    txtdiagnosisid.Text = r[0].ToString();
                    txtpatientid.Text = r[1].ToString();
                    txtpatientname.Text = r[2].ToString();
                    txtsymtoms.Text = r[3].ToString();
                    txtdiagnosis.Text = r[4].ToString();
                    txtmedicine.Text = r[5].ToString();
                    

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
