namespace LawOffice
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PageForInvoices = new TabPage();
            PageForSessions = new TabPage();
            PageForLawyers = new TabPage();
            PageForCases = new TabPage();
            PageForClients = new TabPage();
            PageA = new TabControl();
            PageA.SuspendLayout();
            SuspendLayout();
            // 
            // PageForInvoices
            // 
            PageForInvoices.Location = new Point(4, 29);
            PageForInvoices.Name = "PageForInvoices";
            PageForInvoices.Padding = new Padding(3);
            PageForInvoices.Size = new Size(1469, 736);
            PageForInvoices.TabIndex = 4;
            PageForInvoices.Text = "Invoices";
            PageForInvoices.UseVisualStyleBackColor = true;
            PageForInvoices.Click += PageForInvoices_Click;
            // 
            // PageForSessions
            // 
            PageForSessions.Location = new Point(4, 29);
            PageForSessions.Name = "PageForSessions";
            PageForSessions.Padding = new Padding(3);
            PageForSessions.Size = new Size(1469, 736);
            PageForSessions.TabIndex = 3;
            PageForSessions.Text = "Sessions";
            PageForSessions.UseVisualStyleBackColor = true;
            PageForSessions.Click += PageForSessions_Click;
            // 
            // PageForLawyers
            // 
            
            PageForLawyers.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            PageForLawyers.ForeColor = SystemColors.ControlText;
            PageForLawyers.Location = new Point(4, 29);
            PageForLawyers.Name = "PageForLawyers";
            PageForLawyers.Padding = new Padding(3);
            PageForLawyers.Size = new Size(1469, 736);
            PageForLawyers.TabIndex = 2;
            PageForLawyers.Text = "Lawyers";
            PageForLawyers.UseVisualStyleBackColor = true;
         //   PageForLawyers.Click += Lawyers_Click;
//            PageForLawyers.MouseClick += PageForLawyers_MouseClick;
          
            // PageForCases
            // 
            PageForCases.Location = new Point(4, 29);
            PageForCases.Name = "PageForCases";
            PageForCases.Padding = new Padding(3);
            PageForCases.Size = new Size(1469, 736);
            PageForCases.TabIndex = 1;
            PageForCases.Text = "Cases";
            PageForCases.UseVisualStyleBackColor = true;
            PageForCases.Click += PageForCases_Click;
            // 
            // PageForClients
            // 
            PageForClients.Location = new Point(4, 29);
            PageForClients.Name = "PageForClients";
            PageForClients.Padding = new Padding(3);
            PageForClients.Size = new Size(1469, 736);
            PageForClients.TabIndex = 0;
            PageForClients.Text = "Clients";
            PageForClients.UseVisualStyleBackColor = true;
            PageForClients.Click += tabPage1_Click;
            // 
            // PageA
            // 
            PageA.Controls.Add(PageForClients);
            PageA.Controls.Add(PageForCases);
            PageA.Controls.Add(PageForLawyers);
            PageA.Controls.Add(PageForSessions);
            PageA.Controls.Add(PageForInvoices);
            PageA.Location = new Point(-1, -5);
            PageA.Name = "PageA";
            PageA.SelectedIndex = 0;
            PageA.Size = new Size(1477, 769);
            PageA.SizeMode = TabSizeMode.Fixed;
            PageA.TabIndex = 4;
//            PageA.SelectedIndexChanged += PageA_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1476, 767);
            Controls.Add(PageA);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            PageA.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabPage PageForInvoices;
        private TabPage PageForSessions;
        private TabPage PageForLawyers;
        private TabPage PageForCases;
        private TabPage PageForClients;
        private TabControl PageA;
   /*     private Button BtnDelete;
        private Button BtnInsert;
        private Button BtnUpdate;
   */
    }
}
