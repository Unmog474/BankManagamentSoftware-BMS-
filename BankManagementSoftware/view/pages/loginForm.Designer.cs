namespace BankManagementSoftware
{
    partial class loginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(loginForm));
            label1 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            UsernameTxtb = new TextBox();
            LogInBTN = new Button();
            cancelBTN = new Button();
            createAccountLBL = new LinkLabel();
            passwordTxtb = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(75, 110, 158);
            label1.Location = new Point(82, 9);
            label1.Name = "label1";
            label1.Size = new Size(262, 14);
            label1.TabIndex = 0;
            label1.Text = "BANK MANAGEMENT SOFTWARE 2026";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 11F, FontStyle.Bold);
            label2.Location = new Point(82, 24);
            label2.Name = "label2";
            label2.Size = new Size(195, 18);
            label2.TabIndex = 1;
            label2.Text = "Log in to Neretva bank";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.login_padlock_48;
            pictureBox1.Location = new Point(12, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(48, 48);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(60, 60, 60);
            label3.Location = new Point(82, 49);
            label3.Name = "label3";
            label3.Size = new Size(397, 14);
            label3.TabIndex = 3;
            label3.Text = "Enter your user name and password to access your accounts.";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(104, 84);
            label4.Name = "label4";
            label4.Size = new Size(76, 14);
            label4.TabIndex = 4;
            label4.Text = "&Username:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(106, 112);
            label5.Name = "label5";
            label5.Size = new Size(74, 14);
            label5.TabIndex = 5;
            label5.Text = "&Password:";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // UsernameTxtb
            // 
            UsernameTxtb.Location = new Point(190, 81);
            UsernameTxtb.Name = "UsernameTxtb";
            UsernameTxtb.Size = new Size(289, 22);
            UsernameTxtb.TabIndex = 7;
            UsernameTxtb.TextChanged += UsernameTxtb_TextChanged;
            // 
            // LogInBTN
            // 
            LogInBTN.Image = Properties.Resources.ok_16;
            LogInBTN.Location = new Point(433, 203);
            LogInBTN.Name = "LogInBTN";
            LogInBTN.Size = new Size(85, 29);
            LogInBTN.TabIndex = 9;
            LogInBTN.Text = "Log In";
            LogInBTN.TextImageRelation = TextImageRelation.ImageBeforeText;
            LogInBTN.UseVisualStyleBackColor = true;
            LogInBTN.Click += LogInBTN_Click;
            // 
            // cancelBTN
            // 
            cancelBTN.Image = Properties.Resources.cancel_16;
            cancelBTN.Location = new Point(342, 203);
            cancelBTN.Name = "cancelBTN";
            cancelBTN.Size = new Size(85, 29);
            cancelBTN.TabIndex = 10;
            cancelBTN.Text = "Cancel";
            cancelBTN.TextImageRelation = TextImageRelation.ImageBeforeText;
            cancelBTN.UseVisualStyleBackColor = true;
            cancelBTN.Click += cancelBTN_Click;
            // 
            // createAccountLBL
            // 
            createAccountLBL.AutoSize = true;
            createAccountLBL.LinkColor = Color.FromArgb(45, 91, 154);
            createAccountLBL.Location = new Point(12, 218);
            createAccountLBL.Name = "createAccountLBL";
            createAccountLBL.Size = new Size(115, 14);
            createAccountLBL.TabIndex = 11;
            createAccountLBL.TabStop = true;
            createAccountLBL.Text = "Create account...";
            createAccountLBL.LinkClicked += createAccountLBL_LinkClicked;
            // 
            // passwordTxtb
            // 
            passwordTxtb.Location = new Point(190, 109);
            passwordTxtb.Name = "passwordTxtb";
            passwordTxtb.Size = new Size(289, 22);
            passwordTxtb.TabIndex = 12;
            // 
            // errorProvider1
            // 
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider1.ContainerControl = this;
            // 
            // loginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 236, 235);
            ClientSize = new Size(530, 244);
            Controls.Add(passwordTxtb);
            Controls.Add(createAccountLBL);
            Controls.Add(cancelBTN);
            Controls.Add(LogInBTN);
            Controls.Add(UsernameTxtb);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(26, 26, 26);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimizeBox = false;
            Name = "loginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NeretvaBank - Log In";
            Load += loginForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private PictureBox pictureBox1;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox textBox1;
        private TextBox UsernameTxtb;
        private Button LogInBTN;
        private Button cancelBTN;
        private LinkLabel createAccountLBL;
        private TextBox passwordTxtb;
        private ErrorProvider errorProvider1;
    }
}