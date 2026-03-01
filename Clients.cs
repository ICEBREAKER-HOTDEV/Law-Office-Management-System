using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using System.Data.SqlClient;
using System.Windows.Forms;
using LawOffice;
using System.Data.SqlClient;
using static LawOffice.ClassConnectSql;
using System.Net;

namespace LawOffice
{
    public partial class Clients : UserControl
    {
        public Clients()
        {
            InitializeComponent();

            this.Load += Clients_Load;

        }
        private void LoadClients()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Constans.connection_string))
                {
                    string query = @"
            SELECT 
                C.* ,
                CP.PhoneNumber,
                CA.Address
            FROM Clients C
            LEFT JOIN ClientPhones CP ON C.ClientID = CP.ClientID
            LEFT JOIN ClientAddresses CA ON C.ClientID = CA.ClientID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        DGV.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading Clients data ): " + ex.Message);
            }
        }
        private void Clients_Load(object sender, EventArgs e)
        {
            LoadClients();
        }

        private void ClearFields()
        {
            Txt_ClientID.Clear();
            Txt_FullName.Clear();
            Rad_MALE.Checked = false;
            Rad_FEMALE.Checked = false;
            Picker_DateAdded.Value = DateTime.Now;
            Txt_ClientAddresse.Clear();
            Txt_ClientPhone.Clear();
        }

        private void DGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = DGV.Rows[e.RowIndex];

                // Txt_ClientID.ReadOnly = true;

                Txt_ClientID.Text = row.Cells["ClientID"].Value.ToString();
                Txt_ClientID.Tag = Txt_ClientID.Text;
                Txt_FullName.Text = row.Cells["FullName"].Value.ToString();

                string gender = row.Cells["Gender"].Value.ToString();

                Txt_ClientPhone.Text = row.Cells["PhoneNumber"].Value.ToString();
                Txt_ClientAddresse.Text = row.Cells["Address"].Value.ToString();

                if (row.Cells["DateAdded"].Value != DBNull.Value)
                    Picker_DateAdded.Value = Convert.ToDateTime(row.Cells["DateAdded"].Value);
                else
                    Picker_DateAdded.Value = DateTime.Now;

                if (gender == "M")
                    Rad_MALE.Checked = true;
                else if (gender == "F")
                    Rad_FEMALE.Checked = true;
            }
        }
        private void Btn_Insert_Click_1(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(Txt_ClientID.Text))
            {
                MessageBox.Show(" Do not enter Client ID. It is generated automatically.");
                return;
            }
            string gender = Rad_MALE.Checked ? "M" : Rad_FEMALE.Checked ? "F" : "";

            if (string.IsNullOrWhiteSpace(Txt_FullName.Text) || string.IsNullOrWhiteSpace(gender))
            {
                MessageBox.Show("Please fill in all required fields: Full Name and Gender.");
                return;
            }

            if (!string.IsNullOrEmpty(Txt_ClientPhone.Text) && !Txt_ClientPhone.Text.All(char.IsDigit))
            {
                MessageBox.Show("Please enter digits only for the phone number.");
                Txt_ClientPhone.Focus();
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(Constans.connection_string))
                {
                    con.Open();

                    string insertClient = @"INSERT INTO Clients (FullName, Gender, DateAdded) 
                                    OUTPUT INSERTED.ClientID
                                    VALUES (@FullName, @Gender, @DateAdded)";
                    int clientID;
                    using (SqlCommand cmd = new SqlCommand(insertClient, con))
                    {
                        cmd.Parameters.AddWithValue("@FullName", Txt_FullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.Parameters.AddWithValue("@DateAdded", Picker_DateAdded.Value.Date);

                        clientID = (int)cmd.ExecuteScalar();  // Get the auto-generated ClientID
                    }


                    if (!string.IsNullOrWhiteSpace(Txt_ClientPhone.Text))
                    {
                        string insertPhone = @"DELETE FROM ClientPhones WHERE ClientID = @ClientID; 
                                       INSERT INTO ClientPhones (ClientID, PhoneNumber) 
                                       VALUES (@ClientID, @PhoneNumber)";
                        using (SqlCommand cmdPhone = new SqlCommand(insertPhone, con))
                        {
                            cmdPhone.Parameters.AddWithValue("@ClientID", clientID);
                            cmdPhone.Parameters.AddWithValue("@PhoneNumber", Txt_ClientPhone.Text.Trim());
                            cmdPhone.ExecuteNonQuery();
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(Txt_ClientAddresse.Text))
                    {
                        string insertAddress = @"DELETE FROM ClientAddresses WHERE ClientID = @ClientID; 
                                         INSERT INTO ClientAddresses (ClientID, Address) 
                                         VALUES (@ClientID, @Address)";
                        using (SqlCommand cmdAddress = new SqlCommand(insertAddress, con))
                        {
                            cmdAddress.Parameters.AddWithValue("@ClientID", clientID);
                            cmdAddress.Parameters.AddWithValue("@Address", Txt_ClientAddresse.Text.Trim());
                            cmdAddress.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Client inserted successfully (: ");
                    LoadClients();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting client ): " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Are you sure you want to update this case?", "Update Case", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {

                if (string.IsNullOrWhiteSpace(Txt_ClientID.Text))
                {
                    MessageBox.Show("Please select a client to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!string.IsNullOrEmpty(Txt_ClientPhone.Text) && !Txt_ClientPhone.Text.All(char.IsDigit))
                {
                    MessageBox.Show("Please enter digits only for the phone number.");
                    Txt_ClientPhone.Focus();
                    return;
                }
                if (!Equals(Txt_ClientID.Text, Txt_ClientID.Tag?.ToString()))
                {
                    MessageBox.Show("Client ID cannot be modified (: ");
                    return;
                }

                try
                {
                    using (SqlConnection conn = new SqlConnection(Constans.connection_string))
                    {
                        conn.Open();

                        string updateClientQuery = @"
                UPDATE Clients 
                SET FullName = @FullName, Gender = @Gender 
                WHERE ClientID = @ClientID";
                        using (SqlCommand cmd = new SqlCommand(updateClientQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@FullName", Txt_FullName.Text);
                            cmd.Parameters.AddWithValue("@Gender", Rad_MALE.Checked ? "M" : "F");
                            cmd.Parameters.AddWithValue("@ClientID", Txt_ClientID.Text);
                            cmd.ExecuteNonQuery();
                        }


                        string updatePhoneQuery = @"
IF EXISTS (SELECT 1 FROM ClientPhones WHERE ClientID = @ClientID)
    UPDATE ClientPhones SET PhoneNumber = @PhoneNumber WHERE ClientID = @ClientID;
ELSE
    INSERT INTO ClientPhones (ClientID, PhoneNumber) VALUES (@ClientID, @PhoneNumber);";
                        using (SqlCommand cmd = new SqlCommand(updatePhoneQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@PhoneNumber", Txt_ClientPhone.Text);
                            cmd.Parameters.AddWithValue("@ClientID", Txt_ClientID.Text);
                            cmd.ExecuteNonQuery();
                        }


                        string updateAddressQuery = @"
IF EXISTS (SELECT 1 FROM ClientAddresses WHERE ClientID = @ClientID)
    UPDATE ClientAddresses SET [Address] = @Address WHERE ClientID = @ClientID;
ELSE
    INSERT INTO ClientAddresses (ClientID, [Address]) VALUES (@ClientID, @Address);";
                        using (SqlCommand cmd = new SqlCommand(updateAddressQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@Address", Txt_ClientAddresse.Text);
                            cmd.Parameters.AddWithValue("@ClientID", Txt_ClientID.Text);
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Client updated successfully (:", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating client ): " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                LoadClients();
                ClearFields();
            }
        }

        private void Btn_Delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Txt_ClientID.Text))
            {
                MessageBox.Show("Please select a client to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to update this client?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Constans.connection_string))
                {
                    conn.Open();

                    string deletePhonesQuery = @"DELETE FROM ClientPhones WHERE ClientID = @ClientID";
                    using (SqlCommand cmd = new SqlCommand(deletePhonesQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClientID", Txt_ClientID.Text);
                        cmd.ExecuteNonQuery();
                    }

                    string deleteAddressesQuery = @"DELETE FROM ClientAddresses WHERE ClientID = @ClientID";
                    using (SqlCommand cmd = new SqlCommand(deleteAddressesQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClientID", Txt_ClientID.Text);
                        cmd.ExecuteNonQuery();
                    }

                    string deleteClientQuery = @"DELETE FROM Clients WHERE ClientID = @ClientID";
                    using (SqlCommand cmd = new SqlCommand(deleteClientQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClientID", Txt_ClientID.Text);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Client deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating client: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            LoadClients();
            ClearFields();

        }

        private void btn_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrWhiteSpace(Txt_ClientID.Text))
            {
                MessageBox.Show(" Do not enter Client ID. It is generated automatically.");
                return;
            }
            string gender = Rad_MALE.Checked ? "M" : Rad_FEMALE.Checked ? "F" : "";

            if (string.IsNullOrWhiteSpace(Txt_FullName.Text) || string.IsNullOrWhiteSpace(gender))
            {
                MessageBox.Show("Please fill in all required fields: Full Name and Gender.");
                return;
            }

            if (!string.IsNullOrEmpty(Txt_ClientPhone.Text) && !Txt_ClientPhone.Text.All(char.IsDigit))
            {
                MessageBox.Show("Please enter digits only for the phone number.");
                Txt_ClientPhone.Focus();
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(Constans.connection_string))
                {
                    con.Open();

                    string insertClient = @"INSERT INTO Clients (FullName, Gender, DateAdded) 
                                    OUTPUT INSERTED.ClientID
                                    VALUES (@FullName, @Gender, @DateAdded)";
                    int clientID;
                    using (SqlCommand cmd = new SqlCommand(insertClient, con))
                    {
                        cmd.Parameters.AddWithValue("@FullName", Txt_FullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.Parameters.AddWithValue("@DateAdded", Picker_DateAdded.Value.Date);

                        clientID = (int)cmd.ExecuteScalar();  // Get the auto-generated ClientID
                    }


                    if (!string.IsNullOrWhiteSpace(Txt_ClientPhone.Text))
                    {
                        string insertPhone = @"DELETE FROM ClientPhones WHERE ClientID = @ClientID; 
                                       INSERT INTO ClientPhones (ClientID, PhoneNumber) 
                                       VALUES (@ClientID, @PhoneNumber)";
                        using (SqlCommand cmdPhone = new SqlCommand(insertPhone, con))
                        {
                            cmdPhone.Parameters.AddWithValue("@ClientID", clientID);
                            cmdPhone.Parameters.AddWithValue("@PhoneNumber", Txt_ClientPhone.Text.Trim());
                            cmdPhone.ExecuteNonQuery();
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(Txt_ClientAddresse.Text))
                    {
                        string insertAddress = @"DELETE FROM ClientAddresses WHERE ClientID = @ClientID; 
                                         INSERT INTO ClientAddresses (ClientID, Address) 
                                         VALUES (@ClientID, @Address)";
                        using (SqlCommand cmdAddress = new SqlCommand(insertAddress, con))
                        {
                            cmdAddress.Parameters.AddWithValue("@ClientID", clientID);
                            cmdAddress.Parameters.AddWithValue("@Address", Txt_ClientAddresse.Text.Trim());
                            cmdAddress.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Client inserted successfully (: ");
                    LoadClients();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting client ): " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
    }
    }
}

