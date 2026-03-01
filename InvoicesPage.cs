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

namespace LawOffice
{
    public partial class InvoicesPage : UserControl
    {
        public InvoicesPage()
        {
            InitializeComponent();

            this.Load += LoadInvoicesData;

            TxtCompo_PaymentStatus.Items.Add("Paid");
            TxtCompo_PaymentStatus.Items.Add("Unpaid");
            TxtCompo_PaymentStatus.Items.Add("Partially Paid");
        }

        private void LoadInvoicesData()
        {
            string query = "SELECT *  FROM Invoices";
            using (SqlConnection con = new SqlConnection(Constans.connection_string))
            {
                comboBoxFilterStatus.Items.Clear();
                comboBoxFilterStatus.Items.Add("All");
                comboBoxFilterStatus.Items.Add("Paid");
                comboBoxFilterStatus.Items.Add("Unpaid");
                comboBoxFilterStatus.Items.Add("Partially Paid");
                comboBoxFilterStatus.SelectedIndex = 0;

                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    DGV_Invoices.DataSource = dt;

                }
            }
        }
        private void LoadInvoicesData(object sender, EventArgs e)
        {
            LoadInvoicesData();
        }
        private void ClearTextBoxes()
        {
            Txt_InvoiceID.Clear();
            Txt_CaseID.Clear();
            Txt_Description.Clear();
            Txt_Amount.Clear();
            TxtCompo_PaymentStatus.SelectedIndex = -1;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {

                if (e.RowIndex >= 0)
                {

                    //    Txt_InvoiceID.ReadOnly = true;
                    DataGridViewRow row = DGV_Invoices.Rows[e.RowIndex];


                    Txt_InvoiceID.Text = row.Cells["InvoiceID"].Value.ToString();
                    Txt_InvoiceID.Tag = row.Cells["InvoiceID"].Value.ToString();
                    Txt_CaseID.Text = row.Cells["CaseID"].Value.ToString();
                    Txt_Description.Text = row.Cells["Description"].Value.ToString();
                    Txt_Amount.Text = row.Cells["Amount"].Value.ToString();
                    Txt_InvoiceDate.Text = row.Cells["InvoiceDate"].Value.ToString();
                    TxtCompo_PaymentStatus.Text = row.Cells["PaymentStatus"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting invoice: " + ex.Message);
            }

        }

        private void Btn_Filter_Click(object sender, EventArgs e)
        {

            string selectedStatus = comboBoxFilterStatus.SelectedItem.ToString();

            try
            {
                using (SqlConnection con = new SqlConnection(Constans.connection_string))
                {
                    con.Open();

                    string query;
                    SqlCommand cmd;

                    if (selectedStatus == "All")
                    {
                        query = "SELECT * FROM Invoices";
                        cmd = new SqlCommand(query, con);
                    }
                    else
                    {
                        query = "SELECT * FROM Invoices WHERE PaymentStatus = @PaymentStatus";
                        cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@PaymentStatus", selectedStatus);
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    DGV_Invoices.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while filtering invoices: " + ex.Message);
            }
        }

        private void Btn_Insert_Click(object sender, EventArgs e)
        {
            try
            {


                if (string.IsNullOrWhiteSpace(Txt_CaseID.Text) || string.IsNullOrWhiteSpace(Txt_Description.Text) || string.IsNullOrWhiteSpace(Txt_Amount.Text) || string.IsNullOrWhiteSpace(TxtCompo_PaymentStatus.Text))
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


                string query = "INSERT INTO Invoices (CaseID, [Description], InvoiceDate, Amount, PaymentStatus) VALUES (@CaseID, @Description, @InvoiceDate, @Amount, @PaymentStatus)";
                using (SqlConnection con = new SqlConnection(Constans.connection_string))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (!string.IsNullOrWhiteSpace(Txt_InvoiceID.Text))
                        {
                            MessageBox.Show(" Do not enter Invoice ID , It is generated automatically.");
                            return;
                        }
                        con.Open();
                        cmd.Parameters.AddWithValue("@CaseID", Txt_CaseID.Text);
                        cmd.Parameters.AddWithValue("@Description", Txt_Description.Text);
                        cmd.Parameters.AddWithValue("@InvoiceDate", Txt_InvoiceDate.Value.Date);
                        cmd.Parameters.AddWithValue("@Amount", Txt_Amount.Text);
                        cmd.Parameters.AddWithValue("@PaymentStatus", TxtCompo_PaymentStatus.Text);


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
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Invoice added successfully.");
                    }
                }


                LoadInvoicesData();
                ClearTextBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding invoice: " + ex.Message);
            }
        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(Txt_InvoiceID.Text) || string.IsNullOrWhiteSpace(Txt_CaseID.Text) || string.IsNullOrWhiteSpace(Txt_Description.Text) || string.IsNullOrWhiteSpace(Txt_Amount.Text) || string.IsNullOrWhiteSpace(TxtCompo_PaymentStatus.Text))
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
                if (!Equals(Txt_InvoiceID.Text, Txt_InvoiceID.Tag?.ToString()))
                {
                    MessageBox.Show("Invoice ID cannot be modified (: ");
                    return;
                }
                string query = "UPDATE Invoices SET CaseID = @CaseID, [Description] = @Description, InvoiceDate = @InvoiceDate, Amount = @Amount, PaymentStatus = @PaymentStatus WHERE InvoiceID = @InvoiceID";
                using (SqlConnection con = new SqlConnection(Constans.connection_string))
                {

                    con.Open();
                    string checkQuery = "SELECT COUNT(*) FROM Cases WHERE CaseID = @CaseID";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@CaseID", Txt_CaseID.Text);
                        object result = checkCmd.ExecuteScalar();
                        if (result == null || Convert.ToInt32(result) == 0)
                        {
                            MessageBox.Show("The entered Case ID does not exist ):");
                            return;
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@InvoiceID", Txt_InvoiceID.Text);
                        cmd.Parameters.AddWithValue("@CaseID", Txt_CaseID.Text);
                        cmd.Parameters.AddWithValue("@Description", Txt_Description.Text);
                        cmd.Parameters.AddWithValue("@InvoiceDate", Txt_InvoiceDate.Value.Date);
                        cmd.Parameters.AddWithValue("@Amount", Txt_Amount.Text);
                        cmd.Parameters.AddWithValue("@PaymentStatus", TxtCompo_PaymentStatus.Text);


                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                            MessageBox.Show("Invoice updated successfully.");
                        else
                            MessageBox.Show("No invoice found with this ID.");
                    }
                    con.Close();
                }

                LoadInvoicesData();
                ClearTextBoxes();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating invoice: " + ex.Message);
            }


        }

        //Delete
        private void button3_Click(object sender, EventArgs e)
        {
            //DElete
            DialogResult res = MessageBox.Show("Are you sure you want to delete this invoice?", "Delete Invoice", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                try
                {

                    if (string.IsNullOrWhiteSpace(Txt_InvoiceID.Text))
                    {
                        MessageBox.Show("Please select an invoice to delete.");
                        return;
                    }


                    string query = "DELETE FROM Invoices WHERE InvoiceID = @InvoiceID";
                    using (SqlConnection con = new SqlConnection(Constans.connection_string))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@InvoiceID", Txt_InvoiceID.Text);

                            con.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Invoice deleted successfully.");
                        }
                    }

                    LoadInvoicesData();
                    ClearTextBoxes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting invoice: " + ex.Message);
                }
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
