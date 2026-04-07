using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CRUD_APP
{
    public partial class StudentList : Form
    {
        public StudentList()
        {
            InitializeComponent();
        }

        private void StudentList_Load(object sender, EventArgs e)
        {
            cmbCourse.Items.AddRange(new string[] { "ACT", "BSOA", "HM" });
            cmbCourse.Items.AddRange(new string[] { "1A", "1B", "1C", "1D" });
            LoadStudents();


        }
        private void LoadStudents()
        {
            string search = txtSearch.Text.Trim();
            //Create database connection
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = "Select * FROM students WHERE" +
                    "firstname LIKE @search" +
                    "OR lastname Like @search " +
                    "OR lastname Like @search " +
                    "OR Course Like @search " +
                    "OR Section Like @search ";

                //CREATE MYSQK command
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //ADD parameters
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");
                // DECLARE DataAdapter for data Table with the quert result
                MySql.Data.MySqlClient.MySqlDataAdapter adapter =
                    new MySql.Data.MySqlClient.MySqlDataAdapter(cmd);
                //Create a DATA Table
                System.Data.DataTable table = new System.Data.DataTable();
                //Fill table
                adapter.Fill(table);
                dgvStudents.DataSource = table;

                //Change column headers
                dgvStudents.Columns["id"].HeaderText = "Student ID";
                dgvStudents.Columns["firstname"].HeaderText = "First name";
                dgvStudents.Columns["lastname"].HeaderText = "Last name";
                dgvStudents.Columns["course"].HeaderText = "Course";
                dgvStudents.Columns["section"].HeaderText = "Section";
                dgvStudents.Columns["age"].HeaderText = "Age";
                adapter.Dispose();//reset value after used
                cmd.Dispose();//reset value after used



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();
            }
        }



        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
               DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
                //Transfer data from table to textboxes

                txtID.Text = row.Cells["id"].Value.ToString();
                txtFirstName.Text = row.Cells["firstname"].Value.ToString();
                txtLastName.Text = row.Cells["lastname"].Value.ToString();
                cmbCourse.Text = row.Cells["course"].Value.ToString();
                cmbSection.Text = row.Cells["secion"].Value.ToString();
                txtAge.Text = row.Cells["age"].Value.ToString();



            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Declare inputs
            string firstname = txtFirstName.Text;
            string lastname = txtLastName.Text;
            string course = cmbCourse.SelectedItem.ToString();
            string section = cmbSection.SelectedItem.ToString();
            int age;
            int ID;

            //Validate inputs if empty
            if (string.IsNullOrEmpty(firstname)
                || string.IsNullOrEmpty(firstname)
                || string.IsNullOrEmpty(lastname)
                || string.IsNullOrEmpty(course)
                || string.IsNullOrEmpty(section))
            {
                MessageBox.Show("Please fill all fields");
                return; // stop process

            }
            //Validate input for age
            if (!int.TryParse(txtAge.Text.Trim(), out age))

            {
                MessageBox.Show("Please enter a valid age");
                return; // Stop process
            }
            {
                if (!int.TryParse(txtID.Text.Trim(), out ID)) ;
            }
            {
                MessageBox.Show("Please select Record");
                return; // Stop process
            }

            //Call Dataase Connection
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = @"UPDATE students                 
                  SET firstname=@firstname,
                    lastname=@lastname,
                    course=@course 
                    section=@sectoion
                    age=@age
                  WHEWRE id=@id";


                MySql.Data.MySqlClient.MySqlCommand cmd =
                   new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //Add parameters
                cmd.Parameters.AddWithValue("@ID", txtID.Text);
                cmd.Parameters.AddWithValue("@firstname", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@lastname", txtLastName.Text);
                cmd.Parameters.AddWithValue("@course", cmbCourse.Text);
                cmd.Parameters.AddWithValue("@section", cmbSection);
                cmd.Parameters.AddWithValue("@age", txtAge.Text);
                //Execute command
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record updated Successfully");
                txtAge.Clear();
                txtID.Clear();
                txtFirstName.Clear();
                cmbCourse.SelectedItem = -1;
                cmbSection.SelectedItem = -1;
                LoadStudents();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();
            }








        }






        private void button1_Click(object sender, EventArgs e)
        {
            //DELETE
            int ID;
            if (!int.TryParse(txtID.Text.Trim(), out ID))
            {
                MessageBox.Show("Please Click Record to Delete");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want " + "to delete this student",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return; //stop process
            }

            // Create Database Connection

            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = "DELETE FROM students WHERE id=@id";
                MySql.Data.MySqlClient.MySqlCommand cmd =
                   new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@id", ID);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                MessageBox.Show("RECORD DELETED SUCCESFULLY");
                txtID.Clear();
                txtAge.Clear();
                txtFirstName.Clear();
                txtLastName.Clear();
                cmbCourse.SelectedItem = -1;
                cmbCourse.SelectedIndex = 1;
                LoadStudents();

            }

            catch
            {

            }



        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
             
        }
    }
}
