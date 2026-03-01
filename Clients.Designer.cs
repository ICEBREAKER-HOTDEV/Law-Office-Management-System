

namespace LawOffice
{
    partial class Clients
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override

            void Dispose(bool disposing)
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
            Txt_ClientID = new TextBox();
            Txt_FullName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            Rad_MALE = new RadioButton();
            Rad_FEMALE = new RadioButton();
            Picker_DateAdded = new DateTimePicker();
            Btn_Delete = new Button();
            Btn_Update = new Button();
            DGV = new DataGridView();
            Btn_Insert = new Button();
            label5 = new Label();
            label6 = new Label();
            Txt_ClientAddresse = new TextBox();
            Txt_ClientPhone = new TextBox();
            btn = new Button();
            ((System.ComponentModel.ISupportInitialize)DGV).BeginInit();
            SuspendLayout();
            // 
            // Txt_ClientID
            // 
            Txt_ClientID.Location = new Point(84, 565);
            Txt_ClientID.Name = "Txt_ClientID";
            Txt_ClientID.Size = new Size(81, 27);
            Txt_ClientID.TabIndex = 0;
            // 
            // Txt_FullName
            // 
            Txt_FullName.Location = new Point(266, 565);
            Txt_FullName.Name = "Txt_FullName";
            Txt_FullName.Size = new Size(136, 27);
            Txt_FullName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(924, 563);
            label1.Name = "label1";
            label1.Size = new Size(86, 20);
            label1.TabIndex = 1;
            label1.Text = "DateAdded";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1302, 553);
            label2.Name = "label2";
            label2.Size = new Size(57, 20);
            label2.TabIndex = 1;
            label2.Text = "Gender";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 570);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 1;
            label3.Text = "ClientID";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(188, 566);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 1;
            label4.Text = "FullName";
            // 
            // Rad_MALE
            // 
            Rad_MALE.AutoSize = true;
            Rad_MALE.Location = new Point(1365, 570);
            Rad_MALE.Name = "Rad_MALE";
            Rad_MALE.Size = new Size(63, 24);
            Rad_MALE.TabIndex = 3;
            Rad_MALE.TabStop = true;
            Rad_MALE.Text = "Male";
            Rad_MALE.UseVisualStyleBackColor = true;
            // 
            // Rad_FEMALE
            // 
            Rad_FEMALE.AutoSize = true;
            Rad_FEMALE.Location = new Point(1365, 535);
            Rad_FEMALE.Name = "Rad_FEMALE";
            Rad_FEMALE.Size = new Size(78, 24);
            Rad_FEMALE.TabIndex = 3;
            Rad_FEMALE.TabStop = true;
            Rad_FEMALE.Text = "Female";
            Rad_FEMALE.UseVisualStyleBackColor = true;
            // 
            // Picker_DateAdded
            // 
            Picker_DateAdded.Location = new Point(1026, 563);
            Picker_DateAdded.Name = "Picker_DateAdded";
            Picker_DateAdded.Size = new Size(253, 27);
            Picker_DateAdded.TabIndex = 4;
            // 
            // Btn_Delete
            // 
            Btn_Delete.Location = new Point(934, 667);
            Btn_Delete.Name = "Btn_Delete";
            Btn_Delete.Size = new Size(94, 29);
            Btn_Delete.TabIndex = 6;
            Btn_Delete.Text = "Delete";
            Btn_Delete.UseVisualStyleBackColor = true;
            Btn_Delete.Click += Btn_Delete_Click;
            // 
            // Btn_Update
            // 
            Btn_Update.Location = new Point(669, 676);
            Btn_Update.Name = "Btn_Update";
            Btn_Update.Size = new Size(94, 29);
            Btn_Update.TabIndex = 7;
            Btn_Update.Text = "Update";
            Btn_Update.UseVisualStyleBackColor = true;
            Btn_Update.Click += Btn_Update_Click;
            // 
            // DGV
            // 
            DGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV.Location = new Point(0, 0);
            DGV.Name = "DGV";
            DGV.RowHeadersWidth = 51;
            DGV.Size = new Size(1446, 474);
            DGV.TabIndex = 9;
            DGV.CellClick += DGV_CellClick;
            // 
            // Btn_Insert
            // 
            Btn_Insert.Location = new Point(289, 667);
            Btn_Insert.Name = "Btn_Insert";
            Btn_Insert.Size = new Size(94, 29);
            Btn_Insert.TabIndex = 8;
            Btn_Insert.Text = "Insert";
            Btn_Insert.Click += Btn_Insert_Click_1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(421, 568);
            label5.Name = "label5";
            label5.Size = new Size(104, 20);
            label5.TabIndex = 1;
            label5.Text = "PhoneNumber";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(683, 568);
            label6.Name = "label6";
            label6.Size = new Size(56, 20);
            label6.TabIndex = 1;
            label6.Text = "Addres";
            // 
            // Txt_ClientAddresse
            // 
            Txt_ClientAddresse.Location = new Point(745, 563);
            Txt_ClientAddresse.Name = "Txt_ClientAddresse";
            Txt_ClientAddresse.Size = new Size(173, 27);
            Txt_ClientAddresse.TabIndex = 13;
            // 
            // Txt_ClientPhone
            // 
            Txt_ClientPhone.Location = new Point(531, 565);
            Txt_ClientPhone.Name = "Txt_ClientPhone";
            Txt_ClientPhone.Size = new Size(131, 27);
            Txt_ClientPhone.TabIndex = 13;
            // 
            // btn
            // 
            btn.Location = new Point(460, 676);
            btn.Name = "btn";
            btn.Size = new Size(94, 29);
            btn.TabIndex = 14;
            btn.Text = "test";
            btn.UseVisualStyleBackColor = true;
            btn.Click += btn_Click;
            // 
            // Clients
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btn);
            Controls.Add(Txt_ClientPhone);
            Controls.Add(Txt_ClientAddresse);
            Controls.Add(DGV);
            Controls.Add(label2);
            Controls.Add(Rad_MALE);
            Controls.Add(Rad_FEMALE);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(Txt_FullName);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(Btn_Insert);
            Controls.Add(Txt_ClientID);
            Controls.Add(Btn_Update);
            Controls.Add(Btn_Delete);
            Controls.Add(Picker_DateAdded);
            Name = "Clients";
            Size = new Size(1446, 787);
            Load += Clients_Load;
            ((System.ComponentModel.ISupportInitialize)DGV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void Btn_Insert_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private TextBox Txt_ClientID;
        private TextBox Txt_FullName;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private RadioButton Rad_MALE;
        private RadioButton Rad_FEMALE;
        private DateTimePicker Picker_DateAdded;
        private Button Btn_Delete;
        private Button Btn_Update;
        private DataGridView DGV;
        private Button Btn_Insert;
        private Label label5;
        private Label label6;
        private TextBox Txt_ClientAddresse;
        private TextBox Txt_ClientPhone;
        private Button btn;
    }
}
