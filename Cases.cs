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
using Microsoft.VisualBasic.ApplicationServices;

namespace LawOffice
{
    public partial class Cases : UserControl
    {
        public Cases()
        {
            InitializeComponent();
            this.Load += Cases_Load;
        }



        private void LoadCases()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Constans.connection_string))
                {
                    conn.Open();
                    string query = @"
SELECT  c.CaseID,
        c.ClientID,
        c.Status,
        c.CaseType,
        c.DateOpend,
        c.DateClosed,
        c.FinalVerdict,
        c.CurrentVerdict,
       (SELECT TOP 1 LawyerID
                 FROM LawCASE lc
                 WHERE lc.CaseID = c.CaseID
                 ORDER BY LawyerID) AS LawyerID
FROM Cases c;";


                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        DGV_Cases.DataSource = dt;

                        comboBox_Filter.Items.Clear();
                        comboBox_Filter.Items.AddRange(new object[] { "All", "Open", "Closed" });
                        comboBox_Filter.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading case  data: " + ex.Message);
            }
        }
        private void Cases_Load(object sender, EventArgs e)
        {
            LoadCases();
        }
        private void ClearCasesInputs()
        {

            Txt_CaseID.Clear();
            Txt_ClientID.Clear();
            Txt_Status.Clear();
            Txt_CaseType.Clear();
            Txt_DateOpend.Value = DateTime.Now;
            Txt_DateClosed.Value = DateTime.Now;
            Txt_CurrentVerdict.Clear();
            Txt_FinalVerdict.Clear();
            Txt_LawyerID.Clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                // Txt_CaseID.ReadOnly = true;

                DataGridViewRow row = DGV_Cases.Rows[e.RowIndex];
                Txt_CaseID.Text = row.Cells["CaseID"].Value.ToString();
                Txt_CaseID.Tag = row.Cells["CaseID"].Value.ToString();

                Txt_ClientID.Text = row.Cells["ClientID"].Value.ToString();
                Txt_LawyerID.Text = row.Cells["LawyerID"].Value?.ToString();
                Txt_Status.Text = row.Cells["Status"].Value.ToString();
                Txt_CaseType.Text = row.Cells["CaseType"].Value.ToString();
                Txt_DateOpend.Text = row.Cells["DateOpend"].Value.ToString();
                Txt_DateClosed.Text = row.Cells["DateClosed"].Value.ToString();
                Txt_CurrentVerdict.Text = row.Cells["CurrentVerdict"].Value.ToString();
                Txt_FinalVerdict.Text = row.Cells["FinalVerdict"].Value.ToString();


            }


        }


        private void Btn_Filter_Click(object sender, EventArgs e)
        {


            string filter = comboBox_Filter.SelectedItem.ToString();
            string query;

            try
            {
                using (SqlConnection con = new SqlConnection(Constans.connection_string))
                {
                    if (con.State != ConnectionState.Open)
                        con.Open();

                    SqlCommand cmd;

                    if (filter == "All")
                    {
                        query = "SELECT * FROM Cases";
                        cmd = new SqlCommand(query, con);
                    }
                    else
                    {
                        query = "SELECT * FROM Cases WHERE Status = @Status";
                        cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@Status", filter);
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    DGV_Cases.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while filtering data: " + ex.Message);
            }
        }

        private void Btn_Insert_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrWhiteSpace(Txt_CaseID.Text))
            {
                MessageBox.Show("Please leave Case ID empty. It is generated automatically.");
                return;
            }
            if (string.IsNullOrWhiteSpace(Txt_Status.Text) ||
                string.IsNullOrWhiteSpace(Txt_CaseType.Text) ||
                string.IsNullOrWhiteSpace(Txt_CurrentVerdict.Text))
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(Constans.connection_string))
                {
                    con.Open();
                    SqlTransaction tx = con.BeginTransaction();

                    try
                    {
                        /* 1) تأكد من العميل */
                        using (SqlCommand chkClient = new SqlCommand(
                              "SELECT COUNT(*) FROM Clients WHERE ClientID = @CID", con, tx))
                        {
                            chkClient.Parameters.AddWithValue("@CID", Txt_ClientID.Text);
                            if ((int)chkClient.ExecuteScalar() == 0)
                            {
                                MessageBox.Show("Client ID does not exist. Please enter a valid Client ID.");
                                tx.Rollback();
                                return;
                            }
                        }

                        /* 2) تأكد من المحامى إن وُجِد */
                        if (!string.IsNullOrWhiteSpace(Txt_LawyerID.Text))
                        {
                            using (SqlCommand chkLawyer = new SqlCommand(
                                  "SELECT COUNT(*) FROM Lawyers WHERE LawyerID = @LID", con, tx))
                            {
                                chkLawyer.Parameters.AddWithValue("@LID", Txt_LawyerID.Text);
                                if ((int)chkLawyer.ExecuteScalar() == 0)
                                {
                                    MessageBox.Show("Lawyer ID does not exist. Please enter a valid Lawyer ID.");
                                    tx.Rollback();
                                    return;
                                }
                            }
                        }

                        /* 3) إدراج القضية مع الحصول على الـ ID الجديد */
                        string insertCase = @"
INSERT INTO Cases (ClientID ,Status ,CaseType ,DateOpend ,
                   DateClosed ,FinalVerdict ,CurrentVerdict)
VALUES (@ClientID ,@Status ,@CaseType ,@DateOpend ,
        @DateClosed ,@FinalVerdict ,@CurrentVerdict);
SELECT CAST(SCOPE_IDENTITY() AS int);";   // تُرجِع الـ ID الجديد

                        int newCaseID;
                        using (SqlCommand cmd = new SqlCommand(insertCase, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@ClientID", Txt_ClientID.Text);
                            cmd.Parameters.AddWithValue("@Status", Txt_Status.Text.Trim());
                            cmd.Parameters.AddWithValue("@CaseType", Txt_CaseType.Text.Trim());
                            cmd.Parameters.AddWithValue("@DateOpend", Txt_DateOpend.Value);
                            cmd.Parameters.AddWithValue("@CurrentVerdict", Txt_CurrentVerdict.Text.Trim());
                            cmd.Parameters.AddWithValue("@FinalVerdict", Txt_FinalVerdict.Text.Trim());
                            cmd.Parameters.AddWithValue("@DateClosed",
                                Txt_DateClosed.Checked ? (object)Txt_DateClosed.Value : DBNull.Value);

                            newCaseID = (int)cmd.ExecuteScalar();   // تنفيذ مرة واحدة فقط
                        }

                        /* 4) إدراج الربط مع المحامى إن وُجِد */
                        if (!string.IsNullOrWhiteSpace(Txt_LawyerID.Text))
                        {
                            using (SqlCommand link = new SqlCommand(
                                  "INSERT INTO LawCASE (LawyerID, CaseID) VALUES (@LID, @CID)", con, tx))
                            {
                                link.Parameters.AddWithValue("@LID", Txt_LawyerID.Text);
                                link.Parameters.AddWithValue("@CID", newCaseID);
                                link.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        MessageBox.Show("Case (and lawyer link) inserted successfully.");
                        LoadCases();
                        ClearCasesInputs();
                    }
                    catch (Exception exTx)
                    {
                        tx.Rollback();
                        MessageBox.Show("An error occurred while inserting data: " + exTx.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message);
            }
        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Are you sure you want to update this case?", "Update Case", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {

                try
                {
                    if (string.IsNullOrWhiteSpace(Txt_CaseID.Text))
                    {
                        MessageBox.Show("Please enter the Cases ID Or Select Cases to update.");
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(Txt_Status.Text) || string.IsNullOrWhiteSpace(Txt_CaseType.Text) || Txt_DateOpend.Value == null || string.IsNullOrWhiteSpace(Txt_CurrentVerdict.Text))
                    {
                        MessageBox.Show("Please fill all fields.");
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(Txt_LawyerID.Text))
                    {
                        MessageBox.Show("Please enter the Lawyer ID.");
                        return;
                    }
                    if (!Equals(Txt_CaseID.Text, Txt_CaseID.Tag?.ToString()))
                    {
                        MessageBox.Show("Case ID cannot be modified (: ");
                        return;
                    }

                    string upsert = @"
DELETE FROM LawCASE WHERE LawyerID = @LawyerID AND CaseID = @CaseID;

INSERT INTO LawCASE (LawyerID, CaseID) VALUES (@LawyerID, @CaseID)";


                    string query = "UPDATE Cases SET ClientID = @ClientID, Status = @Status, CaseType = @CaseType, DateOpend = @DateOpend, DateClosed = @DateClosed, CurrentVerdict = @CurrentVerdict, FinalVerdict = @FinalVerdict WHERE CaseID = @CaseID";
                    using (SqlConnection con = new SqlConnection(Constans.connection_string))
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();

                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@CaseID", Txt_CaseID.Text);
                        cmd.Parameters.AddWithValue("@ClientID", Txt_ClientID.Text);
                        cmd.Parameters.AddWithValue("@Status", Txt_Status.Text.Trim());
                        cmd.Parameters.AddWithValue("@CaseType", Txt_CaseType.Text.Trim());
                        cmd.Parameters.AddWithValue("@DateOpend", Txt_DateOpend.Value);
                        cmd.Parameters.AddWithValue("@CurrentVerdict", Txt_CurrentVerdict.Text.Trim());
                        cmd.Parameters.AddWithValue("@FinalVerdict", Txt_FinalVerdict.Text.Trim());

                        if (Txt_DateClosed.Checked)
                            cmd.Parameters.AddWithValue("@DateClosed", Txt_DateClosed.Value);
                        else
                            cmd.Parameters.AddWithValue("@DateClosed", DBNull.Value);

                        if (!string.IsNullOrWhiteSpace(Txt_LawyerID.Text))
                        {
                            string chkClient = "SELECT COUNT(*) FROM Clients WHERE ClientID = @CID";
                            using (SqlCommand cchk = new SqlCommand(chkClient, con))
                            {
                                cchk.Parameters.AddWithValue("@CID", Txt_ClientID.Text);
                                if ((int)cchk.ExecuteScalar() == 0)
                                {
                                    MessageBox.Show("Client ID does not exist. Please enter a valid Client ID.");
                                    return;
                                }
                            }

                            string chkLawyer = "SELECT COUNT(*) FROM Lawyers WHERE LawyerID = @LID";
                            using (SqlCommand lchk = new SqlCommand(chkLawyer, con))
                            {
                                lchk.Parameters.AddWithValue("@LID", Txt_LawyerID.Text);
                                if ((int)lchk.ExecuteScalar() == 0)
                                {
                                    MessageBox.Show("Lawyer ID does not exist. Please enter a valid Lawyer ID.");
                                    return;
                                }
                            }

                            // حذف المحامي القديم المرتبط بهذه القضية
                            string getOldLawyer = "SELECT LawyerID FROM LawCASE WHERE CaseID = @CaseID";
                            string oldLawyerID = null;
                            using (SqlCommand cmdOld = new SqlCommand(getOldLawyer, con))
                            {
                                cmdOld.Parameters.AddWithValue("@CaseID", Txt_CaseID.Text);
                                var result = cmdOld.ExecuteScalar();
                                if (result != null)
                                    oldLawyerID = result.ToString();
                            }

                            if (oldLawyerID != null)
                            {
                                string deleteOldLink = "DELETE FROM LawCASE WHERE LawyerID = @OldLID AND CaseID = @CaseID";
                                using (SqlCommand cmdDel = new SqlCommand(deleteOldLink, con))
                                {
                                    cmdDel.Parameters.AddWithValue("@OldLID", oldLawyerID);
                                    cmdDel.Parameters.AddWithValue("@CaseID", Txt_CaseID.Text);
                                    cmdDel.ExecuteNonQuery();
                                }
                            }


                            string insertNewLink = "INSERT INTO LawCASE (LawyerID, CaseID) VALUES (@NewLID, @CaseID)";
                            using (SqlCommand cmdInsert = new SqlCommand(insertNewLink, con))
                            {
                                cmdInsert.Parameters.AddWithValue("@NewLID", Txt_LawyerID.Text);
                                cmdInsert.Parameters.AddWithValue("@CaseID", Txt_CaseID.Text);
                                cmdInsert.ExecuteNonQuery();
                            }
                        }
                        else
                        {

                            string deleteOldLink = "DELETE FROM LawCASE WHERE CaseID = @CaseID";
                            using (SqlCommand cmdDel = new SqlCommand(deleteOldLink, con))
                            {
                                cmdDel.Parameters.AddWithValue("@CaseID", Txt_CaseID.Text);
                                cmdDel.ExecuteNonQuery();
                            }

                        }

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                            MessageBox.Show("Data updated successfully.");
                        else
                            MessageBox.Show("No case found with this ID.");

                    }
                    LoadCases();
                    ClearCasesInputs();
                }
                catch

                (Exception ex)
                {
                    MessageBox.Show("An error occurred while updating data: " + ex.Message);
                }

            }
        }

        private void Btn_Delete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this case?",
                                "Delete Case", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            if (string.IsNullOrWhiteSpace(Txt_CaseID.Text))
            {
                MessageBox.Show("Please enter the Case ID to delete.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(Constans.connection_string))
                {
                    con.Open();
                    SqlTransaction tx = con.BeginTransaction();

                    try
                    {
                        /* 1) احذف أى ربط فى LawCASE */
                        using (SqlCommand delLink = new SqlCommand(
                               "DELETE FROM LawCASE WHERE CaseID = @CID", con, tx))
                        {
                            delLink.Parameters.AddWithValue("@CID", Txt_CaseID.Text);
                            delLink.ExecuteNonQuery();  // ممكن يرجع 0 لو مفيش ربط؛ مقبول
                        }

                        /* 2) احذف القضية نفسها */
                        int rowsAffected;
                        using (SqlCommand delCase = new SqlCommand(
                               "DELETE FROM Cases WHERE CaseID = @CID", con, tx))
                        {
                            delCase.Parameters.AddWithValue("@CID", Txt_CaseID.Text);
                            rowsAffected = delCase.ExecuteNonQuery();
                        }

                        if (rowsAffected > 0)
                        {
                            tx.Commit();
                            MessageBox.Show("Case deleted successfully.");
                            LoadCases();
                            ClearCasesInputs();
                        }
                        else
                        {
                            tx.Rollback();
                            MessageBox.Show("No case found with this ID.");
                        }
                    }
                    catch (Exception exTx)
                    {
                        tx.Rollback();
                        MessageBox.Show("An error occurred while deleting data: " + exTx.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message);
            }
        }

        private void btn1_Click(object sender, EventArgs e)
        {

        
            string searchText = t1.Text.Trim();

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
           FROM Cases c
           WHERE c.CaseType LIKE @SearchText;";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@SearchText", "%" + searchText + "%");

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        DGV_Cases.DataSource = dt;
                    }
                }
                ClearCasesInputs();
                //LoadCases();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while searching: " + ex.Message);
            }
        }
    }
    
}
