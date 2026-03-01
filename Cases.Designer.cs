namespace LawOffice
{
    partial class Cases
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
            DGV_Cases = new DataGridView();
            Btn_Insert = new Button();
            Btn_Update = new Button();
            Btn_Delete = new Button();
            Txt_CaseID = new TextBox();
            Txt_DateClosed = new DateTimePicker();
            Txt_DateOpend = new DateTimePicker();
            Txt_CaseType = new TextBox();
            label1 = new Label();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            Txt_ClientID = new TextBox();
            Txt_Status = new TextBox();
            label9 = new Label();
            label2 = new Label();
            Txt_CurrentVerdict = new TextBox();
            label8 = new Label();
            Txt_FinalVerdict = new TextBox();
            label4 = new Label();
            comboBox_Filter = new ComboBox();
            Btn_Filter = new Button();
            label7 = new Label();
            Txt_LawyerID = new TextBox();
            label10 = new Label();
            btn1 = new Button();
            t1 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)DGV_Cases).BeginInit();
            SuspendLayout();
            // 
            // DGV_Cases
            // 
            DGV_Cases.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGV_Cases.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV_Cases.Location = new Point(3, 3);
            DGV_Cases.Name = "DGV_Cases";
            DGV_Cases.RowHeadersWidth = 51;
            DGV_Cases.Size = new Size(1467, 492);
            DGV_Cases.TabIndex = 0;
            DGV_Cases.CellClick += dataGridView1_CellClick;
            // 
            // Btn_Insert
            // 
            Btn_Insert.Location = new Point(320, 677);
            Btn_Insert.Name = "Btn_Insert";
            Btn_Insert.Size = new Size(94, 29);
            Btn_Insert.TabIndex = 1;
            Btn_Insert.Text = "Insert";
            Btn_Insert.UseVisualStyleBackColor = true;
            Btn_Insert.Click += Btn_Insert_Click;
            // 
            // Btn_Update
            // 
            Btn_Update.Location = new Point(458, 695);
            Btn_Update.Name = "Btn_Update";
            Btn_Update.Size = new Size(94, 29);
            Btn_Update.TabIndex = 2;
            Btn_Update.Text = "Update";
            Btn_Update.UseVisualStyleBackColor = true;
            Btn_Update.Click += Btn_Update_Click;
            // 
            // Btn_Delete
            // 
            Btn_Delete.Location = new Point(735, 695);
            Btn_Delete.Name = "Btn_Delete";
            Btn_Delete.Size = new Size(94, 29);
            Btn_Delete.TabIndex = 3;
            Btn_Delete.Text = "Delete";
            Btn_Delete.UseVisualStyleBackColor = true;
            Btn_Delete.Click += Btn_Delete_Click;
            // 
            // Txt_CaseID
            // 
            Txt_CaseID.Location = new Point(85, 563);
            Txt_CaseID.Name = "Txt_CaseID";
            Txt_CaseID.Size = new Size(83, 27);
            Txt_CaseID.TabIndex = 4;
            // 
            // Txt_DateClosed
            // 
            Txt_DateClosed.Location = new Point(648, 619);
            Txt_DateClosed.Name = "Txt_DateClosed";
            Txt_DateClosed.ShowCheckBox = true;
            Txt_DateClosed.Size = new Size(250, 27);
            Txt_DateClosed.TabIndex = 6;
            // 
            // Txt_DateOpend
            // 
            Txt_DateOpend.Location = new Point(209, 612);
            Txt_DateOpend.Name = "Txt_DateOpend";
            Txt_DateOpend.Size = new Size(250, 27);
            Txt_DateOpend.TabIndex = 6;
            // 
            // Txt_CaseType
            // 
            Txt_CaseType.Location = new Point(668, 563);
            Txt_CaseType.Name = "Txt_CaseType";
            Txt_CaseType.Size = new Size(125, 27);
            Txt_CaseType.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 566);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 7;
            label1.Text = "CaseID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(97, 619);
            label3.Name = "label3";
            label3.Size = new Size(86, 20);
            label3.TabIndex = 7;
            label3.Text = "DateOpend";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(158, 537);
            label5.Name = "label5";
            label5.Size = new Size(74, 20);
            label5.TabIndex = 7;
            label5.Text = "Lawyer ID";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(355, 566);
            label6.Name = "label6";
            label6.Size = new Size(49, 20);
            label6.TabIndex = 7;
            label6.Text = "Status";
            // 
            // Txt_ClientID
            // 
            Txt_ClientID.Location = new Point(247, 563);
            Txt_ClientID.Name = "Txt_ClientID";
            Txt_ClientID.Size = new Size(83, 27);
            Txt_ClientID.TabIndex = 5;
            // 
            // Txt_Status
            // 
            Txt_Status.Location = new Point(410, 563);
            Txt_Status.Name = "Txt_Status";
            Txt_Status.Size = new Size(157, 27);
            Txt_Status.TabIndex = 5;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(591, 566);
            label9.Name = "label9";
            label9.Size = new Size(71, 20);
            label9.TabIndex = 7;
            label9.Text = "CaseType";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(996, 650);
            label2.Name = "label2";
            label2.Size = new Size(175, 20);
            label2.TabIndex = 7;
            label2.Text = "Filter (Open | Close) Case";
            // 
            // Txt_CurrentVerdict
            // 
            Txt_CurrentVerdict.Location = new Point(965, 536);
            Txt_CurrentVerdict.Name = "Txt_CurrentVerdict";
            Txt_CurrentVerdict.Size = new Size(425, 27);
            Txt_CurrentVerdict.TabIndex = 5;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(839, 584);
            label8.Name = "label8";
            label8.Size = new Size(86, 20);
            label8.TabIndex = 7;
            label8.Text = "FinalVerdict";
            // 
            // Txt_FinalVerdict
            // 
            Txt_FinalVerdict.Location = new Point(965, 581);
            Txt_FinalVerdict.Name = "Txt_FinalVerdict";
            Txt_FinalVerdict.Size = new Size(425, 27);
            Txt_FinalVerdict.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(542, 624);
            label4.Name = "label4";
            label4.Size = new Size(86, 20);
            label4.TabIndex = 7;
            label4.Text = "DateClosed";
            // 
            // comboBox_Filter
            // 
            comboBox_Filter.FormattingEnabled = true;
            comboBox_Filter.Location = new Point(1187, 647);
            comboBox_Filter.Name = "comboBox_Filter";
            comboBox_Filter.Size = new Size(151, 28);
            comboBox_Filter.TabIndex = 8;
            // 
            // Btn_Filter
            // 
            Btn_Filter.Location = new Point(1212, 695);
            Btn_Filter.Name = "Btn_Filter";
            Btn_Filter.Size = new Size(94, 29);
            Btn_Filter.TabIndex = 9;
            Btn_Filter.Text = "Filter";
            Btn_Filter.UseVisualStyleBackColor = true;
            Btn_Filter.Click += Btn_Filter_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(839, 539);
            label7.Name = "label7";
            label7.Size = new Size(107, 20);
            label7.TabIndex = 7;
            label7.Text = "Current Verdict";
            // 
            // Txt_LawyerID
            // 
            Txt_LawyerID.Location = new Point(247, 530);
            Txt_LawyerID.Name = "Txt_LawyerID";
            Txt_LawyerID.Size = new Size(83, 27);
            Txt_LawyerID.TabIndex = 5;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(167, 570);
            label10.Name = "label10";
            label10.Size = new Size(66, 20);
            label10.TabIndex = 7;
            label10.Text = "Client ID";
            // 
            // btn1
            // 
            btn1.Location = new Point(53, 695);
            btn1.Name = "btn1";
            btn1.Size = new Size(94, 29);
            btn1.TabIndex = 10;
            btn1.Text = "button1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // t1
            // 
            t1.Location = new Point(153, 696);
            t1.Name = "t1";
            t1.Size = new Size(125, 27);
            t1.TabIndex = 11;
            // 
            // Cases
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(t1);
            Controls.Add(btn1);
            Controls.Add(Btn_Filter);
            Controls.Add(comboBox_Filter);
            Controls.Add(label7);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(label6);
            Controls.Add(label10);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(Txt_DateOpend);
            Controls.Add(Txt_DateClosed);
            Controls.Add(Txt_CurrentVerdict);
            Controls.Add(Txt_FinalVerdict);
            Controls.Add(Txt_CaseType);
            Controls.Add(Txt_Status);
            Controls.Add(Txt_LawyerID);
            Controls.Add(Txt_ClientID);
            Controls.Add(Txt_CaseID);
            Controls.Add(Btn_Delete);
            Controls.Add(Btn_Update);
            Controls.Add(Btn_Insert);
            Controls.Add(DGV_Cases);
            Name = "Cases";
            Size = new Size(1480, 773);
            Load += Cases_Load;
            ((System.ComponentModel.ISupportInitialize)DGV_Cases).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView DGV_Cases;
        private Button Btn_Insert;
        private Button Btn_Update;
        private Button Btn_Delete;
        private TextBox Txt_CaseID;
        private DateTimePicker Txt_DateClosed;
        private DateTimePicker Txt_DateOpend;
        private TextBox Txt_CaseType;
        private Label label1;
        private Label label3;
        private Label label5;
        private Label label6;
        private TextBox Txt_ClientID;
        private TextBox Txt_Status;
        private Label label9;
        private Label label2;
        private TextBox Txt_CurrentVerdict;
        private Label label8;
        private TextBox Txt_FinalVerdict;
        private Label label4;
        private ComboBox comboBox_Filter;
        private Button Btn_Filter;
        private Label label7;
        private TextBox Txt_LawyerID;
        private Label label10;
        private Button btn1;
        private TextBox t1;
    }
}
