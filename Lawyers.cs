using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Windows.Forms;
using static LawOffice.ClassConnectSql;
namespace LawOffice
{
    public partial class Lawyers : UserControl
    {
        Clients clientPage;
        SqlConnection Connect_Sql;
        SqlCommand Cmd;
        string quiry;

        public Lawyers()
        {
            InitializeComponent();
            this.Load += Lawyer_Load;
            Connect_Sql = new SqlConnection(Constans.connection_string);
        }
        private void Lawyer_Load(object sender, EventArgs e)
        {
            LoadLawyersData();
        }
        private void ClearLawyerInputs()
        {
            Txt_LawyerID.Clear();
            Txt_FullName.Clear();
            Txt_Specialization.Clear();
            Txt_SupervisorID.Clear();
            radBtn_Male.Checked = false;
            radBtn_Female.Checked = false;
        }

        private void LoadLawyersData()
        {
            try
            {
                if (Connect_Sql.State != ConnectionState.Open)
                    Connect_Sql.Open();
                string query = "SELECT * FROM Lawyers";
                using (SqlCommand cmd = new SqlCommand(query, Connect_Sql))
                {

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        comboBox_FilterSpecilization.Items.Clear();
                        comboBox_FilterSpecilization.Items.Add("All");
                        comboBox_FilterSpecilization.Items.Add("Criminal Law");
                        comboBox_FilterSpecilization.Items.Add("Family Law");
                        comboBox_FilterSpecilization.Items.Add("Corporate Law");
                        comboBox_FilterSpecilization.Items.Add("General");
                        comboBox_FilterSpecilization.SelectedIndex = 0;
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        DGVLawyers.DataSource = dt;

                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading lawyers data: " + ex.Message);
            }

            Connect_Sql.Close();

        }

        private void DGVLawyers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                //   Txt_LawyerID.ReadOnly = true;

                DataGridViewRow row = DGVLawyers.Rows[e.RowIndex];

                Txt_LawyerID.Text = row.Cells["LawyerID"].Value.ToString();
                Txt_LawyerID.Tag = row.Cells["LawyerID"].Value.ToString(); // Store the original 

                Txt_FullName.Text = row.Cells["FullName"].Value.ToString();
                Txt_Specialization.Text = row.Cells["Specialization"].Value.ToString();
                Txt_SupervisorID.Text = row.Cells["SupervisorID"].Value.ToString();

                string gender = row.Cells["Gender"].Value.ToString();
                if (gender == "M")
                {
                    radBtn_Male.Checked = true;
                }
                else if (gender == "F")
                {
                    radBtn_Female.Checked = true;
                }
                else
                {
                    radBtn_Male.Checked = false;
                    radBtn_Female.Checked = false;
                }
            }
        }

        private void Btn_Filter_Click(object sender, EventArgs e)
        {
            string selectedSpecialization = comboBox_FilterSpecilization.SelectedItem.ToString();

            try
            {
                if (Connect_Sql.State != ConnectionState.Open)
                    Connect_Sql.Open();

                string query;
                SqlCommand cmd;

                if (selectedSpecialization == "All")
                {
                    query = "SELECT * FROM Lawyers";
                    cmd = new SqlCommand(query, Connect_Sql);
                }
                else
                {
                    query = "SELECT * FROM Lawyers WHERE Specialization = @Specialization";
                    cmd = new SqlCommand(query, Connect_Sql);
                    cmd.Parameters.AddWithValue("@Specialization", selectedSpecialization);
                }

                SqlDataReader reader = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DGVLawyers.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error filtering lawyers data: " + ex.Message);
            }
            finally
            {
                Connect_Sql.Close();
            }
        }

        private void Btn_Insert_Click(object sender, EventArgs e)

        {

            try
            {
                if (Connect_Sql.State != ConnectionState.Open)
                    Connect_Sql.Open();


                if (!string.IsNullOrWhiteSpace(Txt_LawyerID.Text))
                {
                    MessageBox.Show("Please leave Lawyer ID empty. It is generated automatically.");
                    return;
                }

                string checkClientQuery = "SELECT COUNT(*) FROM Lawyers WHERE LawyerID = @LawyerID";
                using (SqlCommand checkCmd = new SqlCommand(checkClientQuery, Connect_Sql))
                {
                    checkCmd.Parameters.AddWithValue("@LawyerID", Txt_SupervisorID.Text);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count == 0)
                    {
                        MessageBox.Show("Lawyer ID  does not exist. Please enter a valid Lawyer ID.");
                        return;
                    }
                }




                if (string.IsNullOrWhiteSpace(Txt_FullName.Text) || string.IsNullOrWhiteSpace(Txt_Specialization.Text) || string.IsNullOrWhiteSpace(Txt_SupervisorID.Text))
                {
                    MessageBox.Show("Please fill in all fields before adding.");
                    return;
                }
                if (!string.IsNullOrEmpty(Txt_SupervisorID.Text) && !Txt_SupervisorID.Text.All(char.IsDigit))
                {
                    MessageBox.Show("Please enter digits only for the Supervisor ID.");
                    Txt_SupervisorID.Focus();
                    return;
                }

                string gender = radBtn_Male.Checked ? "M" : (radBtn_Female.Checked ? "F" : "");

                string query = "INSERT INTO Lawyers (FullName, Gender, Specialization, SupervisorID) " +
                               "VALUES (@FullName, @Gender, @Specialization, @SupervisorID)";



                using (SqlCommand cmd = new SqlCommand(query, Connect_Sql))
                {
                    cmd.Parameters.AddWithValue("@FullName", Txt_FullName.Text);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@Specialization", Txt_Specialization.Text);
                    cmd.Parameters.AddWithValue("@SupervisorID", Txt_SupervisorID.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Lawyer added successfully (: ");
                    LoadLawyersData();
                    ClearLawyerInputs();



                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting lawyer ): " + ex.Message);
            }
            Connect_Sql.Close();

        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to update this lawyer's info?", "Confirm Update", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    if (!Equals(Txt_LawyerID.Text, Txt_LawyerID.Tag?.ToString()))
                    {
                        MessageBox.Show("Lawyer ID cannot be modified (: ");
                        return;
                    }

                    if (Connect_Sql.State != ConnectionState.Open)
                        Connect_Sql.Open();


                    if (string.IsNullOrWhiteSpace(Txt_LawyerID.Text))
                    {
                        MessageBox.Show("Please enter the Lawyer ID Or Select Lawyer to update.");
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(Txt_FullName.Text) || string.IsNullOrWhiteSpace(Txt_Specialization.Text) || string.IsNullOrWhiteSpace(Txt_SupervisorID.Text))
                    {
                        MessageBox.Show("Please fill in all fields before updating.");
                        return;
                    }
                    if (!string.IsNullOrEmpty(Txt_SupervisorID.Text) && !Txt_SupervisorID.Text.All(char.IsDigit))
                    {
                        MessageBox.Show("Please enter digits only for the Supervisor ID.");
                        Txt_SupervisorID.Focus();
                        return;

                    }
                    string checkSupQuery = "SELECT COUNT(*) FROM Lawyers WHERE LawyerID = @SupID";
                    using (SqlCommand checkCmd = new SqlCommand(checkSupQuery, Connect_Sql))
                    {
                        checkCmd.Parameters.AddWithValue("@SupID", Txt_SupervisorID.Text);

                        int supExists = (int)checkCmd.ExecuteScalar();
                        if (supExists == 0)
                        {
                            MessageBox.Show(" Supervisor ID does not exist. Please enter a valid Supervisor ID  .");
                            return;         
                        }
                    }
                    string gender = radBtn_Male.Checked ? "M" : (radBtn_Female.Checked ? "F" : "");

                    string query = "UPDATE Lawyers SET FullName = @FullName, Gender = @Gender, Specialization = @Specialization, SupervisorID = @SupervisorID " +
                                   "WHERE LawyerID = @LawyerID";


                    using (SqlCommand cmd = new SqlCommand(query, Connect_Sql))
                    {
                        cmd.Parameters.AddWithValue("@FullName", Txt_FullName.Text);
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.Parameters.AddWithValue("@Specialization", Txt_Specialization.Text);
                        cmd.Parameters.AddWithValue("@SupervisorID", Txt_SupervisorID.Text);
                        cmd.Parameters.AddWithValue("@LawyerID", Txt_LawyerID.Text);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                            MessageBox.Show("Lawyer updated successfully.");
                        else
                            MessageBox.Show("No lawyer found with this ID.");

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating lawyer ): " + ex.Message);
                }
            }
            LoadLawyersData();
            ClearLawyerInputs();
            Connect_Sql.Close();
        }

        private void Txt_Delete_Click(object sender, EventArgs e)
        {
            Connect_Sql.Open();
            DialogResult result = MessageBox.Show("Are you sure you want to delete this lawyer?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    if (Connect_Sql.State != ConnectionState.Open)
                        Connect_Sql.Open();

                    if (string.IsNullOrWhiteSpace(Txt_LawyerID.Text))
                    {
                        MessageBox.Show("Please enter the Lawyer ID to delete.");
                        return;
                    }

                    string query = "DELETE FROM Lawyers WHERE LawyerID = @LawyerID";

                    using (SqlCommand cmd = new SqlCommand(query, Connect_Sql))
                    {
                        cmd.Parameters.AddWithValue("@LawyerID", Txt_LawyerID.Text);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                            MessageBox.Show("Lawyer deleted successfully.");
                        else
                            MessageBox.Show("No lawyer found with this ID.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting lawyer: " + ex.Message);
                }
            }
            LoadLawyersData();
            ClearLawyerInputs();
            Connect_Sql.Close();
        }

       

     

     
    }
}
