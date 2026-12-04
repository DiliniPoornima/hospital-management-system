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
    public partial class Medicine : Form
    {
        public Medicine()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-659UQTS\SQLEXPRESS;Initial Catalog=HospitalDB;Integrated Security=True");
        private void Medicine_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'hospitalDBDataSet14.tbmedicine' table. You can move, or remove it, as needed.
            this.tbmedicineTableAdapter1.Fill(this.hospitalDBDataSet14.tbmedicine);
            
        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
            this.Hide();
          Patients obj2=new Patients();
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

        }

        private void btnDoctors_Click(object sender, EventArgs e)
        {
            this.Hide();
            Doctors obj = new Doctors();
            obj.Show();

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                String mediid = txtmediid.Text;
                String mediname = txtmediname.Text;
                String meditype = txtmeditype.Text;
                String bydoctor = txtbydoctor.Text;



                String query_insert = "INSERT INTO tbmedicine VALUES('" + mediid + "','" + mediname + "','" + meditype + "','" + bydoctor + "')";
                SqlCommand cmnd = new SqlCommand(query_insert, con);
                con.Open();
                cmnd.ExecuteNonQuery();
                MessageBox.Show("Saved Successfully");
               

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
                String mediid = txtmediid.Text;
                String mediname = txtmediname.Text;
                String meditype = txtmeditype.Text;
                String bydoctor = txtbydoctor.Text;

                String query_update = "UPDATE tbmedicine SET MedicineId='" + mediid + "',MedicineName='" + mediname + "',MedicineType='" + meditype + "',ByDoctor='"+bydoctor+"'  WHERE MedicineId='" + mediid + "'";
                SqlCommand cmnd = new SqlCommand(query_update, con);
                con.Open();
                cmnd.ExecuteNonQuery();
                MessageBox.Show("Saved Successfully");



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



                String mediid = txtmediid.Text;
                String mediname = txtmediname.Text;
                String meditype = txtmeditype.Text;
                String bydoctor = txtbydoctor.Text;



                String query_delete = "DELETE FROM tbmedicine WHERE MedicineId='" + mediid + "'";
                SqlCommand cmnd = new SqlCommand(query_delete, con);
                con.Open();
                cmnd.ExecuteNonQuery();
                MessageBox.Show("Saved Successfully");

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
                String medicine_id = txtsearch.Text;
                String query_search = "SELECT * FROM tbmedicine WHERE MedicineId='" + medicine_id + "'";
                SqlCommand cmnd = new SqlCommand(query_search, con);
                con.Open();
                SqlDataReader r = cmnd.ExecuteReader();
                while (r.Read())
                {
                    txtmediid.Text = r[0].ToString();
                    txtmediname.Text = r[1].ToString();
                    txtmeditype.Text = r[2].ToString();
                    txtbydoctor.Text = r[3].ToString();
                    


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
