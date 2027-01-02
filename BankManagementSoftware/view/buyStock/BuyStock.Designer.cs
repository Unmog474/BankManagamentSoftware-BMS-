namespace BankManagementSoftware.view.buyStock
{
    partial class BuyStock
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BuyStock));
            BuyBtn = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            comboBox1 = new ComboBox();
            panel1 = new Panel();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            currentPriceLBL = new Label();
            label5 = new Label();
            label10 = new Label();
            label11 = new Label();
            comboBox2 = new ComboBox();
            label12 = new Label();
            BalanceLBL = new Label();
            label13 = new Label();
            numericUpDown1 = new NumericUpDown();
            label14 = new Label();
            panel2 = new Panel();
            YouPayLbl = new Label();
            TotalLbl = new Label();
            label24 = new Label();
            label23 = new Label();
            label19 = new Label();
            label20 = new Label();
            SharesLbl = new Label();
            PPSLBL = new Label();
            label18 = new Label();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            label21 = new Label();
            CancelBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // BuyBtn
            // 
            BuyBtn.Image = Properties.Resources.ok_16;
            BuyBtn.Location = new Point(386, 516);
            BuyBtn.Name = "BuyBtn";
            BuyBtn.Size = new Size(106, 33);
            BuyBtn.TabIndex = 0;
            BuyBtn.Text = "Buy";
            BuyBtn.TextAlign = ContentAlignment.MiddleRight;
            BuyBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            BuyBtn.UseVisualStyleBackColor = true;
            BuyBtn.Click += BuyBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(66, 12);
            label1.Name = "label1";
            label1.Size = new Size(108, 18);
            label1.TabIndex = 2;
            label1.Text = "Buy a stock";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.buy_32;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(48, 48);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(66, 30);
            label2.Name = "label2";
            label2.Size = new Size(426, 14);
            label2.TabIndex = 4;
            label2.Text = "Choose a stock and how many shares you want. Prices are in USD";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 10F, FontStyle.Bold);
            label3.Location = new Point(12, 81);
            label3.Name = "label3";
            label3.Size = new Size(51, 17);
            label3.TabIndex = 5;
            label3.Text = "Stock";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(57, 109);
            label4.Name = "label4";
            label4.Size = new Size(46, 14);
            label4.TabIndex = 6;
            label4.Text = "Stock:";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(109, 106);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(383, 22);
            comboBox1.TabIndex = 7;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // panel1
            // 
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(currentPriceLBL);
            panel1.Controls.Add(label5);
            panel1.Location = new Point(29, 134);
            panel1.Name = "panel1";
            panel1.Size = new Size(463, 60);
            panel1.TabIndex = 8;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Verdana", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(401, 37);
            label9.Name = "label9";
            label9.Size = new Size(28, 18);
            label9.TabIndex = 14;
            label9.Text = "34";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(389, 9);
            label8.Name = "label8";
            label8.Size = new Size(62, 14);
            label8.TabIndex = 13;
            label8.Text = "Day high";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Verdana", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(197, 37);
            label7.Name = "label7";
            label7.Size = new Size(78, 18);
            label7.TabIndex = 12;
            label7.Text = "+1,35%";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(197, 9);
            label6.Name = "label6";
            label6.Size = new Size(44, 14);
            label6.TabIndex = 11;
            label6.Text = "Today";
            // 
            // currentPriceLBL
            // 
            currentPriceLBL.AutoSize = true;
            currentPriceLBL.Font = new Font("Verdana", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            currentPriceLBL.Location = new Point(5, 33);
            currentPriceLBL.Name = "currentPriceLBL";
            currentPriceLBL.Size = new Size(104, 23);
            currentPriceLBL.TabIndex = 10;
            currentPriceLBL.Text = "900 USD";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(5, 9);
            label5.Name = "label5";
            label5.Size = new Size(89, 14);
            label5.TabIndex = 9;
            label5.Text = "Current Price";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Verdana", 10F, FontStyle.Bold);
            label10.Location = new Point(12, 213);
            label10.Name = "label10";
            label10.Size = new Size(53, 17);
            label10.TabIndex = 9;
            label10.Text = "Order";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(36, 255);
            label11.Name = "label11";
            label11.Size = new Size(67, 14);
            label11.TabIndex = 10;
            label11.Text = "Pay from:";
            // 
            // comboBox2
            // 
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(109, 252);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(359, 22);
            comboBox2.TabIndex = 11;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(109, 277);
            label12.Name = "label12";
            label12.Size = new Size(121, 14);
            label12.TabIndex = 12;
            label12.Text = "Available balance:";
            // 
            // BalanceLBL
            // 
            BalanceLBL.AutoSize = true;
            BalanceLBL.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BalanceLBL.Location = new Point(226, 277);
            BalanceLBL.Name = "BalanceLBL";
            BalanceLBL.Size = new Size(76, 14);
            BalanceLBL.TabIndex = 13;
            BalanceLBL.Text = "1800 BAM";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(47, 305);
            label13.Name = "label13";
            label13.Size = new Size(56, 14);
            label13.TabIndex = 14;
            label13.Text = "Shares:";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(109, 303);
            numericUpDown1.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(92, 22);
            numericUpDown1.TabIndex = 15;
            numericUpDown1.TextAlign = HorizontalAlignment.Right;
            numericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Verdana", 10F, FontStyle.Bold);
            label14.Location = new Point(12, 339);
            label14.Name = "label14";
            label14.Size = new Size(81, 17);
            label14.TabIndex = 16;
            label14.Text = "Summary";
            // 
            // panel2
            // 
            panel2.Controls.Add(YouPayLbl);
            panel2.Controls.Add(TotalLbl);
            panel2.Controls.Add(label24);
            panel2.Controls.Add(label23);
            panel2.Controls.Add(label19);
            panel2.Controls.Add(label20);
            panel2.Controls.Add(SharesLbl);
            panel2.Controls.Add(PPSLBL);
            panel2.Controls.Add(label18);
            panel2.Controls.Add(label17);
            panel2.Controls.Add(label16);
            panel2.Controls.Add(label15);
            panel2.Location = new Point(29, 363);
            panel2.Name = "panel2";
            panel2.Size = new Size(463, 147);
            panel2.TabIndex = 17;
            // 
            // YouPayLbl
            // 
            YouPayLbl.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            YouPayLbl.Location = new Point(336, 119);
            YouPayLbl.Name = "YouPayLbl";
            YouPayLbl.Size = new Size(115, 14);
            YouPayLbl.TabIndex = 22;
            YouPayLbl.Text = "You pay";
            YouPayLbl.TextAlign = ContentAlignment.MiddleRight;
            // 
            // TotalLbl
            // 
            TotalLbl.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TotalLbl.Location = new Point(336, 93);
            TotalLbl.Name = "TotalLbl";
            TotalLbl.Size = new Size(115, 14);
            TotalLbl.TabIndex = 21;
            TotalLbl.Text = "Total";
            TotalLbl.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label24.Location = new Point(7, 119);
            label24.Name = "label24";
            label24.Size = new Size(61, 14);
            label24.TabIndex = 20;
            label24.Text = "You pay";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label23.Location = new Point(7, 93);
            label23.Name = "label23";
            label23.Size = new Size(40, 14);
            label23.TabIndex = 19;
            label23.Text = "Total";
            // 
            // label19
            // 
            label19.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label19.Location = new Point(336, 63);
            label19.Name = "label19";
            label19.Size = new Size(115, 14);
            label19.TabIndex = 18;
            label19.Text = "2.00 USD";
            label19.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label20
            // 
            label20.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label20.Location = new Point(336, 45);
            label20.Name = "label20";
            label20.Size = new Size(115, 14);
            label20.TabIndex = 17;
            label20.Text = "Subtotal";
            label20.TextAlign = ContentAlignment.MiddleRight;
            // 
            // SharesLbl
            // 
            SharesLbl.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SharesLbl.Location = new Point(336, 27);
            SharesLbl.Name = "SharesLbl";
            SharesLbl.Size = new Size(115, 14);
            SharesLbl.TabIndex = 16;
            SharesLbl.Text = "Shares";
            SharesLbl.TextAlign = ContentAlignment.MiddleRight;
            // 
            // PPSLBL
            // 
            PPSLBL.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PPSLBL.Location = new Point(336, 9);
            PPSLBL.Name = "PPSLBL";
            PPSLBL.Size = new Size(115, 14);
            PPSLBL.TabIndex = 15;
            PPSLBL.Text = "Price per share";
            PPSLBL.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label18.Location = new Point(7, 63);
            label18.Name = "label18";
            label18.Size = new Size(30, 14);
            label18.TabIndex = 14;
            label18.Text = "Fee";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.Location = new Point(7, 45);
            label17.Name = "label17";
            label17.Size = new Size(60, 14);
            label17.TabIndex = 13;
            label17.Text = "Subtotal";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label16.Location = new Point(7, 27);
            label16.Name = "label16";
            label16.Size = new Size(51, 14);
            label16.TabIndex = 12;
            label16.Text = "Shares";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(7, 9);
            label15.Name = "label15";
            label15.Size = new Size(102, 14);
            label15.TabIndex = 11;
            label15.Text = "Price per share";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label21.Location = new Point(29, 516);
            label21.Name = "label21";
            label21.Size = new Size(215, 14);
            label21.TabIndex = 23;
            label21.Text = "Exchange rate 1 USD = 1.80 BAM";
            // 
            // CancelBtn
            // 
            CancelBtn.Image = Properties.Resources.cancel_16;
            CancelBtn.Location = new Point(274, 516);
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Size = new Size(106, 33);
            CancelBtn.TabIndex = 1;
            CancelBtn.Text = "Cancel";
            CancelBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            CancelBtn.UseVisualStyleBackColor = true;
            CancelBtn.Click += CancelBtn_Click;
            // 
            // BuyStock
            // 
            AutoScaleDimensions = new SizeF(8F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 236, 235);
            ClientSize = new Size(504, 561);
            Controls.Add(label21);
            Controls.Add(panel2);
            Controls.Add(label14);
            Controls.Add(numericUpDown1);
            Controls.Add(label13);
            Controls.Add(BalanceLBL);
            Controls.Add(label12);
            Controls.Add(comboBox2);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(panel1);
            Controls.Add(comboBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(CancelBtn);
            Controls.Add(BuyBtn);
            Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(60, 60, 60);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(520, 600);
            MinimizeBox = false;
            MinimumSize = new Size(520, 600);
            Name = "BuyStock";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Neretva Bank - Buy Stock";
            Load += BuyStock_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BuyBtn;
        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox comboBox1;
        private Panel panel1;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label currentPriceLBL;
        private Label label5;
        private Label label10;
        private Label label11;
        private ComboBox comboBox2;
        private Label label12;
        private Label BalanceLBL;
        private Label label13;
        private NumericUpDown numericUpDown1;
        private Label label14;
        private Panel panel2;
        private Label label18;
        private Label label17;
        private Label label16;
        private Label label15;
        private Label label24;
        private Label label23;
        private Label label19;
        private Label label20;
        private Label SharesLbl;
        private Label PPSLBL;
        private Label YouPayLbl;
        private Label TotalLbl;
        private Label label21;
        private Button CancelBtn;
    }
}