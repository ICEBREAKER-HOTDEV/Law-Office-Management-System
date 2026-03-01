namespace LawOffice
{
    partial class Sessions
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
            Txt_SessionVerdict = new TextBox();
            Txt_SessionID = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label7 = new Label();
            label8 = new Label();
            Txt_CaseID = new TextBox();
            Txt_CourtLocation = new TextBox();
            Txt_SessionStatus = new TextBox();
            Txt_SessionTime = new DateTimePicker();
            label1 = new Label();
            Txt_SessionDate = new DateTimePicker();
            label6 = new Label();
            Btn_Insert = new Button();
            Btn_Update = new Button();
            Btn_Delete = new Button();
            DGV_Sessions = new DataGridView();
            comboBox_FilterStatus = new ComboBox();
            Btn_FilterStatus = new Button();
            label5 = new Label();
            b2 = new Button();
            textBox1 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)DGV_Sessions).BeginInit();
            SuspendLayout();
            // 
            // Txt_SessionVerdict
            // 
            Txt_SessionVerdict.Location = new Point(818, 531);
            Txt_SessionVerdict.Name = "Txt_SessionVerdict";
            Txt_SessionVerdict.Size = new Size(155, 27);
            Txt_SessionVerdict.TabIndex = 1;
            // 
            // Txt_SessionID
            // 
            Txt_SessionID.Location = new Point(92, 524);
            Txt_SessionID.Name = "Txt_SessionID";
            Txt_SessionID.Size = new Size(83, 27);
            Txt_SessionID.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(218, 527);
            label2.Name = "label2";
            label2.Size = new Size(55, 20);
            label2.TabIndex = 2;
            label2.Text = "CaseID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(700, 531);
            label3.Name = "label3";
            label3.Size = new Size(104, 20);
            label3.TabIndex = 2;
            label3.Text = "SessionVerdict";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(417, 527);
            label4.Name = "label4";
            label4.Size = new Size(102, 20);
            label4.TabIndex = 2;
            label4.Text = "CourtLocation";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(1018, 531);
            label7.Name = "label7";
            label7.Size = new Size(49, 20);
            label7.TabIndex = 2;
            label7.Text = "Status";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(4, 527);
            label8.Name = "label8";
            label8.Size = new Size(73, 20);
            label8.TabIndex = 2;
            label8.Text = "SessionID";
            // 
            // Txt_CaseID
            // 
            Txt_CaseID.Location = new Point(306, 524);
            Txt_CaseID.Name = "Txt_CaseID";
            Txt_CaseID.Size = new Size(83, 27);
            Txt_CaseID.TabIndex = 1;
            // 
            // Txt_CourtLocation
            // 
            Txt_CourtLocation.Location = new Point(535, 524);
            Txt_CourtLocation.Name = "Txt_CourtLocation";
            Txt_CourtLocation.Size = new Size(125, 27);
            Txt_CourtLocation.TabIndex = 1;
            // 
            // Txt_SessionStatus
            // 
            Txt_SessionStatus.Location = new Point(1093, 528);
            Txt_SessionStatus.Name = "Txt_SessionStatus";
            Txt_SessionStatus.Size = new Size(125, 27);
            Txt_SessionStatus.TabIndex = 1;
            // 
            // Txt_SessionTime
            // 
            Txt_SessionTime.Format = DateTimePickerFormat.Time;
            Txt_SessionTime.Location = new Point(818, 589);
            Txt_SessionTime.Name = "Txt_SessionTime";
            Txt_SessionTime.ShowUpDown = true;
            Txt_SessionTime.Size = new Size(125, 27);
            Txt_SessionTime.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(270, 589);
            label1.Name = "label1";
            label1.Size = new Size(94, 20);
            label1.TabIndex = 2;
            label1.Text = "Session Date";
            // 
            // Txt_SessionDate
            // 
            Txt_SessionDate.Location = new Point(382, 586);
            Txt_SessionDate.Name = "Txt_SessionDate";
            Txt_SessionDate.Size = new Size(250, 27);
            Txt_SessionDate.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(700, 591);
            label6.Name = "label6";
            label6.Size = new Size(95, 20);
            label6.TabIndex = 2;
            label6.Text = "Session Time";
            // 
            // Btn_Insert
            // 
            Btn_Insert.Location = new Point(287, 656);
            Btn_Insert.Name = "Btn_Insert";
            Btn_Insert.Size = new Size(94, 29);
            Btn_Insert.TabIndex = 5;
            Btn_Insert.Text = "Insert";
            Btn_Insert.UseVisualStyleBackColor = true;
            Btn_Insert.Click += Btn_Insert_Click;
            // 
            // Btn_Update
            // 
            Btn_Update.Location = new Point(507, 656);
            Btn_Update.Name = "Btn_Update";
            Btn_Update.Size = new Size(94, 29);
            Btn_Update.TabIndex = 5;
            Btn_Update.Text = "Update";
            Btn_Update.UseVisualStyleBackColor = true;
            Btn_Update.Click += Btn_Update_Click;
            // 
            // Btn_Delete
            // 
            Btn_Delete.Location = new Point(707, 656);
            Btn_Delete.Name = "Btn_Delete";
            Btn_Delete.Size = new Size(94, 29);
            Btn_Delete.TabIndex = 5;
            Btn_Delete.Text = "Delete";
            Btn_Delete.UseVisualStyleBackColor = true;
            Btn_Delete.Click += Btn_Delete_Click;
            // 
            // DGV_Sessions
            // 
            DGV_Sessions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGV_Sessions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV_Sessions.Location = new Point(2, 1);
            DGV_Sessions.Name = "DGV_Sessions";
            DGV_Sessions.RowHeadersWidth = 51;
            DGV_Sessions.Size = new Size(1398, 465);
            DGV_Sessions.TabIndex = 6;
            DGV_Sessions.CellClick += DGV_Sessions_CellClick;
            // 
            // comboBox_FilterStatus
            // 
            comboBox_FilterStatus.FormattingEnabled = true;
            comboBox_FilterStatus.Location = new Point(1184, 614);
            comboBox_FilterStatus.Name = "comboBox_FilterStatus";
            comboBox_FilterStatus.Size = new Size(151, 28);
            comboBox_FilterStatus.TabIndex = 8;
            // 
            // Btn_FilterStatus
            // 
            Btn_FilterStatus.Location = new Point(1105, 688);
            Btn_FilterStatus.Name = "Btn_FilterStatus";
            Btn_FilterStatus.Size = new Size(94, 29);
            Btn_FilterStatus.TabIndex = 9;
            Btn_FilterStatus.Text = "Filter";
            Btn_FilterStatus.UseVisualStyleBackColor = true;
            Btn_FilterStatus.Click += Btn_FilterStatus_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(1092, 622);
            label5.Name = "label5";
            label5.Size = new Size(86, 20);
            label5.TabIndex = 2;
            label5.Text = "Filter Status";
            // 
            // b2
            // 
            b2.Location = new Point(33, 669);
            b2.Name = "b2";
            b2.Size = new Size(94, 29);
            b2.TabIndex = 10;
            b2.Text = "Serch ";
            b2.UseVisualStyleBackColor = true;
            b2.Click += b2_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(133, 669);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 11;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // Sessions
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(textBox1);
            Controls.Add(b2);
            Controls.Add(Btn_FilterStatus);
            Controls.Add(comboBox_FilterStatus);
            Controls.Add(DGV_Sessions);
            Controls.Add(Btn_Delete);
            Controls.Add(Btn_Update);
            Controls.Add(Btn_Insert);
            Controls.Add(Txt_SessionDate);
            Controls.Add(Txt_SessionTime);
            Controls.Add(label1);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label7);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label8);
            Controls.Add(Txt_CaseID);
            Controls.Add(Txt_CourtLocation);
            Controls.Add(Txt_SessionID);
            Controls.Add(Txt_SessionStatus);
            Controls.Add(Txt_SessionVerdict);
            Name = "Sessions";
            Size = new Size(1432, 761);
            ((System.ComponentModel.ISupportInitialize)DGV_Sessions).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox Txt_SessionVerdict;
        private TextBox Txt_SessionID;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label7;
        private Label label8;
        private TextBox Txt_CaseID;
        private TextBox Txt_CourtLocation;
        private TextBox Txt_SessionStatus;
        private DateTimePicker Txt_SessionTime;
        private Label label1;
        private DateTimePicker Txt_SessionDate;
        private Label label6;
        private Button Btn_Insert;
        private Button Btn_Update;
        private Button Btn_Delete;
        private DataGridView DGV_Sessions;
        private Button button1;
        private ComboBox comboBox_FilterStatus;
        private Button Btn_FilterStatus;
        private Label label5;
        private Button b2;
        private TextBox textBox1;
    }
}
