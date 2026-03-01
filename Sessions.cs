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
using LawOffice;
using static LawOffice.ClassConnectSql;
using Microsoft.VisualBasic;
namespace LawOffice
{
    public partial class Sessions : UserControl
    {
        Sessions sessionsPage;
        SqlConnection con;
        SqlCommand cmd;
        public Sessions()
        {
            InitializeComponent();
            this.Load += Sessions_Load;
        }
        private void LoadSessionsData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Constans.connection_string))
                {
                    con.Open();
                    string query = "SELECT * FROM Sessions";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        DGV_Sessions.DataSource = dt;
                        comboBox_FilterStatus.Items.Clear();
                        comboBox_FilterStatus.Items.Add("All");
                        comboBox_FilterStatus.Items.Add("Concluded");
                        comboBox_FilterStatus.Items.Add("Scheduled");
                        comboBox_FilterStatus.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading session data: " + ex.Message);
            }
        }

        private void Sessions_Load(object sender, EventArgs e)
        {
            LoadSessionsData();
        }
        private void ClearSessionsInputs()
        {
            Txt_CaseID.Clear();
            Txt_CourtLocation.Clear();
            Txt_SessionDate.Value = DateTime.Now;
            Txt_SessionTime.Value = DateTime.Now;
            Txt_SessionStatus.Clear();
            Txt_SessionVerdict.Clear();
            Txt_SessionID.Clear();
        }

        private void DGV_Sessions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                //   Txt_SessionID.ReadOnly = true;
                DataGridViewRow row = DGV_Sessions.Rows[e.RowIndex];
                Txt_SessionID.Text = row.Cells["SessionID"].Value.ToString();
                Txt_SessionID.Tag = row.Cells["SessionID"].Value.ToString();
                Txt_CaseID.Text = row.Cells["CaseID"].Value.ToString();
                Txt_CourtLocation.Text = row.Cells["CourtLocation"].Value.ToString();
                Txt_SessionStatus.Text = row.Cells["Status"].Value.ToString();
                Txt_SessionVerdict.Text = row.Cells["SessionVerdict"].Value.ToString();
                if (row.Cells["SessionDate"].Value != DBNull.Value)
                {
                    Txt_SessionDate.Value = Convert.ToDateTime(row.Cells["SessionDate"].Value);
                }
                else
                {
                    Txt_SessionDate.Value = DateTime.Now;
                }

                if (row.Cells["SessionTime"].Value != DBNull.Value)
                {
                    TimeSpan time = (TimeSpan)row.Cells["SessionTime"].Value;

                    Txt_SessionTime.Value = DateTime.Today.Add(time);
                }
                else
                {
                    Txt_SessionTime.Value = DateTime.Now;
                }

            }

        }

        private void Btn_FilterStatus_Click(object sender, EventArgs e)
        {
            string selectedStatus = comboBox_FilterStatus.SelectedItem.ToString();

            try
            {
                using (SqlConnection con = new SqlConnection(Constans.connection_string))
                {
                    con.Open();

                    string query;
                    SqlCommand cmd;

                    if (selectedStatus == "All")
                    {
                        query = "SELECT * FROM Sessions";
                        cmd = new SqlCommand(query, con);
                    }
                    else
                    {
                        query = "SELECT * FROM Sessions WHERE Status = @Status";
                        cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@Status", selectedStatus);
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    DGV_Sessions.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while filtering sessions: " + ex.Message);
            }
        }

        private void Btn_Insert_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(Txt_SessionID.Text))
                {
                    MessageBox.Show(" Do not enter Session ID. It is generated automatically.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Txt_CaseID.Text) || string.IsNullOrWhiteSpace(Txt_CourtLocation.Text) || string.IsNullOrWhiteSpace(Txt_SessionVerdict.Text) || string.IsNullOrWhiteSpace(Txt_SessionStatus.Text))
                {
                    MessageBox.Show("Please fill in all fields before adding.");
                    return;
                }
                if (!string.IsNullOrEmpty(Txt_CaseID.Text) && !Txt_CaseID.Text.All(char.IsDigit))
                {
                    MessageBox.Show("Please enter digits only for the Case ID.");
                    Txt_CaseID.Focus();
                    return;
                }
                string query = "INSERT INTO Sessions (CaseID, CourtLocation, SessionDate, SessionTime, Status, SessionVerdict) VALUES (@CaseID, @CourtLocation, @SessionDate, @SessionTime, @Status, @SessionVerdict)";
                using (SqlConnection con = new SqlConnection(Constans.connection_string))
                {
                    con.Open();

                    string checkQuery = "SELECT COUNT(*) FROM Cases WHERE CaseID = @CaseID";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {

                        checkCmd.Parameters.AddWithValue("@CaseID", Txt_CaseID.Text);

                        object result = checkCmd.ExecuteScalar();
                        int caseExists = 0;

                        if (result != null && int.TryParse(result.ToString(), out caseExists))
                        {
                            if (caseExists == 0)
                            {
                                MessageBox.Show("The entered Case ID does not exist ):");
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Error checking Case ID.");
                            return;
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CaseID", Txt_CaseID.Text);
                        cmd.Parameters.AddWithValue("@CourtLocation", Txt_CourtLocation.Text);
                        cmd.Parameters.AddWithValue("@SessionDate", Txt_SessionDate.Value.Date);
                        cmd.Parameters.AddWithValue("@SessionTime", Txt_SessionTime.Value.ToString("HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@Status", Txt_SessionStatus.Text);
                        cmd.Parameters.AddWithValue("@SessionVerdict", Txt_SessionVerdict.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Session added successfully.");
                    }
                }

                LoadSessionsData();
                ClearSessionsInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while adding session data ): " + ex.Message);
            }
        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Txt_SessionID.Text))
                {
                    MessageBox.Show("Please select a session to update.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Txt_CaseID.Text) || string.IsNullOrWhiteSpace(Txt_CourtLocation.Text) ||
                    string.IsNullOrWhiteSpace(Txt_SessionVerdict.Text) || string.IsNullOrWhiteSpace(Txt_SessionStatus.Text) ||
                    string.IsNullOrWhiteSpace(Txt_SessionTime.Text) || string.IsNullOrWhiteSpace(Txt_SessionDate.Text))
                {
                    MessageBox.Show("Please fill in all fields before updating.");
                    return;
                }
                if (!string.IsNullOrEmpty(Txt_CaseID.Text) && !Txt_CaseID.Text.All(char.IsDigit))
                {
                    MessageBox.Show("Please enter digits only for the Case ID.");
                    Txt_CaseID.Focus();
                    return;
                }
                if (!Equals(Txt_SessionID.Text, Txt_SessionID.Tag?.ToString()))
                {
                    MessageBox.Show("Session ID cannot be modified (: ");
                    return;
                }

                string query = "UPDATE Sessions SET CaseID = @CaseID, CourtLocation = @CourtLocation, SessionDate = @SessionDate, SessionTime = @SessionTime, Status = @Status, SessionVerdict = @SessionVerdict WHERE SessionID = @SessionID";

                using (SqlConnection con = new SqlConnection(Constans.connection_string))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        string checkQuery = "SELECT COUNT(*) FROM Cases WHERE CaseID = @CaseID";
                        using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                        {

                            checkCmd.Parameters.AddWithValue("@CaseID", Txt_CaseID.Text);

                            object result = checkCmd.ExecuteScalar();
                            int caseExists = 0;

                            if (result != null && int.TryParse(result.ToString(), out caseExists))
                            {
                                if (caseExists == 0)
                                {
                                    MessageBox.Show("Case ID does not exist. Please enter a valid Case ID.");
                                    return;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Error checking Case ID.");
                                return;
                            }
                        }

                        cmd.Parameters.AddWithValue("@CaseID", Txt_CaseID.Text);
                        cmd.Parameters.AddWithValue("@CourtLocation", Txt_CourtLocation.Text);
                        cmd.Parameters.AddWithValue("@SessionDate", Txt_SessionDate.Value);
                        cmd.Parameters.AddWithValue("@SessionTime", Txt_SessionTime.Value.ToString("HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@Status", Txt_SessionStatus.Text);
                        cmd.Parameters.AddWithValue("@SessionVerdict", Txt_SessionVerdict.Text);
                        cmd.Parameters.AddWithValue("@SessionID", Txt_SessionID.Text);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                            MessageBox.Show("Session updated successfully.");
                        else
                            MessageBox.Show("No session found with this ID.");
                    }
                }

                LoadSessionsData();
                ClearSessionsInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating session: " + ex.Message);
            }
        }


        private void Btn_Delete_Click(object sender, EventArgs e)
        {

            DialogResult res = MessageBox.Show("Are you sure you want to delete this session?", "Delete Session", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(Txt_SessionID.Text))
                    {
                        MessageBox.Show("Please select a session to delete.");
                        return;
                    }
                    string query = "DELETE FROM Sessions WHERE SessionID = @SessionID";
                    using (SqlConnection con = new SqlConnection(Constans.connection_string))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {

                            cmd.Parameters.AddWithValue("@SessionID", Txt_SessionID.Text);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Session deleted successfully.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting session: " + ex.Message);
                }
            }
            LoadSessionsData();
            ClearSessionsInputs();


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void b2_Click(object sender, EventArgs e)
        { 
            string searchText = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("Please enter text to search.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(Constans.connection_string))
                {
                    con.Open();
                    string query = @"
         SELECT *
         
         FROM Sessions s
         WHERE s.CourtLocation LIKE @CourtLocation;";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CourtLocation", "%" + searchText + "%");

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        DGV_Sessions.DataSource = dt;
                    }
                }
                ClearSessionsInputs();
                //LoadCases();

            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while searching: " + ex.Message);
            }
        }
    }
    
}
