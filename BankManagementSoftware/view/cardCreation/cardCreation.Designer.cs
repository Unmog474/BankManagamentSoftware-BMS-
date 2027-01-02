namespace BankManagementSoftware.view.cardCreation
{
    partial class cardCreation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cardCreation));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            linkedAccountSelect = new ComboBox();
            holderTxtb = new TextBox();
            label6 = new Label();
            pnlCardType = new Panel();
            panel3 = new Panel();
            label11 = new Label();
            label12 = new Label();
            rbRechargable = new RadioButton();
            panel2 = new Panel();
            panel1 = new Panel();
            label9 = new Label();
            label10 = new Label();
            label8 = new Label();
            rbCredit = new RadioButton();
            label7 = new Label();
            rbDebit = new RadioButton();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            label16 = new Label();
            cardNumberTxtb = new TextBox();
            cvcTxtb = new TextBox();
            expTxtb = new TextBox();
            reGenerateBtn = new Button();
            label17 = new Label();
            panel4 = new Panel();
            nameDisplay = new Label();
            expDateDisplay = new Label();
            cardNumberDisplay = new Label();
            label18 = new Label();
            label19 = new Label();
            panel5 = new Panel();
            label22 = new Label();
            CancelBtn = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlCardType.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.new_card_32;
            pictureBox1.Location = new Point(22, 22);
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
            label1.Location = new Point(86, 20);
            label1.Name = "label1";
            label1.Size = new Size(157, 18);
            label1.TabIndex = 1;
            label1.Text = "Create a new card";
            // 
            // label2
            // 
            label2.ForeColor = Color.FromArgb(60, 60, 60);
            label2.Location = new Point(86, 44);
            label2.Name = "label2";
            label2.Size = new Size(640, 32);
            label2.TabIndex = 2;
            label2.Text = "Choose an account and a card type. The number, CVC and expiry date are generated for you.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 163);
            label3.Name = "label3";
            label3.Size = new Size(71, 14);
            label3.TabIndex = 3;
            label3.Text = "Card type";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 81);
            label4.Name = "label4";
            label4.Size = new Size(86, 14);
            label4.TabIndex = 4;
            label4.Text = "Card details";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(60, 60, 60);
            label5.Location = new Point(33, 108);
            label5.Name = "label5";
            label5.Size = new Size(106, 14);
            label5.TabIndex = 5;
            label5.Text = "Linked account:";
            // 
            // linkedAccountSelect
            // 
            linkedAccountSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            linkedAccountSelect.FormattingEnabled = true;
            linkedAccountSelect.Location = new Point(145, 105);
            linkedAccountSelect.Name = "linkedAccountSelect";
            linkedAccountSelect.Size = new Size(206, 22);
            linkedAccountSelect.TabIndex = 6;
            // 
            // holderTxtb
            // 
            holderTxtb.Enabled = false;
            holderTxtb.Location = new Point(145, 133);
            holderTxtb.Name = "holderTxtb";
            holderTxtb.Size = new Size(206, 22);
            holderTxtb.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(60, 60, 60);
            label6.Location = new Point(51, 136);
            label6.Name = "label6";
            label6.Size = new Size(86, 14);
            label6.TabIndex = 8;
            label6.Text = "Card holder:";
            // 
            // pnlCardType
            // 
            pnlCardType.Controls.Add(panel3);
            pnlCardType.Controls.Add(label11);
            pnlCardType.Controls.Add(label12);
            pnlCardType.Controls.Add(rbRechargable);
            pnlCardType.Controls.Add(panel2);
            pnlCardType.Controls.Add(panel1);
            pnlCardType.Controls.Add(label9);
            pnlCardType.Controls.Add(label10);
            pnlCardType.Controls.Add(label8);
            pnlCardType.Controls.Add(rbCredit);
            pnlCardType.Controls.Add(label7);
            pnlCardType.Controls.Add(rbDebit);
            pnlCardType.Location = new Point(33, 190);
            pnlCardType.Name = "pnlCardType";
            pnlCardType.Size = new Size(318, 152);
            pnlCardType.TabIndex = 9;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(206, 92, 0);
            panel3.Location = new Point(23, 117);
            panel3.Name = "panel3";
            panel3.Size = new Size(15, 15);
            panel3.TabIndex = 11;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Verdana", 8F);
            label11.ForeColor = Color.FromArgb(60, 60, 60);
            label11.Location = new Point(44, 125);
            label11.Name = "label11";
            label11.Size = new Size(160, 13);
            label11.TabIndex = 10;
            label11.Text = "Top it up again at any time";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(44, 111);
            label12.Name = "label12";
            label12.Size = new Size(97, 14);
            label12.TabIndex = 9;
            label12.Text = "Rechargeable";
            // 
            // rbRechargable
            // 
            rbRechargable.AutoSize = true;
            rbRechargable.Location = new Point(3, 117);
            rbRechargable.Name = "rbRechargable";
            rbRechargable.Size = new Size(14, 13);
            rbRechargable.TabIndex = 8;
            rbRechargable.UseVisualStyleBackColor = true;
            rbRechargable.CheckedChanged += rbRechargable_CheckedChanged;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(78, 154, 6);
            panel2.Location = new Point(23, 66);
            panel2.Name = "panel2";
            panel2.Size = new Size(15, 15);
            panel2.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(52, 101, 164);
            panel1.Location = new Point(23, 13);
            panel1.Name = "panel1";
            panel1.Size = new Size(15, 15);
            panel1.TabIndex = 3;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Verdana", 8F);
            label9.ForeColor = Color.FromArgb(60, 60, 60);
            label9.Location = new Point(44, 74);
            label9.Name = "label9";
            label9.Size = new Size(175, 13);
            label9.TabIndex = 6;
            label9.Text = "Borrow up to your credit limit";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(44, 60);
            label10.Name = "label10";
            label10.Size = new Size(47, 14);
            label10.TabIndex = 5;
            label10.Text = "Credit";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Verdana", 8F);
            label8.ForeColor = Color.FromArgb(60, 60, 60);
            label8.Location = new Point(44, 23);
            label8.Name = "label8";
            label8.Size = new Size(242, 13);
            label8.TabIndex = 2;
            label8.Text = "Spend money straight from your account";
            // 
            // rbCredit
            // 
            rbCredit.AutoSize = true;
            rbCredit.Location = new Point(3, 67);
            rbCredit.Name = "rbCredit";
            rbCredit.Size = new Size(14, 13);
            rbCredit.TabIndex = 4;
            rbCredit.UseVisualStyleBackColor = true;
            rbCredit.CheckedChanged += rbCredit_CheckedChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(44, 9);
            label7.Name = "label7";
            label7.Size = new Size(42, 14);
            label7.TabIndex = 1;
            label7.Text = "Debit";
            // 
            // rbDebit
            // 
            rbDebit.AutoSize = true;
            rbDebit.Checked = true;
            rbDebit.Location = new Point(3, 15);
            rbDebit.Name = "rbDebit";
            rbDebit.Size = new Size(14, 13);
            rbDebit.TabIndex = 0;
            rbDebit.TabStop = true;
            rbDebit.UseVisualStyleBackColor = true;
            rbDebit.CheckedChanged += rbDebit_CheckedChanged;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(12, 356);
            label13.Name = "label13";
            label13.Size = new Size(124, 14);
            label13.TabIndex = 10;
            label13.Text = "Generated details";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.ForeColor = Color.FromArgb(60, 60, 60);
            label14.Location = new Point(33, 384);
            label14.Name = "label14";
            label14.Size = new Size(94, 14);
            label14.TabIndex = 11;
            label14.Text = "Card number:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.ForeColor = Color.FromArgb(60, 60, 60);
            label15.Location = new Point(89, 420);
            label15.Name = "label15";
            label15.Size = new Size(38, 14);
            label15.TabIndex = 12;
            label15.Text = "CVC:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.ForeColor = Color.FromArgb(60, 60, 60);
            label16.Location = new Point(69, 452);
            label16.Name = "label16";
            label16.Size = new Size(58, 14);
            label16.TabIndex = 13;
            label16.Text = "Expires:";
            // 
            // cardNumberTxtb
            // 
            cardNumberTxtb.Enabled = false;
            cardNumberTxtb.Location = new Point(133, 381);
            cardNumberTxtb.Name = "cardNumberTxtb";
            cardNumberTxtb.Size = new Size(218, 22);
            cardNumberTxtb.TabIndex = 14;
            // 
            // cvcTxtb
            // 
            cvcTxtb.Enabled = false;
            cvcTxtb.Location = new Point(133, 417);
            cvcTxtb.Name = "cvcTxtb";
            cvcTxtb.Size = new Size(81, 22);
            cvcTxtb.TabIndex = 15;
            // 
            // expTxtb
            // 
            expTxtb.Enabled = false;
            expTxtb.Location = new Point(133, 449);
            expTxtb.Name = "expTxtb";
            expTxtb.Size = new Size(81, 22);
            expTxtb.TabIndex = 16;
            // 
            // reGenerateBtn
            // 
            reGenerateBtn.Image = Properties.Resources.refresh_24;
            reGenerateBtn.Location = new Point(133, 487);
            reGenerateBtn.Name = "reGenerateBtn";
            reGenerateBtn.Size = new Size(159, 38);
            reGenerateBtn.TabIndex = 17;
            reGenerateBtn.Text = "Generate Again";
            reGenerateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            reGenerateBtn.UseVisualStyleBackColor = true;
            reGenerateBtn.Click += reGenerateBtn_Click;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.ForeColor = Color.FromArgb(60, 60, 60);
            label17.Location = new Point(12, 583);
            label17.Name = "label17";
            label17.Size = new Size(221, 14);
            label17.TabIndex = 18;
            label17.Text = "Bank Management Software 2026";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(237, 236, 235);
            panel4.BackgroundImage = Properties.Resources.card_front_debit;
            panel4.Controls.Add(nameDisplay);
            panel4.Controls.Add(expDateDisplay);
            panel4.Controls.Add(cardNumberDisplay);
            panel4.Location = new Point(402, 105);
            panel4.Name = "panel4";
            panel4.Size = new Size(320, 200);
            panel4.TabIndex = 19;
            // 
            // nameDisplay
            // 
            nameDisplay.AutoSize = true;
            nameDisplay.BackColor = Color.Transparent;
            nameDisplay.Font = new Font("Verdana", 9F, FontStyle.Bold);
            nameDisplay.ForeColor = Color.White;
            nameDisplay.Location = new Point(17, 171);
            nameDisplay.Name = "nameDisplay";
            nameDisplay.Size = new Size(68, 14);
            nameDisplay.TabIndex = 2;
            nameDisplay.Text = "John Doe";
            // 
            // expDateDisplay
            // 
            expDateDisplay.AutoSize = true;
            expDateDisplay.BackColor = Color.Transparent;
            expDateDisplay.Font = new Font("Verdana", 9F);
            expDateDisplay.ForeColor = Color.White;
            expDateDisplay.Location = new Point(238, 171);
            expDateDisplay.Name = "expDateDisplay";
            expDateDisplay.Size = new Size(44, 14);
            expDateDisplay.TabIndex = 1;
            expDateDisplay.Text = "XX/XX";
            // 
            // cardNumberDisplay
            // 
            cardNumberDisplay.AutoSize = true;
            cardNumberDisplay.BackColor = Color.Transparent;
            cardNumberDisplay.Font = new Font("Verdana", 14F);
            cardNumberDisplay.ForeColor = Color.White;
            cardNumberDisplay.Location = new Point(17, 108);
            cardNumberDisplay.Name = "cardNumberDisplay";
            cardNumberDisplay.Size = new Size(239, 23);
            cardNumberDisplay.TabIndex = 0;
            cardNumberDisplay.Text = "XXXX XXXX XXXX XXXX";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.Location = new Point(402, 81);
            label18.Name = "label18";
            label18.Size = new Size(42, 14);
            label18.TabIndex = 20;
            label18.Text = "Front";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.Location = new Point(402, 328);
            label19.Name = "label19";
            label19.Size = new Size(39, 14);
            label19.TabIndex = 22;
            label19.Text = "Back";
            // 
            // panel5
            // 
            panel5.BackgroundImage = Properties.Resources.card_back_debit;
            panel5.Controls.Add(label22);
            panel5.Location = new Point(402, 352);
            panel5.Name = "panel5";
            panel5.Size = new Size(320, 200);
            panel5.TabIndex = 21;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.BackColor = Color.Transparent;
            label22.Font = new Font("Verdana", 11F, FontStyle.Bold);
            label22.ForeColor = Color.Black;
            label22.Location = new Point(240, 88);
            label22.Name = "label22";
            label22.Size = new Size(41, 18);
            label22.TabIndex = 3;
            label22.Text = "XXX";
            // 
            // CancelBtn
            // 
            CancelBtn.Image = Properties.Resources.cancel_16;
            CancelBtn.Location = new Point(474, 563);
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Size = new Size(105, 38);
            CancelBtn.TabIndex = 23;
            CancelBtn.Text = "Cancel";
            CancelBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            CancelBtn.UseVisualStyleBackColor = true;
            CancelBtn.Click += CancelBtn_Click;
            // 
            // button2
            // 
            button2.Image = Properties.Resources.ok_16;
            button2.Location = new Point(585, 563);
            button2.Name = "button2";
            button2.Size = new Size(137, 38);
            button2.TabIndex = 24;
            button2.Text = "Create Card";
            button2.TextImageRelation = TextImageRelation.ImageBeforeText;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // cardCreation
            // 
            AutoScaleDimensions = new SizeF(8F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 236, 235);
            ClientSize = new Size(744, 606);
            Controls.Add(button2);
            Controls.Add(CancelBtn);
            Controls.Add(label19);
            Controls.Add(panel5);
            Controls.Add(label18);
            Controls.Add(panel4);
            Controls.Add(label17);
            Controls.Add(reGenerateBtn);
            Controls.Add(expTxtb);
            Controls.Add(cvcTxtb);
            Controls.Add(cardNumberTxtb);
            Controls.Add(label16);
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(pnlCardType);
            Controls.Add(label6);
            Controls.Add(holderTxtb);
            Controls.Add(linkedAccountSelect);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "cardCreation";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Neretva Bank - New Card";
            Load += cardCreation_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlCardType.ResumeLayout(false);
            pnlCardType.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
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
        private ComboBox linkedAccountSelect;
        private TextBox holderTxtb;
        private Label label6;
        private Panel pnlCardType;
        private RadioButton rbDebit;
        private Label label8;
        private Label label7;
        private Panel panel1;
        private Panel panel3;
        private Label label11;
        private Label label12;
        private RadioButton rbRechargable;
        private Panel panel2;
        private Label label9;
        private Label label10;
        private RadioButton rbCredit;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label16;
        private TextBox cardNumberTxtb;
        private TextBox cvcTxtb;
        private TextBox expTxtb;
        private Button reGenerateBtn;
        private Label label17;
        private Panel panel4;
        private Label label18;
        private Label label19;
        private Panel panel5;
        private Label cardNumberDisplay;
        private Label expDateDisplay;
        private Label nameDisplay;
        private Label label22;
        private Button CancelBtn;
        private Button button2;
    }
}