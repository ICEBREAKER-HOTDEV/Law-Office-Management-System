namespace LawOffice
{
    partial class InvoicesPage
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DGV_Invoices = new DataGridView();
            Txt_InvoiceID = new TextBox();
            Txt_Description = new TextBox();
            InvoiceID = new Label();
            label2 = new Label();
            label3 = new Label();
            label7 = new Label();
            Txt_CaseID = new TextBox();
            label1 = new Label();
            Txt_Amount = new TextBox();
            TxtCompo_PaymentStatus = new ComboBox();
            label4 = new Label();
            Txt_InvoiceDate = new DateTimePicker();
            Btn_Insert = new Button();
            Btn_Update = new Button();
            Btn_Delete = new Button();
            comboBoxFilterStatus = new ComboBox();
            Btn_Filter = new Button();
            label5 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)DGV_Invoices).BeginInit();
            SuspendLayout();
            // 
            // DGV_Invoices
            // 
            DGV_Invoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGV_Invoices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV_Invoices.Location = new Point(3, 3);
            DGV_Invoices.Name = "DGV_Invoices";
            DGV_Invoices.RowHeadersWidth = 51;
            DGV_Invoices.Size = new Size(1412, 455);
            DGV_Invoices.TabIndex = 0;
            DGV_Invoices.CellClick += dataGridView1_CellClick;
            // 
            // Txt_InvoiceID
            // 
            Txt_InvoiceID.Location = new Point(107, 542);
            Txt_InvoiceID.Name = "Txt_InvoiceID";
            Txt_InvoiceID.Size = new Size(76, 27);
            Txt_InvoiceID.TabIndex = 1;
            // 
            // Txt_Description
            // 
            Txt_Description.Location = new Point(486, 542);
            Txt_Description.Name = "Txt_Description";
            Txt_Description.Size = new Size(283, 27);
            Txt_Description.TabIndex = 1;
            // 
            // InvoiceID
            // 
            InvoiceID.AutoSize = true;
            InvoiceID.Location = new Point(17, 545);
            InvoiceID.Name = "InvoiceID";
            InvoiceID.Size = new Size(71, 20);
            InvoiceID.TabIndex = 2;
            InvoiceID.Text = "InvoiceID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(271, 612);
            label2.Name = "label2";
            label2.Size = new Size(92, 20);
            label2.TabIndex = 2;
            label2.Text = "Invoice Date";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(213, 549);
            label3.Name = "label3";
            label3.Size = new Size(55, 20);
            label3.TabIndex = 2;
            label3.Text = "CaseID";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(993, 622);
            label7.Name = "label7";
            label7.Size = new Size(146, 20);
            label7.TabIndex = 2;
            label7.Text = "Filter Payment Status";
            // 
            // Txt_CaseID
            // 
            Txt_CaseID.Location = new Point(287, 542);
            Txt_CaseID.Name = "Txt_CaseID";
            Txt_CaseID.Size = new Size(76, 27);
            Txt_CaseID.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(395, 545);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 2;
            label1.Text = "Description";
            // 
            // Txt_Amount
            // 
            Txt_Amount.Location = new Point(866, 542);
            Txt_Amount.Name = "Txt_Amount";
            Txt_Amount.Size = new Size(115, 27);
            Txt_Amount.TabIndex = 3;
            // 
            // TxtCompo_PaymentStatus
            // 
            TxtCompo_PaymentStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            TxtCompo_PaymentStatus.FormattingEnabled = true;
            TxtCompo_PaymentStatus.Location = new Point(1156, 543);
            TxtCompo_PaymentStatus.Name = "TxtCompo_PaymentStatus";
            TxtCompo_PaymentStatus.Size = new Size(151, 28);
            TxtCompo_PaymentStatus.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(787, 546);
            label4.Name = "label4";
            label4.Size = new Size(62, 20);
            label4.TabIndex = 2;
            label4.Text = "Amount";
            // 
            // Txt_InvoiceDate
            // 
            Txt_InvoiceDate.Location = new Point(385, 612);
            Txt_InvoiceDate.Name = "Txt_InvoiceDate";
            Txt_InvoiceDate.Size = new Size(250, 27);
            Txt_InvoiceDate.TabIndex = 5;
            // 
            // Btn_Insert
            // 
            Btn_Insert.Location = new Point(213, 680);
            Btn_Insert.Name = "Btn_Insert";
            Btn_Insert.Size = new Size(94, 29);
            Btn_Insert.TabIndex = 8;
            Btn_Insert.Text = "Insert";
            Btn_Insert.UseVisualStyleBackColor = true;
            Btn_Insert.Click += Btn_Insert_Click;
            // 
            // Btn_Update
            // 
            Btn_Update.Location = new Point(465, 680);
            Btn_Update.Name = "Btn_Update";
            Btn_Update.Size = new Size(94, 29);
            Btn_Update.TabIndex = 8;
            Btn_Update.Text = "Update";
            Btn_Update.UseVisualStyleBackColor = true;
            Btn_Update.Click += Btn_Update_Click;
            // 
            // Btn_Delete
            // 
            Btn_Delete.Location = new Point(703, 680);
            Btn_Delete.Name = "Btn_Delete";
            Btn_Delete.Size = new Size(94, 29);
            Btn_Delete.TabIndex = 8;
            Btn_Delete.Text = "Delete";
            Btn_Delete.UseVisualStyleBackColor = true;
            Btn_Delete.Click += button3_Click;
            // 
            // comboBoxFilterStatus
            // 
            comboBoxFilterStatus.FormattingEnabled = true;
            comboBoxFilterStatus.Location = new Point(1156, 614);
            comboBoxFilterStatus.Name = "comboBoxFilterStatus";
            comboBoxFilterStatus.Size = new Size(151, 28);
            comboBoxFilterStatus.TabIndex = 9;
            // 
            // Btn_Filter
            // 
            Btn_Filter.Location = new Point(1182, 680);
            Btn_Filter.Name = "Btn_Filter";
            Btn_Filter.Size = new Size(94, 29);
            Btn_Filter.TabIndex = 10;
            Btn_Filter.Text = "Filter";
            Btn_Filter.UseVisualStyleBackColor = true;
            Btn_Filter.Click += Btn_Filter_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(1030, 549);
            label5.Name = "label5";
            label5.Size = new Size(109, 20);
            label5.TabIndex = 2;
            label5.Text = "Payment Status";
            // 
            // button1
            // 
            button1.Location = new Point(341, 668);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 11;
            button1.Text = "BB";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // InvoicesPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button1);
            Controls.Add(Btn_Filter);
            Controls.Add(comboBoxFilterStatus);
            Controls.Add(Btn_Delete);
            Controls.Add(Btn_Update);
            Controls.Add(Btn_Insert);
            Controls.Add(Txt_InvoiceDate);
            Controls.Add(TxtCompo_PaymentStatus);
            Controls.Add(Txt_Amount);
            Controls.Add(label5);
            Controls.Add(label7);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(InvoiceID);
            Controls.Add(Txt_Description);
            Controls.Add(Txt_InvoiceID);
            Controls.Add(Txt_CaseID);
            Controls.Add(DGV_Invoices);
            Name = "InvoicesPage";
            Size = new Size(1418, 753);
            ((System.ComponentModel.ISupportInitialize)DGV_Invoices).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView DGV_Invoices;
        private TextBox Txt_InvoiceID;
        private TextBox Txt_Description;
        private Label InvoiceID;
        private Label label2;
        private Label label3;
        private Label label7;
        private TextBox Txt_CaseID;
        private Label label1;
        private TextBox Txt_Amount;
        private ComboBox TxtCompo_PaymentStatus;
        private Label label4;
        private DateTimePicker Txt_InvoiceDate;
        private Button Btn_Insert;
        private Button Btn_Update;
        private Button Btn_Delete;
        private ComboBox comboBoxFilterStatus;
        private Button Btn_Filter;
        private Label label5;
        private Button button1;
    }
}
