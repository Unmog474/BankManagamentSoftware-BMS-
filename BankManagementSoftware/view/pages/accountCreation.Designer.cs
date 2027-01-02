namespace BankManagementSoftware
{
    partial class accountCreation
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            EmailTxtb = new TextBox();
            label9 = new Label();
            PhoneTxtb = new TextBox();
            label10 = new Label();
            userNameTxb = new TextBox();
            label11 = new Label();
            PasswordTxtb = new TextBox();
            label12 = new Label();
            ConfirmPasswordTxtb = new TextBox();
            label13 = new Label();
            label14 = new Label();
            DateOfBirthPicker = new DateTimePicker();
            comboBox1 = new ComboBox();
            lastNameTxtb = new TextBox();
            firstNameTxtb = new TextBox();
            CancelBtn = new Button();
            label16 = new Label();
            createAccountBtn = new Button();
            isAdmingCHKB = new CheckBox();
            adminKeyTXTB = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.new_account_48;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(48, 48);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 11F, FontStyle.Bold);
            label1.Location = new Point(82, 12);
            label1.Name = "label1";
            label1.Size = new Size(185, 18);
            label1.TabIndex = 1;
            label1.Text = "Create a new account";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(82, 34);
            label2.Name = "label2";
            label2.Size = new Size(120, 14);
            label2.TabIndex = 2;
            label2.Text = "Fill in your details.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 74);
            label3.Name = "label3";
            label3.Size = new Size(117, 14);
            label3.TabIndex = 3;
            label3.Text = "Persional details";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 250);
            label4.Name = "label4";
            label4.Size = new Size(91, 14);
            label4.TabIndex = 4;
            label4.Text = "Login details";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 371);
            label5.Name = "label5";
            label5.Size = new Size(59, 14);
            label5.TabIndex = 5;
            label5.Text = "Account";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(82, 100);
            label6.Name = "label6";
            label6.Size = new Size(78, 14);
            label6.TabIndex = 6;
            label6.Text = "&First name:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(82, 128);
            label7.Name = "label7";
            label7.Size = new Size(78, 14);
            label7.TabIndex = 8;
            label7.Text = "&Last name:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(69, 159);
            label8.Name = "label8";
            label8.Size = new Size(91, 14);
            label8.TabIndex = 10;
            label8.Text = "&Date of birth:";
            // 
            // EmailTxtb
            // 
            EmailTxtb.Location = new Point(166, 181);
            EmailTxtb.Name = "EmailTxtb";
            EmailTxtb.Size = new Size(444, 22);
            EmailTxtb.TabIndex = 13;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(115, 184);
            label9.Name = "label9";
            label9.Size = new Size(45, 14);
            label9.TabIndex = 12;
            label9.Text = "&Email:";
            // 
            // PhoneTxtb
            // 
            PhoneTxtb.Location = new Point(166, 209);
            PhoneTxtb.Name = "PhoneTxtb";
            PhoneTxtb.Size = new Size(444, 22);
            PhoneTxtb.TabIndex = 15;
            PhoneTxtb.KeyPress += PhoneTxtb_KeyPress;
            PhoneTxtb.Leave += PhoneTxtb_Leave;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(108, 212);
            label10.Name = "label10";
            label10.Size = new Size(52, 14);
            label10.TabIndex = 14;
            label10.Text = "&Phone:";
            // 
            // userNameTxb
            // 
            userNameTxb.Location = new Point(166, 276);
            userNameTxb.Name = "userNameTxb";
            userNameTxb.Size = new Size(444, 22);
            userNameTxb.TabIndex = 17;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(80, 279);
            label11.Name = "label11";
            label11.Size = new Size(80, 14);
            label11.TabIndex = 16;
            label11.Text = "&User name:";
            // 
            // PasswordTxtb
            // 
            PasswordTxtb.Location = new Point(166, 304);
            PasswordTxtb.Name = "PasswordTxtb";
            PasswordTxtb.Size = new Size(444, 22);
            PasswordTxtb.TabIndex = 19;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(86, 307);
            label12.Name = "label12";
            label12.Size = new Size(74, 14);
            label12.TabIndex = 18;
            label12.Text = "&Password:";
            // 
            // ConfirmPasswordTxtb
            // 
            ConfirmPasswordTxtb.Location = new Point(166, 332);
            ConfirmPasswordTxtb.Name = "ConfirmPasswordTxtb";
            ConfirmPasswordTxtb.Size = new Size(444, 22);
            ConfirmPasswordTxtb.TabIndex = 21;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(34, 335);
            label13.Name = "label13";
            label13.Size = new Size(126, 14);
            label13.TabIndex = 20;
            label13.Text = "&Confirm Password:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(67, 396);
            label14.Name = "label14";
            label14.Size = new Size(93, 14);
            label14.TabIndex = 22;
            label14.Text = "&Account type:";
            // 
            // DateOfBirthPicker
            // 
            DateOfBirthPicker.Format = DateTimePickerFormat.Short;
            DateOfBirthPicker.Location = new Point(166, 153);
            DateOfBirthPicker.Name = "DateOfBirthPicker";
            DateOfBirthPicker.Size = new Size(200, 22);
            DateOfBirthPicker.TabIndex = 26;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(166, 393);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(155, 22);
            comboBox1.TabIndex = 27;
            // 
            // lastNameTxtb
            // 
            lastNameTxtb.Location = new Point(166, 125);
            lastNameTxtb.Name = "lastNameTxtb";
            lastNameTxtb.Size = new Size(444, 22);
            lastNameTxtb.TabIndex = 30;
            // 
            // firstNameTxtb
            // 
            firstNameTxtb.Location = new Point(166, 97);
            firstNameTxtb.Name = "firstNameTxtb";
            firstNameTxtb.Size = new Size(444, 22);
            firstNameTxtb.TabIndex = 29;
            // 
            // CancelBtn
            // 
            CancelBtn.Image = Properties.Resources.cancel_16;
            CancelBtn.Location = new Point(392, 472);
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Size = new Size(84, 32);
            CancelBtn.TabIndex = 32;
            CancelBtn.Text = "Cancel";
            CancelBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            CancelBtn.UseVisualStyleBackColor = true;
            CancelBtn.Click += CancelBtn_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(12, 490);
            label16.Name = "label16";
            label16.Size = new Size(319, 14);
            label16.TabIndex = 33;
            label16.Text = "Neretva Bank - Bank Management Software 2026";
            // 
            // createAccountBtn
            // 
            createAccountBtn.Image = Properties.Resources.ok_16;
            createAccountBtn.Location = new Point(482, 472);
            createAccountBtn.Name = "createAccountBtn";
            createAccountBtn.Size = new Size(128, 32);
            createAccountBtn.TabIndex = 34;
            createAccountBtn.Text = "Create Account";
            createAccountBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            createAccountBtn.UseVisualStyleBackColor = true;
            createAccountBtn.Click += createAccountBtn_Click;
            // 
            // isAdmingCHKB
            // 
            isAdmingCHKB.AutoSize = true;
            isAdmingCHKB.Location = new Point(69, 434);
            isAdmingCHKB.Name = "isAdmingCHKB";
            isAdmingCHKB.Size = new Size(164, 18);
            isAdmingCHKB.TabIndex = 35;
            isAdmingCHKB.Text = "Create admin account";
            isAdmingCHKB.UseVisualStyleBackColor = true;
            isAdmingCHKB.CheckedChanged += isAdmingCHKB_CheckedChanged;
            // 
            // adminKeyTXTB
            // 
            adminKeyTXTB.Location = new Point(239, 432);
            adminKeyTXTB.MaxLength = 12;
            adminKeyTXTB.Name = "adminKeyTXTB";
            adminKeyTXTB.Size = new Size(203, 22);
            adminKeyTXTB.TabIndex = 36;
            adminKeyTXTB.Text = "Enter an admin key here";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // accountCreation
            // 
            AutoScaleDimensions = new SizeF(8F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 236, 235);
            ClientSize = new Size(633, 516);
            Controls.Add(adminKeyTXTB);
            Controls.Add(isAdmingCHKB);
            Controls.Add(createAccountBtn);
            Controls.Add(label16);
            Controls.Add(CancelBtn);
            Controls.Add(lastNameTxtb);
            Controls.Add(firstNameTxtb);
            Controls.Add(comboBox1);
            Controls.Add(DateOfBirthPicker);
            Controls.Add(label14);
            Controls.Add(ConfirmPasswordTxtb);
            Controls.Add(label13);
            Controls.Add(PasswordTxtb);
            Controls.Add(label12);
            Controls.Add(userNameTxb);
            Controls.Add(label11);
            Controls.Add(PhoneTxtb);
            Controls.Add(label10);
            Controls.Add(EmailTxtb);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(26, 26, 26);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "accountCreation";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Neretva Bank - Create Account";
            Load += accountCreation_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label7;
        private Label label8;
        private TextBox EmailTxtb;
        private Label label9;
        private TextBox PhoneTxtb;
        private Label label10;
        private TextBox userNameTxb;
        private Label label11;
        private TextBox PasswordTxtb;
        private Label label12;
        private TextBox ConfirmPasswordTxtb;
        private Label label13;
        private TextBox textBox9;
        private Label label14;
        private TextBox textBox10;
        private DateTimePicker DateOfBirthPicker;
        private ComboBox comboBox1;
        private TextBox lastNameTxtb;
        private TextBox firstNameTxtb;
        private Button button1;
        private Button CancelBtn;
        private Label label16;
        private Button createAccountBtn;
        private CheckBox isAdmingCHKB;
        private TextBox adminKeyTXTB;
        private ErrorProvider errorProvider1;
    }
}