namespace QRUserInfo
{
    partial class MainForm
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
            grpUserDetails = new GroupBox();
            txtPhoneNumber = new TextBox();
            lblPhoneNumber = new Label();
            txtAddress = new TextBox();
            lblAddress = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtId = new TextBox();
            lblId = new Label();
            txtMotherName = new TextBox();
            lblMotherName = new Label();
            txtFatherName = new TextBox();
            lblFatherName = new Label();
            cmbGender = new ComboBox();
            lblGender = new Label();
            dtpDOB = new DateTimePicker();
            lblDOB = new Label();
            txtName = new TextBox();
            lblName = new Label();
            picQrCode = new PictureBox();
            btnGenerateQr = new Button();
            grpUserDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picQrCode).BeginInit();
            SuspendLayout();
            // 
            // grpUserDetails
            // 
            grpUserDetails.Controls.Add(txtPhoneNumber);
            grpUserDetails.Controls.Add(lblPhoneNumber);
            grpUserDetails.Controls.Add(txtAddress);
            grpUserDetails.Controls.Add(lblAddress);
            grpUserDetails.Controls.Add(txtEmail);
            grpUserDetails.Controls.Add(lblEmail);
            grpUserDetails.Controls.Add(txtId);
            grpUserDetails.Controls.Add(lblId);
            grpUserDetails.Controls.Add(txtMotherName);
            grpUserDetails.Controls.Add(lblMotherName);
            grpUserDetails.Controls.Add(txtFatherName);
            grpUserDetails.Controls.Add(lblFatherName);
            grpUserDetails.Controls.Add(cmbGender);
            grpUserDetails.Controls.Add(lblGender);
            grpUserDetails.Controls.Add(dtpDOB);
            grpUserDetails.Controls.Add(lblDOB);
            grpUserDetails.Controls.Add(txtName);
            grpUserDetails.Controls.Add(lblName);
            grpUserDetails.Location = new Point(20, 20);
            grpUserDetails.Name = "grpUserDetails";
            grpUserDetails.Size = new Size(500, 460);
            grpUserDetails.TabIndex = 0;
            grpUserDetails.TabStop = false;
            grpUserDetails.Text = "User Details";
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(150, 310);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(300, 27);
            txtPhoneNumber.TabIndex = 17;
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.Location = new Point(20, 310);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(120, 25);
            lblPhoneNumber.TabIndex = 16;
            lblPhoneNumber.Text = "Phone Number";
            lblPhoneNumber.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(150, 350);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.ScrollBars = ScrollBars.Vertical;
            txtAddress.Size = new Size(300, 80);
            txtAddress.TabIndex = 15;
            // 
            // lblAddress
            // 
            lblAddress.Location = new Point(20, 350);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(120, 60);
            lblAddress.TabIndex = 14;
            lblAddress.Text = "Address";
            lblAddress.TextAlign = ContentAlignment.TopRight;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(150, 270);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(300, 27);
            txtEmail.TabIndex = 13;
            // 
            // lblEmail
            // 
            lblEmail.Location = new Point(20, 270);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(120, 25);
            lblEmail.TabIndex = 12;
            lblEmail.Text = "Email";
            lblEmail.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtId
            // 
            txtId.Location = new Point(150, 230);
            txtId.Name = "txtId";
            txtId.Size = new Size(300, 27);
            txtId.TabIndex = 11;
            // 
            // lblId
            // 
            lblId.Location = new Point(20, 230);
            lblId.Name = "lblId";
            lblId.Size = new Size(120, 25);
            lblId.TabIndex = 10;
            lblId.Text = "ID";
            lblId.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtMotherName
            // 
            txtMotherName.Location = new Point(150, 190);
            txtMotherName.Name = "txtMotherName";
            txtMotherName.Size = new Size(300, 27);
            txtMotherName.TabIndex = 9;
            // 
            // lblMotherName
            // 
            lblMotherName.Location = new Point(20, 190);
            lblMotherName.Name = "lblMotherName";
            lblMotherName.Size = new Size(120, 25);
            lblMotherName.TabIndex = 8;
            lblMotherName.Text = "Mother's Name";
            lblMotherName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtFatherName
            // 
            txtFatherName.Location = new Point(150, 150);
            txtFatherName.Name = "txtFatherName";
            txtFatherName.Size = new Size(300, 27);
            txtFatherName.TabIndex = 7;
            // 
            // lblFatherName
            // 
            lblFatherName.Location = new Point(20, 150);
            lblFatherName.Name = "lblFatherName";
            lblFatherName.Size = new Size(120, 25);
            lblFatherName.TabIndex = 6;
            lblFatherName.Text = "Father's Name";
            lblFatherName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(150, 110);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(300, 28);
            cmbGender.TabIndex = 5;
            // 
            // lblGender
            // 
            lblGender.Location = new Point(20, 110);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(120, 25);
            lblGender.TabIndex = 4;
            lblGender.Text = "Gender";
            lblGender.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpDOB
            // 
            dtpDOB.Format = DateTimePickerFormat.Short;
            dtpDOB.Location = new Point(150, 70);
            dtpDOB.Name = "dtpDOB";
            dtpDOB.Size = new Size(300, 27);
            dtpDOB.TabIndex = 3;
            dtpDOB.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // lblDOB
            // 
            lblDOB.Location = new Point(20, 70);
            lblDOB.Name = "lblDOB";
            lblDOB.Size = new Size(120, 25);
            lblDOB.TabIndex = 2;
            lblDOB.Text = "Date Of Birth";
            lblDOB.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtName
            // 
            txtName.Location = new Point(150, 30);
            txtName.Name = "txtName";
            txtName.Size = new Size(300, 27);
            txtName.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.Location = new Point(20, 30);
            lblName.Name = "lblName";
            lblName.Size = new Size(120, 25);
            lblName.TabIndex = 0;
            lblName.Text = "Name ";
            lblName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // picQrCode
            // 
            picQrCode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picQrCode.BorderStyle = BorderStyle.FixedSingle;
            picQrCode.Location = new Point(560, 20);
            picQrCode.Name = "picQrCode";
            picQrCode.Size = new Size(300, 300);
            picQrCode.SizeMode = PictureBoxSizeMode.Zoom;
            picQrCode.TabIndex = 1;
            picQrCode.TabStop = false;
            // 
            // btnGenerateQr
            // 
            btnGenerateQr.Location = new Point(617, 366);
            btnGenerateQr.Name = "btnGenerateQr";
            btnGenerateQr.Size = new Size(180, 35);
            btnGenerateQr.TabIndex = 2;
            btnGenerateQr.Text = "Generate QR Code";
            btnGenerateQr.UseVisualStyleBackColor = true;
            btnGenerateQr.Click += btnGenerateQr_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 503);
            Controls.Add(btnGenerateQr);
            Controls.Add(picQrCode);
            Controls.Add(grpUserDetails);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "User QR Generator";
            Load += MainForm_Load;
            grpUserDetails.ResumeLayout(false);
            grpUserDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picQrCode).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpUserDetails;
        private Label lblName;
        private TextBox txtName;
        private DateTimePicker dtpDOB;
        private Label lblDOB;
        private TextBox txtMotherName;
        private Label lblMotherName;
        private TextBox txtFatherName;
        private Label lblFatherName;
        private ComboBox cmbGender;
        private Label lblGender;
        private TextBox txtEmail;
        private Label lblEmail;
        private TextBox txtId;
        private Label lblId;
        private TextBox txtAddress;
        private Label lblAddress;
        private TextBox txtPhoneNumber;
        private Label lblPhoneNumber;
        private PictureBox picQrCode;
        private Button btnGenerateQr;
    }
}
