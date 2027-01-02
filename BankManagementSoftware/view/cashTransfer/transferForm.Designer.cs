namespace BankManagementSoftware.view.cashTransfer
{
    partial class transferForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(transferForm));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            balanceLBL = new Label();
            accountsCmbbx = new ComboBox();
            label8 = new Label();
            accountNumberTxtb = new TextBox();
            label9 = new Label();
            pictureBox2 = new PictureBox();
            recipiantLbl = new Label();
            label10 = new Label();
            label11 = new Label();
            transferAmounttxtb = new NumericUpDown();
            label12 = new Label();
            descriptionTxtb = new TextBox();
            label17 = new Label();
            transferBtn = new Button();
            CancelBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)transferAmounttxtb).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.transfer_32;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(48, 48);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 11F, FontStyle.Bold);
            label1.Location = new Point(66, 12);
            label1.Name = "label1";
            label1.Size = new Size(138, 18);
            label1.TabIndex = 1;
            label1.Text = "Transfer money";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 9F);
            label2.ForeColor = Color.FromArgb(60, 60, 60);
            label2.Location = new Point(66, 30);
            label2.Name = "label2";
            label2.Size = new Size(477, 14);
            label2.TabIndex = 2;
            label2.Text = "Send money from one of your accounts to another Neretva Bank customer.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 9F, FontStyle.Bold);
            label3.Location = new Point(12, 76);
            label3.Name = "label3";
            label3.Size = new Size(41, 14);
            label3.TabIndex = 3;
            label3.Text = "From";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 9F, FontStyle.Bold);
            label4.Location = new Point(12, 136);
            label4.Name = "label4";
            label4.Size = new Size(23, 14);
            label4.TabIndex = 4;
            label4.Text = "To";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 9F, FontStyle.Bold);
            label5.Location = new Point(12, 231);
            label5.Name = "label5";
            label5.Size = new Size(57, 14);
            label5.TabIndex = 5;
            label5.Text = "Amount";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Verdana", 9F);
            label6.ForeColor = Color.FromArgb(60, 60, 60);
            label6.Location = new Point(43, 99);
            label6.Name = "label6";
            label6.Size = new Size(92, 14);
            label6.TabIndex = 6;
            label6.Text = "Your account:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Verdana", 9F);
            label7.ForeColor = Color.FromArgb(60, 60, 60);
            label7.Location = new Point(141, 127);
            label7.Name = "label7";
            label7.Size = new Size(121, 14);
            label7.TabIndex = 7;
            label7.Text = "Available balance:";
            // 
            // balanceLBL
            // 
            balanceLBL.AutoSize = true;
            balanceLBL.Font = new Font("Verdana", 9F, FontStyle.Bold);
            balanceLBL.ForeColor = Color.FromArgb(60, 60, 60);
            balanceLBL.Location = new Point(268, 127);
            balanceLBL.Name = "balanceLBL";
            balanceLBL.Size = new Size(59, 14);
            balanceLBL.TabIndex = 8;
            balanceLBL.Text = "Balance";
            // 
            // accountsCmbbx
            // 
            accountsCmbbx.DropDownStyle = ComboBoxStyle.DropDownList;
            accountsCmbbx.FormattingEnabled = true;
            accountsCmbbx.Location = new Point(141, 96);
            accountsCmbbx.Name = "accountsCmbbx";
            accountsCmbbx.Size = new Size(402, 22);
            accountsCmbbx.TabIndex = 9;
            accountsCmbbx.SelectedIndexChanged += accountsCmbbx_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Verdana", 9F);
            label8.ForeColor = Color.FromArgb(60, 60, 60);
            label8.Location = new Point(22, 168);
            label8.Name = "label8";
            label8.Size = new Size(113, 14);
            label8.TabIndex = 10;
            label8.Text = "Account number:";
            // 
            // accountNumberTxtb
            // 
            accountNumberTxtb.Location = new Point(141, 165);
            accountNumberTxtb.MaxLength = 15;
            accountNumberTxtb.Name = "accountNumberTxtb";
            accountNumberTxtb.Size = new Size(402, 22);
            accountNumberTxtb.TabIndex = 11;
            accountNumberTxtb.TextChanged += accountNumberTxtb_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Verdana", 9F);
            label9.ForeColor = Color.FromArgb(60, 60, 60);
            label9.Location = new Point(66, 200);
            label9.Name = "label9";
            label9.Size = new Size(69, 14);
            label9.TabIndex = 12;
            label9.Text = "Recipient:";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.ok_16;
            pictureBox2.Location = new Point(141, 200);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(16, 16);
            pictureBox2.TabIndex = 13;
            pictureBox2.TabStop = false;
            // 
            // recipiantLbl
            // 
            recipiantLbl.AutoSize = true;
            recipiantLbl.Font = new Font("Verdana", 9F);
            recipiantLbl.ForeColor = Color.FromArgb(60, 60, 60);
            recipiantLbl.Location = new Point(163, 200);
            recipiantLbl.Name = "recipiantLbl";
            recipiantLbl.Size = new Size(65, 14);
            recipiantLbl.TabIndex = 14;
            recipiantLbl.Text = "John Doe";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Verdana", 9F);
            label10.ForeColor = Color.FromArgb(60, 60, 60);
            label10.Location = new Point(75, 259);
            label10.Name = "label10";
            label10.Size = new Size(60, 14);
            label10.TabIndex = 15;
            label10.Text = "Amount:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Verdana", 9F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(60, 60, 60);
            label11.Location = new Point(278, 259);
            label11.Name = "label11";
            label11.Size = new Size(27, 14);
            label11.TabIndex = 17;
            label11.Text = "KM";
            // 
            // transferAmounttxtb
            // 
            transferAmounttxtb.DecimalPlaces = 2;
            transferAmounttxtb.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            transferAmounttxtb.Location = new Point(141, 257);
            transferAmounttxtb.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            transferAmounttxtb.Name = "transferAmounttxtb";
            transferAmounttxtb.Size = new Size(131, 22);
            transferAmounttxtb.TabIndex = 18;
            transferAmounttxtb.TextAlign = HorizontalAlignment.Right;
            transferAmounttxtb.ThousandsSeparator = true;
            transferAmounttxtb.ValueChanged += transferAmounttxtb_ValueChanged;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Verdana", 9F);
            label12.ForeColor = Color.FromArgb(60, 60, 60);
            label12.Location = new Point(53, 288);
            label12.Name = "label12";
            label12.Size = new Size(82, 14);
            label12.TabIndex = 19;
            label12.Text = "Description:";
            // 
            // descriptionTxtb
            // 
            descriptionTxtb.Location = new Point(141, 285);
            descriptionTxtb.Name = "descriptionTxtb";
            descriptionTxtb.Size = new Size(402, 22);
            descriptionTxtb.TabIndex = 20;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.ForeColor = Color.FromArgb(60, 60, 60);
            label17.Location = new Point(7, 355);
            label17.Name = "label17";
            label17.Size = new Size(221, 14);
            label17.TabIndex = 21;
            label17.Text = "Bank Management Software 2026";
            // 
            // transferBtn
            // 
            transferBtn.Image = Properties.Resources.transfer_24;
            transferBtn.Location = new Point(434, 331);
            transferBtn.Name = "transferBtn";
            transferBtn.Size = new Size(137, 38);
            transferBtn.TabIndex = 26;
            transferBtn.Text = "Transfer";
            transferBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            transferBtn.UseVisualStyleBackColor = true;
            transferBtn.Click += transferBtn_Click;
            // 
            // CancelBtn
            // 
            CancelBtn.Image = Properties.Resources.cancel_16;
            CancelBtn.Location = new Point(323, 331);
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Size = new Size(105, 38);
            CancelBtn.TabIndex = 25;
            CancelBtn.Text = "Cancel";
            CancelBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            CancelBtn.UseVisualStyleBackColor = true;
            CancelBtn.Click += CancelBtn_Click;
            // 
            // transferForm
            // 
            AutoScaleDimensions = new SizeF(8F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 236, 235);
            ClientSize = new Size(583, 378);
            Controls.Add(transferBtn);
            Controls.Add(CancelBtn);
            Controls.Add(label17);
            Controls.Add(descriptionTxtb);
            Controls.Add(label12);
            Controls.Add(transferAmounttxtb);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(recipiantLbl);
            Controls.Add(pictureBox2);
            Controls.Add(label9);
            Controls.Add(accountNumberTxtb);
            Controls.Add(label8);
            Controls.Add(accountsCmbbx);
            Controls.Add(balanceLBL);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "transferForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Neretva Bank - Transfer Money";
            Load += transferForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)transferAmounttxtb).EndInit();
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
        private Label label7;
        private Label balanceLBL;
        private ComboBox accountsCmbbx;
        private Label label8;
        private TextBox accountNumberTxtb;
        private Label label9;
        private PictureBox pictureBox2;
        private Label recipiantLbl;
        private Label label10;
        private Label label11;
        private NumericUpDown transferAmounttxtb;
        private Label label12;
        private TextBox descriptionTxtb;
        private Label label17;
        private Button transferBtn;
        private Button CancelBtn;
    }
}