using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using LawOffice;
using static LawOffice.ClassConnectSql;

namespace LawOffice
{
    public partial class Form1 : Form
    { 
        InvoicesPage invoicesPage;
        Sessions sessionsPage;
        Clients clientPage;
        Lawyers lawyersPage;
        Cases casesPage;
        SqlConnection Connect_Sql;
        SqlCommand Cmd;
        string quiry;


        public Form1()
        {
            InitializeComponent();
            Connect_Sql = new SqlConnection(Constans.connection_string);
        }

        private void LoadPage(UserControl page, Control container)
        {
            container.Controls.Clear();
            page.Dock = DockStyle.Fill;
            container.Controls.Add(page);
        }
 
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                Connect_Sql.Open();
                MessageBox.Show("Welcome On Law Office DaraBsse (: \nConnection Established Successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in connection ): " + ex.Message);
            }


            clientPage = new Clients();
            LoadPage(clientPage, PageForClients);


            lawyersPage = new Lawyers();
            LoadPage(lawyersPage, PageForLawyers);


            casesPage = new Cases();
            LoadPage(casesPage, PageForCases);


            sessionsPage = new Sessions();
            LoadPage(sessionsPage, PageForSessions);

            invoicesPage = new InvoicesPage();
            LoadPage(invoicesPage, PageForInvoices);
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
            // Clients  
            PageForClients.Controls.Clear(); 
            Clients ClientsControl = new Clients();
            ClientsControl.Dock = DockStyle.Fill;
            PageForClients.Controls.Add(ClientsControl);
        }

        private void PageForSessions_Click(object sender, EventArgs e)
        {
            LoadPage(new Sessions() , PageForSessions);
            Sessions sessionsControl = new Sessions();
            PageForSessions.Controls.Add(sessionsControl);

        }
        
        private void PageForCases_Click(object sender, EventArgs e)
        {
            // Cases

            LoadPage(new Cases(), PageForCases);
            Cases CasesControl = new Cases();
            CasesControl.Dock = DockStyle.Fill;
            PageForClients.Controls.Add(CasesControl);

        }

        private void PageForInvoices_Click(object sender, EventArgs e)
        {
            invoicesPage =new InvoicesPage();
            LoadPage(invoicesPage, PageForInvoices);
        }
   


       


    }
}
