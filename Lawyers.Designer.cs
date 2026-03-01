namespace LawOffice
{
    partial class Lawyers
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
            Txt_LawyerID = new TextBox();
            radBtn_Female = new RadioButton();
            label5 = new Label();
            Txt_FullName = new TextBox();
            DGVLawyers = new DataGridView();
            textBox3 = new TextBox();
            Txt_SupervisorID = new TextBox();
            radBtn_Male = new RadioButton();
            Txt_Specialization = new TextBox();
            Btn_Insert = new Button();
            Btn_Update = new Button();
            Txt_Delete = new Button();
            label6 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            comboBox_FilterSpecilization = new ComboBox();
            Btn_Filter = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)DGVLawyers).BeginInit();
            SuspendLayout();
            // 
            // Txt_LawyerID
            // 
            Txt_LawyerID.Location = new Point(117, 527);
            Txt_LawyerID.Name = "Txt_LawyerID";
            Txt_LawyerID.Size = new Size(65, 27);
            Txt_LawyerID.TabIndex = 17;
            // 
            // radBtn_Female
            // 
            radBtn_Female.AutoSize = true;
            radBtn_Female.Location = new Point(1349, 541);
            radBtn_Female.Name = "radBtn_Female";
            radBtn_Female.Size = new Size(78, 24);
            radBtn_Female.TabIndex = 16;
            radBtn_Female.TabStop = true;
            radBtn_Female.Text = "Female";
            radBtn_Female.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(1260, 530);
            label5.Name = "label5";
            label5.Size = new Size(57, 20);
            label5.TabIndex = 14;
            label5.Text = "Gender";
            // 
            // Txt_FullName
            // 
            Txt_FullName.Location = new Point(574, 523);
            Txt_FullName.Name = "Txt_FullName";
            Txt_FullName.Size = new Size(232, 27);
            Txt_FullName.TabIndex = 9;
            // 
            // DGVLawyers
            // 
            DGVLawyers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGVLawyers.BorderStyle = BorderStyle.Fixed3D;
            DGVLawyers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVLawyers.Location = new Point(3, 3);
            DGVLawyers.Name = "DGVLawyers";
            DGVLawyers.RowHeadersWidth = 51;
            DGVLawyers.Size = new Size(1441, 459);
            DGVLawyers.TabIndex = 19;
            DGVLawyers.CellClick += DGVLawyers_CellClick;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(281, 1024);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(65, 27);
            textBox3.TabIndex = 17;
            // 
            // Txt_SupervisorID
            // 
            Txt_SupervisorID.Location = new Point(348, 523);
            Txt_SupervisorID.Name = "Txt_SupervisorID";
            Txt_SupervisorID.Size = new Size(65, 27);
            Txt_SupervisorID.TabIndex = 8;
        //    Txt_SupervisorID.TextChanged += Txt_SupervisorID_TextChanged;
            // 
            // radBtn_Male
            // 
            radBtn_Male.AutoSize = true;
            radBtn_Male.Location = new Point(1349, 502);
            radBtn_Male.Name = "radBtn_Male";
            radBtn_Male.Size = new Size(63, 24);
            radBtn_Male.TabIndex = 15;
            radBtn_Male.TabStop = true;
            radBtn_Male.Text = "Male";
            radBtn_Male.UseVisualStyleBackColor = true;
            // 
            // Txt_Specialization
            // 
            Txt_Specialization.Location = new Point(1027, 530);
            Txt_Specialization.Name = "Txt_Specialization";
            Txt_Specialization.Size = new Size(173, 27);
            Txt_Specialization.TabIndex = 10;
            // 
            // Btn_Insert
            // 
            Btn_Insert.Location = new Point(319, 641);
            Btn_Insert.Name = "Btn_Insert";
            Btn_Insert.Size = new Size(94, 29);
            Btn_Insert.TabIndex = 20;
            Btn_Insert.Text = "Insert";
            Btn_Insert.UseVisualStyleBackColor = true;
            Btn_Insert.Click += Btn_Insert_Click;
            // 
            // Btn_Update
            // 
            Btn_Update.Location = new Point(608, 641);
            Btn_Update.Name = "Btn_Update";
            Btn_Update.Size = new Size(94, 29);
            Btn_Update.TabIndex = 20;
            Btn_Update.Text = "Update";
            Btn_Update.UseVisualStyleBackColor = true;
            Btn_Update.Click += Btn_Update_Click;
            // 
            // Txt_Delete
            // 
            Txt_Delete.Location = new Point(901, 641);
            Txt_Delete.Name = "Txt_Delete";
            Txt_Delete.Size = new Size(94, 29);
            Txt_Delete.TabIndex = 20;
            Txt_Delete.Text = "Delete";
            Txt_Delete.UseVisualStyleBackColor = true;
            Txt_Delete.Click += Txt_Delete_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(901, 530);
            label6.Name = "label6";
            label6.Size = new Size(102, 20);
            label6.TabIndex = 12;
            label6.Text = "Specialization";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(228, 527);
            label2.Name = "label2";
            label2.Size = new Size(93, 20);
            label2.TabIndex = 21;
            label2.Text = "SupervisorID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(484, 527);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 21;
            label3.Text = "FullName";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 533);
            label4.Name = "label4";
            label4.Size = new Size(74, 20);
            label4.TabIndex = 21;
            label4.Text = "Lawyer ID";
            // 
            // comboBox_FilterSpecilization
            // 
            comboBox_FilterSpecilization.FormattingEnabled = true;
            comboBox_FilterSpecilization.Location = new Point(1199, 614);
            comboBox_FilterSpecilization.Name = "comboBox_FilterSpecilization";
            comboBox_FilterSpecilization.Size = new Size(151, 28);
            comboBox_FilterSpecilization.TabIndex = 22;
            // 
            // Btn_Filter
            // 
            Btn_Filter.Location = new Point(1245, 669);
            Btn_Filter.Name = "Btn_Filter";
            Btn_Filter.Size = new Size(94, 29);
            Btn_Filter.TabIndex = 23;
            Btn_Filter.Text = "Filter";
            Btn_Filter.UseVisualStyleBackColor = true;
            Btn_Filter.Click += Btn_Filter_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1005, 614);
            label1.Name = "label1";
            label1.Size = new Size(188, 20);
            label1.TabIndex = 12;
            label1.Text = "FilterDependSpecialization";
            // 
            // Lawyers
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(Btn_Filter);
            Controls.Add(comboBox_FilterSpecilization);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Txt_Delete);
            Controls.Add(Btn_Update);
            Controls.Add(Btn_Insert);
            Controls.Add(DGVLawyers);
            Controls.Add(textBox3);
            Controls.Add(Txt_LawyerID);
            Controls.Add(radBtn_Female);
            Controls.Add(radBtn_Male);
            Controls.Add(label5);
            Controls.Add(label1);
            Controls.Add(label6);
            Controls.Add(Txt_SupervisorID);
            Controls.Add(Txt_FullName);
            Controls.Add(Txt_Specialization);
            Name = "Lawyers";
            Size = new Size(1447, 743);
            ((System.ComponentModel.ISupportInitialize)DGVLawyers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox Txt_LawyerID;
        private RadioButton radBtn_Female;
        private Label label5;
        private TextBox Txt_FullName;
        private DataGridView DGVLawyers;
        private TextBox textBox3;
        private TextBox Txt_SupervisorID;
        private RadioButton radBtn_Male;
        private TextBox Txt_Specialization;
        private Button Btn_Insert;
        private Button Btn_Update;
        private Button Txt_Delete;
        private Label label6;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox comboBox_FilterSpecilization;
        private Button Btn_Filter;
        private Label label1;
    }
}
