namespace Form1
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
            dgvCustomer = new DataGridView();
            tbId = new TextBox();
            tbName = new TextBox();
            tbEmail = new TextBox();
            tbAddress = new TextBox();
            tbPhone = new TextBox();
            cbArea = new ComboBox();
            dtpBirth = new DateTimePicker();
            pbAvatar = new PictureBox();
            rbNu = new RadioButton();
            rbNam = new RadioButton();
            btNew = new Button();
            btRead = new Button();
            btDelete = new Button();
            btEdit = new Button();
            btUpload = new Button();
            btExit = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            btExcel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCustomer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbAvatar).BeginInit();
            SuspendLayout();
            // 
            // dgvCustomer
            // 
            dgvCustomer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomer.Location = new Point(12, 12);
            dgvCustomer.Name = "dgvCustomer";
            dgvCustomer.RowHeadersWidth = 51;
            dgvCustomer.Size = new Size(962, 170);
            dgvCustomer.TabIndex = 0;
            dgvCustomer.CellClick += dgvCustomer_CellClick;
            dgvCustomer.Click += Form1_Load;
            // 
            // tbId
            // 
            tbId.Location = new Point(260, 250);
            tbId.Name = "tbId";
            tbId.Size = new Size(308, 27);
            tbId.TabIndex = 1;
            // 
            // tbName
            // 
            tbName.Location = new Point(260, 325);
            tbName.Name = "tbName";
            tbName.Size = new Size(308, 27);
            tbName.TabIndex = 2;
            // 
            // tbEmail
            // 
            tbEmail.Location = new Point(640, 250);
            tbEmail.Name = "tbEmail";
            tbEmail.Size = new Size(334, 27);
            tbEmail.TabIndex = 3;
            // 
            // tbAddress
            // 
            tbAddress.Location = new Point(640, 316);
            tbAddress.Name = "tbAddress";
            tbAddress.Size = new Size(334, 27);
            tbAddress.TabIndex = 4;
            // 
            // tbPhone
            // 
            tbPhone.Location = new Point(260, 400);
            tbPhone.Name = "tbPhone";
            tbPhone.Size = new Size(308, 27);
            tbPhone.TabIndex = 5;
            // 
            // cbArea
            // 
            cbArea.FormattingEnabled = true;
            cbArea.Location = new Point(640, 399);
            cbArea.Name = "cbArea";
            cbArea.Size = new Size(334, 28);
            cbArea.TabIndex = 6;
            // 
            // dtpBirth
            // 
            dtpBirth.Location = new Point(263, 477);
            dtpBirth.Name = "dtpBirth";
            dtpBirth.Size = new Size(250, 27);
            dtpBirth.TabIndex = 7;
            // 
            // pbAvatar
            // 
            pbAvatar.Location = new Point(12, 223);
            pbAvatar.Name = "pbAvatar";
            pbAvatar.Size = new Size(206, 176);
            pbAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            pbAvatar.TabIndex = 8;
            pbAvatar.TabStop = false;
            // 
            // rbNu
            // 
            rbNu.AutoSize = true;
            rbNu.Location = new Point(732, 480);
            rbNu.Name = "rbNu";
            rbNu.Size = new Size(50, 24);
            rbNu.TabIndex = 9;
            rbNu.TabStop = true;
            rbNu.Text = "Nữ";
            rbNu.UseVisualStyleBackColor = true;
            // 
            // rbNam
            // 
            rbNam.AutoSize = true;
            rbNam.Location = new Point(640, 480);
            rbNam.Name = "rbNam";
            rbNam.Size = new Size(62, 24);
            rbNam.TabIndex = 10;
            rbNam.TabStop = true;
            rbNam.Text = "Nam";
            rbNam.UseVisualStyleBackColor = true;
            // 
            // btNew
            // 
            btNew.Location = new Point(23, 573);
            btNew.Name = "btNew";
            btNew.Size = new Size(94, 29);
            btNew.TabIndex = 11;
            btNew.Text = "Thêm";
            btNew.UseVisualStyleBackColor = true;
            btNew.Click += btNew_Click;
            // 
            // btRead
            // 
            btRead.Location = new Point(416, 573);
            btRead.Name = "btRead";
            btRead.Size = new Size(94, 29);
            btRead.TabIndex = 12;
            btRead.Text = "Đọc";
            btRead.UseVisualStyleBackColor = true;
            btRead.Click += btRead_Click;
            // 
            // btDelete
            // 
            btDelete.Location = new Point(285, 573);
            btDelete.Name = "btDelete";
            btDelete.Size = new Size(94, 29);
            btDelete.TabIndex = 13;
            btDelete.Text = "Xóa";
            btDelete.UseVisualStyleBackColor = true;
            btDelete.Click += btDelete_Click;
            // 
            // btEdit
            // 
            btEdit.Location = new Point(152, 573);
            btEdit.Name = "btEdit";
            btEdit.Size = new Size(94, 29);
            btEdit.TabIndex = 14;
            btEdit.Text = "Sửa";
            btEdit.UseVisualStyleBackColor = true;
            btEdit.Click += btEdit_Click;
            // 
            // btUpload
            // 
            btUpload.Location = new Point(12, 414);
            btUpload.Name = "btUpload";
            btUpload.Size = new Size(206, 29);
            btUpload.TabIndex = 15;
            btUpload.Text = "Thêm ảnh";
            btUpload.UseVisualStyleBackColor = true;
            btUpload.Click += btUpload_Click;
            // 
            // btExit
            // 
            btExit.Location = new Point(880, 573);
            btExit.Name = "btExit";
            btExit.Size = new Size(94, 29);
            btExit.TabIndex = 16;
            btExit.Text = "Thoát";
            btExit.UseVisualStyleBackColor = true;
            btExit.Click += btExit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(263, 222);
            label1.Name = "label1";
            label1.Size = new Size(109, 20);
            label1.TabIndex = 17;
            label1.Text = "Mã khách hàng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(263, 302);
            label2.Name = "label2";
            label2.Size = new Size(111, 20);
            label2.TabIndex = 18;
            label2.Text = "Tên khách hàng";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(263, 377);
            label3.Name = "label3";
            label3.Size = new Size(97, 20);
            label3.TabIndex = 19;
            label3.Text = "Số điện thoại";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(640, 222);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 20;
            label4.Text = "Email";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(640, 293);
            label5.Name = "label5";
            label5.Size = new Size(55, 20);
            label5.TabIndex = 21;
            label5.Text = "Địa chỉ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(640, 376);
            label6.Name = "label6";
            label6.Size = new Size(61, 20);
            label6.TabIndex = 22;
            label6.Text = "Khu vực";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(263, 453);
            label7.Name = "label7";
            label7.Size = new Size(74, 20);
            label7.TabIndex = 23;
            label7.Text = "Ngày sinh";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(640, 456);
            label8.Name = "label8";
            label8.Size = new Size(65, 20);
            label8.TabIndex = 24;
            label8.Text = "Giới tính";
            // 
            // btExcel
            // 
            btExcel.Location = new Point(653, 569);
            btExcel.Name = "btExcel";
            btExcel.Size = new Size(94, 29);
            btExcel.TabIndex = 25;
            btExcel.Text = "Xuất Excel";
            btExcel.UseVisualStyleBackColor = true;
            btExcel.Click += btExcel_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(986, 627);
            Controls.Add(btExcel);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btExit);
            Controls.Add(btUpload);
            Controls.Add(btEdit);
            Controls.Add(btDelete);
            Controls.Add(btRead);
            Controls.Add(btNew);
            Controls.Add(rbNam);
            Controls.Add(rbNu);
            Controls.Add(pbAvatar);
            Controls.Add(dtpBirth);
            Controls.Add(cbArea);
            Controls.Add(tbPhone);
            Controls.Add(tbAddress);
            Controls.Add(tbEmail);
            Controls.Add(tbName);
            Controls.Add(tbId);
            Controls.Add(dgvCustomer);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomer).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbAvatar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCustomer;
        private TextBox tbId;
        private TextBox tbName;
        private TextBox tbEmail;
        private TextBox tbAddress;
        private TextBox tbPhone;
        private ComboBox cbArea;
        private DateTimePicker dtpBirth;
        private PictureBox pbAvatar;
        private RadioButton rbNu;
        private RadioButton rbNam;
        private Button btNew;
        private Button btRead;
        private Button btDelete;
        private Button btEdit;
        private Button btUpload;
        private Button btExit;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Button btExcel;
    }
}
